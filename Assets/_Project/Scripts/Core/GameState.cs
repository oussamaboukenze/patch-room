using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace PatchRoom.Core
{
    /// <summary>Un crédit en cours : ce qu'on a emprunté, ce qu'on doit rendre au total, et ce qui reste.</summary>
    [Serializable]
    public class Loan
    {
        public int principal;     // somme empruntée
        public int total;         // somme à rendre (emprunt + intérêts)
        public int days;          // durée en jours de jeu
        public int daysLeft;      // jours restants
        public int remaining;     // reste à payer
        public int missed;        // échéances ratées (compte vide)

        public int Interest => total - principal;
        /// <summary>Mensualité... ici "journalité" : prélevée chaque matin.</summary>
        public int NextInstallment => daysLeft <= 1 ? remaining : Mathf.CeilToInt(remaining / (float)daysLeft);
        /// <summary>Remboursement anticipé : on ne paie pas les intérêts des jours qui restent.</summary>
        public int EarlyPayoff => Mathf.Max(0, remaining - Mathf.FloorToInt(Interest * (daysLeft / (float)days)));
    }

    /// <summary>Un SMS reçu sur le téléphone.</summary>
    [Serializable]
    public class PhoneMessage
    {
        public string from, text, time;
        public bool read;
    }

    /// <summary>Offres de crédit de la banque : plus c'est long, plus les intérêts sont élevés.</summary>
    public static class LoanOffers
    {
        public static readonly int[] Amounts = { 500, 1000, 1500, 2000, 3000, 5000 };
        public static readonly int[] Durations = { 7, 14, 28 };
        public const int MaxLoan = 5000;
        public const float LateFee = 0.10f;   // +10 % de l'échéance ratée

        /// <summary>Intérêts totaux selon la durée (taux du jeu : le temps passe beaucoup plus vite que dans la vraie vie).</summary>
        public static float Rate(int days) => days <= 7 ? 0.10f : days <= 14 ? 0.18f : 0.30f;

        public static int Total(int amount, int days) => Mathf.RoundToInt(amount * (1f + Rate(days)));
    }

    /// <summary>
    /// Données du joueur partagées par le PC, le téléphone et le studio :
    /// argent (en dirhams), historique bancaire, notes, outils achetés,
    /// réputation (titre d'analyste) et loyer à payer régulièrement.
    /// </summary>
    public class GameState : MonoBehaviour
    {
        public int money = 300;
        public int reputation;

        /// <summary>Mode expert : pas de guide pas à pas, mais missions mieux payées (+30 %).</summary>
        public bool expertMode;

        [Header("Loyer (prélevé tous les 30 jours de jeu, avec la facture d'électricité)")]
        public const int MonthDays = 30;
        public int rentAmount = 1200;
        public int rentDays = MonthDays;      // jours avant le prochain loyer
        public float kwhThisMonth;            // électricité consommée depuis la dernière facture
        public bool bookRead;                 // le livre a été lu en entier (récompense une seule fois)

        // Statistiques de la semaine (pour l'évaluation du chef, chaque lundi matin)
        public int weekSolved, weekLate, weekExpired, weekPhishGood, weekPhishBad;

        public void ResetWeek()
        {
            weekSolved = weekLate = weekExpired = weekPhishGood = weekPhishBad = 0;
        }

        // Statistiques de la journée (pour le bilan au réveil)
        public int dayEarned, daySpent, dayRepStart;
        public float dayKwhStart;

        public void StartDayStats()
        {
            dayEarned = 0;
            daySpent = 0;
            dayRepStart = reputation;
            dayKwhStart = kwhThisMonth;
        }
        public string homeName = "Chambre";

        public readonly List<string> transactions = new List<string>();
        public readonly List<string> notes = new List<string>
        {
            "Ne jamais écrire un mot de passe en clair.",
            "Courses : penser à commander de l'eau."
        };
        public readonly List<string> ownedTools = new List<string>();

        // Niveaux des outils et des améliorations (id -> niveau acheté)
        public readonly Dictionary<string, int> upgradeLevels = new Dictionary<string, int>();

        // Certifications : formations achetées, diplômes obtenus, jour du dernier examen (un essai par jour)
        public readonly List<string> certsBought = new List<string>();
        public readonly List<string> certs = new List<string>();
        public int lastExamDay;

        // Formation Linux : obligatoire avant le premier client dans une nouvelle partie (optionnelle dans les anciennes)
        public bool trainingRequired = true;
        public bool linuxCertified;
        public int trainingModule;        // modules déjà terminés (0 à 6)
        public bool trainingIntroDone;

        /// <summary>Les clients peuvent écrire seulement si la formation est validée (ou pas obligatoire).</summary>
        public bool CanWork => !trainingRequired || linuxCertified;

        public bool HasCert(string id) => certs.Contains(id);

        /// <summary>Crédit en cours (null = aucun).</summary>
        public Loan loan;
        public readonly List<PhoneMessage> messages = new List<PhoneMessage>();
        public event Action<PhoneMessage> SmsReceived;

        public int UnreadSms
        {
            get { int n = 0; foreach (var m in messages) if (!m.read) n++; return n; }
        }

        /// <summary>Reçoit un SMS (le texte est déjà traduit avec Loc.R / Loc.Raw).</summary>
        public void Sms(string from, string text)
        {
            var m = new PhoneMessage { from = from, text = text, time = DayCycle.NowText };
            messages.Insert(0, m);
            if (messages.Count > 60) messages.RemoveAt(messages.Count - 1);
            SmsReceived?.Invoke(m);
        }

        // ---------- Crédit ----------

        /// <summary>
        /// Plafond de crédit : comme une vraie banque, elle prête plus à quelqu'un de fiable.
        /// 1000 DH au début, +40 DH par point de réputation, 5000 DH au maximum.
        /// </summary>
        public int LoanLimit => Mathf.Clamp(1000 + reputation * 40, 1000, LoanOffers.MaxLoan);

        public bool CanBorrow(int amount) => loan == null && amount <= LoanLimit;

        public bool TakeLoan(int amount, int days)
        {
            if (!CanBorrow(amount)) return false;
            int total = LoanOffers.Total(amount, days);
            loan = new Loan { principal = amount, total = total, days = days, daysLeft = days, remaining = total };
            Earn(amount, Loc.R("Crédit PatchBank ({0} jours)", days));
            Sms("PatchBank", Loc.R("Crédit accordé : {0} DH. À rembourser : {1} DH en {2} jours (environ {3} DH prélevés chaque matin).",
                amount, total, days, loan.NextInstallment));
            return true;
        }

        /// <summary>Rembourser tout de suite ce qui reste (sans les intérêts des jours restants).</summary>
        public bool RepayEarly()
        {
            if (loan == null) return false;
            int cost = loan.EarlyPayoff;
            if (!TrySpend(cost, Loc.Raw("Remboursement anticipé du crédit"))) return false;
            Sms("PatchBank", Loc.R("Crédit remboursé ({0} DH). Merci ! Tu as économisé {1} DH d'intérêts.", cost, loan.remaining - cost));
            loan = null;
            return true;
        }

        /// <summary>Chaque matin : on prélève l'échéance du crédit. Compte trop bas = échéance ratée + pénalité.</summary>
        void ChargeLoan()
        {
            if (loan == null) return;
            int due = loan.NextInstallment;
            if (money >= due)
            {
                Debit(due, Loc.Raw("Échéance du crédit"));
                loan.remaining -= due;
                loan.daysLeft--;
                if (loan.remaining <= 0 || loan.daysLeft <= 0)
                {
                    Sms("PatchBank", Loc.Raw("Dernière échéance payée : ton crédit est terminé. Bravo !"));
                    loan = null;
                    return;
                }
                Sms("PatchBank", Loc.R("Échéance payée : {0} DH. Reste {1} DH sur {2} jour(s).", due, loan.remaining, loan.daysLeft));
            }
            else
            {
                int fee = Mathf.CeilToInt(due * LoanOffers.LateFee);
                loan.remaining += fee;
                loan.missed++;
                loan.daysLeft = Mathf.Max(1, loan.daysLeft);   // la dette ne disparaît pas
                reputation = Mathf.Max(0, reputation - 2);
                Sms("PatchBank", Loc.R("Échéance de {0} DH ratée : solde insuffisant. Pénalité +{1} DH, réputation -2. Reste à payer : {2} DH.",
                    due, fee, loan.remaining));
            }
        }

        /// <summary>Appelé quand le loyer est prélevé (true = payé, false = compte à découvert).</summary>
        public event Action<bool> RentCharged;

        public string Title =>
            Loc.Raw(reputation < 25 ? "Analyste junior" :
                    reputation < 60 ? "Analyste confirmé" :
                    reputation < 120 ? "Analyste senior" : "Expert sécurité");

        /// <summary>Points qu'il manque pour le titre suivant (0 = titre maximum).</summary>
        public int NextTitleAt => reputation < 25 ? 25 : reputation < 60 ? 60 : reputation < 120 ? 120 : 0;

        // ---------- Bonus des outils et améliorations du PatchStore ----------

        /// <summary>Niveau actuel d'un outil ou d'une amélioration. 0 = pas possédé.
        /// Un outil présent dans ownedTools (ancienne sauvegarde) est considéré niveau 1.</summary>
        public int UpgradeLevel(string id)
        {
            int lvl;
            upgradeLevels.TryGetValue(id, out lvl);
            if (lvl <= 0 && ownedTools.Contains(id)) lvl = 1;
            return lvl;
        }

        /// <summary>Passe l'outil ou l'amélioration au niveau suivant (le prix est débité par l'appelant).</summary>
        public bool Upgrade(string id)
        {
            var def = Upgrades.Find(id);
            if (def == null) return false;
            int lvl = UpgradeLevel(id);
            if (lvl >= def.maxLevel) return false;
            upgradeLevels[id] = lvl + 1;
            return true;
        }

        public bool HasTool(string id) => UpgradeLevel(id) > 0;

        // Barèmes par niveau (index = niveau). Le niveau 1 des outils garde les valeurs d'origine.
        static readonly float[] UsbPay = { 0f, 0.05f, 0.08f, 0.12f };
        static readonly float[] RpiPay = { 0f, 0.10f, 0.15f, 0.20f };
        static readonly float[] EcranPay = { 0f, 0.15f, 0.22f, 0.30f };
        static readonly float[] CasqueFatigue = { 1f, 0.8f, 0.7f, 0.6f };
        static readonly float[] FidoLoss = { 1f, 0.5f, 0.35f, 0.25f };
        static readonly float[] FidoReport = { 0f, 10f, 15f, 20f };
        static readonly float[] LivreRep = { 0f, 1f, 2f, 3f };
        static readonly float[] LivreQuiz = { 0f, 15f, 20f, 25f };
        static readonly float[] PcTime = { 1f, 1.10f, 1.20f, 1.30f };
        static readonly float[] LitHungerLoss = { 20f, 15f, 10f, 5f };
        static readonly float[] LitWakeEnergy = { 60f, 70f, 80f, 90f };
        static readonly float[] LitNapGain = { 40f, 50f, 60f, 70f };
        static readonly float[] FibreChance = { 1f, 0.6f, 0.4f, 0.2f };
        static readonly float[] FibreDuration = { 1f, 0.8f, 0.6f, 0.4f };

        float At(string id, float[] values) => values[Mathf.Clamp(UpgradeLevel(id), 0, values.Length - 1)];

        public float MissionPayMultiplier => 1f + At("usb128", UsbPay) + At("rpi5", RpiPay) + At("ecran", EcranPay)
                                             + Certifications.All.Where(c => HasCert(c.id)).Sum(c => c.payBonus);
        public int MissionRepBonus => Mathf.RoundToInt(At("livre", LivreRep)) + Certifications.All.Where(c => HasCert(c.id)).Sum(c => c.repBonus);
        public int QuizBonusExtra => Mathf.RoundToInt(At("livre", LivreQuiz));
        public float EnergyDrainMultiplier => At("casque", CasqueFatigue);
        public int PhishingReportBonusExtra => Mathf.RoundToInt(At("fido2", FidoReport));
        public float PhishingLossMultiplier => At("fido2", FidoLoss) * (HasTool("antivirus") ? 0.75f : 1f);

        // Phase 2 : PC plus puissant (tour d'atelier) -> plus de temps avant l'heure limite
        public float TicketTimeMultiplier => At("pc", PcTime);
        // Phase 3 : lit ergonomique
        public float SleepHungerLoss => At("lit", LitHungerLoss);
        public float PassOutWakeEnergy => At("lit", LitWakeEnergy);
        public float NapEnergyGain => At("lit", LitNapGain);
        // Phase 3 : box fibre
        public float InternetOutageChanceMultiplier => At("fibre", FibreChance);
        public float InternetOutageDurationMultiplier => At("fibre", FibreDuration);
        // Phase 4 : logiciels (achat unique)
        public float PersonalAttackChanceMultiplier => HasTool("vpn") ? 0.5f : 1f;
        public float PersonalFixTimeBonus => HasTool("antivirus") ? 60f : 0f;
        public float PersonalTheftMultiplier => HasTool("sauvegarde") ? 0.5f : 1f;

#if UNITY_EDITOR
        // Raccourci de test (éditeur seulement) : F9 = +1000 DH
        void Update()
        {
            var kb = UnityEngine.InputSystem.Keyboard.current;
            if (kb != null && kb.f9Key.wasPressedThisFrame) Earn(1000, "Test éditeur (F9)");
        }
#endif

        /// <summary>Appelé chaque matin : compte les jours, prélève le loyer le 7e jour.</summary>
        public void OnNewDay()
        {
            ChargeLoan();
            rentDays--;
            if (rentDays == 1)
                Sms(Loc.Raw("Propriétaire"), Loc.R("Rappel : le loyer ({0} DH) sera prélevé demain matin.", rentAmount));
            if (rentDays > 0) return;
            rentDays = MonthDays;
            Debit(rentAmount, Loc.R("Loyer du mois ({0})", Loc.Raw(homeName)));   // prélevé même si le compte passe en négatif

            // Facture d'électricité du mois
            int bill = Mathf.RoundToInt(kwhThisMonth * Electricity.PricePerKwh);
            if (bill > 0)
            {
                Debit(bill, Loc.R("Électricité ({0:0} kWh)", kwhThisMonth));
                Sms("PatchÉnergie", Loc.R("Facture du mois : {0:0} kWh = {1} DH. Éteins les lumières et le PC quand tu ne t'en sers pas !", kwhThisMonth, bill));
            }
            kwhThisMonth = 0f;
            RentCharged?.Invoke(money >= 0);
        }

        public string RentCountdown => rentDays <= 1 ? Loc.Raw("demain matin") : Loc.R("dans {0} jours", rentDays);

        public bool TrySpend(int amount, string label)
        {
            if (amount > money) return false;
            Debit(amount, label);
            return true;
        }

        /// <summary>Prélève un montant même si le solde devient négatif (loyer, urgence, arnaque).</summary>
        public void Debit(int amount, string label)
        {
            money -= amount;
            daySpent += amount;
            transactions.Insert(0, $"-{amount} DH   {label}");
        }

        public void Earn(int amount, string label)
        {
            money += amount;
            dayEarned += amount;
            transactions.Insert(0, $"+{amount} DH   {label}");
        }
    }
}

using System;
using UnityEngine;
using PatchRoom.Computer;

namespace PatchRoom.Core
{
    /// <summary>
    /// Entraînement anti-phishing : de temps en temps, un email arrive (vrai ou piège).
    /// Le joueur doit l'analyser lui-même : "Signaler phishing" ou "Ouvrir le lien".
    /// Bonne décision = bonus ; tomber dans le piège = argent volé ; fausse alerte = petite pénalité.
    /// </summary>
    public class PhishingTrainer : MonoBehaviour
    {
        public float firstEmailDelay = 90f;
        public Vector2 delayRange = new Vector2(150f, 240f);
        public int reportBonus = 30;
        public int scamLoss = 250;

        [NonSerialized] public MailBox mail;
        [NonSerialized] public GameState state;

        float timer;
        int lastTemplate = -1;
        readonly System.Random rng = new System.Random();

        class Template
        {
            public string from, subject, body, link, clues;
            public bool phishing;
        }

        static readonly Template[] Templates =
        {
            // ----- Pièges -----
            new Template { phishing = true, from = "service-client@attijari-wafa-bank.co", subject = "URGENT : votre compte sera suspendu sous 24h",
                body = "Cher client,\n\nSuite à une activité inhabituelle, votre compte sera SUSPENDU dans 24 heures.\nPour éviter la suspension, confirmez vos identifiants immédiatement :",
                link = "http://attijari-securite-login.xyz/confirm",
                clues = "domaine en .co (pas le vrai site de la banque) ; menace + urgence (24h) ; demande tes identifiants ; lien vers un site en .xyz." },
            new Template { phishing = true, from = "colis@poste-maroc-livraison.info", subject = "Votre colis est bloqué - frais de 9,90 DH",
                body = "Bonjour,\n\nVotre colis n°MA48291 est bloqué au centre de tri.\nRéglez 9,90 DH de frais de douane pour le recevoir demain :",
                link = "http://amana-colis-paiement.top/payer",
                clues = "tu n'attends aucun colis ; petite somme pour te faire donner ta CARTE BANCAIRE ; domaine .info / .top au lieu du site officiel." },
            new Template { phishing = true, from = "it-support@patchroom-ma.com", subject = "Votre mot de passe expire aujourd'hui",
                body = "Bonjour,\n\nVotre mot de passe Patch Room expire aujourd'hui à 18h.\nGardez le même mot de passe en le confirmant ici :",
                link = "http://patchroom-ma.com/reset",
                clues = "le vrai domaine est patchroom.ma, pas patchroom-ma.com (un tiret en plus) ; le service IT ne demande JAMAIS ton mot de passe par email." },
            new Template { phishing = true, from = "direction@patchr00m.ma", subject = "Virement urgent et CONFIDENTIEL",
                body = "Bonjour,\n\nJe suis en réunion, je ne peux pas appeler. J'ai besoin d'un virement de 15 000 DH à un fournisseur avant midi.\nN'en parle à personne. Les coordonnées sont ici :",
                link = "http://patchr00m.ma/virement",
                clues = "patchr00m avec deux ZÉROS au lieu de 'oo' ; pression + secret + argent = 'fraude au président' ; vérifie toujours par téléphone." },
            new Template { phishing = true, from = "support@netf1ix-billing.com", subject = "Paiement refusé : mettez à jour votre carte",
                body = "Votre abonnement va être annulé : le dernier paiement a échoué.\nMettez à jour vos informations de paiement :",
                link = "http://netf1ix-billing.com/update",
                clues = "netf1ix avec un CHIFFRE 1 à la place du l ; demande de carte bancaire ; menace d'annulation." },
            new Template { phishing = true, from = "remboursement.cnss@gmail.com", subject = "Remboursement de 1 250 DH en attente",
                body = "Vous avez droit à un remboursement de 1 250 DH.\nRemplissez le formulaire avec votre RIB et votre carte pour le recevoir :",
                link = "http://cnss-remboursement.online/form",
                clues = "un organisme officiel n'écrit pas depuis une adresse gmail ; trop beau pour être vrai ; demande RIB + carte." },
            new Template { phishing = true, from = "securite@microsoft-alertes.net", subject = "Connexion inhabituelle détectée depuis la Russie",
                body = "Nous avons bloqué une connexion suspecte à votre compte.\nSi ce n'était pas vous, sécurisez votre compte en vous connectant ici :",
                link = "http://microsoft-alertes.net/secure-login",
                clues = "domaine microsoft-alertes.net (pas microsoft.com) ; la peur te pousse à cliquer vite ; on te demande de te connecter via le lien." },

            // ----- Vrais emails -----
            new Template { phishing = false, from = "rh@patchroom.ma", subject = "Rappel : formation sécurité vendredi 10h",
                body = "Salut,\n\nPetit rappel : formation 'Bonnes pratiques de sécurité' vendredi à 10h en visio.\nLe programme est sur l'intranet :",
                link = "https://intranet.patchroom.ma/formation",
                clues = "vrai domaine patchroom.ma ; pas d'urgence ni de menace ; on ne te demande ni mot de passe ni argent." },
            new Template { phishing = false, from = "factures@iam.ma", subject = "Votre facture Internet de novembre est disponible",
                body = "Bonjour,\n\nVotre facture de novembre (299 DH) est disponible dans votre espace client.\nAucune action urgente n'est nécessaire.",
                link = "https://www.iam.ma/espace-client",
                clues = "domaine officiel iam.ma ; montant habituel ; pas de menace ; lien en https vers le site officiel." },
            new Template { phishing = false, from = "compta@patchroom.ma", subject = "Note de frais validée",
                body = "Bonjour,\n\nTa note de frais (taxi + déjeuner client) a été validée. Le détail est sur l'intranet :",
                link = "https://intranet.patchroom.ma/frais",
                clues = "expéditeur et lien sur le vrai domaine patchroom.ma ; contenu normal, rien à donner." },
            new Template { phishing = false, from = "noreply@github.com", subject = "[GitHub] Nouvelle clé SSH ajoutée à ton compte",
                body = "Une clé SSH 'laptop-studio' a été ajoutée à ton compte (c'est toi, hier soir).\nTu peux voir tes clés ici :",
                link = "https://github.com/settings/keys",
                clues = "domaine officiel github.com ; il décrit une action que TU as faite ; aucun identifiant demandé." },
        };

        void Start()
        {
            timer = firstEmailDelay;
        }

        void Update()
        {
            timer -= Time.deltaTime;
            if (timer > 0f) return;
            timer = Mathf.Lerp(delayRange.x, delayRange.y, (float)rng.NextDouble());
            SendRandom();
        }

        void SendRandom()
        {
            int i;
            do i = rng.Next(Templates.Length); while (i == lastTemplate);
            lastTemplate = i;
            var t = Templates[i];
            mail.AddWithLink(t.from, t.subject, t.body, t.link, t.phishing, t.clues);
        }

        /// <summary>Le joueur a choisi : signaler (true) ou ouvrir le lien (false).</summary>
        public void Decide(Email e, bool reported)
        {
            if (e == null || e.decided || string.IsNullOrEmpty(e.link)) return;
            e.decided = true;
            string why = string.IsNullOrEmpty(e.clues) ? "" : "\nIndices : " + e.clues;

            if (e.phishing && reported)
            {
                int bonus = reportBonus + state.PhishingReportBonusExtra;
                state.reputation += 2;
                state.Earn(bonus, "Prime de vigilance (phishing signalé)");
                Sfx.Play("success", 0.5f);
                e.verdictGood = true;
                state.weekPhishGood++;
                e.verdict = $"BIEN VU ! C'était du phishing. +{bonus} DH, réputation +2." + why;
            }
            else if (e.phishing)
            {
                int loss = Mathf.RoundToInt(scamLoss * state.PhishingLossMultiplier);
                state.reputation = Mathf.Max(0, state.reputation - 4);
                state.Debit(loss, "Achat frauduleux (piège phishing)");
                Sfx.Play("error");
                e.verdictGood = false;
                state.weekPhishBad++;
                e.verdict = $"PIÈGE ! Le faux site a volé tes infos : -{loss} DH, réputation -4." + why +
                            "\nRéflexe : avant de cliquer, lis l'adresse de l'expéditeur et le lien, lettre par lettre.";
            }
            else if (reported)
            {
                state.reputation = Mathf.Max(0, state.reputation - 1);
                e.verdictGood = false;
                e.verdict = "FAUSSE ALERTE : cet email était légitime (réputation -1)." + why +
                            "\nÊtre prudent, c'est bien ; mais il faut aussi savoir reconnaître un vrai email.";
            }
            else
            {
                e.verdictGood = true;
                e.verdict = "OK : c'était un vrai email, le lien était sûr." + why;
            }
        }
    }
}

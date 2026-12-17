// Fichier généré par Tools/loc/gen_loctable.py : ne pas modifier à la main (modifier Tools/loc/tr.py).
using System.Collections.Generic;

namespace PatchRoom.Core
{
    /// <summary>Traductions : texte français -> { anglais, espagnol, arabe }.</summary>
    public static class LocTable
    {
        public static readonly Dictionary<string, string[]> Entries = Build();

        static Dictionary<string, string[]> Build()
        {
            var d = new Dictionary<string, string[]>();
            void Add(string fr, string en, string es, string ar) => d[fr] = new[] { en, es, ar };

            Add("Nouvel email : ",
                "New email: ",
                "Nuevo correo: ",
                "بريد جديد: ");
            Add("Banque",
                "Bank",
                "Banco",
                "البنك");
            Add("Terminal - connexion SSH",
                "Terminal - SSH connection",
                "Terminal - conexión SSH",
                "الطرفية - اتصال SSH");
            Add("Mail - boîte de réception",
                "Mail - inbox",
                "Correo - bandeja de entrada",
                "البريد - صندوق الوارد");
            Add("PatchStore - outils pour pros de la sécurité",
                "PatchStore - tools for security pros",
                "PatchStore - herramientas para profesionales de la seguridad",
                "PatchStore - أدوات لمحترفي الأمن");
            Add("Banque - ton compte",
                "Bank - your account",
                "Banco - tu cuenta",
                "البنك - حسابك");
            Add("Immo Casa - trouver un logement",
                "Immo Casa - find a home",
                "Immo Casa - encontrar vivienda",
                "إيمو كازا - ابحث عن سكن");
            Add("Vérifier / valider le ticket",
                "Check / validate the ticket",
                "Comprobar / validar el ticket",
                "تحقق من التذكرة / صادق عليها");
            Add("Validé : va dans Mail et clique sur 'Encaisser'.",
                "Validated: go to Mail and click 'Cash in'.",
                "Validado: ve a Correo y pulsa 'Cobrar'.",
                "تمت المصادقة: اذهب إلى البريد واضغط 'استلام المبلغ'.");
            Add("Ticket réglé et payé.",
                "Ticket solved and paid.",
                "Ticket resuelto y pagado.",
                "تم حل التذكرة ودفعها.");
            Add("Fini ? Clique sur Vérifier : je te dis ce qui manque.",
                "Done? Click Check: I'll tell you what's missing.",
                "¿Terminado? Pulsa Comprobar: te digo lo que falta.",
                "انتهيت؟ اضغط تحقق: سأخبرك بما ينقص.");
            Add("Encaisser {0} DH",
                "Cash in {0} DH",
                "Cobrar {0} DH",
                "استلام {0} DH");
            Add("+{0} DH ! Paiement du ticket #{1:000} reçu.",
                "+{0} DH! Payment for ticket #{1:000} received.",
                "¡+{0} DH! Pago del ticket #{1:000} recibido.",
                "+{0} DH! تم استلام دفعة التذكرة #{1:000}.");
            Add("Boîte vide.",
                "Inbox empty.",
                "Bandeja vacía.",
                "الصندوق فارغ.");
            Add("Supprimer les lus ({0})",
                "Delete read ({0})",
                "Borrar leídos ({0})",
                "حذف المقروءة ({0})");
            Add("Annuler",
                "Cancel",
                "Cancelar",
                "إلغاء");
            Add("Oui, supprimer",
                "Yes, delete",
                "Sí, borrar",
                "نعم، احذف");
            Add("{0} email(s) supprimé(s). Les emails gardés (étoile) sont toujours là.",
                "{0} email(s) deleted. Kept emails (star) are still there.",
                "{0} correo(s) borrado(s). Los correos guardados (estrella) siguen ahí.",
                "تم حذف {0} رسالة. الرسائل المحفوظة (النجمة) ما زالت موجودة.");
            Add("Choisis un email à gauche.",
                "Pick an email on the left.",
                "Elige un correo a la izquierda.",
                "اختر رسالة من اليسار.");
            Add("Gardé",
                "Kept",
                "Guardado",
                "محفوظ");
            Add("Garder",
                "Keep",
                "Guardar",
                "احتفظ");
            Add("Supprimer",
                "Delete",
                "Borrar",
                "حذف");
            Add("Email supprimé.",
                "Email deleted.",
                "Correo borrado.",
                "تم حذف الرسالة.");
            Add("Ticket en cours : impossible à supprimer.",
                "Ticket in progress: can't delete.",
                "Ticket en curso: no se puede borrar.",
                "تذكرة قيد العمل: لا يمكن حذفها.");
            Add("De : ",
                "From: ",
                "De: ",
                "من: ");
            Add("Ticket d'un autre jour (terminé ou annulé).",
                "Ticket from another day (done or cancelled).",
                "Ticket de otro día (terminado o cancelado).",
                "تذكرة من يوم آخر (منتهية أو ملغاة).");
            Add("Ticket #{0:000} : RÉGLÉ ! Il ne reste plus qu'à te faire payer.",
                "Ticket #{0:000}: SOLVED! Now just get paid.",
                "Ticket #{0:000}: ¡RESUELTO! Solo falta cobrar.",
                "التذكرة #{0:000}: تم الحل! بقي فقط أن تستلم أجرك.");
            Add("Ticket #{0:000} : RÉGLÉ et PAYÉ ({1} DH). Merci !",
                "Ticket #{0:000}: SOLVED and PAID ({1} DH). Thanks!",
                "Ticket #{0:000}: RESUELTO y PAGADO ({1} DH). ¡Gracias!",
                "التذكرة #{0:000}: تم الحل والدفع ({1} DH). شكرا!");
            Add("Ticket #{0:000} : annulé.",
                "Ticket #{0:000}: cancelled.",
                "Ticket #{0:000}: cancelado.",
                "التذكرة #{0:000}: ملغاة.");
            Add("Ticket #{0:000} : {1} DH, avant {2}",
                "Ticket #{0:000}: {1} DH, before {2}",
                "Ticket #{0:000}: {1} DH, antes de las {2}",
                "التذكرة #{0:000}: {1} DH، قبل {2}");
            Add("  (EN RETARD)",
                "  (LATE)",
                "  (CON RETRASO)",
                "  (متأخرة)");
            Add("   -   c'est ton ticket en cours",
                "   -   this is your current ticket",
                "   -   es tu ticket actual",
                "   -   هذه تذكرتك الحالية");
            Add("Travailler sur ce ticket",
                "Work on this ticket",
                "Trabajar en este ticket",
                "اعمل على هذه التذكرة");
            Add("Ouvrir le Terminal",
                "Open the Terminal",
                "Abrir el Terminal",
                "افتح الطرفية");
            Add("Vrai email ou piège ? Regarde l'expéditeur, le lien et le ton du message.",
                "Real email or trap? Check the sender, the link and the tone.",
                "¿Correo real o trampa? Mira el remitente, el enlace y el tono.",
                "رسالة حقيقية أم فخ؟ انظر إلى المرسل والرابط ونبرة الرسالة.");
            Add("Signaler phishing",
                "Report phishing",
                "Denunciar phishing",
                "الإبلاغ عن تصيد");
            Add("Ouvrir le lien",
                "Open the link",
                "Abrir el enlace",
                "افتح الرابط");
            Add("Ton solde : {0} DH",
                "Your balance: {0} DH",
                "Tu saldo: {0} DH",
                "رصيدك: {0} DH");
            Add("Les achats sont livrés dans ton armoire et donnent des bonus permanents.",
                "Purchases are delivered to your wardrobe and give permanent bonuses.",
                "Las compras llegan a tu armario y dan bonus permanentes.",
                "تصل المشتريات إلى خزانتك وتمنح مكافآت دائمة.");
            Add("Bonus actifs : ",
                "Active bonuses: ",
                "Bonus activos: ",
                "المكافآت النشطة: ");
            Add("Acheté",
                "Bought",
                "Comprado",
                "تم الشراء");
            Add("Acheter",
                "Buy",
                "Comprar",
                "اشترِ");
            Add("Solde insuffisant : il te faut {0} DH. Réussis des missions pour gagner de l'argent.",
                "Not enough money: you need {0} DH. Complete missions to earn money.",
                "Saldo insuficiente: necesitas {0} DH. Completa misiones para ganar dinero.",
                "رصيد غير كاف: تحتاج إلى {0} DH. أنجز المهام لتربح المال.");
            Add("Remboursement : armoire pleine",
                "Refund: wardrobe full",
                "Reembolso: armario lleno",
                "استرجاع: الخزانة ممتلئة");
            Add("Ton armoire est pleine, l'achat a été remboursé.",
                "Your wardrobe is full, the purchase was refunded.",
                "Tu armario está lleno, la compra fue reembolsada.",
                "خزانتك ممتلئة، تم استرجاع ثمن الشراء.");
            Add("{0} acheté ! Il t'attend dans ton armoire.",
                "{0} bought! It's waiting in your wardrobe.",
                "¡{0} comprado! Te espera en tu armario.",
                "تم شراء {0}! إنه ينتظرك في خزانتك.");
            Add("+{0}% paiement",
                "+{0}% pay",
                "+{0}% de pago",
                "+{0}% أجر");
            Add("+{0} rép./mission",
                "+{0} rep./mission",
                "+{0} rep./misión",
                "+{0} سمعة/مهمة");
            Add("+{0} DH/question",
                "+{0} DH/question",
                "+{0} DH/pregunta",
                "+{0} DH/سؤال");
            Add("-20% fatigue",
                "-20% fatigue",
                "-20% de cansancio",
                "-20% تعب");
            Add("protection phishing",
                "phishing protection",
                "protección phishing",
                "حماية من التصيد");
            Add("SOLDE DISPONIBLE",
                "AVAILABLE BALANCE",
                "SALDO DISPONIBLE",
                "الرصيد المتاح");
            Add("Chaque mission réussie est payée par ton employeur. Les courses, les outils et le loyer sont débités ici.",
                "Each successful mission is paid by your employer. Groceries, tools and rent are charged here.",
                "Cada misión lograda la paga tu empleador. La compra, las herramientas y el alquiler se cobran aquí.",
                "كل مهمة ناجحة يدفع أجرها صاحب العمل. تُخصم هنا المشتريات والأدوات والإيجار.");
            Add("Titre : {0}   -   Réputation : {1}",
                "Title: {0}   -   Reputation: {1}",
                "Título: {0}   -   Reputación: {1}",
                "اللقب: {0}   -   السمعة: {1}");
            Add(" (prochain titre à {0})",
                " (next title at {0})",
                " (siguiente título a {0})",
                " (اللقب التالي عند {0})");
            Add("   -   Prochain loyer : {0} DH {1}",
                "   -   Next rent: {0} DH {1}",
                "   -   Próximo alquiler: {0} DH {1}",
                "   -   الإيجار القادم: {0} DH {1}");
            Add("Dernières opérations",
                "Recent transactions",
                "Últimas operaciones",
                "آخر العمليات");
            Add("Aucune opération pour l'instant.",
                "No transactions yet.",
                "Ninguna operación por ahora.",
                "لا توجد عمليات حتى الآن.");
            Add("Ton logement : {0} ({1}) - loyer {2} DH / mois, prochain {3}",
                "Your home: {0} ({1}) - rent {2} DH / month, next {3}",
                "Tu vivienda: {0} ({1}) - alquiler {2} DH / mes, próximo {3}",
                "سكنك: {0} ({1}) - الإيجار {2} DH / شهر، القادم {3}");
            Add("Déménagement prévu demain matin vers : {0}. Va dormir !",
                "Moving tomorrow morning to: {0}. Go to sleep!",
                "Mudanza mañana por la mañana a: {0}. ¡Ve a dormir!",
                "الانتقال صباح الغد إلى: {0}. اذهب للنوم!");
            Add("Signer un bail : la caution est payée tout de suite, tu emménages le lendemain matin (après une nuit).",
                "Sign a lease: the deposit is paid now, you move in the next morning (after one night).",
                "Firmar un contrato: la fianza se paga ya, te mudas a la mañana siguiente (tras una noche).",
                "توقيع عقد: تُدفع الكفالة فورا، وتنتقل صباح اليوم التالي (بعد ليلة).");
            Add("Loyer : {0} DH / mois      Caution : {1} DH",
                "Rent: {0} DH / month      Deposit: {1} DH",
                "Alquiler: {0} DH / mes      Fianza: {1} DH",
                "الإيجار: {0} DH / شهر      الكفالة: {1} DH");
            Add("C'est ton logement actuel",
                "This is your current home",
                "Es tu vivienda actual",
                "هذا سكنك الحالي");
            Add("Emménagement demain matin",
                "Moving in tomorrow morning",
                "Mudanza mañana por la mañana",
                "الانتقال صباح الغد");
            Add("Signer (caution {0} DH)",
                "Sign (deposit {0} DH)",
                "Firmar (fianza {0} DH)",
                "وقّع (كفالة {0} DH)");
            Add("Caution",
                "Deposit",
                "Fianza",
                "كفالة");
            Add("Bail signé : ",
                "Lease signed: ",
                "Contrato firmado: ",
                "تم توقيع العقد: ");
            Add("Bonjour,\n\nVotre bail pour le logement '{0}' ({1}) est signé.\nCaution encaissée : {2} DH. Loyer : {3} DH par mois (+ électricité).\nLes déménageurs passent demain matin : dormez tranquille, on s'occupe de tout (frigo et armoire compris).\n\nL'agence Immo Casa",
                "Hello,\n\nYour lease for '{0}' ({1}) is signed.\nDeposit received: {2} DH. Rent: {3} DH per month (+ electricity).\nThe movers come tomorrow morning: sleep well, we take care of everything (fridge and wardrobe included).\n\nImmo Casa agency",
                "Hola:\n\nTu contrato para la vivienda '{0}' ({1}) está firmado.\nFianza cobrada: {2} DH. Alquiler: {3} DH al mes (+ electricidad).\nLos de la mudanza pasan mañana por la mañana: duerme tranquilo, nos ocupamos de todo (nevera y armario incluidos).\n\nLa agencia Immo Casa",
                "مرحبا،\n\nتم توقيع عقدك للسكن '{0}' ({1}).\nالكفالة المستلمة: {2} DH. الإيجار: {3} DH في الشهر (+ الكهرباء).\nيأتي عمال النقل صباح الغد: نم مرتاحا، نحن نتكفل بكل شيء (الثلاجة والخزانة أيضا).\n\nوكالة إيمو كازا");
            Add("Bail signé : {0}. Emménagement demain matin.",
                "Lease signed: {0}. Moving in tomorrow morning.",
                "Contrato firmado: {0}. Mudanza mañana por la mañana.",
                "تم توقيع العقد: {0}. الانتقال صباح الغد.");
            Add("Il te manque {0} DH",
                "You need {0} DH more",
                "Te faltan {0} DH",
                "ينقصك {0} DH");
            Add("Faim {0:0}%  Soif {1:0}%  Én. {2:0}%  Hyg. {3:0}%     ",
                "Hunger {0:0}%  Thirst {1:0}%  En. {2:0}%  Hyg. {3:0}%     ",
                "Hambre {0:0}%  Sed {1:0}%  En. {2:0}%  Hig. {3:0}%     ",
                "جوع {0:0}%  عطش {1:0}%  طاقة {2:0}%  نظافة {3:0}%     ");
            Add("[Echap] quitter le PC",
                "[Esc] leave the PC",
                "[Esc] salir del PC",
                "[Esc] مغادرة الحاسوب");
            Add("Jour {0} - {1} {2}",
                "Day {0} - {1} {2}",
                "Día {0} - {1} {2}",
                "اليوم {0} - {1} {2}");
            Add("(il est tard, va dormir !)",
                "(it's late, go to sleep!)",
                "(es tarde, ¡ve a dormir!)",
                "(الوقت متأخر، اذهب للنوم!)");
            Add("Lundi",
                "Monday",
                "Lunes",
                "الاثنين");
            Add("Mardi",
                "Tuesday",
                "Martes",
                "الثلاثاء");
            Add("Mercredi",
                "Wednesday",
                "Miércoles",
                "الأربعاء");
            Add("Jeudi",
                "Thursday",
                "Jueves",
                "الخميس");
            Add("Vendredi",
                "Friday",
                "Viernes",
                "الجمعة");
            Add("Samedi",
                "Saturday",
                "Sábado",
                "السبت");
            Add("Dimanche",
                "Sunday",
                "Domingo",
                "الأحد");
            Add("Analyste junior",
                "Junior analyst",
                "Analista júnior",
                "محلل مبتدئ");
            Add("Analyste confirmé",
                "Skilled analyst",
                "Analista experimentado",
                "محلل متمرس");
            Add("Analyste senior",
                "Senior analyst",
                "Analista sénior",
                "محلل أول");
            Add("Expert sécurité",
                "Security expert",
                "Experto en seguridad",
                "خبير أمن");
            Add("demain matin",
                "tomorrow morning",
                "mañana por la mañana",
                "صباح الغد");
            Add("dans {0} jours",
                "in {0} days",
                "en {0} días",
                "بعد {0} أيام");
            Add("Partie chargée : {0}. Bon retour !  (Echap = pause)",
                "Game loaded: {0}. Welcome back!  (Esc = pause)",
                "Partida cargada: {0}. ¡Bienvenido de nuevo!  (Esc = pausa)",
                "تم تحميل اللعبة: {0}. مرحبا بعودتك!  (Esc = إيقاف مؤقت)");
            Add("Bienvenue dans ton {0} !",
                "Welcome to your {0}!",
                "¡Bienvenido a tu {0}!",
                "مرحبا بك في {0} الخاص بك!");
            Add("Bonjour,\n\nLe déménagement est terminé : tes courses sont dans le frigo et tes outils dans l'armoire.\nLoyer : {0} DH par mois (+ électricité selon ta consommation).\n\nL'agence Immo Casa",
                "Hello,\n\nThe move is done: your groceries are in the fridge and your tools in the wardrobe.\nRent: {0} DH per month (+ electricity, depending on use).\n\nImmo Casa agency",
                "Hola:\n\nLa mudanza ha terminado: tu compra está en la nevera y tus herramientas en el armario.\nAlquiler: {0} DH al mes (+ electricidad según tu consumo).\n\nLa agencia Immo Casa",
                "مرحبا،\n\nانتهى الانتقال: مشترياتك في الثلاجة وأدواتك في الخزانة.\nالإيجار: {0} DH في الشهر (+ الكهرباء حسب استهلاكك).\n\nوكالة إيمو كازا");
            Add("Mission réglée ! Va dans Mail et clique 'Encaisser' pour être payé.",
                "Mission solved! Go to Mail and click 'Cash in' to get paid.",
                "¡Misión resuelta! Ve a Correo y pulsa 'Cobrar' para recibir el pago.",
                "تم حل المهمة! اذهب إلى البريد واضغط 'استلام المبلغ' لتحصل على أجرك.");
            Add("Loyer prélevé",
                "Rent charged",
                "Alquiler cobrado",
                "تم خصم الإيجار");
            Add("Bonjour,\n\nLe loyer du mois ({0} : {1} DH) a bien été prélevé.\nProchain prélèvement dans 30 jours.\n\nVotre propriétaire, M. Bennani",
                "Hello,\n\nThis month's rent ({0}: {1} DH) has been charged.\nNext payment in 30 days.\n\nYour landlord, Mr. Bennani",
                "Hola:\n\nEl alquiler del mes ({0}: {1} DH) se ha cobrado.\nPróximo cobro en 30 días.\n\nTu casero, el Sr. Bennani",
                "مرحبا،\n\nتم خصم إيجار الشهر ({0}: {1} DH).\nالخصم القادم بعد 30 يوما.\n\nمالك السكن، السيد بناني");
            Add("RETARD DE LOYER !",
                "LATE RENT!",
                "¡ALQUILER ATRASADO!",
                "تأخر في الإيجار!");
            Add("Bonjour,\n\nLe loyer ({0} DH) a été prélevé mais votre compte est à DÉCOUVERT ({1} DH).\nMerci de régulariser vite : travaillez sur des tickets pour être payé.\nTant que le compte est négatif, vous ne pouvez plus rien acheter.\n\nM. Bennani",
                "Hello,\n\nThe rent ({0} DH) was charged but your account is OVERDRAWN ({1} DH).\nPlease fix this quickly: work on tickets to get paid.\nAs long as your account is negative, you can't buy anything.\n\nMr. Bennani",
                "Hola:\n\nEl alquiler ({0} DH) se ha cobrado pero tu cuenta está en NÚMEROS ROJOS ({1} DH).\nRegulariza pronto: trabaja en tickets para cobrar.\nMientras la cuenta esté en negativo, no puedes comprar nada.\n\nSr. Bennani",
                "مرحبا،\n\nتم خصم الإيجار ({0} DH) لكن حسابك مكشوف ({1} DH).\nالمرجو التسوية بسرعة: اعمل على التذاكر لتحصل على أجرك.\nما دام الحساب سالبا، لا يمكنك شراء أي شيء.\n\nالسيد بناني");
            Add("FÉLICITATIONS ! Vous avez gagné un iPhone 17 !!!",
                "CONGRATULATIONS! You won an iPhone 17!!!",
                "¡¡¡FELICIDADES!!! ¡Has ganado un iPhone 17!",
                "تهانينا! لقد ربحت iPhone 17 !!!");
            Add("Cher client,\n\nVous êtes notre 1 000 000e visiteur ! Pour recevoir votre iPhone 17 GRATUIT, connectez-vous avec votre email et votre mot de passe.\n\nOffre valable 10 minutes seulement !!!",
                "Dear customer,\n\nYou are our 1,000,000th visitor! To receive your FREE iPhone 17, log in with your email and your password.\n\nOffer valid for 10 minutes only!!!",
                "Estimado cliente:\n\n¡Eres nuestro visitante 1.000.000! Para recibir tu iPhone 17 GRATIS, inicia sesión con tu correo y tu contraseña.\n\n¡¡¡Oferta válida solo 10 minutos!!!",
                "عزيزي الزبون،\n\nأنت الزائر رقم 1000000! لتحصل على iPhone 17 مجانا، سجّل الدخول ببريدك الإلكتروني وكلمة المرور.\n\nالعرض صالح لمدة 10 دقائق فقط!!!");
            Add("Bienvenue dans l'équipe Patch Room !",
                "Welcome to the Patch Room team!",
                "¡Bienvenido al equipo de Patch Room!",
                "مرحبا بك في فريق Patch Room!");
            Add("Ticket #{0:000} réglé ! Au PC : Mail > 'Encaisser {1} DH'",
                "Ticket #{0:000} solved! At the PC: Mail > 'Cash in {1} DH'",
                "¡Ticket #{0:000} resuelto! En el PC: Correo > 'Cobrar {1} DH'",
                "تم حل التذكرة #{0:000}! في الحاسوب: البريد > 'استلام {1} DH'");
            Add("Ticket #{0:000} réglé ! Finis le RAPPORT au PC (bonus)",
                "Ticket #{0:000} solved! Finish the REPORT at the PC (bonus)",
                "¡Ticket #{0:000} resuelto! Termina el INFORME en el PC (bonus)",
                "تم حل التذكرة #{0:000}! أكمل التقرير في الحاسوب (مكافأة)");
            Add("Pas de ticket aujourd'hui.",
                "No tickets today.",
                "Ningún ticket hoy.",
                "لا توجد تذاكر اليوم.");
            Add("Tickets du jour : {0}/{1} réglés. Va dormir pour passer à demain !",
                "Today's tickets: {0}/{1} solved. Go to sleep to start tomorrow!",
                "Tickets del día: {0}/{1} resueltos. ¡Ve a dormir para pasar a mañana!",
                "تذاكر اليوم: {0}/{1} محلولة. اذهب للنوم لتنتقل إلى الغد!");
            Add("Tickets du jour : {0}/{1} réglés - prochain : #{2:000} avant {3}",
                "Today's tickets: {0}/{1} solved - next: #{2:000} before {3}",
                "Tickets del día: {0}/{1} resueltos - siguiente: #{2:000} antes de las {3}",
                "تذاكر اليوم: {0}/{1} محلولة - التالية: #{2:000} قبل {3}");
            Add("AIDE",
                "HELP",
                "AYUDA",
                "مساعدة");
            Add("PAUSE",
                "PAUSE",
                "PAUSA",
                "إيقاف مؤقت");
            Add("Retour",
                "Back",
                "Volver",
                "رجوع");
            Add("Reprendre",
                "Resume",
                "Continuar",
                "استئناف");
            Add("Sauvegarder",
                "Save",
                "Guardar partida",
                "حفظ");
            Add("Langue",
                "Language",
                "Idioma",
                "اللغة");
            Add("LANGUE",
                "LANGUAGE",
                "IDIOMA",
                "اللغة");
            Add("Son : activé",
                "Sound: on",
                "Sonido: activado",
                "الصوت: مفعل");
            Add("Son : coupé",
                "Sound: off",
                "Sonido: apagado",
                "الصوت: مغلق");
            Add("Aide : les touches",
                "Help: controls",
                "Ayuda: los controles",
                "مساعدة: الأزرار");
            Add("Mode expert : ACTIVÉ",
                "Expert mode: ON",
                "Modo experto: ACTIVADO",
                "وضع الخبير: مفعل");
            Add("Mode expert : désactivé",
                "Expert mode: off",
                "Modo experto: desactivado",
                "وضع الخبير: غير مفعل");
            Add("Expert = pas de barre jaune dès le prochain ticket, mais +30 % de paiement et +3 réputation.",
                "Expert = no yellow bar from the next ticket, but +30% pay and +3 reputation.",
                "Experto = sin barra amarilla desde el próximo ticket, pero +30 % de pago y +3 de reputación.",
                "خبير = بدون الشريط الأصفر ابتداء من التذكرة القادمة، لكن +30% أجر و+3 سمعة.");
            Add("Nouvelle partie",
                "New game",
                "Nueva partida",
                "لعبة جديدة");
            Add("Oui, tout effacer",
                "Yes, erase everything",
                "Sí, borrar todo",
                "نعم، امسح كل شيء");
            Add("Sauvegarder et quitter",
                "Save and quit",
                "Guardar y salir",
                "حفظ وخروج");
            Add("Au PC : les clients écrivent dans Mail, tu répares dans le Terminal.\nBloqué ? tape  indice . Un mot inconnu ? tape  lexique .\nMange, bois, dors et douche-toi : à 0 %, il y a des conséquences !",
                "At the PC: clients write in Mail, you fix things in the Terminal.\nStuck? type  indice . Unknown word? type  lexique .\nEat, drink, sleep and shower: at 0% there are consequences!",
                "En el PC: los clientes escriben en Correo y tú reparas en el Terminal.\n¿Atascado? escribe  indice . ¿Palabra desconocida? escribe  lexique .\nCome, bebe, duerme y dúchate: ¡a 0 % hay consecuencias!",
                "في الحاسوب: يكتب الزبائن في البريد، وأنت تصلح في الطرفية.\nعالق؟ اكتب indice . كلمة مجهولة؟ اكتب lexique .\nكُل واشرب ونم واستحم: عند 0% هناك عواقب!");
            Add("se déplacer (W A S D en QWERTY)",
                "move (Z Q S D on AZERTY)",
                "moverse (Z Q S D en AZERTY)",
                "التحرك (W A S D في QWERTY)");
            Add("Souris",
                "Mouse",
                "Ratón",
                "الفأرة");
            Add("regarder autour de toi",
                "look around",
                "mirar alrededor",
                "انظر حولك");
            Add("utiliser, ouvrir, manger, dormir...",
                "use, open, eat, sleep...",
                "usar, abrir, comer, dormir...",
                "استعمل، افتح، كُل، نم...");
            Add("téléphone : notes, courses, banque",
                "phone: notes, groceries, bank",
                "teléfono: notas, compra, banco",
                "الهاتف: ملاحظات، مشتريات، بنك");
            Add("Echap",
                "Esc",
                "Esc",
                "Esc");
            Add("pause / quitter le PC / ranger le tél.",
                "pause / leave the PC / put the phone away",
                "pausa / salir del PC / guardar el móvil",
                "إيقاف / مغادرة الحاسوب / إبعاد الهاتف");
            Add("Dormir jusqu'à demain",
                "Sleep until tomorrow",
                "Dormir hasta mañana",
                "نم حتى الغد");
            Add("Faire une sieste (2 h)",
                "Take a nap (2 h)",
                "Echar una siesta (2 h)",
                "خذ قيلولة (ساعتان)");
            Add("Tu as pris {0}.",
                "You had {0}.",
                "Has tomado {0}.",
                "تناولت {0}.");
            Add("Faim",
                "Hunger",
                "Hambre",
                "الجوع");
            Add("Soif",
                "Thirst",
                "Sed",
                "العطش");
            Add("Énergie",
                "Energy",
                "Energía",
                "الطاقة");
            Add("Hygiène",
                "Hygiene",
                "Higiene",
                "النظافة");
            Add("Ranger la commande dans le frigo ({0} article(s))",
                "Put the order in the fridge ({0} item(s))",
                "Guardar el pedido en la nevera ({0} artículo(s))",
                "ضع الطلبية في الثلاجة ({0} منتج)");
            Add("{0} article(s) rangé(s) dans le frigo.",
                "{0} item(s) put in the fridge.",
                "{0} artículo(s) guardado(s) en la nevera.",
                "تم وضع {0} منتج في الثلاجة.");
            Add("Frigo plein ! {0} rangé(s), il reste : {1}. Mange quelque chose d'abord.",
                "Fridge full! {0} stored, left over: {1}. Eat something first.",
                "¡Nevera llena! {0} guardado(s), quedan: {1}. Come algo primero.",
                "الثلاجة ممتلئة! تم وضع {0}، تبقى: {1}. كُل شيئا أولا.");
            Add("Regarder : ",
                "Look: ",
                "Mirar: ",
                "انظر: ");
            Add("Fermer ",
                "Close ",
                "Cerrar ",
                "أغلق ");
            Add("Ouvrir ",
                "Open ",
                "Abrir ",
                "افتح ");
            Add("Intervention des secours (malaise)",
                "Paramedics (collapse)",
                "Intervención de emergencias (desmayo)",
                "تدخل الإسعاف (إغماء)");
            Add("Les secours t'ont soigné (-{0} DH). Mange et bois régulièrement : surveille tes barres !",
                "The paramedics treated you (-{0} DH). Eat and drink regularly: watch your bars!",
                "Los servicios de emergencia te atendieron (-{0} DH). Come y bebe con regularidad: ¡vigila tus barras!",
                "عالجك المسعفون (-{0} DH). كُل واشرب بانتظام: راقب أشرطتك!");
            Add("Utiliser le PC",
                "Use the PC",
                "Usar el PC",
                "استعمل الحاسوب");
            Add("BIENVENUE CHEZ TOI",
                "WELCOME HOME",
                "BIENVENIDO A CASA",
                "مرحبا بك في بيتك");
            Add("Tu es analyste en cybersécurité et tu travailles de chez toi. Un client t'attend sur le PC.",
                "You are a cybersecurity analyst working from home. A client is waiting for you on the PC.",
                "Eres analista de ciberseguridad y trabajas desde casa. Un cliente te espera en el PC.",
                "أنت محلل في الأمن السيبراني وتعمل من بيتك. زبون ينتظرك على الحاسوب.");
            Add("COMMENT JOUER",
                "HOW TO PLAY",
                "CÓMO JUGAR",
                "كيف تلعب");
            Add("Surveille tes barres en bas à gauche : mange, bois, dors et prends ta douche.",
                "Watch your bars at the bottom left: eat, drink, sleep and shower.",
                "Vigila tus barras abajo a la izquierda: come, bebe, duerme y dúchate.",
                "راقب أشرطتك أسفل اليسار: كُل واشرب ونم واستحم.");
            Add("OBJECTIF : va au bureau et utilise le PC.",
                "GOAL: go to the desk and use the PC.",
                "OBJETIVO: ve al escritorio y usa el PC.",
                "الهدف: اذهب إلى المكتب واستعمل الحاسوب.");
            Add("[T] téléphone",
                "[T] phone",
                "[T] teléfono",
                "[T] الهاتف");
            Add("utiliser, ouvrir, manger, boire, dormir",
                "use, open, eat, drink, sleep",
                "usar, abrir, comer, beber, dormir",
                "استعمل، افتح، كُل، اشرب، نم");
            Add("sortir le téléphone (notes, courses, banque)",
                "take out the phone (notes, groceries, bank)",
                "sacar el teléfono (notas, compra, banco)",
                "أخرج الهاتف (ملاحظات، مشتريات، بنك)");
            Add("Prendre une douche",
                "Take a shower",
                "Darse una ducha",
                "خذ حماما");
            Add("MALAISE dans {0:0} s ! Mange et bois tout de suite !",
                "COLLAPSE in {0:0} s! Eat and drink right now!",
                "¡DESMAYO en {0:0} s! ¡Come y bebe ya!",
                "إغماء بعد {0:0} ث! كُل واشرب فورا!");
            Add("Tu t'endors debout... dodo forcé dans {0:0} s. Va au lit !",
                "You're falling asleep... forced sleep in {0:0} s. Go to bed!",
                "Te duermes de pie... sueño forzado en {0:0} s. ¡A la cama!",
                "أنت تنام واقفا... نوم إجباري بعد {0:0} ث. اذهب إلى السرير!");
            Add("Tu as soif ! Bois de l'eau (frigo ou robinet).",
                "You're thirsty! Drink water (fridge or tap).",
                "¡Tienes sed! Bebe agua (nevera o grifo).",
                "أنت عطشان! اشرب الماء (الثلاجة أو الصنبور).");
            Add("Tu as faim ! Va manger quelque chose au frigo.",
                "You're hungry! Eat something from the fridge.",
                "¡Tienes hambre! Come algo de la nevera.",
                "أنت جائع! كُل شيئا من الثلاجة.");
            Add("Tu es fatigué ! Va dormir dans le lit.",
                "You're tired! Go sleep in the bed.",
                "¡Estás cansado! Ve a dormir a la cama.",
                "أنت متعب! اذهب للنوم في السرير.");
            Add("Tu sens mauvais ! Va prendre une douche.",
                "You smell bad! Go take a shower.",
                "¡Hueles mal! Ve a ducharte.",
                "رائحتك كريهة! اذهب لتستحم.");
            Add("Ahh, ça fait du bien ! Hygiène 100 %.",
                "Ahh, that feels good! Hygiene 100%.",
                "¡Ahh, qué bien sienta! Higiene 100 %.",
                "آه، هذا مريح! النظافة 100%.");
            Add("Tu as bien dormi. Énergie 100 %, mais tu as un peu faim et soif.",
                "You slept well. Energy 100%, but you're a bit hungry and thirsty.",
                "Has dormido bien. Energía 100 %, pero tienes algo de hambre y sed.",
                "نمت جيدا. الطاقة 100%، لكنك جائع وعطشان قليلا.");
            Add("Bonne nuit... Zzz",
                "Good night... Zzz",
                "Buenas noches... Zzz",
                "تصبح على خير... Zzz");
            Add("Il est 2h du matin... tu t'endors sur place.",
                "It's 2 AM... you fall asleep where you stand.",
                "Son las 2 de la mañana... te duermes donde estás.",
                "إنها الثانية صباحا... تنام في مكانك.");
            Add("Malaise... les secours arrivent.",
                "You collapse... paramedics are coming.",
                "Te desmayas... llegan los servicios de emergencia.",
                "إغماء... المسعفون قادمون.");
            Add("Petite sieste...",
                "Short nap...",
                "Siestecita...",
                "قيلولة قصيرة...");
            Add("Sous la douche...",
                "In the shower...",
                "En la ducha...",
                "تحت الدش...");
            Add("Tu t'es endormi d'épuisement...",
                "You passed out from exhaustion...",
                "Te has dormido de agotamiento...",
                "غلبك النوم من شدة التعب...");
            Add("Ding dong ! Ta commande est arrivée devant la porte.",
                "Ding dong! Your order arrived at the door.",
                "¡Din don! Tu pedido ha llegado a la puerta.",
                "دينغ دونغ! وصلت طلبيتك أمام الباب.");
            Add("Partie sauvegardée.",
                "Game saved.",
                "Partida guardada.",
                "تم حفظ اللعبة.");
            Add("Tu es déjà tout propre.",
                "You're already clean.",
                "Ya estás limpio.",
                "أنت نظيف بالفعل.");
            Add("Tu n'en as pas besoin pour l'instant.",
                "You don't need it right now.",
                "No lo necesitas por ahora.",
                "لا تحتاجه الآن.");
            Add("Tu n'es pas fatigué. Sieste possible sous 50 % d'énergie, et dodo pour la nuit à partir de 20:00.",
                "You're not tired. Naps below 50% energy, and night sleep from 20:00.",
                "No estás cansado. Siesta por debajo del 50 % de energía, y a dormir por la noche desde las 20:00.",
                "لست متعبا. القيلولة ممكنة تحت 50% من الطاقة، ونوم الليل ابتداء من 20:00.");
            Add("2 heures de sieste : énergie +40 %. Attention aux heures limites des tickets !",
                "2-hour nap: energy +40%. Watch the ticket deadlines!",
                "Siesta de 2 horas: energía +40 %. ¡Ojo con las horas límite de los tickets!",
                "قيلولة ساعتين: الطاقة +40%. انتبه لمواعيد التذاكر!");
            Add("Bonjour ! Nouveau jour. Tes nouveaux tickets t'attendent dans Mail (au PC).",
                "Good morning! New day. Your new tickets are waiting in Mail (at the PC).",
                "¡Buenos días! Nuevo día. Tus nuevos tickets te esperan en Correo (en el PC).",
                "صباح الخير! يوم جديد. تذاكرك الجديدة تنتظرك في البريد (على الحاسوب).");
            Add("Réveil à 9h30, courbaturé (énergie 60 %). Couche-toi plus tôt : les clients n'attendent pas !",
                "You wake up at 9:30, sore (energy 60%). Go to bed earlier: clients don't wait!",
                "Te despiertas a las 9:30, dolorido (energía 60 %). Acuéstate antes: ¡los clientes no esperan!",
                "استيقظت في 9:30 متألما (الطاقة 60%). نم مبكرا: الزبائن لا ينتظرون!");
            Add("Tu t'es réveillé par terre, courbaturé. Énergie 45 %. La prochaine fois, va au lit !",
                "You woke up on the floor, sore. Energy 45%. Next time, go to bed!",
                "Te has despertado en el suelo, dolorido. Energía 45 %. ¡La próxima vez, a la cama!",
                "استيقظت على الأرض متألما. الطاقة 45%. في المرة القادمة اذهب إلى السرير!");
            Add("J{0}  {1}",
                "D{0}  {1}",
                "D{0}  {1}",
                "ي{0}  {1}");
            Add("Ranger (T)",
                "Put away (T)",
                "Guardar (T)",
                "إبعاد (T)");
            Add("Accueil",
                "Home",
                "Inicio",
                "الرئيسية");
            Add("{0}  -  réputation {1}",
                "{0}  -  reputation {1}",
                "{0}  -  reputación {1}",
                "{0}  -  السمعة {1}");
            Add("Loyer ({0} DH) {1}",
                "Rent ({0} DH) {1}",
                "Alquiler ({0} DH) {1}",
                "الإيجار ({0} DH) {1}");
            Add("Livraison en cours : arrivée dans {0:0} s, devant la porte.",
                "Delivery on its way: arriving in {0:0} s, at the door.",
                "Entrega en camino: llega en {0:0} s, a la puerta.",
                "التوصيل في الطريق: يصل بعد {0:0} ث أمام الباب.");
            Add("Nouvelle note :",
                "New note:",
                "Nueva nota:",
                "ملاحظة جديدة:");
            Add("Ajouter la note",
                "Add note",
                "Añadir nota",
                "أضف الملاحظة");
            Add("Livraison en {0:0} s, devant ta porte.",
                "Delivered in {0:0} s, at your door.",
                "Entrega en {0:0} s, en tu puerta.",
                "التوصيل خلال {0:0} ث أمام بابك.");
            Add("Panier : {0} article(s)   Total : {1} DH",
                "Cart: {0} item(s)   Total: {1} DH",
                "Cesta: {0} artículo(s)   Total: {1} DH",
                "السلة: {0} منتج   المجموع: {1} DH");
            Add("Commander ({0} DH)",
                "Order ({0} DH)",
                "Pedir ({0} DH)",
                "اطلب ({0} DH)");
            Add("Vider",
                "Empty",
                "Vaciar",
                "إفراغ");
            Add("Market : courses",
                "Market: groceries",
                "Market: compra",
                "السوق: مشتريات");
            Add("Solde insuffisant ({0} DH). Réussis des missions pour gagner de l'argent.",
                "Not enough money ({0} DH). Complete missions to earn money.",
                "Saldo insuficiente ({0} DH). Completa misiones para ganar dinero.",
                "رصيد غير كاف ({0} DH). أنجز المهام لتربح المال.");
            Add("Commande payée ({0} DH). Livraison dans {1:0} secondes !",
                "Order paid ({0} DH). Delivery in {1:0} seconds!",
                "Pedido pagado ({0} DH). ¡Entrega en {1:0} segundos!",
                "تم دفع الطلبية ({0} DH). التوصيل بعد {1:0} ثانية!");
            Add("Solde",
                "Balance",
                "Saldo",
                "الرصيد");
            Add("Prochain loyer : {0} DH {1}",
                "Next rent: {0} DH {1}",
                "Próximo alquiler: {0} DH {1}",
                "الإيجار القادم: {0} DH {1}");
            Add("Dernières opérations :",
                "Recent transactions:",
                "Últimas operaciones:",
                "آخر العمليات:");
            Add("Aucune opération.",
                "No transactions.",
                "Ninguna operación.",
                "لا توجد عمليات.");
            Add("SAUVEGARDE",
                "SAVE",
                "PARTIDA",
                "الحفظ");
            Add("Automatique chaque minute et après chaque mission.\nDernière : {0}",
                "Automatic every minute and after each mission.\nLast: {0}",
                "Automática cada minuto y tras cada misión.\nÚltima: {0}",
                "تلقائي كل دقيقة وبعد كل مهمة.\nآخر حفظ: {0}");
            Add("Sauvegarder maintenant",
                "Save now",
                "Guardar ahora",
                "احفظ الآن");
            Add("SON",
                "SOUND",
                "SONIDO",
                "الصوت");
            Add("Son : activé (cliquer pour couper)",
                "Sound: on (click to mute)",
                "Sonido: activado (pulsa para silenciar)",
                "الصوت: مفعل (اضغط للإيقاف)");
            Add("Son : coupé (cliquer pour activer)",
                "Sound: off (click to turn on)",
                "Sonido: apagado (pulsa para activar)",
                "الصوت: مغلق (اضغط للتفعيل)");
            Add("NOUVELLE PARTIE",
                "NEW GAME",
                "NUEVA PARTIDA",
                "لعبة جديدة");
            Add("Efface la sauvegarde et recommence au ticket #001.",
                "Erases the save and restarts at ticket #001.",
                "Borra la partida y empieza de nuevo en el ticket #001.",
                "يمسح الحفظ ويبدأ من جديد عند التذكرة #001.");
            Add("Tout effacer ? (argent, missions, frigo...)",
                "Erase everything? (money, missions, fridge...)",
                "¿Borrar todo? (dinero, misiones, nevera...)",
                "مسح كل شيء؟ (المال، المهام، الثلاجة...)");
            Add("Oui, effacer",
                "Yes, erase",
                "Sí, borrar",
                "نعم، امسح");
            Add("Bonjour !",
                "Hello!",
                "¡Hola!",
                "مرحبا!");
            Add("Notes",
                "Notes",
                "Notas",
                "ملاحظات");
            Add("Market",
                "Market",
                "Market",
                "السوق");
            Add("Réglages",
                "Settings",
                "Ajustes",
                "الإعدادات");
            Add("Market - livré chez toi",
                "Market - delivered to you",
                "Market - te lo llevamos a casa",
                "السوق - التوصيل إلى بيتك");
            Add("Eau 0,5 L",
                "Water 0.5 L",
                "Agua 0,5 L",
                "ماء 0.5 ل");
            Add("une bouteille d'eau (0,5 L)",
                "a bottle of water (0.5 L)",
                "una botella de agua (0,5 L)",
                "قنينة ماء (0.5 ل)");
            Add("Boire",
                "Drink",
                "Beber",
                "اشرب");
            Add("Manger",
                "Eat",
                "Comer",
                "كُل");
            Add("Soda cola",
                "Cola",
                "Refresco de cola",
                "مشروب كولا");
            Add("une canette de soda",
                "a can of soda",
                "una lata de refresco",
                "علبة مشروب غازي");
            Add("Jus d'orange",
                "Orange juice",
                "Zumo de naranja",
                "عصير برتقال");
            Add("un jus d'orange",
                "an orange juice",
                "un zumo de naranja",
                "عصير برتقال");
            Add("Jus de pomme",
                "Apple juice",
                "Zumo de manzana",
                "عصير تفاح");
            Add("un jus de pomme",
                "an apple juice",
                "un zumo de manzana",
                "عصير تفاح");
            Add("Lben",
                "Lben (buttermilk)",
                "Lben (suero de leche)",
                "لبن");
            Add("une bouteille de lben",
                "a bottle of lben",
                "una botella de lben",
                "قنينة لبن");
            Add("Thé glacé",
                "Iced tea",
                "Té helado",
                "شاي مثلج");
            Add("un thé glacé",
                "an iced tea",
                "un té helado",
                "شاي مثلج");
            Add("Boisson énergisante",
                "Energy drink",
                "Bebida energética",
                "مشروب طاقة");
            Add("une boisson énergisante",
                "an energy drink",
                "una bebida energética",
                "مشروب طاقة");
            Add("Sandwich",
                "Sandwich",
                "Sándwich",
                "شطيرة");
            Add("un sandwich",
                "a sandwich",
                "un sándwich",
                "شطيرة");
            Add("Tajine",
                "Tajine",
                "Tajín",
                "طاجين");
            Add("un tajine",
                "a tajine",
                "un tajín",
                "طاجين");
            Add("Pizza",
                "Pizza",
                "Pizza",
                "بيتزا");
            Add("une pizza",
                "a pizza",
                "una pizza",
                "بيتزا");
            Add("Msemen",
                "Msemen",
                "Msemen",
                "مسمن");
            Add("un msemen",
                "a msemen",
                "un msemen",
                "مسمن");
            Add("Salade",
                "Salad",
                "Ensalada",
                "سلطة");
            Add("une salade",
                "a salad",
                "una ensalada",
                "سلطة");
            Add("Yaourt",
                "Yogurt",
                "Yogur",
                "زبادي");
            Add("un yaourt",
                "a yogurt",
                "un yogur",
                "زبادي");
            Add("Pomme",
                "Apple",
                "Manzana",
                "تفاحة");
            Add("une pomme",
                "an apple",
                "una manzana",
                "تفاحة");
            Add("de l'eau du robinet",
                "tap water",
                "agua del grifo",
                "ماء الصنبور");
            Add("de l'eau du lavabo",
                "water from the sink",
                "agua del lavabo",
                "ماء المغسلة");
            Add("un café",
                "a coffee",
                "un café",
                "قهوة");
            Add("le frigo",
                "the fridge",
                "la nevera",
                "الثلاجة");
            Add("l'armoire",
                "the wardrobe",
                "el armario",
                "الخزانة");
            Add("Clé USB 128 Go",
                "128 GB USB stick",
                "Memoria USB de 128 GB",
                "مفتاح USB بسعة 128 جيجا");
            Add("Scripts de secours hors ligne : +5 % sur les paiements de tickets.",
                "Offline rescue scripts: +5% on ticket payments.",
                "Scripts de rescate sin conexión: +5 % en los pagos de tickets.",
                "سكربتات إنقاذ دون اتصال: +5% على أجور التذاكر.");
            Add("Clé de sécurité FIDO2",
                "FIDO2 security key",
                "Llave de seguridad FIDO2",
                "مفتاح أمان FIDO2");
            Add("Double authentification physique : pertes phishing -50 % et +10 DH par piège signalé.",
                "Physical two-factor authentication: phishing losses -50% and +10 DH per reported trap.",
                "Doble autenticación física: pérdidas por phishing -50 % y +10 DH por trampa denunciada.",
                "مصادقة ثنائية مادية: خسائر التصيد -50% و+10 DH لكل فخ تبلغ عنه.");
            Add("Livre : Bases de la cybersécurité",
                "Book: Cybersecurity basics",
                "Libro: Fundamentos de ciberseguridad",
                "كتاب: أساسيات الأمن السيبراني");
            Add("Référence rapide : +1 réputation par mission et +15 DH par bonne réponse au rapport.",
                "Quick reference: +1 reputation per mission and +15 DH per correct report answer.",
                "Referencia rápida: +1 de reputación por misión y +15 DH por respuesta correcta en el informe.",
                "مرجع سريع: +1 سمعة لكل مهمة و+15 DH لكل جواب صحيح في التقرير.");
            Add("Casque anti-bruit",
                "Noise-cancelling headphones",
                "Auriculares con cancelación de ruido",
                "سماعة عازلة للضجيج");
            Add("Meilleure concentration : la fatigue (énergie) baisse 20 % moins vite.",
                "Better focus: fatigue (energy) drops 20% slower.",
                "Mejor concentración: el cansancio (energía) baja un 20 % más despacio.",
                "تركيز أفضل: ينخفض التعب (الطاقة) أبطأ بـ 20%.");
            Add("Raspberry Pi 5",
                "Raspberry Pi 5",
                "Raspberry Pi 5",
                "Raspberry Pi 5");
            Add("Mini-labo personnel pour tester tes correctifs : +10 % sur les paiements de tickets.",
                "Personal mini-lab to test your fixes: +10% on ticket payments.",
                "Minilaboratorio personal para probar tus parches: +10 % en los pagos de tickets.",
                "مختبر شخصي صغير لتجربة إصلاحاتك: +10% على أجور التذاكر.");
            Add("Second écran",
                "Second monitor",
                "Segundo monitor",
                "شاشة ثانية");
            Add("Logs et terminal côte à côte : +15 % sur les paiements de tickets.",
                "Logs and terminal side by side: +15% on ticket payments.",
                "Logs y terminal lado a lado: +15 % en los pagos de tickets.",
                "السجلات والطرفية جنبا إلى جنب: +15% على أجور التذاكر.");
            Add("Chambre",
                "Room",
                "Habitación",
                "غرفة");
            Add("Une seule pièce : lit, bureau, coin cuisine et douche. Petit mais suffisant pour débuter.",
                "A single room: bed, desk, kitchen corner and shower. Small but enough to start.",
                "Una sola pieza: cama, escritorio, rincón de cocina y ducha. Pequeño pero suficiente para empezar.",
                "غرفة واحدة: سرير، مكتب، ركن مطبخ ودش. صغيرة لكنها كافية للبداية.");
            Add("Studio",
                "Studio",
                "Estudio",
                "استوديو");
            Add("Grand espace ouvert, vraie cuisine, petit serveur dans le coin bureau, fenêtre sur la ville.",
                "Large open space, real kitchen, small server in the office corner, window on the city.",
                "Gran espacio abierto, cocina de verdad, pequeño servidor en el rincón de trabajo, ventana a la ciudad.",
                "فضاء مفتوح كبير، مطبخ حقيقي، خادم صغير في ركن المكتب، نافذة على المدينة.");
            Add("Appartement",
                "Apartment",
                "Apartamento",
                "شقة");
            Add("Chambre, bureau, cuisine, salle de bain et salon séparés. Le confort d'un analyste senior.",
                "Separate bedroom, office, kitchen, bathroom and living room. The comfort of a senior analyst.",
                "Dormitorio, despacho, cocina, baño y salón separados. La comodidad de un analista sénior.",
                "غرفة نوم ومكتب ومطبخ وحمام وصالون منفصلة. راحة محلل أول.");
            Add("Boîte à outils",
                "Toolbox",
                "Caja de herramientas",
                "صندوق أدوات");
            Add("Tournevis, pince, testeur de câble. Pour ouvrir et réparer un ordinateur.",
                "Screwdriver, pliers, cable tester. To open and repair a computer.",
                "Destornillador, alicates, comprobador de cables. Para abrir y reparar un ordenador.",
                "مفك، كماشة، فاحص كابلات. لفتح وإصلاح حاسوب.");
            Add("Raspberry Pi",
                "Raspberry Pi",
                "Raspberry Pi",
                "Raspberry Pi");
            Add("Un mini-ordinateur. Tu veux en faire un 'honeypot' : un faux serveur qui sert de piège à attaquants.",
                "A mini computer. You want to turn it into a 'honeypot': a fake server that traps attackers.",
                "Un miniordenador. Quieres convertirlo en un 'honeypot': un servidor falso que sirve de trampa para atacantes.",
                "حاسوب صغير. تريد أن تجعله 'مصيدة': خادما مزيفا يوقع بالمهاجمين.");
            Add("Clé USB de sauvegarde",
                "Backup USB stick",
                "Memoria USB de copia de seguridad",
                "مفتاح USB للنسخ الاحتياطي");
            Add("Tes sauvegardes chiffrées. Une sauvegarde hors ligne protège contre les ransomwares.",
                "Your encrypted backups. An offline backup protects against ransomware.",
                "Tus copias cifradas. Una copia sin conexión protege contra el ransomware.",
                "نسخك الاحتياطية المشفرة. النسخة غير المتصلة تحمي من برامج الفدية.");
            Add("Câble réseau RJ45",
                "RJ45 network cable",
                "Cable de red RJ45",
                "كابل شبكة RJ45");
            Add("Pour brancher un ordinateur directement au réseau, sans Wi-Fi.",
                "To plug a computer straight into the network, without Wi-Fi.",
                "Para conectar un ordenador directamente a la red, sin Wi-Fi.",
                "لتوصيل حاسوب مباشرة بالشبكة دون Wi-Fi.");
            Add("Carnet de notes",
                "Notebook",
                "Cuaderno de notas",
                "دفتر ملاحظات");
            Add("Tes notes de cours : 'Ne jamais écrire un mot de passe en clair. Toujours lire les logs.'",
                "Your course notes: 'Never write a password in plain text. Always read the logs.'",
                "Tus apuntes: 'Nunca escribas una contraseña en claro. Lee siempre los logs.'",
                "ملاحظات دروسك: 'لا تكتب كلمة مرور بشكل واضح أبدا. اقرأ السجلات دائما.'");
            Add("Casque audio",
                "Headphones",
                "Auriculares",
                "سماعة");
            Add("Pour te concentrer pendant les longues nuits d'enquête.",
                "To focus during long nights of investigation.",
                "Para concentrarte durante las largas noches de investigación.",
                "للتركيز خلال ليالي التحقيق الطويلة.");
            Add("Ta commande est arrivée devant la porte. Pense à la ranger dans le frigo !",
                "Your order is at the door. Remember to put it in the fridge!",
                "Tu pedido está en la puerta. ¡Acuérdate de guardarlo en la nevera!",
                "طلبيتك أمام الباب. لا تنس وضعها في الثلاجة!");
            Add("SMS de {0} : {1}",
                "SMS from {0}: {1}",
                "SMS de {0}: {1}",
                "رسالة من {0}: {1}");
            Add("TON CRÉDIT EN COURS",
                "YOUR CURRENT LOAN",
                "TU CRÉDITO ACTUAL",
                "قرضك الحالي");
            Add("Emprunté : {0} DH   -   À rendre : {1} DH\n(intérêts : {2} DH)",
                "Borrowed: {0} DH   -   To repay: {1} DH\n(interest: {2} DH)",
                "Prestado: {0} DH   -   A devolver: {1} DH\n(intereses: {2} DH)",
                "المبلغ المقترض: {0} DH   -   للسداد: {1} DH\n(الفوائد: {2} DH)");
            Add("Reste à payer, en {0} jour(s).\nProchain prélèvement demain matin : {1} DH.",
                "Left to pay, over {0} day(s).\nNext payment tomorrow morning: {1} DH.",
                "Queda por pagar, en {0} día(s).\nPróximo cobro mañana por la mañana: {1} DH.",
                "المتبقي للدفع، خلال {0} يوم.\nالخصم القادم صباح الغد: {1} DH.");
            Add("Échéances ratées : {0} (pénalités ajoutées). Garde assez d'argent le matin !",
                "Missed payments: {0} (penalties added). Keep enough money in the morning!",
                "Cuotas impagadas: {0} (penalizaciones añadidas). ¡Guarda dinero suficiente por la mañana!",
                "أقساط فائتة: {0} (أضيفت غرامات). احتفظ بمال كاف في الصباح!");
            Add("Tout rembourser maintenant : {0} DH (tu économises {1} DH d'intérêts).",
                "Repay everything now: {0} DH (you save {1} DH of interest).",
                "Devolver todo ahora: {0} DH (ahorras {1} DH de intereses).",
                "سدّد كل شيء الآن: {0} DH (توفر {1} DH من الفوائد).");
            Add("Rembourser tout ({0} DH)",
                "Repay all ({0} DH)",
                "Devolver todo ({0} DH)",
                "سدّد الكل ({0} DH)");
            Add("Ton plafond : {0} DH (il monte avec ta réputation, maximum {1} DH).",
                "Your limit: {0} DH (it grows with your reputation, max {1} DH).",
                "Tu límite: {0} DH (sube con tu reputación, máximo {1} DH).",
                "سقفك: {0} DH (يرتفع مع سمعتك، الحد الأقصى {1} DH).");
            Add("1. Combien ?",
                "1. How much?",
                "1. ¿Cuánto?",
                "1. كم؟");
            Add("2. Sur combien de jours ?",
                "2. Over how many days?",
                "2. ¿En cuántos días?",
                "2. على كم يوما؟");
            Add("{0} j  (+{1}%)",
                "{0} d  (+{1}%)",
                "{0} d  (+{1}%)",
                "{0} ي  (+{1}%)");
            Add("Tu reçois {0} DH maintenant.\nTu rends {1} DH (intérêts : {2} DH),\nsoit environ {3} DH prélevés chaque matin.",
                "You get {0} DH now.\nYou repay {1} DH (interest: {2} DH),\nabout {3} DH taken every morning.",
                "Recibes {0} DH ahora.\nDevuelves {1} DH (intereses: {2} DH),\nunos {3} DH cobrados cada mañana.",
                "تحصل على {0} DH الآن.\nتسدد {1} DH (الفوائد: {2} DH)،\nأي حوالي {3} DH تخصم كل صباح.");
            Add("Échéance ratée (compte trop bas) = +10 % de pénalité et -2 de réputation. Un seul crédit à la fois.",
                "Missed payment (balance too low) = +10% penalty and -2 reputation. One loan at a time.",
                "Cuota impagada (saldo bajo) = +10 % de penalización y -2 de reputación. Un solo crédito a la vez.",
                "قسط فائت (رصيد غير كاف) = غرامة +10% و-2 سمعة. قرض واحد في كل مرة.");
            Add("Emprunter {0} DH",
                "Borrow {0} DH",
                "Pedir {0} DH",
                "اقترض {0} DH");
            Add("+{0} DH sur ton compte. Pense aux échéances !",
                "+{0} DH in your account. Mind the payments!",
                "+{0} DH en tu cuenta. ¡Ojo con las cuotas!",
                "+{0} DH في حسابك. انتبه للأقساط!");
            Add("TICKETS DU JOUR",
                "TODAY'S TICKETS",
                "TICKETS DEL DÍA",
                "تذاكر اليوم");
            Add("à encaisser",
                "to cash in",
                "por cobrar",
                "للاستلام");
            Add("payé",
                "paid",
                "pagado",
                "مدفوعة");
            Add("annulé",
                "cancelled",
                "cancelado",
                "ملغاة");
            Add("EN RETARD",
                "LATE",
                "CON RETRASO",
                "متأخرة");
            Add("en cours",
                "in progress",
                "en curso",
                "قيد العمل");
            Add("à faire",
                "to do",
                "por hacer",
                "للإنجاز");
            Add("À NE PAS OUBLIER",
                "DON'T FORGET",
                "NO OLVIDAR",
                "لا تنس");
            Add("Loyer : {0} DH {1}",
                "Rent: {0} DH {1}",
                "Alquiler: {0} DH {1}",
                "الإيجار: {0} DH {1}");
            Add("Crédit : {0} DH prélevés demain matin",
                "Loan: {0} DH taken tomorrow morning",
                "Crédito: {0} DH cobrados mañana por la mañana",
                "القرض: {0} DH تخصم صباح الغد");
            Add("Dodo possible à partir de 20:00. À 2:00, tu t'endors sur place.",
                "Bed from 20:00. At 2:00 you fall asleep where you stand.",
                "A dormir desde las 20:00. A las 2:00 te duermes donde estés.",
                "النوم ممكن ابتداء من 20:00. في 2:00 تنام في مكانك.");
            Add("Ticket #{0:000} : il reste moins d'1 heure (avant {1}) ! Après, ton paiement baisse de 40 %.",
                "Ticket #{0:000}: less than 1 hour left (before {1})! After that, your pay drops by 40%.",
                "Ticket #{0:000}: ¡queda menos de 1 hora (antes de las {1})! Después, tu pago baja un 40 %.",
                "التذكرة #{0:000}: بقيت أقل من ساعة (قبل {1})! بعدها ينخفض أجرك بـ 40%.");
            Add("Aucun message.",
                "No messages.",
                "Ningún mensaje.",
                "لا توجد رسائل.");
            Add("Tout effacer",
                "Clear all",
                "Borrar todo",
                "امسح الكل");
            Add("À 0 % il y a des conséquences : malaise (faim + soif), tu t'endors (énergie), les clients sentent... (hygiène).",
                "At 0% there are consequences: collapse (hunger + thirst), you fall asleep (energy), clients notice the smell... (hygiene).",
                "A 0 % hay consecuencias: desmayo (hambre + sed), te duermes (energía), los clientes lo notan... (higiene).",
                "عند 0% هناك عواقب: إغماء (جوع + عطش)، تنام (طاقة)، الزبائن يلاحظون الرائحة... (نظافة).");
            Add("{0:0}%  -  vide dans ~{1:0.0} h",
                "{0:0}%  -  empty in ~{1:0.0} h",
                "{0:0}%  -  vacío en ~{1:0.0} h",
                "{0:0}%  -  ينفد بعد ~{1:0.0} س");
            Add("Mange quelque chose (frigo ou Market).",
                "Eat something (fridge or Market).",
                "Come algo (nevera o Market).",
                "كُل شيئا (الثلاجة أو السوق).");
            Add("Une bouteille d'eau 0,5 L remet la soif à 100.",
                "A 0.5 L water bottle brings thirst back to 100.",
                "Una botella de agua de 0,5 L devuelve la sed a 100.",
                "قنينة ماء 0.5 ل تعيد العطش إلى 100.");
            Add("Dors dans le lit (à partir de 18:00) ou fais une sieste.",
                "Sleep in the bed (from 18:00) or take a nap.",
                "Duerme en la cama (desde las 18:00) o echa una siesta.",
                "نم في السرير (ابتداء من 18:00) أو خذ قيلولة.");
            Add("Prends une douche.",
                "Take a shower.",
                "Date una ducha.",
                "خذ حماما.");
            Add("Crédit",
                "Loans",
                "Crédito",
                "قروض");
            Add("Agenda",
                "Agenda",
                "Agenda",
                "المفكرة");
            Add("Messages",
                "Messages",
                "Mensajes",
                "الرسائل");
            Add("Santé",
                "Health",
                "Salud",
                "الصحة");
            Add("Crédit - PatchBank",
                "Loans - PatchBank",
                "Crédito - PatchBank",
                "القروض - PatchBank");
            Add("Crédit remboursé. Bravo !",
                "Loan repaid. Well done!",
                "Crédito devuelto. ¡Bravo!",
                "تم سداد القرض. أحسنت!");
            Add("Crédit PatchBank ({0} jours)",
                "PatchBank loan ({0} days)",
                "Crédito PatchBank ({0} días)",
                "قرض PatchBank ({0} أيام)");
            Add("Crédit accordé : {0} DH. À rembourser : {1} DH en {2} jours (environ {3} DH prélevés chaque matin).",
                "Loan granted: {0} DH. To repay: {1} DH over {2} days (about {3} DH taken every morning).",
                "Crédito concedido: {0} DH. A devolver: {1} DH en {2} días (unos {3} DH cada mañana).",
                "تمت الموافقة على القرض: {0} DH. للسداد: {1} DH خلال {2} أيام (حوالي {3} DH تخصم كل صباح).");
            Add("Remboursement anticipé du crédit",
                "Early loan repayment",
                "Devolución anticipada del crédito",
                "سداد مسبق للقرض");
            Add("Crédit remboursé ({0} DH). Merci ! Tu as économisé {1} DH d'intérêts.",
                "Loan repaid ({0} DH). Thanks! You saved {1} DH of interest.",
                "Crédito devuelto ({0} DH). ¡Gracias! Has ahorrado {1} DH de intereses.",
                "تم سداد القرض ({0} DH). شكرا! وفرت {1} DH من الفوائد.");
            Add("Échéance du crédit",
                "Loan payment",
                "Cuota del crédito",
                "قسط القرض");
            Add("Dernière échéance payée : ton crédit est terminé. Bravo !",
                "Last payment made: your loan is over. Well done!",
                "Última cuota pagada: tu crédito ha terminado. ¡Bravo!",
                "تم دفع آخر قسط: انتهى قرضك. أحسنت!");
            Add("Échéance payée : {0} DH. Reste {1} DH sur {2} jour(s).",
                "Payment made: {0} DH. {1} DH left over {2} day(s).",
                "Cuota pagada: {0} DH. Quedan {1} DH en {2} día(s).",
                "تم دفع القسط: {0} DH. يتبقى {1} DH خلال {2} يوم.");
            Add("Échéance de {0} DH ratée : solde insuffisant. Pénalité +{1} DH, réputation -2. Reste à payer : {2} DH.",
                "Missed {0} DH payment: not enough money. Penalty +{1} DH, reputation -2. Left to pay: {2} DH.",
                "Cuota de {0} DH impagada: saldo insuficiente. Penalización +{1} DH, reputación -2. Queda por pagar: {2} DH.",
                "فات قسط {0} DH: رصيد غير كاف. غرامة +{1} DH، السمعة -2. المتبقي: {2} DH.");
            Add("Propriétaire",
                "Landlord",
                "Casero",
                "المالك");
            Add("Rappel : le loyer ({0} DH) sera prélevé demain matin.",
                "Reminder: rent ({0} DH) will be charged tomorrow morning.",
                "Recordatorio: el alquiler ({0} DH) se cobrará mañana por la mañana.",
                "تذكير: سيُخصم الإيجار ({0} DH) صباح الغد.");
            Add("Éteindre ",
                "Turn off ",
                "Apagar ",
                "أطفئ ");
            Add("Allumer ",
                "Turn on ",
                "Encender ",
                "أشعل ");
            Add("la lumière",
                "the light",
                "la luz",
                "الضوء");
            Add("la lumière du salon",
                "the living room light",
                "la luz del salón",
                "ضوء الصالون");
            Add("la lumière du bureau",
                "the office light",
                "la luz del despacho",
                "ضوء المكتب");
            Add("la lumière de la chambre",
                "the bedroom light",
                "la luz del dormitorio",
                "ضوء غرفة النوم");
            Add("la lumière de la salle de bain",
                "the bathroom light",
                "la luz del baño",
                "ضوء الحمام");
            Add("la lumière de la cuisine",
                "the kitchen light",
                "la luz de la cocina",
                "ضوء المطبخ");
            Add("la lampe de bureau",
                "the desk lamp",
                "la lámpara del escritorio",
                "مصباح المكتب");
            Add("la lampe de chevet",
                "the bedside lamp",
                "la lámpara de noche",
                "مصباح السرير");
            Add("Éteindre le PC",
                "Turn off the PC",
                "Apagar el PC",
                "أطفئ الحاسوب");
            Add("Allumer le PC",
                "Turn on the PC",
                "Encender el PC",
                "شغّل الحاسوب");
            Add("Le PC démarre...",
                "The PC is starting...",
                "El PC se está encendiendo...",
                "الحاسوب يشتغل...");
            Add("PC éteint. Il ne consomme plus d'électricité.",
                "PC off. It no longer uses electricity.",
                "PC apagado. Ya no consume electricidad.",
                "الحاسوب مطفأ. لم يعد يستهلك الكهرباء.");
            Add("Éteindre",
                "Shut down",
                "Apagar",
                "إيقاف");
            Add("Loyer du mois ({0})",
                "Monthly rent ({0})",
                "Alquiler del mes ({0})",
                "إيجار الشهر ({0})");
            Add("Électricité ({0:0} kWh)",
                "Electricity ({0:0} kWh)",
                "Electricidad ({0:0} kWh)",
                "الكهرباء ({0:0} kWh)");
            Add("Facture du mois : {0:0} kWh = {1} DH. Éteins les lumières et le PC quand tu ne t'en sers pas !",
                "This month's bill: {0:0} kWh = {1} DH. Turn off the lights and the PC when you don't use them!",
                "Factura del mes: {0:0} kWh = {1} DH. ¡Apaga las luces y el PC cuando no los uses!",
                "فاتورة الشهر: {0:0} kWh = {1} DH. أطفئ الأضواء والحاسوب عندما لا تستعملهما!");
            Add("Électricité ce mois : {0:0.0} kWh = {1} DH (payée avec le loyer)",
                "Electricity this month: {0:0.0} kWh = {1} DH (paid with the rent)",
                "Electricidad este mes: {0:0.0} kWh = {1} DH (se paga con el alquiler)",
                "الكهرباء هذا الشهر: {0:0.0} kWh = {1} DH (تُدفع مع الإيجار)");
            Add("Électricité : {0} DH pour l'instant (en ce moment : {1:0} W)",
                "Electricity: {0} DH so far (right now: {1:0} W)",
                "Electricidad: {0} DH por ahora (ahora mismo: {1:0} W)",
                "الكهرباء: {0} DH حتى الآن (حاليا: {1:0} W)");
            Add("   -   Électricité ce mois : {0:0.0} kWh = {1} DH",
                "   -   Electricity this month: {0:0.0} kWh = {1} DH",
                "   -   Electricidad este mes: {0:0.0} kWh = {1} DH",
                "   -   الكهرباء هذا الشهر: {0:0.0} kWh = {1} DH");
            Add("Lire : ",
                "Read: ",
                "Leer: ",
                "اقرأ: ");
            Add("C'est ici : {0}. Vise-le et appuie sur [E].",
                "It's here: {0}. Aim at it and press [E].",
                "Está aquí: {0}. Apúntalo y pulsa [E].",
                "إنه هنا: {0}. صوّب نحوه واضغط [E].");
            Add("{0}  ({1:0} m)",
                "{0}  ({1:0} m)",
                "{0}  ({1:0} m)",
                "{0}  ({1:0} م)");
            Add("BASES DE LA CYBERSÉCURITÉ",
                "CYBERSECURITY BASICS",
                "FUNDAMENTOS DE CIBERSEGURIDAD",
                "أساسيات الأمن السيبراني");
            Add("Page précédente",
                "Previous page",
                "Página anterior",
                "الصفحة السابقة");
            Add("Page suivante",
                "Next page",
                "Página siguiente",
                "الصفحة التالية");
            Add("Fermer le livre",
                "Close the book",
                "Cerrar el libro",
                "أغلق الكتاب");
            Add("Flèches gauche / droite pour tourner les pages  -  E ou Echap pour fermer",
                "Left / right arrows to turn pages  -  E or Esc to close",
                "Flechas izquierda / derecha para pasar página  -  E o Esc para cerrar",
                "الأسهم يمين / يسار لتقليب الصفحات  -  E أو Esc للإغلاق");
            Add("BILAN DU JOUR {0}",
                "DAY {0} SUMMARY",
                "BALANCE DEL DÍA {0}",
                "حصيلة اليوم {0}");
            Add("Tickets réglés",
                "Tickets solved",
                "Tickets resueltos",
                "التذاكر المحلولة");
            Add("Dont en retard",
                "Of which late",
                "De ellos con retraso",
                "منها متأخرة");
            Add("Tickets annulés",
                "Tickets cancelled",
                "Tickets cancelados",
                "التذاكر الملغاة");
            Add("Argent gagné",
                "Money earned",
                "Dinero ganado",
                "المال المكتسب");
            Add("Argent dépensé",
                "Money spent",
                "Dinero gastado",
                "المال المصروف");
            Add("Réputation",
                "Reputation",
                "Reputación",
                "السمعة");
            Add("Électricité utilisée",
                "Electricity used",
                "Electricidad usada",
                "الكهرباء المستهلكة");
            Add("{0:0.0} kWh",
                "{0:0.0} kWh",
                "{0:0.0} kWh",
                "{0:0.0} kWh");
            Add("Journée calme.",
                "A quiet day.",
                "Un día tranquilo.",
                "يوم هادئ.");
            Add("Journée parfaite : tous les clients sont contents !",
                "Perfect day: every client is happy!",
                "Día perfecto: ¡todos los clientes están contentos!",
                "يوم مثالي: كل الزبائن راضون!");
            Add("Bonne journée. Essaie de finir avant les heures limites.",
                "Good day. Try to finish before the deadlines.",
                "Buen día. Intenta terminar antes de las horas límite.",
                "يوم جيد. حاول أن تنهي قبل المواعيد النهائية.");
            Add("Journée difficile : commence par les tickets les plus urgents (app Agenda).",
                "Tough day: start with the most urgent tickets (Agenda app).",
                "Día difícil: empieza por los tickets más urgentes (app Agenda).",
                "يوم صعب: ابدأ بالتذاكر الأكثر استعجالا (تطبيق المفكرة).");
            Add("Commencer la journée",
                "Start the day",
                "Empezar el día",
                "ابدأ اليوم");
            Add("Tu as lu tout le livre : +5 réputation !",
                "You read the whole book: +5 reputation!",
                "Has leído todo el libro: ¡+5 de reputación!",
                "قرأت الكتاب كله: +5 سمعة!");
            Add("1. Les mots de passe",
                "1. Passwords",
                "1. Las contraseñas",
                "1. كلمات المرور");
            Add("2. Reconnaître le phishing",
                "2. Spotting phishing",
                "2. Reconocer el phishing",
                "2. التعرف على التصيد");
            Add("3. Mises à jour et sauvegardes",
                "3. Updates and backups",
                "3. Actualizaciones y copias de seguridad",
                "3. التحديثات والنسخ الاحتياطية");
            Add("4. Les commandes Linux du métier",
                "4. Essential Linux commands",
                "4. Los comandos Linux del oficio",
                "4. أوامر لينكس الأساسية في المهنة");
            Add("5. Réagir à une attaque",
                "5. Responding to an attack",
                "5. Reaccionar ante un ataque",
                "5. الرد على هجوم");
            Add("6. Le moindre privilège",
                "6. Least privilege",
                "6. El mínimo privilegio",
                "6. أقل امتياز");
            Add("Un bon mot de passe est LONG : une phrase de 4 ou 5 mots vaut mieux que 'P@ssw0rd'.\nNe réutilise jamais le même mot de passe sur deux sites : si l'un fuit, tout tombe.\nUtilise un gestionnaire de mots de passe et active la double authentification (2FA), par exemple avec une clé FIDO2.",
                "A good password is LONG: a phrase of 4 or 5 words beats 'P@ssw0rd'.\nNever reuse the same password on two sites: if one leaks, everything falls.\nUse a password manager and turn on two-factor authentication (2FA), for example with a FIDO2 key.",
                "Una buena contraseña es LARGA: una frase de 4 o 5 palabras es mejor que 'P@ssw0rd'.\nNunca reutilices la misma contraseña en dos sitios: si uno se filtra, todo cae.\nUsa un gestor de contraseñas y activa la doble autenticación (2FA), por ejemplo con una llave FIDO2.",
                "كلمة المرور الجيدة طويلة: جملة من 4 أو 5 كلمات أفضل من 'P@ssw0rd'.\nلا تستعمل نفس كلمة المرور في موقعين: إذا تسربت من أحدهما يسقط كل شيء.\nاستعمل مدير كلمات المرور وفعّل المصادقة الثنائية (2FA)، مثلا بمفتاح FIDO2.");
            Add("Un email de phishing veut te faire cliquer VITE : urgence, menace, cadeau trop beau.\nRegarde l'adresse de l'expéditeur (attijari-wafa-bank.co n'est pas la vraie banque) et le vrai lien.\nUne banque ou un service ne te demande JAMAIS ton mot de passe par email. Dans le doute : signale.",
                "A phishing email wants you to click FAST: urgency, threats, a gift too good to be true.\nCheck the sender's address (attijari-wafa-bank.co is not the real bank) and the real link.\nA bank or a service NEVER asks for your password by email. When in doubt: report it.",
                "Un correo de phishing quiere que hagas clic RÁPIDO: urgencia, amenaza, regalo demasiado bueno.\nMira la dirección del remitente (attijari-wafa-bank.co no es el banco real) y el enlace real.\nUn banco o un servicio NUNCA te pide tu contraseña por correo. Ante la duda: denuncia.",
                "رسالة التصيد تريدك أن تضغط بسرعة: استعجال، تهديد، هدية أجمل من أن تكون حقيقية.\nانظر إلى عنوان المرسل (attijari-wafa-bank.co ليس البنك الحقيقي) وإلى الرابط الحقيقي.\nالبنك أو أي خدمة لا تطلب منك أبدا كلمة المرور عبر البريد. عند الشك: أبلغ.");
            Add("La plupart des attaques utilisent des failles déjà corrigées : fais les mises à jour.\nRègle 3-2-1 des sauvegardes : 3 copies, sur 2 supports différents, dont 1 hors ligne (clé USB débranchée).\nUne sauvegarde hors ligne est la meilleure défense contre un ransomware.",
                "Most attacks use flaws that are already fixed: install the updates.\n3-2-1 backup rule: 3 copies, on 2 different media, 1 of them offline (an unplugged USB stick).\nAn offline backup is the best defense against ransomware.",
                "La mayoría de los ataques usan fallos ya corregidos: instala las actualizaciones.\nRegla 3-2-1 de las copias: 3 copias, en 2 soportes distintos, 1 de ellas sin conexión (memoria USB desconectada).\nUna copia sin conexión es la mejor defensa contra un ransomware.",
                "أغلب الهجمات تستغل ثغرات تم إصلاحها: قم بالتحديثات.\nقاعدة 3-2-1 للنسخ الاحتياطي: 3 نسخ، على وسيطين مختلفين، واحدة منها غير متصلة (مفتاح USB مفصول).\nالنسخة غير المتصلة هي أفضل دفاع ضد برامج الفدية.");
            Add("ps / top : voir les programmes (le plus gourmand en premier).   kill PID : arrêter un programme.\ncrontab -l : voir les tâches planifiées (un pirate s'en sert pour revenir).\nnetstat / ss : voir les connexions et les ports ouverts.   last : qui s'est connecté.\nufw deny : bloquer une adresse IP ou un port.   chmod : changer les droits d'un fichier.",
                "ps / top: see running programs (the hungriest first).   kill PID: stop a program.\ncrontab -l: see scheduled tasks (an attacker uses them to come back).\nnetstat / ss: see connections and open ports.   last: who logged in.\nufw deny: block an IP address or a port.   chmod: change a file's permissions.",
                "ps / top: ver los programas (el que más consume primero).   kill PID: detener un programa.\ncrontab -l: ver las tareas programadas (un pirata las usa para volver).\nnetstat / ss: ver las conexiones y los puertos abiertos.   last: quién se ha conectado.\nufw deny: bloquear una IP o un puerto.   chmod: cambiar los permisos de un archivo.",
                "ps / top: رؤية البرامج (الأكثر استهلاكا أولا).   kill PID: إيقاف برنامج.\ncrontab -l: رؤية المهام المجدولة (يستعملها المخترق للعودة).\nnetstat / ss: رؤية الاتصالات والمنافذ المفتوحة.   last: من سجّل الدخول.\nufw deny: حظر عنوان IP أو منفذ.   chmod: تغيير صلاحيات ملف.");
            Add("1. Comprendre : lis les logs (qui, quand, depuis quelle IP).\n2. Contenir : bloque l'IP de l'attaquant, arrête le programme malveillant.\n3. Nettoyer : supprime les fichiers du pirate ET sa persistance (tâche cron, compte caché).\n4. Protéger : change les mots de passe, ferme les ports inutiles.\n5. Expliquer : un rapport clair au client, pour qu'il ne recommence pas.",
                "1. Understand: read the logs (who, when, from which IP).\n2. Contain: block the attacker's IP, stop the malicious program.\n3. Clean: delete the attacker's files AND their persistence (cron task, hidden account).\n4. Protect: change the passwords, close unused ports.\n5. Explain: a clear report for the client, so it doesn't happen again.",
                "1. Entender: lee los logs (quién, cuándo, desde qué IP).\n2. Contener: bloquea la IP del atacante, detén el programa malicioso.\n3. Limpiar: borra los archivos del pirata Y su persistencia (tarea cron, cuenta oculta).\n4. Proteger: cambia las contraseñas, cierra los puertos inútiles.\n5. Explicar: un informe claro para el cliente, para que no se repita.",
                "1. افهم: اقرأ السجلات (من، متى، ومن أي IP).\n2. احتو: احظر IP المهاجم، وأوقف البرنامج الخبيث.\n3. نظّف: احذف ملفات المخترق وطريقة عودته (مهمة cron، حساب مخفي).\n4. احم: غيّر كلمات المرور، وأغلق المنافذ غير المفيدة.\n5. اشرح: تقرير واضح للزبون حتى لا يتكرر ذلك.");
            Add("Donne à chaque compte et à chaque fichier le MINIMUM de droits nécessaires.\nUn fichier de mots de passe : chmod 600 (lisible seulement par son propriétaire).\nN'expose pas une base de données ou un panneau d'administration sur Internet : ferme le port.\nMoins il y a de portes ouvertes, moins il y a d'entrées pour un pirate.",
                "Give every account and every file the MINIMUM rights it needs.\nA password file: chmod 600 (readable only by its owner).\nDon't expose a database or an admin panel to the Internet: close the port.\nThe fewer open doors, the fewer ways in for an attacker.",
                "Da a cada cuenta y a cada archivo el MÍNIMO de permisos necesarios.\nUn archivo de contraseñas: chmod 600 (solo lo lee su propietario).\nNo expongas una base de datos ni un panel de administración en Internet: cierra el puerto.\nCuantas menos puertas abiertas, menos entradas para un pirata.",
                "أعط كل حساب وكل ملف أقل قدر ممكن من الصلاحيات.\nملف كلمات المرور: chmod 600 (يقرؤه مالكه فقط).\nلا تعرض قاعدة بيانات أو لوحة إدارة على الإنترنت: أغلق المنفذ.\nكلما قلت الأبواب المفتوحة، قلت المداخل أمام المخترق.");
            Add("RÉGLAGES",
                "SETTINGS",
                "AJUSTES",
                "الإعدادات");
            Add("Réglages : son, souris",
                "Settings: sound, mouse",
                "Ajustes: sonido, ratón",
                "الإعدادات: الصوت، الفأرة");
            Add("Volume",
                "Volume",
                "Volumen",
                "مستوى الصوت");
            Add("Sensibilité de la souris",
                "Mouse sensitivity",
                "Sensibilidad del ratón",
                "حساسية الفأرة");
            Add("Ces réglages sont gardés pour les prochaines parties.",
                "These settings are kept for your next games.",
                "Estos ajustes se guardan para las próximas partidas.",
                "تُحفظ هذه الإعدادات للألعاب القادمة.");
            Add("Simulateur d'analyste en cybersécurité",
                "Cybersecurity analyst simulator",
                "Simulador de analista de ciberseguridad",
                "محاكي محلل الأمن السيبراني");
            Add("Continuer",
                "Continue",
                "Continuar",
                "متابعة");
            Add("Jouer",
                "Play",
                "Jugar",
                "العب");
            Add("Quitter",
                "Quit",
                "Salir",
                "خروج");
            Add("Les achats arrivent dans ton armoire (elle s'ouvre toute seule) et donnent des bonus permanents. Le livre se lit avec [E].",
                "Purchases arrive in your wardrobe (it opens by itself) and give permanent bonuses. Read the book with [E].",
                "Las compras llegan a tu armario (se abre solo) y dan bonus permanentes. El libro se lee con [E].",
                "تصل المشتريات إلى خزانتك (تُفتح وحدها) وتمنح مكافآت دائمة. يُقرأ الكتاب بـ [E].");
            Add("Dans ton armoire",
                "In your wardrobe",
                "En tu armario",
                "في خزانتك");
            Add("Où est-il ?",
                "Where is it?",
                "¿Dónde está?",
                "أين هو؟");
            Add("{0} acheté ! Il est dans ton armoire (elle est ouverte). Quitte le PC et suis la flèche jaune.",
                "{0} bought! It's in your wardrobe (now open). Leave the PC and follow the yellow arrow.",
                "¡{0} comprado! Está en tu armario (abierto). Sal del PC y sigue la flecha amarilla.",
                "تم شراء {0}! إنه في خزانتك (مفتوحة). غادر الحاسوب واتبع السهم الأصفر.");
            Add("Introuvable dans l'armoire. Ses bonus restent actifs.",
                "Not found in the wardrobe. Its bonuses stay active.",
                "No está en el armario. Sus bonus siguen activos.",
                "غير موجود في الخزانة. مكافآته تبقى نشطة.");
            Add("Flèche activée : quitte le PC (Echap) et suis la flèche jaune jusqu'à {0}.",
                "Arrow on: leave the PC (Esc) and follow the yellow arrow to {0}.",
                "Flecha activada: sal del PC (Esc) y sigue la flecha amarilla hasta {0}.",
                "تم تفعيل السهم: غادر الحاسوب (Esc) واتبع السهم الأصفر حتى {0}.");
            Add("Tu es en pleine forme, pas besoin de sieste. Dodo pour la nuit à partir de 18:00.",
                "You're full of energy, no nap needed. Night sleep from 18:00.",
                "Estás en plena forma, no hace falta siesta. A dormir por la noche desde las 18:00.",
                "أنت في كامل نشاطك، لا حاجة لقيلولة. نوم الليل ابتداء من 18:00.");
            Add("Nouveau ticket #{0:000} : {1} DH, à régler avant {2}. Détails dans Mail, au PC.",
                "New ticket #{0:000}: {1} DH, due before {2}. Details in Mail, on the PC.",
                "Nuevo ticket #{0:000}: {1} DH, antes de las {2}. Detalles en Correo, en el PC.",
                "تذكرة جديدة #{0:000}: {1} DH، قبل {2}. التفاصيل في البريد على الحاسوب.");
            Add("Nouveau ticket #{0:000} de {1} ({2} DH, avant {3})",
                "New ticket #{0:000} from {1} ({2} DH, before {3})",
                "Nuevo ticket #{0:000} de {1} ({2} DH, antes de las {3})",
                "تذكرة جديدة #{0:000} من {1} ({2} DH، قبل {3})");
            Add("Lente",
                "Slow",
                "Lenta",
                "بطيئة");
            Add("Normale",
                "Normal",
                "Normal",
                "عادية");
            Add("Rapide",
                "Fast",
                "Rápida",
                "سريعة");
            Add("Très rapide",
                "Very fast",
                "Muy rápida",
                "سريعة جدا");
            Add("Vitesse du temps",
                "Time speed",
                "Velocidad del tiempo",
                "سرعة الوقت");
            Add("{0} (1 h = {1:0} s)",
                "{0} (1 h = {1:0} s)",
                "{0} (1 h = {1:0} s)",
                "{0} (1 س = {1:0} ث)");
            Add("D'autres clients peuvent encore écrire aujourd'hui (jusqu'à 18:00). Tu recevras un SMS.",
                "More clients may still write today (until 18:00). You'll get an SMS.",
                "Otros clientes pueden escribir todavía hoy (hasta las 18:00). Recibirás un SMS.",
                "قد يكتب زبائن آخرون اليوم (حتى 18:00). ستصلك رسالة.");
            Add("Journée de travail : 8:00 - 18:00. Dodo possible dès 18:00. À 2:00, tu t'endors sur place.",
                "Work day: 8:00 - 18:00. Bed from 18:00. At 2:00 you fall asleep where you stand.",
                "Jornada laboral: 8:00 - 18:00. A dormir desde las 18:00. A las 2:00 te duermes donde estés.",
                "يوم العمل: 8:00 - 18:00. النوم ممكن من 18:00. في 2:00 تنام في مكانك.");
            Add("Tickets du jour : {0}/{1} réglés. D'autres clients peuvent écrire jusqu'à 18:00 : surveille ton téléphone.",
                "Today's tickets: {0}/{1} solved. More clients may write until 18:00: keep an eye on your phone.",
                "Tickets del día: {0}/{1} resueltos. Otros clientes pueden escribir hasta las 18:00: vigila tu teléfono.",
                "تذاكر اليوم: {0}/{1} محلولة. قد يكتب زبائن آخرون حتى 18:00: راقب هاتفك.");
            Add("rapport de bug (capture + état du jeu)",
                "bug report (screenshot + game state)",
                "informe de error (captura + estado del juego)",
                "تقرير خطأ (لقطة شاشة + حالة اللعبة)");
            Add("Rapport de bug enregistré (capture + état du jeu) : {0}",
                "Bug report saved (screenshot + game state): {0}",
                "Informe de error guardado (captura + estado del juego): {0}",
                "تم حفظ تقرير الخطأ (لقطة + حالة اللعبة): {0}");
            Add("F2",
                "F2",
                "F2",
                "F2");
            Add("Tu sors sans payer : {0} article(s) remis en rayon. Passe à la caisse avant de sortir !",
                "You're leaving without paying: {0} item(s) put back. Go to the checkout before leaving!",
                "Sales sin pagar: {0} artículo(s) devueltos al estante. ¡Pasa por caja antes de salir!",
                "تخرج دون أن تدفع: أعيد {0} منتج إلى الرف. مر بالصندوق قبل الخروج!");
            Add("Rentrer chez toi",
                "Go back home",
                "Volver a casa",
                "ارجع إلى بيتك");
            Add("Sortir dans la rue (supermarché)",
                "Go out to the street (supermarket)",
                "Salir a la calle (supermercado)",
                "اخرج إلى الشارع (السوبرماركت)");
            Add("Prendre : {0} ({1} DH, {2:0.##} kg)",
                "Take: {0} ({1} DH, {2:0.##} kg)",
                "Coger: {0} ({1} DH, {2:0.##} kg)",
                "خذ: {0} ({1} DH، {2:0.##} كغ)");
            Add("Fermé (ouvert de 09:00 à 22:00)",
                "Closed (open 09:00 - 22:00)",
                "Cerrado (abierto de 09:00 a 22:00)",
                "مغلق (مفتوح من 09:00 إلى 22:00)");
            Add("Caisse (ton panier est vide)",
                "Checkout (your basket is empty)",
                "Caja (tu cesta está vacía)",
                "الصندوق (سلتك فارغة)");
            Add("Payer {0} article(s) : {1} DH",
                "Pay for {0} item(s): {1} DH",
                "Pagar {0} artículo(s): {1} DH",
                "ادفع ثمن {0} منتج: {1} DH");
            Add("Te voilà dans la rue. Le supermarché est en face (ouvert de 09:00 à 22:00).",
                "You're out in the street. The supermarket is across the road (open 09:00 - 22:00).",
                "Ya estás en la calle. El supermercado está enfrente (abierto de 09:00 a 22:00).",
                "أنت في الشارع. السوبرماركت في الجهة المقابلة (مفتوح من 09:00 إلى 22:00).");
            Add("Tu poses ton sac de courses près de la porte : [E] pour tout ranger dans le frigo.",
                "You put your shopping bag by the door: [E] to put everything in the fridge.",
                "Dejas la bolsa de la compra junto a la puerta: [E] para guardarlo todo en la nevera.",
                "وضعت كيس المشتريات قرب الباب: [E] لترتيب كل شيء في الثلاجة.");
            Add("Le supermarché est fermé (ouvert de 09:00 à 22:00).",
                "The supermarket is closed (open 09:00 - 22:00).",
                "El supermercado está cerrado (abierto de 09:00 a 22:00).",
                "السوبرماركت مغلق (مفتوح من 09:00 إلى 22:00).");
            Add("Trop lourd ! Ton sac pèse déjà {0:0.0} kg (maximum {1:0} kg). Paie et ramène tes courses, puis reviens.",
                "Too heavy! Your bag already weighs {0:0.0} kg (max {1:0} kg). Pay, take your shopping home, then come back.",
                "¡Demasiado pesado! Tu bolsa ya pesa {0:0.0} kg (máximo {1:0} kg). Paga, lleva la compra a casa y vuelve.",
                "ثقيل جدا! كيسك يزن {0:0.0} كغ (الحد {1:0} كغ). ادفع وأوصل مشترياتك إلى البيت ثم عد.");
            Add("{0} dans le panier ({1} DH). Sac : {2:0.0} / {3:0} kg.",
                "{0} in the basket ({1} DH). Bag: {2:0.0} / {3:0} kg.",
                "{0} en la cesta ({1} DH). Bolsa: {2:0.0} / {3:0} kg.",
                "{0} في السلة ({1} DH). الكيس: {2:0.0} / {3:0} كغ.");
            Add("Ça commence à peser : tu marches plus lentement.",
                "It's getting heavy: you walk more slowly.",
                "Empieza a pesar: caminas más despacio.",
                "بدأ يثقل: أنت تمشي أبطأ.");
            Add("Ton panier est vide : prends des articles dans les rayons.",
                "Your basket is empty: take items from the shelves.",
                "Tu cesta está vacía: coge artículos de los estantes.",
                "سلتك فارغة: خذ منتجات من الرفوف.");
            Add("Pas assez d'argent ({0} DH) : la caissière remet tout en rayon.",
                "Not enough money ({0} DH): the cashier puts everything back.",
                "No tienes bastante dinero ({0} DH): la cajera lo devuelve todo al estante.",
                "المال غير كاف ({0} DH): أعادت البائعة كل شيء إلى الرفوف.");
            Add("Supermarché ({0} article(s))",
                "Supermarket ({0} item(s))",
                "Supermercado ({0} artículo(s))",
                "السوبرماركت ({0} منتج)");
            Add("Payé : {0} DH pour {1} article(s). Rentre chez toi pour les ranger dans le frigo.",
                "Paid: {0} DH for {1} item(s). Go home to put them in the fridge.",
                "Pagado: {0} DH por {1} artículo(s). Vuelve a casa para guardarlos en la nevera.",
                "تم الدفع: {0} DH مقابل {1} منتج. ارجع إلى البيت لترتيبها في الثلاجة.");
            Add("(Pas assez d'argent pour : {0})",
                "(Not enough money for: {0})",
                "(No hay dinero suficiente para: {0})",
                "(المال غير كاف لـ: {0})");
            Add("Sac de courses : {0} article(s)\nPoids : {1:0.0} / {2:0} kg",
                "Shopping bag: {0} item(s)\nWeight: {1:0.0} / {2:0} kg",
                "Bolsa de la compra: {0} artículo(s)\nPeso: {1:0.0} / {2:0} kg",
                "كيس المشتريات: {0} منتج\nالوزن: {1:0.0} / {2:0} كغ");
            Add("Pas encore payé : {0} article(s), {1} DH (caisse)",
                "Not paid yet: {0} item(s), {1} DH (checkout)",
                "Sin pagar todavía: {0} artículo(s), {1} DH (caja)",
                "لم يُدفع بعد: {0} منتج، {1} DH (الصندوق)");
            Add("Livraison en {0:0} s, devant ta porte (+{1} DH). Moins cher : le supermarché d'en face.",
                "Delivered in {0:0} s at your door (+{1} DH). Cheaper: the supermarket across the street.",
                "Entrega en {0:0} s en tu puerta (+{1} DH). Más barato: el supermercado de enfrente.",
                "التوصيل خلال {0:0} ث إلى بابك (+{1} DH). أرخص: السوبرماركت المقابل.");
            Add("Supermarché d'en face : ouvert de 09:00 à 22:00 (sors par la porte d'entrée).",
                "Supermarket across the street: open 09:00 - 22:00 (go out through the front door).",
                "Supermercado de enfrente: abierto de 09:00 a 22:00 (sal por la puerta de entrada).",
                "السوبرماركت المقابل: مفتوح من 09:00 إلى 22:00 (اخرج من باب المدخل).");
            Add("Prime de la semaine {0} (note {1})",
                "Week {0} bonus (grade {1})",
                "Prima de la semana {0} (nota {1})",
                "مكافأة الأسبوع {0} (النقطة {1})");
            Add("Excellent travail ! Les clients ne parlent que de toi. Continue comme ça.",
                "Excellent work! Clients only talk about you. Keep it up.",
                "¡Excelente trabajo! Los clientes solo hablan de ti. Sigue así.",
                "عمل ممتاز! الزبائن لا يتحدثون إلا عنك. واصل هكذا.");
            Add("Très bonne semaine. Encore un peu plus de rapidité et c'est parfait.",
                "Very good week. A little faster and it'll be perfect.",
                "Muy buena semana. Un poco más de rapidez y será perfecto.",
                "أسبوع جيد جدا. قليل من السرعة الإضافية ويصبح مثاليا.");
            Add("Semaine correcte. Essaie de régler les tickets avant l'heure limite.",
                "Decent week. Try to solve tickets before the deadline.",
                "Semana correcta. Intenta resolver los tickets antes de la hora límite.",
                "أسبوع مقبول. حاول حل التذاكر قبل الموعد النهائي.");
            Add("Semaine difficile. Trop de clients attendent : commence par les plus urgents (app Agenda).",
                "Tough week. Too many clients are waiting: start with the most urgent (Agenda app).",
                "Semana difícil. Demasiados clientes esperan: empieza por los más urgentes (app Agenda).",
                "أسبوع صعب. زبائن كثيرون ينتظرون: ابدأ بالأكثر استعجالا (تطبيق المفكرة).");
            Add("AVERTISSEMENT : beaucoup de tickets perdus. Si ça continue, on ne pourra plus te confier de clients.",
                "WARNING: many tickets lost. If this goes on, we won't be able to give you clients anymore.",
                "AVISO: muchos tickets perdidos. Si sigue así, no podremos confiarte más clientes.",
                "إنذار: تذاكر كثيرة ضاعت. إذا استمر الأمر، لن نستطيع أن نكلفك بزبائن.");
            Add("Bonjour,\n\nVoici ton évaluation de la semaine {0} :\n\nTickets réglés : {1}\nDont en retard : {2}\nTickets perdus : {3}\nPièges de phishing évités : {4}\nPièges tombés : {5}\n\nNOTE : {6}\n\n{7}\n\n",
                "Hello,\n\nHere is your week {0} review:\n\nTickets solved: {1}\nOf which late: {2}\nTickets lost: {3}\nPhishing traps avoided: {4}\nTraps fallen into: {5}\n\nGRADE: {6}\n\n{7}\n\n",
                "Hola:\n\nAquí tienes tu evaluación de la semana {0}:\n\nTickets resueltos: {1}\nCon retraso: {2}\nTickets perdidos: {3}\nTrampas de phishing evitadas: {4}\nTrampas en las que caíste: {5}\n\nNOTA: {6}\n\n{7}\n\n",
                "مرحبا،\n\nهذا تقييمك للأسبوع {0}:\n\nالتذاكر المحلولة: {1}\nمنها متأخرة: {2}\nالتذاكر الضائعة: {3}\nفخاخ التصيد المتجنبة: {4}\nالفخاخ التي وقعت فيها: {5}\n\nالنقطة: {6}\n\n{7}\n\n");
            Add("Prime versée sur ton compte : +{0} DH.",
                "Bonus paid into your account: +{0} DH.",
                "Prima ingresada en tu cuenta: +{0} DH.",
                "تم تحويل المكافأة إلى حسابك: +{0} DH.");
            Add("Réputation : {0}{1}",
                "Reputation: {0}{1}",
                "Reputación: {0}{1}",
                "السمعة: {0}{1}");
            Add("Ton chef, M. Chraibi",
                "Your boss, Mr. Chraibi",
                "Tu jefe, el Sr. Chraibi",
                "مديرك، السيد الشرايبي");
            Add("Évaluation de la semaine {0} : note {1}",
                "Week {0} review: grade {1}",
                "Evaluación de la semana {0}: nota {1}",
                "تقييم الأسبوع {0}: النقطة {1}");
            Add("Ton évaluation de la semaine est arrivée : note {0}. Détails dans Mail.",
                "Your weekly review is here: grade {0}. Details in Mail.",
                "Ha llegado tu evaluación semanal: nota {0}. Detalles en Correo.",
                "وصل تقييمك الأسبوعي: النقطة {0}. التفاصيل في البريد.");
            Add("Cette semaine : {0} ticket(s) réglé(s), {1} perdu(s). Évaluation du chef lundi matin (note A à F, prime).",
                "This week: {0} ticket(s) solved, {1} lost. Boss review on Monday morning (grade A to F, bonus).",
                "Esta semana: {0} ticket(s) resuelto(s), {1} perdido(s). Evaluación del jefe el lunes por la mañana (nota de A a F, prima).",
                "هذا الأسبوع: {0} تذكرة محلولة، {1} ضائعة. تقييم المدير صباح الاثنين (نقطة من A إلى F، مكافأة).");
            Add("Maj / Espace",
                "Shift / Space",
                "Mayús / Espacio",
                "Shift / مسافة");
            Add("courir / sauter (ça fatigue vite)",
                "run / jump (tires you quickly)",
                "correr / saltar (cansa rápido)",
                "الجري / القفز (يتعبك بسرعة)");
            Add("Ton sac est trop lourd pour courir ou sauter.",
                "Your bag is too heavy to run or jump.",
                "Tu bolsa pesa demasiado para correr o saltar.",
                "حقيبتك ثقيلة جدا للجري أو القفز.");
            Add("Tu es trop fatigué pour sauter. Mange ou dors un peu.",
                "You're too tired to jump. Eat or get some sleep.",
                "Estás demasiado cansado para saltar. Come o duerme un poco.",
                "أنت متعب جدا للقفز. كل شيئا أو نم قليلا.");
            Add("Tu es trop fatigué pour courir. Mange ou dors un peu.",
                "You're too tired to run. Eat or get some sleep.",
                "Estás demasiado cansado para correr. Come o duerme un poco.",
                "أنت متعب جدا للجري. كل شيئا أو نم قليلا.");
            Add("Supermarché : ouvert jusqu'à 21:00",
                "Supermarket: open until 21:00",
                "Supermercado: abierto hasta las 21:00",
                "السوبرماركت: مفتوح حتى 21:00");
            Add("Fermé : le supermarché ouvre à 8:00",
                "Closed: the supermarket opens at 8:00",
                "Cerrado: el supermercado abre a las 8:00",
                "مغلق: يفتح السوبرماركت على 8:00");
            Add("Approche-toi : la porte s'ouvre toute seule.",
                "Walk closer: the door opens by itself.",
                "Acércate: la puerta se abre sola.",
                "اقترب: الباب يفتح وحده.");
            Add("3 pour 2",
                "3 for 2",
                "3x2",
                "3 بثمن 2");
            Add("Supermarché",
                "Supermarket",
                "Supermercado",
                "السوبرماركت");
            Add("Promos",
                "Deals",
                "Ofertas",
                "العروض");
            Add("Promos du jour",
                "Today's deals",
                "Ofertas del día",
                "عروض اليوم");
            Add("Promos du jour au supermarché : {0}. Détails dans l'appli Promos.",
                "Today's supermarket deals: {0}. Details in the Deals app.",
                "Ofertas de hoy en el supermercado: {0}. Detalles en la app Ofertas.",
                "عروض اليوم في السوبرماركت: {0}. التفاصيل في تطبيق العروض.");
            Add("Trop lourd ! Tu peux en porter {0} au maximum (sac : {1:0.0} / {2:0} kg).",
                "Too heavy! You can carry {0} at most (bag: {1:0.0} / {2:0} kg).",
                "¡Demasiado pesado! Puedes llevar {0} como máximo (bolsa: {1:0.0} / {2:0} kg).",
                "ثقيل جدا! يمكنك حمل {0} على الأكثر (الحقيبة: {1:0.0} / {2:0} كغ).");
            Add("{0} : remis en rayon.",
                "{0}: put back on the shelf.",
                "{0}: devuelto a la estantería.",
                "{0}: أعيد إلى الرف.");
            Add("{0} x {1} dans le panier ({2} DH). Sac : {3:0.0} / {4:0} kg.",
                "{0} x {1} in the basket ({2} DH). Bag: {3:0.0} / {4:0} kg.",
                "{0} x {1} en la cesta ({2} DH). Bolsa: {3:0.0} / {4:0} kg.",
                "{0} × {1} في السلة ({2} DH). الحقيبة: {3:0.0} / {4:0} كغ.");
            Add("Promos : tu as économisé {0} DH !",
                "Deals: you saved {0} DH!",
                "Ofertas: ¡has ahorrado {0} DH!",
                "العروض: وفرت {0} DH!");
            Add("{0} DH / pièce",
                "{0} DH each",
                "{0} DH / unidad",
                "{0} DH للقطعة");
            Add("Combien en prendre ?",
                "How many do you want?",
                "¿Cuántos quieres?",
                "كم تريد أن تأخذ؟");
            Add("Prix : {0} DH",
                "Price: {0} DH",
                "Precio: {0} DH",
                "الثمن: {0} DH");
            Add("(tu économises {0} DH)",
                "(you save {0} DH)",
                "(ahorras {0} DH)",
                "(توفر {0} DH)");
            Add("Promo : prends-en 3, tu n'en paies que 2.",
                "Deal: take 3, pay for only 2.",
                "Oferta: llévate 3 y paga solo 2.",
                "عرض: خذ 3 وادفع ثمن 2 فقط.");
            Add("Sac : {0:0.0} / {1:0} kg  (max. {2} pièces de cet article)",
                "Bag: {0:0.0} / {1:0} kg  (max. {2} of this item)",
                "Bolsa: {0:0.0} / {1:0} kg  (máx. {2} de este artículo)",
                "الحقيبة: {0:0.0} / {1:0} كغ  (الحد الأقصى {2} من هذا المنتج)");
            Add("Déjà dans ton panier : {0}  (0 = tout remettre en rayon)",
                "Already in your basket: {0}  (0 = put them all back)",
                "Ya en tu cesta: {0}  (0 = devolver todo)",
                "في سلتك مسبقا: {0}  (0 = أعد الكل إلى الرف)");
            Add("Remettre en rayon",
                "Put back",
                "Devolver",
                "إعادة إلى الرف");
            Add("Mettre dans le panier",
                "Add to basket",
                "Añadir a la cesta",
                "ضع في السلة");
            Add("Choisir : {0} ({1} DH)",
                "Choose: {0} ({1} DH)",
                "Elegir: {0} ({1} DH)",
                "اختر: {0} ({1} DH)");
            Add("Choisir : {0} ({1} DH) - PROMO 3 pour 2",
                "Choose: {0} ({1} DH) - DEAL 3 for 2",
                "Elegir: {0} ({1} DH) - OFERTA 3x2",
                "اختر: {0} ({1} DH) - عرض 3 بثمن 2");
            Add("Choisir : {0} - PROMO {1} DH au lieu de {2} DH",
                "Choose: {0} - DEAL {1} DH instead of {2} DH",
                "Elegir: {0} - OFERTA {1} DH en vez de {2} DH",
                "اختر: {0} - عرض {1} DH بدل {2} DH");
            Add("Au supermarché d'en face, aujourd'hui seulement. Ouvert de 09:00 à 22:00 : {0}.",
                "At the supermarket across the street, today only. Open 09:00 - 22:00: {0}.",
                "En el supermercado de enfrente, solo hoy. Abierto de 09:00 a 22:00: {0}.",
                "في السوبرماركت المقابل، اليوم فقط. مفتوح من 09:00 إلى 22:00: {0}.");
            Add("ouvert maintenant",
                "open now",
                "abierto ahora",
                "مفتوح الآن");
            Add("fermé maintenant",
                "closed now",
                "cerrado ahora",
                "مغلق الآن");
            Add("3 pour {0} DH au lieu de {1} DH",
                "3 for {0} DH instead of {1} DH",
                "3 por {0} DH en vez de {1} DH",
                "3 بـ {0} DH بدل {1} DH");
            Add("{0} DH au lieu de {1} DH",
                "{0} DH instead of {1} DH",
                "{0} DH en vez de {1} DH",
                "{0} DH بدل {1} DH");
            Add("Nouvelles promos chaque matin (SMS).",
                "New deals every morning (SMS).",
                "Nuevas ofertas cada mañana (SMS).",
                "عروض جديدة كل صباح (رسالة).");
            Add("Prix en magasin (sans livraison) :",
                "In-store prices (no delivery):",
                "Precios en tienda (sin envío):",
                "الأثمنة في المتجر (بدون توصيل):");
            Add("Y aller (itinéraire)",
                "Go there (directions)",
                "Ir allí (ruta)",
                "اذهب إلى هناك (المسار)");
            Add("Sors par la porte d'entrée de chez toi : le supermarché est juste en face, de l'autre côté de la rue.",
                "Go out through your front door: the supermarket is right across the street.",
                "Sal por la puerta de tu casa: el supermercado está justo enfrente, al otro lado de la calle.",
                "اخرج من باب منزلك: السوبرماركت مقابل بيتك، في الجهة الأخرى من الشارع.");
            Add("SOC-1 : Analyste SOC",
                "SOC-1: SOC Analyst",
                "SOC-1: Analista SOC",
                "SOC-1: محلل مركز العمليات الأمنية");
            Add("IR-2 : Réponse aux incidents",
                "IR-2: Incident Response",
                "IR-2: Respuesta a incidentes",
                "IR-2: الاستجابة للحوادث");
            Add("PT-3 : Test d'intrusion",
                "PT-3: Penetration Testing",
                "PT-3: Pruebas de intrusión",
                "PT-3: اختبار الاختراق");
            Add("Academy - formations et certifications",
                "Academy - courses and certifications",
                "Academy - cursos y certificaciones",
                "الأكاديمية - تكوينات وشهادات");
            Add("Certifications",
                "Certifications",
                "Certificaciones",
                "الشهادات");
            Add("Chaque certification augmente le paiement de tes missions et attire plus de clients. Achète la formation, révise, puis passe l'examen (4 bonnes réponses sur 5, un essai par jour).",
                "Each certification raises your mission pay and brings more clients. Buy the course, study, then take the exam (4 right answers out of 5, one try per day).",
                "Cada certificación aumenta el pago de tus misiones y atrae más clientes. Compra el curso, repasa y haz el examen (4 respuestas correctas de 5, un intento al día).",
                "كل شهادة ترفع أجر مهامك وتجلب زبائن أكثر. اشتر التكوين، راجع، ثم اجتز الامتحان (4 أجوبة صحيحة من 5، محاولة واحدة في اليوم).");
            Add("Paiement des missions +{0} %",
                "Mission pay +{0} %",
                "Pago de misiones +{0} %",
                "أجر المهام +{0} %");
            Add("Réputation +{0} par mission",
                "Reputation +{0} per mission",
                "Reputación +{0} por misión",
                "السمعة +{0} لكل مهمة");
            Add("+1 client par jour",
                "+1 client per day",
                "+1 cliente al día",
                "+1 زبون في اليوم");
            Add("OBTENUE",
                "EARNED",
                "OBTENIDA",
                "تم الحصول عليها");
            Add("Il faut {0} de réputation (tu as {1})",
                "Requires {0} reputation (you have {1})",
                "Hace falta {0} de reputación (tienes {1})",
                "يلزم {0} من السمعة (لديك {1})");
            Add("Formation achetée : révise puis passe l'examen",
                "Course bought: study, then take the exam",
                "Curso comprado: repasa y haz el examen",
                "تم شراء التكوين: راجع ثم اجتز الامتحان");
            Add("Formation + examen : {0} DH",
                "Course + exam: {0} DH",
                "Curso + examen: {0} DH",
                "التكوين + الامتحان: {0} DH");
            Add("Relire la fiche",
                "Read the notes again",
                "Releer la ficha",
                "إعادة قراءة الملخص");
            Add("Acheter ({0} DH)",
                "Buy ({0} DH)",
                "Comprar ({0} DH)",
                "اشتر ({0} DH)");
            Add("Réviser",
                "Study",
                "Repasar",
                "مراجعة");
            Add("Examen : demain",
                "Exam: tomorrow",
                "Examen: mañana",
                "الامتحان: غدا");
            Add("Passer l'examen",
                "Take the exam",
                "Hacer el examen",
                "اجتز الامتحان");
            Add("Solde insuffisant : il te faut {0} DH.",
                "Not enough money: you need {0} DH.",
                "Saldo insuficiente: necesitas {0} DH.",
                "الرصيد غير كاف: تحتاج إلى {0} DH.");
            Add("Formation {0} achetée ! Lis la fiche, puis passe l'examen.",
                "{0} course bought! Read the notes, then take the exam.",
                "¡Curso {0} comprado! Lee la ficha y haz el examen.",
                "تم شراء تكوين {0}! اقرأ الملخص ثم اجتز الامتحان.");
            Add("Fiche de révision : {0}",
                "Study notes: {0}",
                "Ficha de repaso: {0}",
                "ملخص المراجعة: {0}");
            Add("Astuce : les missions déjà faites (et leurs fiches de cours) sont la meilleure révision.",
                "Tip: missions you've already done (and their lesson notes) are the best revision.",
                "Consejo: las misiones ya hechas (y sus fichas) son el mejor repaso.",
                "نصيحة: المهام التي أنجزتها (وملخصاتها) هي أفضل مراجعة.");
            Add("Examen {0} - question {1} / {2}",
                "{0} exam - question {1} / {2}",
                "Examen {0} - pregunta {1} / {2}",
                "امتحان {0} - السؤال {1} / {2}");
            Add("Juste !",
                "Correct!",
                "¡Correcto!",
                "صحيح!");
            Add("Faux.",
                "Wrong.",
                "Incorrecto.",
                "خطأ.");
            Add("Question suivante",
                "Next question",
                "Siguiente pregunta",
                "السؤال التالي");
            Add("Voir le résultat",
                "See the result",
                "Ver el resultado",
                "عرض النتيجة");
            Add("Félicitations : certification {0} obtenue !",
                "Congratulations: {0} certification earned!",
                "Enhorabuena: ¡certificación {0} obtenida!",
                "تهانينا: حصلت على شهادة {0}!");
            Add("Bonjour,\n\nTu as réussi l'examen {0} avec {1}/{2}.\n\nTes nouveaux avantages :\n- paiement des missions +{3} %\n- un client de plus chaque jour\n- réputation +5\n\nAffiche ton diplôme avec fierté !\n\nPatch Room Academy",
                "Hello,\n\nYou passed the {0} exam with {1}/{2}.\n\nYour new perks:\n- mission pay +{3} %\n- one more client every day\n- reputation +5\n\nShow off your diploma!\n\nPatch Room Academy",
                "Hola:\n\nHas aprobado el examen {0} con {1}/{2}.\n\nTus nuevas ventajas:\n- pago de misiones +{3} %\n- un cliente más cada día\n- reputación +5\n\n¡Luce tu diploma con orgullo!\n\nPatch Room Academy",
                "مرحبا،\n\nلقد نجحت في امتحان {0} بنتيجة {1}/{2}.\n\nامتيازاتك الجديدة:\n- أجر المهام +{3} %\n- زبون إضافي كل يوم\n- السمعة +5\n\nافتخر بشهادتك!\n\nأكاديمية Patch Room");
            Add("Bravo ! Certification {0} obtenue ({1}/{2}).",
                "Well done! {0} certification earned ({1}/{2}).",
                "¡Bravo! Certificación {0} obtenida ({1}/{2}).",
                "برافو! حصلت على شهادة {0} ({1}/{2}).");
            Add("RÉUSSI !",
                "PASSED!",
                "¡APROBADO!",
                "نجحت!");
            Add("Pas encore...",
                "Not yet...",
                "Todavía no...",
                "ليس بعد...");
            Add("Score : {0} / {1} (il faut {2})",
                "Score: {0} / {1} (you need {2})",
                "Puntuación: {0} / {1} (hace falta {2})",
                "النتيجة: {0} / {1} (يلزم {2})");
            Add("Tu es certifié {0}. Tes missions paient {1} % de plus, et plus de clients vont t'écrire. Un email de l'Academy t'attend.",
                "You are {0} certified. Your missions pay {1} % more, and more clients will write to you. An email from the Academy is waiting.",
                "Ya tienes la certificación {0}. Tus misiones pagan un {1} % más y te escribirán más clientes. Te espera un correo de la Academy.",
                "أنت الآن حاصل على شهادة {0}. مهامك تدفع {1} % أكثر، وسيراسلك زبائن أكثر. رسالة من الأكاديمية تنتظرك.");
            Add("Relis la fiche de révision et réessaie demain. Tu ne repaies pas la formation.",
                "Read the study notes again and retry tomorrow. You don't pay for the course again.",
                "Relee la ficha y vuelve a intentarlo mañana. No pagas el curso otra vez.",
                "أعد قراءة الملخص وحاول غدا. لن تدفع ثمن التكوين مرة أخرى.");
            Add("Pas de connexion internet",
                "No internet connection",
                "Sin conexión a internet",
                "لا يوجد اتصال بالإنترنت");
            Add("Le Terminal ne peut pas joindre les serveurs des clients. Les nouveaux emails arriveront quand la connexion reviendra.",
                "The Terminal can't reach the clients' servers. New emails will arrive when the connection is back.",
                "El Terminal no puede conectar con los servidores de los clientes. Los nuevos correos llegarán cuando vuelva la conexión.",
                "لا يستطيع الطرفية الوصول إلى خوادم الزبائن. ستصل الرسائل الجديدة عند عودة الاتصال.");
            Add("Partage de connexion du téléphone ({0} DH)",
                "Phone hotspot ({0} DH)",
                "Compartir conexión del móvil ({0} DH)",
                "مشاركة اتصال الهاتف ({0} DH)");
            Add("Connexion partagée depuis ton téléphone : tu peux retravailler.",
                "Connection shared from your phone: you can work again.",
                "Conexión compartida desde tu móvil: puedes volver a trabajar.",
                "تمت مشاركة الاتصال من هاتفك: يمكنك العمل من جديد.");
            Add("Coupure de courant jusqu'à environ {0}",
                "Power cut until about {0}",
                "Corte de luz hasta las {0} aprox.",
                "انقطاع الكهرباء حتى حوالي {0}");
            Add("Pas d'internet jusqu'à environ {0}",
                "No internet until about {0}",
                "Sin internet hasta las {0} aprox.",
                "لا إنترنت حتى حوالي {0}");
            Add("Coupure de courant ! Tout s'éteint. Retour prévu vers {0}. Les clients sont prévenus : heures limites repoussées.",
                "Power cut! Everything goes dark. Expected back around {0}. Clients were told: deadlines pushed back.",
                "¡Corte de luz! Todo se apaga. Vuelve hacia las {0}. Los clientes están avisados: plazos aplazados.",
                "انقطاع الكهرباء! كل شيء انطفأ. العودة متوقعة حوالي {0}. تم إخبار الزبائن: تم تأجيل المواعيد.");
            Add("Électricité",
                "Electricity",
                "Electricidad",
                "الكهرباء");
            Add("Coupure de courant dans ton quartier (travaux). Retour prévu vers {0}.",
                "Power cut in your area (works). Expected back around {0}.",
                "Corte de luz en tu barrio (obras). Vuelve hacia las {0}.",
                "انقطاع الكهرباء في حيك (أشغال). العودة متوقعة حوالي {0}.");
            Add("Plus d'internet ! Le Terminal ne peut plus se connecter aux clients. Retour vers {0} (ou partage de connexion du téléphone : {1} DH).",
                "Internet is down! The Terminal can't reach clients. Back around {0} (or phone hotspot: {1} DH).",
                "¡Sin internet! El Terminal no puede conectar con los clientes. Vuelve hacia las {0} (o compartir conexión del móvil: {1} DH).",
                "انقطع الإنترنت! لا تستطيع الطرفية الاتصال بالزبائن. العودة حوالي {0} (أو مشاركة اتصال الهاتف: {1} DH).");
            Add("Fournisseur internet",
                "Internet provider",
                "Proveedor de internet",
                "مزود الإنترنت");
            Add("Panne sur ta ligne. Rétablissement estimé vers {0}. Nous nous excusons.",
                "Fault on your line. Estimated repair around {0}. We apologise.",
                "Avería en tu línea. Reparación estimada hacia las {0}. Disculpa las molestias.",
                "عطل في خطك. الإصلاح متوقع حوالي {0}. نعتذر.");
            Add("ALERTE : TON PC est attaqué ! Règle-le avant {0}, sinon le pirate pourrait vider ton compte.",
                "ALERT: YOUR PC is under attack! Fix it before {0}, or the hacker could empty your account.",
                "ALERTA: ¡TU PC está siendo atacado! Resuélvelo antes de las {0} o el pirata podría vaciar tu cuenta.",
                "تنبيه: حاسوبك يتعرض لهجوم! أصلحه قبل {0}، وإلا قد يفرغ القرصان حسابك.");
            Add("Antivirus",
                "Antivirus",
                "Antivirus",
                "مضاد الفيروسات");
            Add("Menace détectée sur ton PC ! Ouvre Mail sur le PC. À régler avant {0}.",
                "Threat detected on your PC! Open Mail on the PC. Fix it before {0}.",
                "¡Amenaza detectada en tu PC! Abre Correo en el PC. Resolver antes de las {0}.",
                "تم اكتشاف تهديد في حاسوبك! افتح البريد في الحاسوب. يجب حله قبل {0}.");
            Add("Le courant est revenu. Rallume le PC si tu en as besoin.",
                "Power is back. Turn the PC on again if you need it.",
                "Ha vuelto la luz. Enciende el PC si lo necesitas.",
                "عادت الكهرباء. شغل الحاسوب إذا احتجت إليه.");
            Add("Le courant est rétabli. Merci de votre patience.",
                "Power is restored. Thank you for your patience.",
                "La luz se ha restablecido. Gracias por tu paciencia.",
                "تمت إعادة الكهرباء. شكرا لصبرك.");
            Add("Internet est revenu !",
                "Internet is back!",
                "¡Ha vuelto internet!",
                "عاد الإنترنت!");
            Add("Coupure de courant : rien ne s'allume pour l'instant.",
                "Power cut: nothing turns on for now.",
                "Corte de luz: nada se enciende por ahora.",
                "انقطاع الكهرباء: لا شيء يشتغل حاليا.");
            Add("Coupure de courant : le PC ne peut pas s'allumer.",
                "Power cut: the PC can't turn on.",
                "Corte de luz: el PC no puede encenderse.",
                "انقطاع الكهرباء: لا يمكن تشغيل الحاسوب.");
            Add("Virement frauduleux (PC piraté)",
                "Fraudulent transfer (hacked PC)",
                "Transferencia fraudulenta (PC pirateado)",
                "تحويل احتيالي (حاسوب مخترق)");
            Add("Virement de {0} DH effectué depuis ton compte. Ce n'est pas toi ? Ton PC a été piraté.",
                "A {0} DH transfer was made from your account. Not you? Your PC was hacked.",
                "Se ha hecho una transferencia de {0} DH desde tu cuenta. ¿No has sido tú? Tu PC fue pirateado.",
                "تم تحويل {0} DH من حسابك. لست أنت؟ تم اختراق حاسوبك.");
            Add("Forfait internet mobile (partage de connexion)",
                "Mobile data (hotspot)",
                "Datos móviles (compartir conexión)",
                "باقة إنترنت الهاتف (مشاركة الاتصال)");
            Add("Examen final",
                "Final exam",
                "Examen final",
                "الامتحان النهائي");
            Add("{0}/{1} tâches validées · seuil {2}/{1}",
                "{0}/{1} tasks completed · pass mark {2}/{1}",
                "{0}/{1} tareas completadas · mínimo {2}/{1}",
                "اكتملت {0}/{1} مهام · درجة النجاح {2}/{1}");
            Add("Résultat de l'examen : {0}/{1}",
                "Exam result: {0}/{1}",
                "Resultado del examen: {0}/{1}",
                "نتيجة الامتحان: {0}/{1}");
            Add("Certification obtenue · Terminal disponible",
                "Certified · Terminal available",
                "Certificación obtenida · Terminal disponible",
                "تم الحصول على الشهادة · الطرفية متاحة");
            Add("Tous les modules sont terminés. L'examen est disponible.",
                "All modules complete. You can now take the exam.",
                "Has completado todos los módulos. Ya puedes hacer el examen.",
                "اكتملت جميع الوحدات. يمكنك الآن اجتياز الامتحان.");
            Add("Module {0}/{1}",
                "Module {0}/{1}",
                "Módulo {0}/{1}",
                "الوحدة {0}/{1}");
            Add("Voir les tâches",
                "View tasks",
                "Ver las tareas",
                "عرض المهام");
            Add("Rendre l'examen",
                "Submit exam",
                "Entregar el examen",
                "تسليم الامتحان");
            Add("Aller aux tickets",
                "Go to tickets",
                "Ir a los tickets",
                "الانتقال إلى التذاكر");
            Add("Retenter l'examen",
                "Retry exam",
                "Reintentar el examen",
                "إعادة الامتحان");
            Add("Commencer l'examen",
                "Start exam",
                "Comenzar el examen",
                "بدء الامتحان");
            Add("Revoir le cours",
                "Review lesson",
                "Repasar la lección",
                "مراجعة الدرس");
            Add("Demander un indice",
                "Get a hint",
                "Pedir una pista",
                "طلب تلميح");
            Add("Termine la formation Linux pour ouvrir le Terminal.",
                "Complete Linux training to open the Terminal.",
                "Completa la formación de Linux para abrir el Terminal.",
                "أكمل تكوين لينكس لفتح الطرفية.");
            Add("Formation validée ! Le Terminal est débloqué. Consulte Mail pour ton premier ticket.",
                "Training complete! The Terminal is unlocked. Check Mail for your first ticket.",
                "¡Formación completada! El Terminal está desbloqueado. Consulta el correo para ver tu primer ticket.",
                "اكتمل التكوين! أصبحت الطرفية متاحة. راجع البريد للاطلاع على تذكرتك الأولى.");
            Add("Bonjour et bienvenue !\n\nFormation s'ouvre à ta première connexion au PC. Suis les exercices des six modules dans l'ordre, puis réussis l'examen final.\n\nTu pourras ensuite ouvrir le Terminal et traiter ton premier ticket.\n\nTon chef, M. Chraibi",
                "Hello and welcome!\n\nTraining opens when you first use the PC. Complete the six modules in order, then pass the final exam.\n\nYou can then open the Terminal and handle your first ticket.\n\nYour boss, Mr. Chraibi",
                "¡Hola y bienvenido!\n\nFormación se abre la primera vez que usas el PC. Completa los seis módulos en orden y aprueba el examen final.\n\nDespués podrás abrir el Terminal y atender tu primer ticket.\n\nTu jefe, el Sr. Chraibi",
                "مرحبا وأهلا بك!\n\nيفتح التكوين عند استخدام الحاسوب لأول مرة. أكمل الوحدات الست بالترتيب، ثم اجتز الامتحان النهائي.\n\nبعد ذلك يمكنك فتح الطرفية ومعالجة تذكرتك الأولى.\n\nمديرك، السيد الشرايبي");
            Add("Au PC, ouvre Formation et lis le journal du premier exercice.",
                "On the PC, open Training and read the first exercise's log.",
                "En el PC, abre Formación y lee el registro del primer ejercicio.",
                "افتح التكوين على الحاسوب واقرأ سجل التمرين الأول.");
            Add("Ton premier ticket",
                "Your first ticket",
                "Tu primer ticket",
                "تذكرتك الأولى");
            Add("Bien joué ! Ouvre Mail pour traiter ton premier ticket. Les clients écrivent entre 8 h et 18 h.",
                "Well done! Open Mail to handle your first ticket. Clients write between 8 AM and 6 PM.",
                "¡Bien hecho! Abre el correo para atender tu primer ticket. Los clientes escriben entre las 8 y las 18 h.",
                "أحسنت! افتح البريد لمعالجة تذكرتك الأولى. يراسلك الزبائن بين الثامنة صباحا والسادسة مساء.");
            Add("Certification Linux",
                "Linux certification",
                "Certificación de Linux",
                "شهادة لينكس");
            Add("Bravo ! Examen Linux réussi avec {0}/{1}. Réputation +5.",
                "Well done! You passed the Linux exam with {0}/{1}. Reputation +5.",
                "¡Bravo! Has aprobado el examen de Linux con {0}/{1}. Reputación +5.",
                "أحسنت! نجحت في امتحان لينكس بنتيجة {0}/{1}. السمعة +5.");
            Add("Bonjour et bienvenue !\n\nOuvre Formation sur le bureau du PC et lis le journal du premier exercice. Ensuite, ouvre Mail pour ton premier ticket. Les clients écrivent entre 8 h et 18 h.\n\nTu peux reprendre les six modules quand tu veux. L'examen final te donne une certification.\n\nTon chef, M. Chraibi",
                "Hello and welcome!\n\nOpen Training on the PC desktop and read the first exercise's log. Then open Mail for your first ticket. Clients write between 8 AM and 6 PM.\n\nYou can return to the six modules anytime. The final exam earns you a certification.\n\nYour boss, Mr. Chraibi",
                "¡Hola y bienvenido!\n\nAbre Formación en el escritorio del PC y lee el registro del primer ejercicio. Luego abre el correo para ver tu primer ticket. Los clientes escriben entre las 8 y las 18 h.\n\nPuedes retomar los seis módulos cuando quieras. El examen final te da una certificación.\n\nTu jefe, el Sr. Chraibi",
                "مرحبا وأهلا بك!\n\nافتح التكوين على سطح مكتب الحاسوب واقرأ سجل التمرين الأول. ثم افتح البريد للاطلاع على تذكرتك الأولى. يراسلك الزبائن بين الثامنة صباحا والسادسة مساء.\n\nيمكنك متابعة الوحدات الست في أي وقت. يمنحك الامتحان النهائي شهادة.\n\nمديرك، السيد الشرايبي");
            Add("Formation",
                "Training",
                "Formación",
                "التكوين");
            Add("Formation Linux - les commandes de base",
                "Linux training - the basic commands",
                "Formación Linux - los comandos básicos",
                "تكوين لينكس - الأوامر الأساسية");
            Add("Formation Linux : module {0}/6. Au PC, ouvre l'icône Formation (pas de clients avant l'examen).",
                "Linux training: module {0}/6. On the PC, open the Training icon (no clients before the exam).",
                "Formación Linux: módulo {0}/6. En el PC, abre el icono Formación (no hay clientes antes del examen).",
                "تكوين لينكس: الوحدة {0}/6. في الحاسوب، افتح أيقونة التكوين (لا زبائن قبل الامتحان).");
            Add("Pas encore de client : termine d'abord la FORMATION LINUX (icône Formation, en haut à gauche du bureau).",
                "No clients yet: finish the LINUX TRAINING first (Training icon, top left of the desktop).",
                "Todavía no hay clientes: termina primero la FORMACIÓN LINUX (icono Formación, arriba a la izquierda).",
                "لا زبائن بعد: أكمل أولا تكوين لينكس (أيقونة التكوين، أعلى يسار سطح المكتب).");
            Add("Formation Linux validée ({0}/{1}) : au travail !",
                "Linux training passed ({0}/{1}): get to work!",
                "Formación Linux aprobada ({0}/{1}): ¡a trabajar!",
                "تم اجتياز تكوين لينكس ({0}/{1}): إلى العمل!");
            Add("Bravo !\n\nTu as réussi l'examen Linux avec {0}/{1}. Tu es maintenant prêt pour les vrais clients.\n\n",
                "Well done!\n\nYou passed the Linux exam with {0}/{1}. You are now ready for real clients.\n\n",
                "¡Bravo!\n\nHas aprobado el examen de Linux con {0}/{1}. Ya estás listo para clientes reales.\n\n",
                "برافو!\n\nنجحت في امتحان لينكس بنتيجة {0}/{1}. أنت الآن جاهز للزبائن الحقيقيين.\n\n");
            Add("Les premiers clients vont t'écrire aujourd'hui : surveille ton téléphone et Mail.\n",
                "The first clients will write to you today: keep an eye on your phone and Mail.\n",
                "Los primeros clientes te escribirán hoy: vigila tu teléfono y el Correo.\n",
                "سيراسلك أول الزبائن اليوم: راقب هاتفك والبريد.\n");
            Add("Il est tard : les premiers clients t'écriront demain matin, à partir de 8:00.\n",
                "It's late: the first clients will write tomorrow morning, from 8:00.\n",
                "Es tarde: los primeros clientes te escribirán mañana a partir de las 8:00.\n",
                "الوقت متأخر: سيراسلك أول الزبائن غدا صباحا، ابتداء من 8:00.\n");
            Add("Chaque client explique son problème avec ses mots. À toi de trouver ce qui se passe, dans le Terminal.\n\nRéputation +5.\n\nTon chef, M. Chraibi",
                "Each client explains the problem in their own words. It's up to you to find what's going on, in the Terminal.\n\nReputation +5.\n\nYour boss, Mr. Chraibi",
                "Cada cliente explica su problema con sus palabras. Te toca descubrir qué pasa, en el Terminal.\n\nReputación +5.\n\nTu jefe, el Sr. Chraibi",
                "كل زبون يشرح مشكلته بكلماته. عليك أن تكتشف ما يحدث، في الطرفية.\n\nالسمعة +5.\n\nمديرك، السيد الشرايبي");
            Add("Formation validée ! Les premiers clients arrivent aujourd'hui.",
                "Training passed! The first clients arrive today.",
                "¡Formación aprobada! Los primeros clientes llegan hoy.",
                "تم اجتياز التكوين! أول الزبائن يصلون اليوم.");
            Add("Formation validée ! Les premiers clients arrivent demain à 8:00.",
                "Training passed! The first clients arrive tomorrow at 8:00.",
                "¡Formación aprobada! Los primeros clientes llegan mañana a las 8:00.",
                "تم اجتياز التكوين! أول الزبائن يصلون غدا على 8:00.");
            Add("Avant tout : ta formation Linux",
                "First of all: your Linux training",
                "Antes que nada: tu formación Linux",
                "قبل كل شيء: تكوينك في لينكس");
            Add("Bonjour et bienvenue !\n\nAvant de te confier des clients, tu dois connaître les commandes Linux.\n\nSur le bureau du PC, ouvre l'icône FORMATION (en haut à gauche) :\n- 6 petits modules : se repérer, fichiers, logs, programmes, droits, réseau ;\n- dans chaque module, un cours puis des exercices dans un terminal d'entraînement ;\n- à la fin, un examen pratique : 8 tâches réussies sur 10.\n\nEnsuite seulement, les clients pourront t'écrire. Tu as toute la journée, prends ton temps.\n\nTon chef, M. Chraibi",
                "Hello and welcome!\n\nBefore we give you clients, you need to know the Linux commands.\n\nOn the PC desktop, open the TRAINING icon (top left):\n- 6 short modules: finding your way, files, logs, programs, permissions, network;\n- in each module, a lesson then exercises in a practice terminal;\n- at the end, a practical exam: 8 tasks out of 10.\n\nOnly then can clients write to you. You have all day, take your time.\n\nYour boss, Mr. Chraibi",
                "¡Hola y bienvenido!\n\nAntes de confiarte clientes, debes conocer los comandos de Linux.\n\nEn el escritorio del PC, abre el icono FORMACIÓN (arriba a la izquierda):\n- 6 módulos cortos: orientarse, archivos, logs, programas, permisos, red;\n- en cada módulo, una lección y luego ejercicios en un terminal de práctica;\n- al final, un examen práctico: 8 tareas de 10.\n\nSolo entonces los clientes podrán escribirte. Tienes todo el día, tómate tu tiempo.\n\nTu jefe, el Sr. Chraibi",
                "مرحبا وأهلا بك!\n\nقبل أن نكلفك بزبائن، يجب أن تعرف أوامر لينكس.\n\nفي سطح مكتب الحاسوب، افتح أيقونة التكوين (أعلى اليسار):\n- 6 وحدات قصيرة: التنقل، الملفات، السجلات، البرامج، الصلاحيات، الشبكة؛\n- في كل وحدة، درس ثم تمارين في طرفية تدريب؛\n- في النهاية، امتحان تطبيقي: 8 مهام من 10.\n\nبعد ذلك فقط يمكن للزبائن مراسلتك. لديك اليوم كله، خذ وقتك.\n\nمديرك، السيد الشرايبي");
            Add("Tour d'atelier",
                "Workshop tower",
                "Torre de taller",
                "برج الورشة");
            Add("Lit ergonomique",
                "Ergonomic bed",
                "Cama ergonómica",
                "سرير مريح");
            Add("Box fibre",
                "Fibre box",
                "Router de fibra",
                "صندوق الألياف البصرية");
            Add("VPN",
                "VPN",
                "VPN",
                "VPN");
            Add("Antivirus Pro",
                "Antivirus Pro",
                "Antivirus Pro",
                "مضاد فيروسات برو");
            Add("Sauvegarde cloud",
                "Cloud backup",
                "Copia en la nube",
                "نسخ احتياطي سحابي");
            Add("+5 % paiement missions",
                "+5% mission pay",
                "+5 % pago de misiones",
                "+5% أجر المهام");
            Add("+8 % paiement missions",
                "+8% mission pay",
                "+8 % pago de misiones",
                "+8% أجر المهام");
            Add("+12 % paiement missions",
                "+12% mission pay",
                "+12 % pago de misiones",
                "+12% أجر المهام");
            Add("+10 % paiement missions",
                "+10% mission pay",
                "+10 % pago de misiones",
                "+10% أجر المهام");
            Add("+15 % paiement missions",
                "+15% mission pay",
                "+15 % pago de misiones",
                "+15% أجر المهام");
            Add("+20 % paiement missions",
                "+20% mission pay",
                "+20 % pago de misiones",
                "+20% أجر المهام");
            Add("+22 % paiement missions",
                "+22% mission pay",
                "+22 % pago de misiones",
                "+22% أجر المهام");
            Add("+30 % paiement missions",
                "+30% mission pay",
                "+30 % pago de misiones",
                "+30% أجر المهام");
            Add("Fatigue -20 %",
                "Fatigue -20%",
                "Cansancio -20 %",
                "التعب -20%");
            Add("Fatigue -30 %",
                "Fatigue -30%",
                "Cansancio -30 %",
                "التعب -30%");
            Add("Fatigue -40 %",
                "Fatigue -40%",
                "Cansancio -40 %",
                "التعب -40%");
            Add("Phishing : pertes -50 %, +10 DH par piège",
                "Phishing: losses -50%, +10 DH per trap",
                "Phishing: pérdidas -50 %, +10 DH por trampa",
                "تصيد: الخسائر -50%، +10 DH لكل فخ");
            Add("Phishing : pertes -65 %, +15 DH par piège",
                "Phishing: losses -65%, +15 DH per trap",
                "Phishing: pérdidas -65 %, +15 DH por trampa",
                "تصيد: الخسائر -65%، +15 DH لكل فخ");
            Add("Phishing : pertes -75 %, +20 DH par piège",
                "Phishing: losses -75%, +20 DH per trap",
                "Phishing: pérdidas -75 %, +20 DH por trampa",
                "تصيد: الخسائر -75%، +20 DH لكل فخ");
            Add("+1 rép./mission, +15 DH par bonne réponse",
                "+1 rep./mission, +15 DH per right answer",
                "+1 rep./misión, +15 DH por respuesta correcta",
                "+1 سمعة/مهمة، +15 DH لكل جواب صحيح");
            Add("+2 rép./mission, +20 DH par bonne réponse",
                "+2 rep./mission, +20 DH per right answer",
                "+2 rep./misión, +20 DH por respuesta correcta",
                "+2 سمعة/مهمة، +20 DH لكل جواب صحيح");
            Add("+3 rép./mission, +25 DH par bonne réponse",
                "+3 rep./mission, +25 DH per right answer",
                "+3 rep./misión, +25 DH por respuesta correcta",
                "+3 سمعة/مهمة، +25 DH لكل جواب صحيح");
            Add("Temps normal sur les tickets",
                "Normal time on tickets",
                "Tiempo normal en los tickets",
                "وقت عادي للتذاكر");
            Add("Temps des tickets +10 %",
                "Ticket time +10%",
                "Tiempo de tickets +10 %",
                "وقت التذاكر +10%");
            Add("Temps des tickets +20 %",
                "Ticket time +20%",
                "Tiempo de tickets +20 %",
                "وقت التذاكر +20%");
            Add("Temps des tickets +30 %",
                "Ticket time +30%",
                "Tiempo de tickets +30 %",
                "وقت التذاكر +30%");
            Add("Réveil normal : faim/soif -20 %, sieste +40 %",
                "Normal wake-up: hunger/thirst -20%, nap +40%",
                "Despertar normal: hambre/sed -20 %, siesta +40 %",
                "استيقاظ عادي: جوع/عطش -20%، قيلولة +40%");
            Add("Réveil à 2h : énergie 70 %, faim/soif -15 %, sieste +50 %",
                "2 AM wake-up: energy 70%, hunger/thirst -15%, nap +50%",
                "Despertar a las 2h: energía 70 %, hambre/sed -15 %, siesta +50 %",
                "استيقاظ 2 صباحا: طاقة 70%، جوع/عطش -15%، قيلولة +50%");
            Add("Réveil à 2h : énergie 80 %, faim/soif -10 %, sieste +60 %",
                "2 AM wake-up: energy 80%, hunger/thirst -10%, nap +60%",
                "Despertar a las 2h: energía 80 %, hambre/sed -10 %, siesta +60 %",
                "استيقاظ 2 صباحا: طاقة 80%، جوع/عطش -10%، قيلولة +60%");
            Add("Réveil à 2h : énergie 90 %, faim/soif -5 %, sieste +70 %",
                "2 AM wake-up: energy 90%, hunger/thirst -5%, nap +70%",
                "Despertar a las 2h: energía 90 %, hambre/sed -5 %, siesta +70 %",
                "استيقاظ 2 صباحا: طاقة 90%، جوع/عطش -5%، قيلولة +70%");
            Add("Pannes internet normales",
                "Normal internet outages",
                "Cortes de internet normales",
                "انقطاعات إنترنت عادية");
            Add("Pannes internet : chance -40 %, durée -20 %",
                "Internet outages: chance -40%, duration -20%",
                "Cortes de internet: probabilidad -40 %, duración -20 %",
                "انقطاع الإنترنت: الاحتمال -40%، المدة -20%");
            Add("Pannes internet : chance -60 %, durée -40 %",
                "Internet outages: chance -60%, duration -40%",
                "Cortes de internet: probabilidad -60 %, duración -40 %",
                "انقطاع الإنترنت: الاحتمال -60%، المدة -40%");
            Add("Pannes internet : chance -80 %, durée -60 %",
                "Internet outages: chance -80%, duration -60%",
                "Cortes de internet: probabilidad -80 %, duración -60 %",
                "انقطاع الإنترنت: الاحتمال -80%، المدة -60%");
            Add("Aucune protection",
                "No protection",
                "Sin protección",
                "لا حماية");
            Add("Attaques contre ton PC -50 %",
                "Attacks on your PC -50%",
                "Ataques contra tu PC -50 %",
                "الهجمات على حاسوبك -50%");
            Add("+60 min pour régler une attaque, pertes phishing -25 %",
                "+60 min to fix an attack, phishing losses -25%",
                "+60 min para resolver un ataque, pérdidas phishing -25 %",
                "+60 دقيقة لحل هجوم، خسائر التصيد -25%");
            Add("Aucune sauvegarde",
                "No backup",
                "Sin copia de seguridad",
                "لا نسخ احتياطي");
            Add("Argent volé divisé par 2",
                "Stolen money halved",
                "Dinero robado dividido por 2",
                "المال المسروق مقسوم على 2");
            Add("Outils",
                "Tools",
                "Herramientas",
                "الأدوات");
            Add("Améliorations",
                "Upgrades",
                "Mejoras",
                "التحسينات");
            Add("Niveau {0}/{1}",
                "Level {0}/{1}",
                "Nivel {0}/{1}",
                "المستوى {0}/{1}");
            Add("Bonus actuel : {0}",
                "Current bonus: {0}",
                "Bonus actual: {0}",
                "المكافأة الحالية: {0}");
            Add("Bonus suivant : {0}",
                "Next bonus: {0}",
                "Siguiente bonus: {0}",
                "المكافأة التالية: {0}");
            Add("Améliorer ({0} DH)",
                "Upgrade ({0} DH)",
                "Mejorar ({0} DH)",
                "تحسين ({0} DH)");
            Add("Niveau max",
                "Max level",
                "Nivel máximo",
                "المستوى الأقصى");
            Add("Amélioré : {0} est maintenant niveau {1}. {2}",
                "Upgraded: {0} is now level {1}. {2}",
                "Mejorado: {0} ahora es nivel {1}. {2}",
                "تم التحسين: {0} أصبح المستوى {1}. {2}");
            Add("Amélioration : {0}",
                "Upgrade: {0}",
                "Mejora: {0}",
                "تحسين: {0}");
            Add("Réveil à 9h30, courbaturé (énergie {0} %). Couche-toi plus tôt : les clients n'attendent pas !",
                "You wake up at 9:30, sore (energy {0}%). Go to bed earlier: clients don't wait!",
                "Te despiertas a las 9:30, dolorido (energía {0} %). Acuéstate antes: ¡los clientes no esperan!",
                "استيقظت في 9:30 متألما (الطاقة {0}%). نم مبكرا: الزبائن لا ينتظرون!");
            Add("2 heures de sieste : énergie +{0} %. Attention aux heures limites des tickets !",
                "2-hour nap: energy +{0}%. Watch the ticket deadlines!",
                "2 horas de siesta: energía +{0} %. ¡Cuidado con las horas límite de los tickets!",
                "قيلولة ساعتين: الطاقة +{0}%. انتبه لمواعيد التذاكر النهائية!");
            Add("-{0}% fatigue",
                "-{0}% fatigue",
                "-{0}% de cansancio",
                "-{0}% تعب");
            Add("protection phishing (+{0} DH/piège)",
                "phishing protection (+{0} DH/trap)",
                "protección phishing (+{0} DH/trampa)",
                "حماية من التصيد (+{0} DH/فخ)");
            Add("temps tickets +{0}%",
                "ticket time +{0}%",
                "tiempo de tickets +{0}%",
                "وقت التذاكر +{0}%");
            Add("lit : sieste +{0}%",
                "bed: nap +{0}%",
                "cama: siesta +{0}%",
                "السرير: قيلولة +{0}%");
            Add("pannes internet -{0}%",
                "internet outages -{0}%",
                "cortes de internet -{0}%",
                "انقطاع الإنترنت -{0}%");
            Add("attaques PC -50%",
                "PC attacks -50%",
                "ataques al PC -50 %",
                "هجمات الحاسوب -50%");
            Add("antivirus",
                "antivirus",
                "antivirus",
                "مضاد الفيروسات");
            Add("sauvegarde cloud",
                "cloud backup",
                "copia en la nube",
                "نسخ احتياطي سحابي");
            Add("Non acheté",
                "Not bought",
                "No comprado",
                "غير مشترى");
            Add(MVP0Game.WelcomeBodyFr,
                "Hi and welcome!\n\nYou now work as a cybersecurity analyst, from your own place.\n\nHOW IT WORKS:\n1. Clients send you their problems by email (here, in Mail).\n2. Open the TERMINAL (>_ icon on the desktop) to connect to their server and fix it.\n3. When it's solved, you get paid: check the Bank app.\n4. With your money, buy tools in the PatchStore, or groceries with your phone (T key).\n\nDon't forget to eat, drink, sleep and shower: a tired analyst makes mistakes!\n\nAlso watch out for emails with links: it's up to YOU to spot the traps.\nFor each email with a link: 'Report phishing' (bonus if it's a trap) or 'Open the link'.\n\nFeeling confident? Turn on EXPERT MODE in the pause menu (Esc): no guide, but +30% pay.\n\nYOUR WORK DAY: from 8:00 to 18:00. Clients write at any time (you get an SMS):\nsometimes 3 in the same hour, sometimes nothing for 2 hours. Each ticket has its PAY and its DEADLINE.\nIn Mail, click 'Work on this ticket', then open the Terminal. From 18:00, go to sleep to move to the next day.\nYou start in a small room (rent 1200 DH / month). With the Immo app, you can move to a studio, then an apartment.\nElectricity is paid every month with the rent: turn off the lights (switches near the doors) and the PC when you don't use them.\nYour progress is saved automatically (phone > Settings).\n\nNote: missions and the terminal are in French for now.\n\nThe HR team",
                "¡Hola y bienvenido!\n\nAhora trabajas como analista de ciberseguridad desde tu casa.\n\nCÓMO FUNCIONA:\n1. Los clientes te envían sus problemas por correo (aquí, en Correo).\n2. Abre el TERMINAL (icono >_ del escritorio) para conectarte a su servidor y repararlo.\n3. Cuando está resuelto, cobras: mira la app Banco.\n4. Con tu dinero, compra herramientas en el PatchStore, o comida con tu teléfono (tecla T).\n\nNo olvides comer, beber, dormir y ducharte: ¡un analista cansado comete errores!\n\nCuidado también con los correos con enlaces: TÚ tienes que detectar las trampas.\nPara cada correo con enlace: 'Denunciar phishing' (bonus si es una trampa) o 'Abrir el enlace'.\n\n¿Te sientes cómodo? Activa el MODO EXPERTO en el menú de pausa (Esc): sin guía, pero +30 % de pago.\n\nTU JORNADA LABORAL: de 8:00 a 18:00. Los clientes escriben en cualquier momento (recibes un SMS):\na veces 3 en la misma hora, a veces nada durante 2 horas. Cada ticket tiene su PAGO y su HORA LÍMITE.\nEn Correo, pulsa 'Trabajar en este ticket' y abre el Terminal. Desde las 18:00, ve a dormir para pasar al día siguiente.\nEmpiezas en una pequeña habitación (alquiler 1200 DH / mes). Con la app Immo podrás mudarte a un estudio y luego a un apartamento.\nLa electricidad se paga cada mes con el alquiler: apaga las luces (interruptores junto a las puertas) y el PC cuando no los uses.\nTu progreso se guarda automáticamente (teléfono > Ajustes).\n\nNota: por ahora, las misiones y el terminal están en francés.\n\nEl equipo de RR. HH.",
                "مرحبا بك!\n\nأنت الآن تعمل محللا في الأمن السيبراني من بيتك.\n\nكيف يعمل ذلك:\n1. يرسل لك الزبائن مشاكلهم عبر البريد (هنا، في البريد).\n2. افتح الطرفية (أيقونة <_ على سطح المكتب) لتتصل بخادمهم وتصلحه.\n3. عندما تُحل المشكلة تحصل على أجرك: انظر تطبيق البنك.\n4. بمالك، اشتر أدوات من PatchStore، أو مشتريات بهاتفك (زر T).\n\nلا تنس أن تأكل وتشرب وتنام وتستحم: المحلل المتعب يرتكب الأخطاء!\n\nاحذر أيضا من الرسائل التي فيها روابط: عليك أنت أن تكتشف الفخاخ.\nلكل رسالة فيها رابط: 'الإبلاغ عن تصيد' (مكافأة إن كانت فخا) أو 'افتح الرابط'.\n\nتشعر بالثقة؟ فعّل وضع الخبير في قائمة الإيقاف (Esc): بدون دليل، لكن +30% أجر.\n\nيوم عملك: من 8:00 إلى 18:00. يكتب الزبائن في أي وقت (تصلك رسالة):\nأحيانا 3 في نفس الساعة، وأحيانا لا شيء لمدة ساعتين. لكل تذكرة أجرها وموعدها النهائي.\nفي البريد، اضغط 'اعمل على هذه التذكرة' ثم افتح الطرفية. ابتداء من 18:00، نم لتنتقل إلى اليوم التالي.\nتبدأ في غرفة صغيرة (الإيجار 1200 DH في الشهر). مع تطبيق إيمو يمكنك الانتقال إلى استوديو ثم إلى شقة.\nتُدفع الكهرباء كل شهر مع الإيجار: أطفئ الأضواء (المفاتيح قرب الأبواب) والحاسوب عندما لا تستعملهما.\nيتم حفظ تقدمك تلقائيا (الهاتف > الإعدادات).\n\nملاحظة: المهام والطرفية بالفرنسية حاليا.\n\nفريق الموارد البشرية");
            return d;
        }
    }
}

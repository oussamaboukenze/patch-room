using UnityEngine;

namespace PatchRoom.Life
{
    /// <summary>Quelque chose qui se mange ou se boit (frigo, Market du téléphone).</summary>
    public class FoodItem
    {
        public string id;
        public string name;        // "une bouteille d'eau"
        public string shortName;   // "Eau" (pour les listes)
        public string verb;        // "Boire" ou "Manger"
        public float hunger, thirst, energy;
        public int price;          // en dirhams
        public bool isDrink;
        public Color color;        // couleur principale (icônes, listes)
    }

    /// <summary>Un outil de travail vendu dans le PatchStore (sur le PC).</summary>
    public class StoreItem
    {
        public string id;
        public string name;
        public string description;
        public int price;
        public Color color;
    }

    public static class ItemCatalog
    {
        public static readonly FoodItem[] Foods =
        {
            // Boissons
            new FoodItem { id = "eau", shortName = "Eau 0,5 L", name = "une bouteille d'eau (0,5 L)", verb = "Boire", thirst = 100, price = 5, isDrink = true, color = new Color(0.6f, 0.8f, 1f) },
            new FoodItem { id = "soda", shortName = "Soda cola", name = "une canette de soda", verb = "Boire", thirst = 40, energy = 5, price = 8, isDrink = true, color = new Color(0.75f, 0.1f, 0.1f) },
            new FoodItem { id = "orange", shortName = "Jus d'orange", name = "un jus d'orange", verb = "Boire", thirst = 50, hunger = 8, price = 10, isDrink = true, color = new Color(1f, 0.6f, 0.1f) },
            new FoodItem { id = "pomme_jus", shortName = "Jus de pomme", name = "un jus de pomme", verb = "Boire", thirst = 50, hunger = 8, price = 10, isDrink = true, color = new Color(0.5f, 0.8f, 0.2f) },
            new FoodItem { id = "lben", shortName = "Lben", name = "une bouteille de lben", verb = "Boire", thirst = 45, hunger = 15, price = 7, isDrink = true, color = new Color(0.97f, 0.97f, 0.95f) },
            new FoodItem { id = "the", shortName = "Thé glacé", name = "un thé glacé", verb = "Boire", thirst = 50, energy = 5, price = 9, isDrink = true, color = new Color(0.65f, 0.4f, 0.15f) },
            new FoodItem { id = "energy", shortName = "Boisson énergisante", name = "une boisson énergisante", verb = "Boire", thirst = 25, energy = 30, price = 15, isDrink = true, color = new Color(0.2f, 0.3f, 0.9f) },

            // Nourriture
            new FoodItem { id = "sandwich", shortName = "Sandwich", name = "un sandwich", verb = "Manger", hunger = 35, price = 20, color = new Color(0.9f, 0.75f, 0.45f) },
            new FoodItem { id = "tajine", shortName = "Tajine", name = "un tajine", verb = "Manger", hunger = 50, price = 40, color = new Color(0.75f, 0.35f, 0.15f) },
            new FoodItem { id = "pizza", shortName = "Pizza", name = "une pizza", verb = "Manger", hunger = 60, price = 45, color = new Color(0.95f, 0.9f, 0.8f) },
            new FoodItem { id = "msemen", shortName = "Msemen", name = "un msemen", verb = "Manger", hunger = 20, price = 6, color = new Color(0.85f, 0.65f, 0.3f) },
            new FoodItem { id = "salade", shortName = "Salade", name = "une salade", verb = "Manger", hunger = 30, thirst = 5, price = 25, color = new Color(0.35f, 0.7f, 0.25f) },
            new FoodItem { id = "yaourt", shortName = "Yaourt", name = "un yaourt", verb = "Manger", hunger = 10, thirst = 5, price = 4, color = Color.white },
            new FoodItem { id = "pomme", shortName = "Pomme", name = "une pomme", verb = "Manger", hunger = 15, thirst = 5, price = 3, color = new Color(0.8f, 0.1f, 0.1f) },
        };

        public static readonly StoreItem[] Tools =
        {
            new StoreItem { id = "usb128", name = "Clé USB 128 Go", price = 80, color = new Color(0.1f, 0.3f, 0.8f),
                description = "Scripts de secours hors ligne : +5 % sur les paiements de tickets." },
            new StoreItem { id = "fido2", name = "Clé de sécurité FIDO2", price = 250, color = new Color(0.9f, 0.75f, 0.1f),
                description = "Double authentification physique : pertes phishing -50 % et +10 DH par piège signalé." },
            new StoreItem { id = "livre", name = "Livre : Bases de la cybersécurité", price = 150, color = new Color(0.2f, 0.5f, 0.3f),
                description = "Référence rapide : +1 réputation par mission et +15 DH par bonne réponse au rapport." },
            new StoreItem { id = "casque", name = "Casque anti-bruit", price = 400, color = new Color(0.15f, 0.15f, 0.15f),
                description = "Meilleure concentration : la fatigue (énergie) baisse 20 % moins vite." },
            new StoreItem { id = "rpi5", name = "Raspberry Pi 5", price = 900, color = new Color(0.8f, 0.15f, 0.3f),
                description = "Mini-labo personnel pour tester tes correctifs : +10 % sur les paiements de tickets." },
            new StoreItem { id = "ecran", name = "Second écran", price = 1200, color = new Color(0.05f, 0.05f, 0.06f),
                description = "Logs et terminal côte à côte : +15 % sur les paiements de tickets." },
        };

        public static FoodItem Food(string id)
        {
            foreach (var f in Foods) if (f.id == id) return f;
            return null;
        }
    }
}

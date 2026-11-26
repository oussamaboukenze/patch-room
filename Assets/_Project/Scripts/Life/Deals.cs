using System.Collections.Generic;
using UnityEngine;
using PatchRoom.Core;

namespace PatchRoom.Life
{
    /// <summary>Une promo du supermarché : un pourcentage de réduction, ou "3 pour le prix de 2".</summary>
    public class Deal
    {
        public FoodItem food;
        public int percent;          // ex. 30 = -30 %
        public bool threeForTwo;     // le 3e est offert

        public string Badge => threeForTwo ? Loc.Raw("3 pour 2") : $"-{percent} %";
    }

    /// <summary>
    /// Les promos du jour au supermarché d'en face (pas sur l'appli de livraison).
    /// Elles changent chaque jour : 3 promos en semaine, 4 le week-end. Toujours les mêmes pour un jour donné.
    /// </summary>
    public static class Deals
    {
        static int cachedDay = -1;
        static readonly List<Deal> today = new List<Deal>();

        static int Day => DayCycle.Instance != null ? DayCycle.Instance.Day : 1;

        public static List<Deal> Today
        {
            get
            {
                int d = Day;
                if (d != cachedDay) Build(d);
                return today;
            }
        }

        static void Build(int day)
        {
            cachedDay = day;
            today.Clear();
            var rng = new System.Random(day * 7349 + 11);
            var pool = new List<FoodItem>(ItemCatalog.Foods);
            bool weekend = (day - 1) % 7 >= 5;
            int count = weekend ? 4 : 3;
            int[] percents = { 20, 25, 30, 40, 50 };
            for (int i = 0; i < count && pool.Count > 0; i++)
            {
                var f = pool[rng.Next(pool.Count)];
                pool.Remove(f);
                bool lot = rng.Next(4) == 0 && f.price <= 15;   // "3 pour 2" sur les petits articles
                today.Add(new Deal { food = f, threeForTwo = lot, percent = lot ? 0 : percents[rng.Next(percents.Length)] });
            }
        }

        public static Deal For(FoodItem f)
        {
            foreach (var d in Today) if (d.food == f) return d;
            return null;
        }

        /// <summary>Prix d'un article à l'unité en magasin (avec la réduction en %).</summary>
        public static int UnitPrice(FoodItem f)
        {
            var d = For(f);
            if (d == null || d.threeForTwo) return f.price;
            return Mathf.Max(1, Mathf.RoundToInt(f.price * (100 - d.percent) / 100f));
        }

        /// <summary>Prix de "qty" fois le même article en magasin (gère le "3 pour 2").</summary>
        public static int LineTotal(FoodItem f, int qty)
        {
            if (qty <= 0) return 0;
            var d = For(f);
            if (d != null && d.threeForTwo) return (qty - qty / 3) * f.price;
            return qty * UnitPrice(f);
        }

        /// <summary>Texte court pour le SMS du matin : "Pizza -40 %, Yaourt 3 pour 2".</summary>
        public static string SmsText()
        {
            var parts = new List<string>();
            foreach (var d in Today) parts.Add(Loc.Raw(d.food.shortName) + " " + d.Badge);
            return Loc.R("Promos du jour au supermarché : {0}. Détails dans l'appli Promos.", string.Join(", ", parts));
        }
    }
}

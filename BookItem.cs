using System;

namespace Lab3Uml
{
    public class BookItem
    {
        // Propriétés (différents types de données)
        public string Title { get; set; }
        public string Author { get; set; }
        public int Pages { get; set; }
        public double Price { get; set; }
        public bool IsAvailable { get; private set; }

        // Constructeur
        public BookItem(string title, string author, int pages, double price, bool isAvailable = true)
        {
            Title = title;
            Author = author;
            Pages = pages;
            Price = price;
            IsAvailable = isAvailable;
        }

        // Méthode 1 : modifie l'état de l'objet
        public string CheckoutBook()
        {
            if (!IsAvailable)
            {
                return $"\"{Title}\" est déjà emprunté.";
            }

            IsAvailable = false;
            return $"Emprunt confirmé pour \"{Title}\" ({Author}).";
        }

        // Méthode 2 : calcule et retourne une valeur
        public double CalculateDiscountedPrice(double discountPercent)
        {
            double clamped = Math.Clamp(discountPercent, 0.0, 100.0);
            return Price * (1.0 - clamped / 100.0);
        }
    }
}
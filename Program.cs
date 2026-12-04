using System;

namespace Lab3Uml
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Types de données de base en C#
            string courseName = "Lab 3 - C# & UML";
            int totalBooks = 2;
            double taxRate = 0.13;
            bool isDemoActive = true;

            Console.WriteLine($"Cours : {courseName} | Livres : {totalBooks} | Actif : {isDemoActive}");
            Console.WriteLine("--------------------------------------------------");

            // Création d'objets à partir de la classe BookItem
            BookItem book1 = new BookItem("Clean Code", "Robert C. Martin", 464, 49.99);
            BookItem book2 = new BookItem("The Pragmatic Programmer", "Andrew Hunt", 352, 54.50, false);

            // Appel des méthodes de la classe
            Console.WriteLine(book1.CheckoutBook());
            Console.WriteLine(book2.CheckoutBook());

            double discounted = book1.CalculateDiscountedPrice(15.0);
            double finalPrice = CalculatePriceWithTax(discounted, taxRate);
            Console.WriteLine($"Prix réduit avec taxes : {finalPrice:F2} $");
        }

        // Méthode utilitaire dans Program
        static double CalculatePriceWithTax(double amount, double tax)
        {
            return amount * (1.0 + tax);
        }
    }
}
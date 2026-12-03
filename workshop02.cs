
using System;
using System.Globalization;
namespace ProductCalculatorWorkshop
{
    class Program
    {
        static void Main(string[] args)
        {
            CultureInfo.CurrentCulture =
                CultureInfo.GetCultureInfo("en-US");
            const decimal VatRate = 0.07m;
            const decimal DiscountRate = 0.10m;
            const decimal MinimumDiscount = 1000m;
            Console.Write("Product name: ");
            string? productName = Console.ReadLine();
            Console.Write("Unit price: ");
            string? priceText = Console.ReadLine();
            Console.Write("Quantity: ");
            string? quantityText = Console.ReadLine();
            bool validPrice = decimal.TryParse(
                priceText, out decimal unitPrice);
            bool validQuantity = int.TryParse(
                quantityText, out int quantity);
            if (string.IsNullOrWhiteSpace(productName)
                || !validPrice || !validQuantity
                || unitPrice < 0 || quantity <= 0)
            {
                Console.WriteLine("Invalid input.");
                return;
            }
            decimal total = unitPrice * quantity;
            decimal discount = 0m;
            if (total >= MinimumDiscount)
            {
                discount = total * DiscountRate;
            }
            decimal subtotal = total - discount;
            decimal vat = subtotal * VatRate;
            decimal netAmount = subtotal + vat;
            Console.WriteLine();
            Console.WriteLine("=== Product Summary ===");
            Console.WriteLine($"Product: {productName}");
            Console.WriteLine($"Quantity: {quantity}");
            Console.WriteLine($"Total: {total:N2}");
            Console.WriteLine($"Discount: {discount:N2}");
            Console.WriteLine($"VAT: {vat:N2}");
            Console.WriteLine($"Net amount: {netAmount:N2}");
        }
    }
}


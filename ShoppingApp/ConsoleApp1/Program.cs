using ShopConsoleApp.Calculation.Services;
using ShopConsoleApp.Calculation;
using ShopConsoleApp.Interfaces;
using ShopConsoleApp.Shared.Entities;
using ShopConsoleApp.Shared.Enum;
using System;

namespace ConsoleApp1
{
    class Program
    {
        static void Main()
        {
            IPriceService priceService = new PriceService();
            IShoppingCartCalculator cartCalculator = new ShoppingCartCalculator(priceService);

            try
            {
                var customer = new BusinessCustomer(
                    companyName: "Adam SA",
                    annualRevenue: 12_000_000m);

                var cart = new ShoppingCart();
                cart.Add(ProductType.HighRangeSmartPhone, 1);
                cart.Add(ProductType.MidleRangeSmartPhone, 2);
                cart.Add(ProductType.Laptop, 1);

                var total = cartCalculator.CalculateTotal(customer, cart);

                Console.WriteLine($"Total panier : {total:N2} €");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Une erreur s'est produite");
                Console.WriteLine(ex.Message);
            }
            finally
            {
                Console.ReadKey();
            }
        }
    }
}

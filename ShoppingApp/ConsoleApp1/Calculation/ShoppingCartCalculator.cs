using ShopConsoleApp.Interfaces;
using ShopConsoleApp.Shared.Entities;
using System;

namespace ShopConsoleApp.Calculation
{
    public class ShoppingCartCalculator : IShoppingCartCalculator
    {
        private readonly IPriceService _priceService;

        public ShoppingCartCalculator(IPriceService priceService)
        {
            _priceService = priceService ?? throw new ArgumentNullException(nameof(priceService));
        }

        public decimal CalculateTotal(BaseCustomer customer, ShoppingCart shoppingCart)
        {
            decimal total = 0m;

            foreach (var item in shoppingCart.Items)
            {
                var unitPrice = _priceService.GetUnitPrice(customer, item.Product);
                total += unitPrice * item.Quantity;
            }

            return total;
        }
    }
}

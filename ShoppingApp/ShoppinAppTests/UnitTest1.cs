using ShopConsoleApp.Calculation;
using ShopConsoleApp.Calculation.Services;
using ShopConsoleApp.Interfaces;
using ShopConsoleApp.Shared.Entities;
using ShopConsoleApp.Shared.Enum;
using Xunit;

namespace ShoppinAppTests
{
    public class UnitTest1
    {
        private readonly IShoppingCartCalculator _calculator =
            new ShoppingCartCalculator(new PriceService());

        [Fact]
        public void IndividualCustomer_Total_IsCorrect()
        {
            var customer = new RegularCustomer("Ali", "Ormon");
            var cart = new ShoppingCart();
            cart.Add(ProductType.HighRangeSmartPhone, 1);
            cart.Add(ProductType.Laptop, 1);

            var total = _calculator.CalculateTotal(customer, cart);

            Assert.Equal(2700m, total);
        }

        [Fact]
        public void BusinessCustomer_BigRevenue_UsesBigPrices()
        {
            var customer = new BusinessCustomer("Boby & Co", 15_000_000m);
            var cart = new ShoppingCart();
            cart.Add(ProductType.HighRangeSmartPhone, 2);

            var total = _calculator.CalculateTotal(customer, cart);

            Assert.Equal(2000m, total);
        }
    }
}

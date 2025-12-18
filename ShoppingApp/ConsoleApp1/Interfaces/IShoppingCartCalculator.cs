using ShopConsoleApp.Shared.Entities;

namespace ShopConsoleApp.Interfaces
{
    public interface IShoppingCartCalculator
    {
        decimal CalculateTotal(BaseCustomer customer, ShoppingCart shoppingCart);
    }
}

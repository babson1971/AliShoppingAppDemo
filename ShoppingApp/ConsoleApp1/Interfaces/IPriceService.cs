using ShopConsoleApp.Shared.Entities;
using ShopConsoleApp.Shared.Enum;

namespace ShopConsoleApp.Interfaces
{
    public interface IPriceService
    {
        decimal GetUnitPrice(BaseCustomer customer, ProductType product);
    }
}

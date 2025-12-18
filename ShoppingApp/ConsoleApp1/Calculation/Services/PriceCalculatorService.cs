using ShopConsoleApp.Interfaces;
using ShopConsoleApp.Shared.Entities;
using ShopConsoleApp.Shared.Enum;
using System;

namespace ShopConsoleApp.Calculation.Services
{
    public class PriceService : IPriceService
    {
        public decimal GetUnitPrice(BaseCustomer customer, ProductType product)
        {
            if (customer is RegularCustomer)
            {
                return product switch
                {
                    ProductType.HighRangeSmartPhone => 1500m,
                    ProductType.MidleRangeSmartPhone => 800m,
                    ProductType.Laptop => 1200m,
                    _ => throw new ArgumentOutOfRangeException()
                };
            }

            if (customer is BusinessCustomer business)
            {
                bool bigCompany = business.AnnualRevenue > 10_000_000m;

                if (bigCompany)
                {
                    return product switch
                    {
                        ProductType.HighRangeSmartPhone => 1000m,
                        ProductType.MidleRangeSmartPhone => 550m,
                        ProductType.Laptop => 900m,
                        _ => throw new ArgumentOutOfRangeException()
                    };
                }

                return product switch
                {
                    ProductType.HighRangeSmartPhone => 1150m,
                    ProductType.MidleRangeSmartPhone => 600m,
                    ProductType.Laptop => 1000m,
                    _ => throw new ArgumentOutOfRangeException()
                };
            }

            throw new NotSupportedException("Unknown customer type");
        }
    }
}

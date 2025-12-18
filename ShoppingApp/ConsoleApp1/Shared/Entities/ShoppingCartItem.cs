using ShopConsoleApp.Shared.Enum;
using System;

namespace ShopConsoleApp.Shared.Entities
{
    public class ShoppingCartItem
    {
        public ProductType Product { get; }
        public int Quantity { get; }

        public ShoppingCartItem(ProductType product, int quantity)
        {
            if (quantity <= 0)
                throw new ArgumentException("Quantity must be positive");

            Product = product;
            Quantity = quantity;
        }
    }
}

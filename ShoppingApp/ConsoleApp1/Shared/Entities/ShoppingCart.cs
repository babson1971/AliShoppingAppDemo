using ShopConsoleApp.Shared.Enum;
using System.Collections.Generic;

namespace ShopConsoleApp.Shared.Entities
{
    public class ShoppingCart
    {
        public List<ShoppingCartItem> Items { get; } = new List<ShoppingCartItem>();

        public void Add(ProductType product, int quantity)
        {
            Items.Add(new ShoppingCartItem(product, quantity));
        }
    }
}

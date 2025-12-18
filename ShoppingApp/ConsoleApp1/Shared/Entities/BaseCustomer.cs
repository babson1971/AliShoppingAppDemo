using System;

namespace ShopConsoleApp.Shared.Entities
{
    public abstract class BaseCustomer
    {
        public Guid Id { get; } = Guid.NewGuid();
    }
}

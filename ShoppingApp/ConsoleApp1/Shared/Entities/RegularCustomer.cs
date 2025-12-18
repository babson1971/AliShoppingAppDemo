namespace ShopConsoleApp.Shared.Entities
{
    public class RegularCustomer: BaseCustomer
    {
        public string FirstName { get; }
        public string LastName { get; }

        public RegularCustomer(string firstName, string lastName)
        {
            FirstName = firstName;
            LastName = lastName;
        }
    }
}

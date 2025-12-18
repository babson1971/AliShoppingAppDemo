namespace ShopConsoleApp.Shared.Entities
{
    public class BusinessCustomer : BaseCustomer
    {
        public string CompanyName { get; }
        public decimal AnnualRevenue { get; }

        public BusinessCustomer(string companyName, decimal annualRevenue)
        {
            CompanyName = companyName;
            AnnualRevenue = annualRevenue;
        }
    }
}

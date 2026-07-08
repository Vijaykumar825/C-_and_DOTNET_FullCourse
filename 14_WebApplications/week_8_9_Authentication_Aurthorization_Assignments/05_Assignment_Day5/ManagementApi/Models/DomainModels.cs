namespace ManagementApi.Models
{
    public class Employee
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public decimal BaseSalary { get; set; }
        public decimal Bonus { get; set; }
        public decimal Deductions { get; set; }
    }

    public class BankAccount
    {
        public string AccountId { get; set; } = string.Empty;
        public string CustomerName { get; set; } = string.Empty;
        public decimal Balance { get; set; }
    }

    public class Claim
    {
        public int ClaimId { get; set; }
        public string PolicyNumber { get; set; } = string.Empty;
        public decimal ClaimAmount { get; set; }
    }
}

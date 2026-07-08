using System;
using ManagementApi.Models;

namespace ManagementApi.Services
{
    public class EmployeeService
    {
        public Employee AddEmployee(Employee employee)
        {
            if (employee == null) throw new ArgumentNullException(nameof(employee));
            employee.Id = new Random().Next(1, 1000);
            return employee;
        }

        public decimal CalculateSalary(Employee employee)
        {
            if (employee == null)
            {
                throw new ArgumentNullException(nameof(employee), "Employee cannot be null.");
            }

            if (employee.BaseSalary < 0 || employee.Bonus < 0 || employee.Deductions < 0)
            {
                throw new ArgumentException("Salary components cannot be negative.");
            }

            return employee.BaseSalary + employee.Bonus - employee.Deductions;
        }
    }

    public class BankingService
    {
        public BankAccount AddCustomer(BankAccount account)
        {
            if (account == null) throw new ArgumentNullException(nameof(account));
            if (string.IsNullOrEmpty(account.CustomerName)) throw new ArgumentException("Name required");
            account.AccountId = Guid.NewGuid().ToString();
            return account;
        }

        public bool Withdraw(BankAccount account, decimal amount)
        {
            if (account == null)
            {
                throw new ArgumentNullException(nameof(account), "Account cannot be null.");
            }

            if (amount <= 0)
            {
                throw new ArgumentException("Withdrawal amount must be greater than zero.");
            }

            if (account.Balance < amount)
            {
                throw new InvalidOperationException("Insufficient balance.");
            }

            account.Balance -= amount;
            return true;
        }

        public bool Deposit(BankAccount account, decimal amount)
        {
            if (account == null)
            {
                throw new ArgumentNullException(nameof(account));
            }

            if (amount <= 0)
            {
                throw new ArgumentException("Deposit amount must be greater than zero.");
            }

            account.Balance += amount;
            return true;
        }
    }

    public class InsuranceService
    {
        public decimal CalculatePremium(int age, decimal coverage)
        {
            if (age <= 0 || coverage <= 0) throw new ArgumentException("Invalid age or coverage");
            decimal basePremium = coverage * 0.05m;
            if (age > 50) basePremium *= 1.5m;
            return basePremium;
        }

        public bool ProcessClaim(Claim claim)
        {
            if (claim == null)
            {
                throw new ArgumentNullException(nameof(claim));
            }

            if (claim.ClaimAmount < 0)
            {
                throw new ArgumentException("Claim amount cannot be negative.");
            }

            // Simple business rule
            if (claim.ClaimAmount > 100000)
            {
                throw new InvalidOperationException("Claim amount exceeds maximum allowable limit.");
            }

            return true;
        }
    }

    public class ReportService
    {
        public string GenerateReports(string reportType)
        {
            if (string.IsNullOrEmpty(reportType)) throw new ArgumentException("Report type is required.");
            return $"Generating {reportType} report... Done.";
        }
    }
}

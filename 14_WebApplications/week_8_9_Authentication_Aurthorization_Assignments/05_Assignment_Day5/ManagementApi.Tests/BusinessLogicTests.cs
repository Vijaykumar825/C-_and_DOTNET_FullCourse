using NUnit.Framework;
using ManagementApi.Models;
using ManagementApi.Services;
using System;

namespace ManagementApi.Tests
{
    [TestFixture]
    public class BusinessLogicTests
    {
        private EmployeeService _employeeService;
        private BankingService _bankingService;
        private InsuranceService _insuranceService;

        [SetUp]
        public void Setup()
        {
            _employeeService = new EmployeeService();
            _bankingService = new BankingService();
            _insuranceService = new InsuranceService();
        }

        // 1. Test if salary calculation returns correct value (Valid Input)
        [Test]
        public void CalculateSalary_ValidInputs_ReturnsCorrectSalary()
        {
            // Arrange
            var employee = new Employee
            {
                BaseSalary = 50000,
                Bonus = 5000,
                Deductions = 2000
            };

            // Act
            var result = _employeeService.CalculateSalary(employee);

            // Assert
            Assert.That(result, Is.EqualTo(53000));
        }

        // 2. Test if withdrawal fails when balance is insufficient (Invalid Input / Business Rule)
        [Test]
        public void Withdraw_InsufficientBalance_ThrowsInvalidOperationException()
        {
            // Arrange
            var account = new BankAccount { Balance = 1000 };

            // Act & Assert
            var ex = Assert.Throws<InvalidOperationException>(() => _bankingService.Withdraw(account, 1500));
            Assert.That(ex.Message, Is.EqualTo("Insufficient balance."));
        }

        // 3. Test if claim amount cannot be negative (Invalid Input / Boundary Value)
        [Test]
        public void ProcessClaim_NegativeAmount_ThrowsArgumentException()
        {
            // Arrange
            var claim = new Claim { ClaimAmount = -500 };

            // Act & Assert
            var ex = Assert.Throws<ArgumentException>(() => _insuranceService.ProcessClaim(claim));
            Assert.That(ex.Message, Is.EqualTo("Claim amount cannot be negative."));
        }

        // 4. Test if exception is thrown for null inputs (Exception Handling)
        [Test]
        public void CalculateSalary_NullEmployee_ThrowsArgumentNullException()
        {
            // Act & Assert
            Assert.Throws<ArgumentNullException>(() => _employeeService.CalculateSalary(null));
        }

        [Test]
        public void Withdraw_NullAccount_ThrowsArgumentNullException()
        {
            // Act & Assert
            Assert.Throws<ArgumentNullException>(() => _bankingService.Withdraw(null, 100));
        }

        // Additional Boundary Value Tests
        [Test]
        public void Withdraw_AmountZero_ThrowsArgumentException()
        {
            // Arrange
            var account = new BankAccount { Balance = 1000 };

            // Act & Assert
            Assert.Throws<ArgumentException>(() => _bankingService.Withdraw(account, 0));
        }

        [Test]
        public void CalculateSalary_NegativeSalaryComponents_ThrowsArgumentException()
        {
            // Arrange
            var employee = new Employee
            {
                BaseSalary = -50000,
                Bonus = 0,
                Deductions = 0
            };

            // Act & Assert
            Assert.Throws<ArgumentException>(() => _employeeService.CalculateSalary(employee));
        }
    }
}

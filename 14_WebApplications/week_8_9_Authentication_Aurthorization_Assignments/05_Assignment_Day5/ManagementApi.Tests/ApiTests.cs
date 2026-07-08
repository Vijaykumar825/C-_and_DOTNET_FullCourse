using NUnit.Framework;
using Microsoft.AspNetCore.Mvc.Testing;
using System.Net;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using ManagementApi.Controllers;
using ManagementApi.Models;

namespace ManagementApi.Tests
{
    [TestFixture]
    public class ApiTests
    {
        private WebApplicationFactory<Program> _factory;
        private HttpClient _client;

        [OneTimeSetUp]
        public void OneTimeSetUp()
        {
            _factory = new WebApplicationFactory<Program>();
            _client = _factory.CreateClient();
        }

        [OneTimeTearDown]
        public void OneTimeTearDown()
        {
            _client.Dispose();
            _factory.Dispose();
        }

        [Test]
        public async Task Withdraw_ValidRequest_ReturnsOk()
        {
            // Arrange
            var request = new WithdrawalRequest
            {
                Account = new BankAccount { AccountId = "ACC-001", Balance = 5000 },
                Amount = 1000
            };

            // Act
            var response = await _client.PostAsJsonAsync("/api/banking/withdraw", request);

            // Assert
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            
            var updatedAccount = await response.Content.ReadFromJsonAsync<BankAccount>();
            Assert.That(updatedAccount, Is.Not.Null);
            Assert.That(updatedAccount.Balance, Is.EqualTo(4000));
        }

        [Test]
        public async Task Withdraw_InsufficientBalance_ReturnsBadRequest()
        {
            // Arrange
            var request = new WithdrawalRequest
            {
                Account = new BankAccount { AccountId = "ACC-002", Balance = 500 },
                Amount = 1000
            };

            // Act
            var response = await _client.PostAsJsonAsync("/api/banking/withdraw", request);

            // Assert
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
            var errorMessage = await response.Content.ReadAsStringAsync();
            Assert.That(errorMessage, Is.EqualTo("Insufficient balance."));
        }

        [Test]
        public async Task Withdraw_NegativeAmount_ReturnsBadRequest()
        {
            // Arrange
            var request = new WithdrawalRequest
            {
                Account = new BankAccount { AccountId = "ACC-003", Balance = 500 },
                Amount = -100
            };

            // Act
            var response = await _client.PostAsJsonAsync("/api/banking/withdraw", request);

            // Assert
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
        }
    }
}

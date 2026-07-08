using Microsoft.AspNetCore.Mvc;
using ManagementApi.Models;
using ManagementApi.Services;

namespace ManagementApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BankingController : ControllerBase
    {
        private readonly BankingService _bankingService;

        public BankingController(BankingService bankingService)
        {
            _bankingService = bankingService;
        }

        [HttpPost("withdraw")]
        public IActionResult Withdraw([FromBody] WithdrawalRequest request)
        {
            if (request == null || request.Account == null)
            {
                return BadRequest("Invalid request.");
            }

            try
            {
                _bankingService.Withdraw(request.Account, request.Amount);
                return Ok(request.Account);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception)
            {
                return StatusCode(500, "An error occurred.");
            }
        }
    }

    public class WithdrawalRequest
    {
        public BankAccount Account { get; set; } = new BankAccount();
        public decimal Amount { get; set; }
    }
}

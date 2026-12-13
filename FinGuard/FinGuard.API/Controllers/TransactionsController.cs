using FinGuard.API.Models;
using FinGuard.Core.Entities;
using Microsoft.AspNetCore.Mvc;

namespace FinGuard.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TransactionsController : ControllerBase
    {
        [HttpGet("health")]
        public IActionResult Health()
        {
            return Ok("FinGuard transactions API is running");
        }

        [HttpPost]
        public IActionResult CreateTransaction([FromBody] CreateTransactionRequest request)
        {
            try
            {
                var transaction = new Transaction(
                    request.AccountNumber,
                    request.Amount,
                    request.Currency,
                    request.TransactionType,
                    request.Country
                    );

                return CreatedAtAction(
                    nameof(Health),
                    new { id = transaction.TransactionId },
                    transaction);
            }
            catch(Exception ex)
            {
                return BadRequest(new {message = ex.Message});
            }
        }
    }
}

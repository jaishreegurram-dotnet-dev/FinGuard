using FinGuard.API.Models;
using FinGuard.Core.Entities;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Concurrent;

namespace FinGuard.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TransactionsController : ControllerBase
    {
        private static readonly ConcurrentDictionary<Guid, Transaction> Transactions = new();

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

        [HttpGet("id:guid")]
        public IActionResult GetTransactionById(Guid id)
        {
            if (!Transactions.TryGetValue(id, out var transaction))
            {
                return NotFound(new
                {
                    message = "Transaction not found"
                });
            }

            return Ok(transaction);
        }
    }
}

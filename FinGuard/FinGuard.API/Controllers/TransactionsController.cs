
using FinGuard.API.Models;
using FinGuard.Application.Services;
using FinGuard.Core.Entities;
using FinGuard.Infra.Persistence;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FinGuard.Core.Models;
using System.Text.Json;
using FluentValidation;

namespace FinGuard.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TransactionsController : ControllerBase
    {
        private readonly FinGuardDbContext _context;
        private readonly TransactionRiskScoringService _riskScoringService;

        private readonly IValidator<CreateTransactionRequest> _validator;

        public TransactionsController(
            FinGuardDbContext context,
            TransactionRiskScoringService riskScoringService,
            IValidator<CreateTransactionRequest> validator)
        {
            _context = context;
            _riskScoringService = riskScoringService;
            _validator = validator;
        }

        [HttpGet("health")]
        public IActionResult Health()
        {
            return Ok("FinGuard transactions API is running");
        }

        [HttpPost]
        public async Task<IActionResult> CreateTransaction(
            [FromBody] CreateTransactionRequest request)
        {
            var validationResult = await _validator.ValidateAsync(request);

            if(!validationResult.IsValid)
            {
                return BadRequest(new
                {
                    Errors = validationResult.Errors.Select(e => e.ErrorMessage)
                });
            }

            try
            {
                var transaction = new Transaction(
                    request.AccountNumber,
                    request.Amount,
                    request.Currency,
                    request.TransactionType,
                    request.Country
                );

                // Calculate transaction risk
                var riskAssessment = _riskScoringService.Assess(transaction);

                // Save transaction
                var riskAssessmentRecord = new RiskAssessmentRecord
                {
                    TransactionID = riskAssessment.TransactionID,
                    RiskScore = riskAssessment.RiskScore,
                    RiskLevel = riskAssessment.RiskLevel,
                    RiskReasons = JsonSerializer.Serialize(riskAssessment.RiskReasons),
                    AssessedAt = DateTime.UtcNow
                };

                _context.Transactions.Add(transaction);
                _context.RiskAssessments.Add(riskAssessmentRecord);

                await _context.SaveChangesAsync();

                // Return transaction and risk assessment
                return CreatedAtAction(
                    nameof(GetTransactionById),
                    new { id = transaction.TransactionId },
                    new
                    {
                        Transaction = transaction,
                        RiskAssessment = riskAssessment
                    }
                );
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetTransactionById(Guid id)
        {
            var transaction = await _context.Transactions
                .FirstOrDefaultAsync(t => t.TransactionId == id);

            if (transaction == null)
            {
                return NotFound(new
                {
                    message = "Transaction not found"
                });
            }

            return Ok(transaction);
        }


        [HttpGet("{id:guid}/risk")]
        public async Task<IActionResult> GetRiskAssessment(Guid id)
        {
            var assessment = await _context.RiskAssessments
                .FirstOrDefaultAsync(r => r.TransactionID == id);

            if (assessment == null)
            {
                return NotFound(new
                {
                    message = "Risk assessment not found for this transaction"
                });
            }

            return Ok(new
            {
                TransactionID = assessment.TransactionID,
                RiskScore = assessment.RiskScore,
                RiskLevel = assessment.RiskLevel,
                RiskReasons = JsonSerializer.Deserialize<List<string>>(
                    assessment.RiskReasons) ?? new List<string>(),
                AssessedAt = assessment.AssessedAt
            });
        }

    }
}

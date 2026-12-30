
using FinGuard.API.Controllers;
using FinGuard.Core.Entities;
using FinGuard.Core.Enums;
using FinGuard.Infra.Persistence;
using Microsoft.EntityFrameworkCore;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using FluentValidation;
using FinGuard.API.Models;
using FinGuard.API.Validators;
using Microsoft.Extensions.Logging.Abstractions;

namespace FinGuard.UnitTests.Controllers
{
    [TestFixture]
    public class TransactionsControllerTests
    {
        private FinGuardDbContext _context = null!;
        private NullLogger<TransactionsController> _logger = null!;

        [SetUp]
        public void Setup()
        {
            var options = new DbContextOptionsBuilder<FinGuardDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            _context = new FinGuardDbContext(options);

            _logger = NullLogger<TransactionsController>.Instance;
        }

        [TearDown]
        public void TearDown()
        {
            _context.Dispose();
        }

        [Test]
        public async Task GetRiskAssessment_WhenAssessmentExists_ReturnsOk()
        {
            var transactionId = Guid.NewGuid();

            var transaction = new Transaction(
                "ACC10001",
                20000m,
                "EUR",
                "International Transfer",
                "Germany");

            var assessment = new RiskAssessmentRecord
            {
                TransactionID = transactionId,
                RiskScore = 70,
                RiskLevel = RiskLevel.High,
                RiskReasons = "[\"High transaction amount\",\"International transfer\"]",
                AssessedAt = DateTime.UtcNow,
                Transaction = transaction
            };

            transaction.TransactionId = transactionId;

            _context.Transactions.Add(transaction);
            _context.RiskAssessments.Add(assessment);
            await _context.SaveChangesAsync();

            var validator = new CreateTransactionRequestValidator();
            var controller = new TransactionsController(
                _context,
                new FinGuard.Application.Services.TransactionRiskScoringService(),
                validator,
                _logger);

            var result = await controller.GetRiskAssessment(transactionId);

            Assert.That(result, Is.InstanceOf<Microsoft.AspNetCore.Mvc.OkObjectResult>());
        }


        [Test]
        public async Task GetRiskAssessment_WhenAssessmentDoesNotExist_ReturnsNotFound()
        {
            var validator = new CreateTransactionRequestValidator();
            var controller = new TransactionsController(
                _context,
                new FinGuard.Application.Services.TransactionRiskScoringService(),
                validator,
                _logger);

            var result = await controller.GetRiskAssessment(Guid.NewGuid());

            Assert.That(
                result,
                Is.InstanceOf<Microsoft.AspNetCore.Mvc.NotFoundObjectResult>());
        }

    }
}

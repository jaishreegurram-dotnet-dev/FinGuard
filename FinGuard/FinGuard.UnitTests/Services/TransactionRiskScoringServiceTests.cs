using FinGuard.Application.Services;
using FinGuard.Core.Entities;
using FinGuard.Core.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace FinGuard.UnitTests.Services
{
    [TestFixture]
    public class TransactionRiskScoringServiceTests
    {
        private TransactionRiskScoringService _service = null!;

        [SetUp]
        public void Setup()
        {
            _service = new TransactionRiskScoringService();
        }

        [Test]
        public void Assess_LowValueTransaction_ShouldReturnLowRisk()
        {
            var transaction = new Transaction("ACC001", 100m, "EUR", "Transfer", "Germany");
            
            var result = _service.Assess(transaction);

            Assert.That(result.RiskScore, Is.EqualTo(0));
            Assert.That(result.RiskLevel, Is.EqualTo(RiskLevel.Low));
        }

        [Test]
        public void Assess_HighValueTransaction_ShouldReturnMediumRisk()
        {
            var transaction = new Transaction("ACC002", 8000m, "EUR", "Transfer", "Germany");

            var result = _service.Assess(transaction);

            Assert.That(result.RiskScore, Is.EqualTo(25));
            Assert.That(result.RiskLevel, Is.EqualTo(RiskLevel.Low)); 
        }

        [Test]
public void Assess_HighValueInternationalTransfer_ShouldReturnHighRisk()
{
    var transaction = new Transaction(
        "ACC003",
        20000m,
        "EUR",
        "International Transfer",
        "Germany");

    var result = _service.Assess(transaction);

    Assert.That(result.RiskScore, Is.EqualTo(70));
    Assert.That(result.RiskLevel, Is.EqualTo(RiskLevel.High));
    Assert.That(result.RiskReasons.Count, Is.EqualTo(2));
}

[Test]
public void Assess_LowValueInternationalTransfer_ShouldReturnLowRisk()
{
    var transaction = new Transaction(
        "ACC004",
        1000m,
        "EUR",
        "International Transfer",
        "Germany");

    var result = _service.Assess(transaction);

    Assert.That(result.RiskScore, Is.EqualTo(30));
    Assert.That(result.RiskLevel, Is.EqualTo(RiskLevel.Low));
}

    }
}

using System;
using FinGuard.API.Validators;
using NUnit.Framework;
using FinGuard.API.Models;
using System.Linq;

namespace FinGuard.UnitTests.Validators;

[TestFixture]
public class CreateTransactionRequestValidatorTests
{
    private CreateTransactionRequestValidator _validator = null!;

    [SetUp]
    public void SetUp()
    {
        _validator = new CreateTransactionRequestValidator();
    }

    [Test]
    public void Validate_WhenAccountNumberIsEmpty_ReturnsValidationError()
    {
        var request = new CreateTransactionRequest
        {
            AccountNumber = "",
            Amount = 100,
            Currency = "EUR",
            TransactionType = "Transfer",
            Country = "Germany"
        };

        var result = _validator.Validate(request);

        Assert.That(result.IsValid, Is.False);
        Assert.That(
            result.Errors.Any(e => e.PropertyName == "AccountNumber"),
            Is.True);
    }

    [Test]
    public void Validate_WhenAmountIsZero_ReturnsValidationError()
    {
        var request = new CreateTransactionRequest
        {
            AccountNumber = "ACC10001",
            Amount = 0,
            Currency = "EUR",
            TransactionType = "Transfer",
            Country = "Germany"
        };

        var result = _validator.Validate(request);

        Assert.That(result.IsValid, Is.False);
        Assert.That(
            result.Errors.Any(e => e.PropertyName == "Amount"),
            Is.True);
    }

    [Test]
    public void Validate_WhenAmountIsNegative_ReturnsValidationError()
    {
        var request = new CreateTransactionRequest
        {
            AccountNumber = "ACC10001",
            Amount = -100,
            Currency = "EUR",
            TransactionType = "Transfer",
            Country = "Germany"
        };

        var result = _validator.Validate(request);

        Assert.That(result.IsValid, Is.False);
        Assert.That(
            result.Errors.Any(e => e.PropertyName == "Amount"),
            Is.True);
    }

    [Test]
    public void Validate_WhenCurrencyIsInvalid_ReturnsValidationError()
    {
        var request = new CreateTransactionRequest
    {
        AccountNumber = "ACC10001",
        Amount = 100,
        Currency = "EU",
        TransactionType = "Transfer",
        Country = "Germany"
    };

    var result = _validator.Validate(request);

    Assert.That(result.IsValid, Is.False);
    Assert.That(
        result.Errors.Any(e => e.PropertyName == "Currency"),
        Is.True);
    }

    [Test]
    public void Validate_WhenTransactionTypeIsInvalid_ReturnsValidationError()
    {
        var request = new CreateTransactionRequest
        {
            AccountNumber = "ACC10001",
            Amount = 100,
            Currency = "EUR",
            TransactionType = "",
            Country = "Germany"
        };  

        var result = _validator.Validate(request);

        Assert.That(result.IsValid, Is.False);
        Assert.That(
            result.Errors.Any(e => e.PropertyName == "TransactionType"),
            Is.True);
    }

    [Test]
    public void Validate_WhenCountryIsInvalid_ReturnsValidationError()
    {
        var request = new CreateTransactionRequest
        {
            AccountNumber = "ACC10001",
            Amount = 100,
            Currency = "EUR",
            TransactionType = "Transfer",
            Country = ""
        };

        var result = _validator.Validate(request);

        Assert.That(result.IsValid, Is.False);
        Assert.That(
            result.Errors.Any(e => e.PropertyName == "Country"),
            Is.True);
    }

    [Test]
    public void Validate_WhenRequestIsValid_ReturnsValidResult()
    {
        var request = new CreateTransactionRequest
        {
            AccountNumber = "ACC10001",
            Amount = 100,
            Currency = "EUR",
            TransactionType = "Transfer",
            Country = "Germany"
        };

        var result = _validator.Validate(request);

        Assert.That(result.IsValid, Is.True);
    }
}


using System;
using FinGuard.Core.Entities;
using NUnit.Framework;

namespace FinGuard.UnitTests.Entities
{
    [TestFixture]
    public class TransactionTest
    {
        [Test]
        public void TransactionWithValidDetails()
        {
            var accountNumber = "ACC01";
            var transactionId = new Guid();
            var amount = 15400m;
            var currency = "EUR";
            var transactionType = "Transfer";
            var country = "Germany";

            var transaction = new Transaction(
                accountNumber, amount, currency, transactionType, country);

            Assert.That(transaction.AccountNumber, Is.EqualTo(accountNumber));
            Assert.That(transaction.Amount, Is.EqualTo(amount));
            Assert.That(transaction.Currency, Is.EqualTo(currency));
            Assert.That(transaction.TransactionType, Is.EqualTo(transactionType));
            Assert.That(transaction.Country, Is.EqualTo(country));
            Assert.That(transaction.Status, Is.EqualTo("Pending"));
            Assert.That(transaction.TransactionId, Is.Not.EqualTo(Guid.Empty));
        }

        [Test]
        public void TransactionWithNegativeValue()
        {
            Assert.Throws<ArgumentException>(() =>
                new Transaction(
                    "ACC10001",
                    -500m,
                    "EUR",
                    "Transfer",
                    "Germany"));
        }

        [Test]
        public void TransactionWithAccountNumber()
        {
            Assert.Throws<ArgumentNullException>(() =>
                new Transaction(
                    "",
                    15400m,
                    "EUR",
                    "Transfer",
                    "Germany"));
        }
    }
}

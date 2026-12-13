namespace FinGuard.API.Models
{
    public class CreateTransactionRequest
    {
        public string AccountNumber { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public string Currency { get; set; } = "EUR";
        public string TransactionType { get; set; } = string.Empty;
        public string Country { get; set; } = string.Empty;
    }
}

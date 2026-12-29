
using FinGuard.Core.Enums;

namespace FinGuard.Core.Entities
{
    public class RiskAssessmentRecord
    {
        public Guid TransactionID { get; set; }

        public int RiskScore { get; set; }

        public RiskLevel RiskLevel { get; set; }

        public string RiskReasons { get; set; } = "[]";

        public DateTime AssessedAt { get; set; } = DateTime.UtcNow;

        public Transaction Transaction { get; set; } = null!;
    }
}

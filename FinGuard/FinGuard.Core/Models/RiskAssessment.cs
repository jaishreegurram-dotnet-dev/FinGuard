using FinGuard.Core.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace FinGuard.Core.Models
{
    public class RiskAssessment
    {
        /* Transaction id, Risk Score, Risk Level, Risk Reasons*/

        public Guid TransactionID { get; set; }
        public int RiskScore { get; set; }
        public RiskLevel RiskLevel { get; set; }
        public List<string> RiskReasons { get; set; } = new();
    }
}

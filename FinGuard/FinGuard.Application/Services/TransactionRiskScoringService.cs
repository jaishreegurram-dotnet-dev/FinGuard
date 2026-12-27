using FinGuard.Core.Entities;
using FinGuard.Core.Enums;
using FinGuard.Core.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace FinGuard.Application.Services
{
    public class TransactionRiskScoringService
    {
        public RiskAssessment Assess(Transaction transaction)
        {
            int score = 0;
            var reasons = new List<string>();

            //Rule 1
            if(transaction.Amount >10000m)
            {
                score += 40;
                reasons.Add("Transaction Amount exceeds EUR 10,000");
            }
            //Rule 2
            else if(transaction.Amount>5000m)
            {
                score += 25;
                reasons.Add("Transaction Amount exceeds EUR 5,000");
            }

            if (string.Equals(transaction.TransactionType, "International Transfer", StringComparison.OrdinalIgnoreCase))
            {
                score += 30;
                reasons.Add("Transfer type is International Transfer");
            }

            score = Math.Min(score, 100);

            //Determine Risk Classification
            var riskLevel = score switch
            {
                >= 70 => RiskLevel.High,
                >= 40 => RiskLevel.Medium,
                _ => RiskLevel.Low
            };

            return new RiskAssessment
            {
                TransactionID = transaction.TransactionId,
                RiskLevel = riskLevel,
                RiskScore = score,
                RiskReasons = reasons
            };
        }
    }
}

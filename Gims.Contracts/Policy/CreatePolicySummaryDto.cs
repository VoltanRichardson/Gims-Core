namespace Gims.Contracts.Policy
{

    public class PolicySummaryDto
    {
        public Guid PolicyId { get; set; }

        // Identity (comes from Header mostly)
        public string PolicyNumber { get; set; } = "";
        public string CustomerName { get; set; } = "";

        // Status
        public string Status { get; set; } = "Active";
        public DateTime EffectiveDate { get; set; }
        public DateTime ExpiryDate { get; set; }

        // Financial
        public decimal GrossPremium { get; set; }
        public decimal CededPremium { get; set; }
        public decimal NetPremium => GrossPremium - CededPremium;

        // Risk
        public int RiskCount { get; set; }
        public decimal TotalRiskValue { get; set; }
        public string MainRiskType { get; set; } = "";

        // Billing
        public decimal CurrentBalance { get; set; }
        public DateTime? LastPaymentDate { get; set; }
        public DateTime? NextDueDate { get; set; }

        // Endorsements
        public int EndorsementCount { get; set; }
        public string LatestEndorsement { get; set; } = "";
        public string LatestEndorsementStatus { get; set; } = "";
    }
}
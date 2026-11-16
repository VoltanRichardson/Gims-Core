namespace Gims.Contracts.Policy
{

    public class PolicySummaryDto
    {
        public Guid PolicyId { get; set; }

        // Identity (comes from Header mostly)
        public string PolicyNumber { get; set; } = "";
        public string CustomerName { get; set; } = "";
        public string PolicyHolderName { get; set; } = "";
        public string ContactName { get; set; } = "";
        public string ContactEmail { get; set; } = "";
        public string ContactPhone { get; set; } = "";
        
        // Product
        public string ProductLine { get; set; } = "";
        public string PolicyClass { get; set; } = "";
        public string PolicyType { get; set; } = "";
        public string Term { get; set; } = "";
        
        // Versioning
        public int CurrentVersion { get; set; }
        public int VersionCount { get; set; }
        
        // Status
        public string Status { get; set; } = "Active";
        public DateTime? EffectiveDate { get; set; }
        public DateTime? ExpiryDate { get; set; }

        // Financial
        public decimal GrossPremium { get; set; }
        public decimal CededPremium { get; set; }
        public decimal NetPremium => GrossPremium - CededPremium;

        //Coverage
        public bool HasCoverage { get; set; }

        // Risk
        public int RiskCount { get; set; }
        public decimal TotalRiskValue { get; set; }
        public string MainRiskType { get; set; } = "";

        // Billing
        public decimal CurrentBalance { get; set; }
        public DateTime? LastPaymentDate { get; set; }
        public DateTime? NextDueDate { get; set; }

        // Endorsements
        public Guid? LatestEndorsementId { get; set; }
        public int EndorsementCount { get; set; }
        public string LatestEndorsement { get; set; } = "";
        public string LatestEndorsementStatus { get; set; } = "";
    }
}
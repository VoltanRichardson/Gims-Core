namespace Gims.Contracts.Policy;

public class CreatePolicyRequest
{
    public string PolicyNumber { get; set; } = string.Empty;

    public string CustomerName { get; set; } = string.Empty;

    public string ProductCode { get; set; } = string.Empty;

    public string TermType { get; set; } = "FixedTerm";

    public PolicyHolderDto PolicyHolder { get; set; } = default!;
    public List<PolicyRiskDto> Risks { get; set; } = new();

    public class PolicyHolderDto
    {
        public string Type { get; set; } = "Individual";

        // Individual
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public DateTime? DateOfBirth { get; set; }

        // Organization
        public string? Name { get; set; }
        public string? TradeName { get; set; }

        // Contact Info
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;

        // Contact Address
        public string AddressLine1 { get; set; } = string.Empty;
        public string? AddressLine2 { get; set; }
        public string City { get; set; } = string.Empty;
        public string Parish { get; set; } = string.Empty;
        public string Country { get; set; } = string.Empty;
    }

}
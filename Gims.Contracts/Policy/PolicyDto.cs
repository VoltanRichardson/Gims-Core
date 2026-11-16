namespace Gims.Contracts.Policy;

public class PolicyDto
{
    public Guid Id { get; set; }
    public string PolicyNumber { get; set; } = string.Empty;
    public string CustomerName { get; set; } = string.Empty;

    public DateTime EffectiveDate { get; set; }
    public DateTime ExpiryDate { get; set; }

    public string Status { get; set; } = "Draft";
}
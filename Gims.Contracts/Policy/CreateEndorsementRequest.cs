namespace Gims.Contracts.Policy;

public class CreateEndorsementRequest
{
    public string Category { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
    public DateTime EffectiveDate { get; set; }
    public string Reason { get; set; } = string.Empty;
    public List<RiskInputDto> Risks { get; set; } = new();
}
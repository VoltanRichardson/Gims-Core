namespace Gims.Core.Policy.Entities.Risk;

public sealed class PolicyRisk
{
    public Guid Id { get; } = Guid.NewGuid();

    public string Description { get; private set; }

    public decimal SumInsured { get; private set; }

    public PolicyRisk(string description, decimal sumInsured)
    {
        Description = description ?? throw new ArgumentNullException(nameof(description));
        SumInsured = sumInsured;
    }
}
namespace Gims.Core.Policy.Entities.Risk;

public sealed class RiskItem
{
    public Guid Id { get; private set; } = Guid.NewGuid();
    public Guid PolicyVersionId { get; private set; }

    public string Description { get; private set; }
    public decimal SumInsured { get; private set; }

    private RiskItem() { } // EF

    public RiskItem(string description, decimal sumInsured)
    {
        if (string.IsNullOrWhiteSpace(description))
            throw new ArgumentException("Description is required.", nameof(description));
        if (sumInsured < 0)
            throw new ArgumentOutOfRangeException(nameof(sumInsured));

        Description = description;
        SumInsured = sumInsured;
    }

    public void Update(string description, decimal sumInsured)
    {
        if (string.IsNullOrWhiteSpace(description))
            throw new ArgumentException("Description is required.", nameof(description));
        if (sumInsured < 0)
            throw new ArgumentOutOfRangeException(nameof(sumInsured));

        Description = description;
        SumInsured = sumInsured;
    }
}

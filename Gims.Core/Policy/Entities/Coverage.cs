namespace Gims.Core.Policy.Entities;

public sealed class Coverage
{
    public Guid Id { get; private set; } = Guid.NewGuid();

    public Guid CoverageTypeId { get; private set; }

    public string Name { get; private set; }

    public decimal SumInsured { get; private set; }

    public decimal Premium { get; private set; }

    private Coverage() { } // EF

    public Coverage(
        Guid coverageTypeId,
        string name,
        decimal sumInsured,
        decimal premium)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Coverage name is required.", nameof(name));

        if (sumInsured < 0)
            throw new ArgumentOutOfRangeException(nameof(sumInsured));

        if (premium < 0)
            throw new ArgumentOutOfRangeException(nameof(premium));

        CoverageTypeId = coverageTypeId;
        Name = name;
        SumInsured = sumInsured;
        Premium = premium;
    }
}
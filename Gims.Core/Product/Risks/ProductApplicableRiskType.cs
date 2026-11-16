namespace Gims.Core.Product.Risks;

public sealed class ProductApplicableRiskType
{
    private ProductApplicableRiskType()
    {
    }

    public Guid Id { get; private set; }

    /// <summary>
    /// Reference to the Risk Type Catalog.
    /// </summary>
    public Guid RiskTypeId { get; private set; }

    public bool IsMandatory { get; private set; }

    public static ProductApplicableRiskType Create(
        Guid riskTypeId,
        bool isMandatory = false)
    {
        if (riskTypeId == Guid.Empty)
            throw new ArgumentException("RiskTypeId is required.");

        return new ProductApplicableRiskType
        {
            Id = Guid.NewGuid(),
            RiskTypeId = riskTypeId,
            IsMandatory = isMandatory
        };
    }

    public void MakeMandatory()
    {
        IsMandatory = true;
    }

    public void MakeOptional()
    {
        IsMandatory = false;
    }
}
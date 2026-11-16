using Gims.Core.Product.Clauses;
using Gims.Core.Product.Enums;
using Gims.Core.Product.Questions;
using Gims.Core.Product.Risks;

namespace Gims.Core.Product;

public sealed class Product
{
    private readonly List<ProductApplicableClause> _clauses = new();
    private readonly List<ProductApplicableQuestion> _questions = new();
    private readonly List<ProductApplicableRiskType> _riskTypes = new();

    private Product()
    {
    }

    public Guid Id { get; private set; }

    public string Code { get; private set; } = string.Empty;

    public string Name { get; private set; } = string.Empty;

    public string? Description { get; private set; }

    public Guid ProductLineId { get; private set; }

    public Guid MarketSegmentId { get; private set; }

    public ProductStatus Status { get; private set; }

    public IReadOnlyCollection<ProductApplicableClause> Clauses =>
        _clauses.AsReadOnly();

    public IReadOnlyCollection<ProductApplicableQuestion> Questions =>
        _questions.AsReadOnly();

    public IReadOnlyCollection<ProductApplicableRiskType> RiskTypes =>
        _riskTypes.AsReadOnly();

    public static Product Create(
        string code,
        string name,
        Guid productLineId,
        Guid marketSegmentId,
        string? description = null)
    {
        if (string.IsNullOrWhiteSpace(code))
            throw new ArgumentException("Product code is required.");

        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Product name is required.");

        return new Product
        {
            Id = Guid.NewGuid(),
            Code = code,
            Name = name,
            Description = description,
            ProductLineId = productLineId,
            MarketSegmentId = marketSegmentId,
            Status = ProductStatus.Active
        };
    }

    public void AddClause(ProductApplicableClause clause)
    {
        ArgumentNullException.ThrowIfNull(clause);

        _clauses.Add(clause);
    }

    public void AddQuestion(ProductApplicableQuestion question)
    {
        ArgumentNullException.ThrowIfNull(question);

        _questions.Add(question);
    }

    public void AddRiskType(ProductApplicableRiskType riskType)
    {
        ArgumentNullException.ThrowIfNull(riskType);

        _riskTypes.Add(riskType);
    }
}
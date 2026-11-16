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

    public Guid ProductId { get; private set; }

    public string ProductNumber { get; private set; } = string.Empty;

    public string ProductCode { get; private set; } = string.Empty;

    public string ProductName { get; private set; } = string.Empty;

    public string? Description { get; private set; }

    public ProductStatus Status { get; private set; }

    public IReadOnlyCollection<ProductApplicableClause> Clauses =>
        _clauses.AsReadOnly();

    public IReadOnlyCollection<ProductApplicableQuestion> Questions =>
        _questions.AsReadOnly();

    public IReadOnlyCollection<ProductApplicableRiskType> RiskTypes =>
        _riskTypes.AsReadOnly();

    public static Product Create(
        string productNumber,
        string productCode,
        string productName,
        string? description = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(productNumber);
        ArgumentException.ThrowIfNullOrWhiteSpace(productCode);
        ArgumentException.ThrowIfNullOrWhiteSpace(productName);

        return new Product
        {
            ProductId = Guid.NewGuid(),
            ProductNumber = productNumber,
            ProductCode = productCode,
            ProductName = productName,
            Description = description,
            Status = ProductStatus.Active
        };
    }
}
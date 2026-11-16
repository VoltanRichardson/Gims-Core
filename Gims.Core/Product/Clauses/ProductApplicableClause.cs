using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gims.Core.Product.Clauses;

public sealed class ProductApplicableClause
{
    private ProductApplicableClause()
    {
    }

    public Guid Id { get; private set; }

    /// <summary>
    /// Reference to the clause catalog definition.
    /// </summary>
    public Guid ClauseId { get; private set; }

    public bool IsMandatory { get; private set; }

    public bool IsDefaultSelected { get; private set; }

    public int DisplayOrder { get; private set; }

    public static ProductApplicableClause Create(
        Guid clauseId,
        bool isMandatory = false,
        bool isDefaultSelected = false,
        int displayOrder = 0)
    {
        if (clauseId == Guid.Empty)
            throw new ArgumentException("ClauseId is required.");

        return new ProductApplicableClause
        {
            Id = Guid.NewGuid(),
            ClauseId = clauseId,
            IsMandatory = isMandatory,
            IsDefaultSelected = isDefaultSelected,
            DisplayOrder = displayOrder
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

    public void SetDefaultSelected(bool selected)
    {
        IsDefaultSelected = selected;
    }

    public void ChangeDisplayOrder(int displayOrder)
    {
        DisplayOrder = displayOrder;
    }
}

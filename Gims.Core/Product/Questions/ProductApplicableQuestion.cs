using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gims.Core.Product.Questions;

public sealed class ProductApplicableQuestion
{
    private ProductApplicableQuestion()
    {
    }

    public Guid Id { get; private set; }

    /// <summary>
    /// Reference to Question Catalog entry.
    /// </summary>
    public Guid QuestionId { get; private set; }

    public bool IsMandatory { get; private set; }

    public int DisplayOrder { get; private set; }

    public ProductQuestionStatus Status { get; private set; }

    public static ProductApplicableQuestion Create(
        Guid questionId,
        bool isMandatory = false,
        int displayOrder = 0)
    {
        if (questionId == Guid.Empty)
            throw new ArgumentException("QuestionId is required.");

        return new ProductApplicableQuestion
        {
            Id = Guid.NewGuid(),
            QuestionId = questionId,
            IsMandatory = isMandatory,
            DisplayOrder = displayOrder,
            Status = ProductQuestionStatus.Active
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

    public void ChangeDisplayOrder(int displayOrder)
    {
        DisplayOrder = displayOrder;
    }

    public void Activate()
    {
        Status = ProductQuestionStatus.Active;
    }

    public void Deactivate()
    {
        Status = ProductQuestionStatus.Inactive;
    }
}
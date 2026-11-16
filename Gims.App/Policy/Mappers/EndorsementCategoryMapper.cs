using Gims.Core.Policy.Enums;

namespace Gims.App.Policy.Mappers;

public static class EndorsementCategoryMapper
{
    public static EndorsementCategory ToDomain(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException("Category is required.");

        return value switch
        {
            "AddRisk" => EndorsementCategory.AddRisk,
            "ModifyRisk" => EndorsementCategory.ModifyRisk,
            "RemoveRisk" => EndorsementCategory.RemoveRisk,

            "Administrative" => EndorsementCategory.Administrative,

            "Renewal" => EndorsementCategory.Renewal,
            "Reissue" => EndorsementCategory.Reissue,
            "Cancellation" => EndorsementCategory.Cancellation,
            "Reinstatement" => EndorsementCategory.Reinstatement,

            "Composite" => EndorsementCategory.Composite,

            "NewBusiness" => EndorsementCategory.NewBusiness,

            _ => throw new InvalidOperationException($"Invalid endorsement category: {value}")
        };
    }

    public static string ToContract(EndorsementCategory category)
    {
        return category.ToString();
    }
}
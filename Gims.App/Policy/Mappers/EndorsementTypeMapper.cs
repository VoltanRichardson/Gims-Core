using Gims.Core.Policy.Enums;

namespace Gims.App.Policy.Mappers;

public static class EndorsementTypeMapper
{
    public static EndorsementType ToDomain(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException("Type is required.");

        return value switch
        {
            "NewBusiness" => EndorsementType.NewBusiness,
            "Renewal" => EndorsementType.Renewal,
            "Reissue" => EndorsementType.Reissue,
            "MidTermAdjustment" => EndorsementType.MidTermAdjustment,
            "Cancellation" => EndorsementType.Cancellation,
            "Reinstatement" => EndorsementType.Reinstatement,

            _ => throw new InvalidOperationException($"Invalid endorsement type: {value}")
        };
    }

    public static string ToContract(EndorsementType type)
    {
        return type.ToString();
    }
}
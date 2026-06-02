namespace Gims.Core.Reinsurance;

public sealed class TreatyVersion
{
    public Guid TreatyVersionId { get; } = Guid.NewGuid();

    public Guid TreatyId { get; }
    public Treaty Treaty { get; }

    public DateTime EffectiveFrom { get; }
    public DateTime EffectiveTo { get; }

    public string StructureType { get; } // e.g. "Layered"
    public string StructureJson { get; } // flexible structure definition

    public TreatyVersion(
        Guid treatyId,
        DateTime from,
        DateTime to,
        string structureType,
        string structureJson)
    {
        TreatyId = treatyId;
        EffectiveFrom = from;
        EffectiveTo = to;
        StructureType = structureType;
        StructureJson = structureJson;
    }

    public bool IsActiveOn(DateTime date)
        => date >= EffectiveFrom && date <= EffectiveTo;
}
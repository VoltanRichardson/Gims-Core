namespace Gims.Core.Reinsurance;

public sealed class TreatyVersion
{
    public Guid TreatyVersionId { get; } = Guid.NewGuid();

    public Guid TreatyId { get; private set; }
    public Treaty Treaty { get; private set; }

    public DateTime EffectiveFrom { get; private set; }
    public DateTime EffectiveTo { get; private set; }

    public string StructureType { get; private set; } // e.g. "Layered"
    public string StructureJson { get; private set; } // flexible structure definition
    private TreatyVersion() { } // for EF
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

    public static TreatyVersion Empty()
    {
        return new TreatyVersion(
            Guid.Empty,
            DateTime.MinValue,
            DateTime.MaxValue,
            "Default Structure",
            "{}"    
        );
    }
    public bool IsActiveOn(DateTime date)
        => date >= EffectiveFrom && date <= EffectiveTo;
}
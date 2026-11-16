namespace Gims.Core.Party;

public class Organization : Party
{
    public string LegalName { get; private set; } = string.Empty;
    public string? TradeName { get; private set; }
    public ContactInfo ContactInfo { get; private set; }

    public Organization(
        string legalName,
        string? tradeName,
        ContactInfo contactInfo)
        : base(PartyType.Organization, legalName, contactInfo)
    {
        LegalName = legalName;
        TradeName = tradeName;
        ContactInfo = contactInfo;
    }

    private Organization() { }
}

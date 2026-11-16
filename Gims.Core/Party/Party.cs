using Gims.Core.Party.Enum;

namespace Gims.Core.Party;

public class Party
{
    public Guid PartyId { get; private set; }

    public string PartyNumber { get; private set; }

    public PartyType PartyType { get; private set; }

    public string DisplayName { get; private set; }

    public PartyStatus Status { get; private set; }

    private readonly List<ContactInfo> _contacts = [];

    private readonly List<Identifier> _identifiers = [];

    public IReadOnlyCollection<ContactInfo> Contacts =>
        _contacts.AsReadOnly();

    public IReadOnlyCollection<Identifier> Identifiers =>
        _identifiers.AsReadOnly();

    private Party()
    {
    }

    public Party(
        string partyNumber,
        PartyType partyType,
        string displayName)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(partyNumber);
        ArgumentException.ThrowIfNullOrWhiteSpace(displayName);

        PartyId = Guid.NewGuid();
        PartyNumber = partyNumber;
        PartyType = partyType;
        DisplayName = displayName;
        Status = PartyStatus.Active;
    }

    public void AddContact(ContactInfo contact)
    {
        ArgumentNullException.ThrowIfNull(contact);

        _contacts.Add(contact);
    }

    public void AddIdentifier(Identifier identifier)
    {
        ArgumentNullException.ThrowIfNull(identifier);

        _identifiers.Add(identifier);
    }

    public void Deactivate()
    {
        Status = PartyStatus.Inactive;
    }

    public void Activate()
    {
        Status = PartyStatus.Active;
    }

    public void UpdateDisplayName(string displayName)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(displayName);

        DisplayName = displayName;
    }
}
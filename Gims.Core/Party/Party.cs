namespace Gims.Core.Party;

public class Party
{
    public Guid PartyId { get; private set; }

    public string PartyNumber { get; private set; }

    public PartyType PartyType { get; private set; }

    public string DisplayName { get; private set; }

    public PartyStatus Status { get; private set; }

    private readonly List<Contact> _contacts = [];

    private readonly List<Identifier> _identifiers = [];

    private readonly List<PartyAddress> _addresses = [];

    private readonly List<PartyRelationship> _relationships = [];
}
namespace Gims.Core.Party;

public class Person : Party
{
    public string FirstName { get; private set; } = string.Empty;
    public string LastName { get; private set; } = string.Empty;
    public ContactInfo ContactInfo { get; private set; }
    public DateTime? DateOfBirth { get; private set; }

    public Person(
        string firstName,
        string lastName,
        ContactInfo contactInfo,
        DateTime? dob = null)
        : base(PartyType.Person, $"{firstName} {lastName}", contactInfo)
    {
        FirstName = firstName;
        LastName = lastName;
        ContactInfo = contactInfo;
        DateOfBirth = dob;
    }

    private Person() { }
}

namespace Gims.Core.Party;

public class ContactInfo
{
    public string Email { get; private set; }
    public string? Phone { get; private set; }
    public Address Address { get; private set; }

    public ContactInfo(string email, string? phone, Address address)
    {
        Email = email;
        Phone = phone;
        Address = address;
    }

    private ContactInfo() { }
}

namespace Gims.Core.Party;

public class ContactInfo
{
    public string Email { get; private set; }

    public string? Phone { get; private set; }

    public ContactInfo(
        string email,
        string? phone)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(email);

        Email = email;
        Phone = phone;
    }

    private ContactInfo()
    {
    }
}
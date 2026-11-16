using Gims.Core.Address.Enum;
using Gims.Core.Address.ValueObject;

namespace Gims.Core.Address;

public class Address
{
    public Guid AddressId { get; private set; }

    public string AddressNumber { get; private set; }

    public AddressType AddressType { get; private set; }

    public string Line1 { get; private set; }

    public string? Line2 { get; private set; }

    public string City { get; private set; }

    public string Parish { get; private set; }

    public string Country { get; private set; }

    public string? PostalCode { get; private set; }

    public AddressStatus Status { get; private set; }

    private Address()
    {
    }

    public Address(
        string addressNumber,
        AddressType addressType,
        string line1,
        string? line2,
        string city,
        string parish,
        string country,
        string? postalCode)
    {
        AddressId = Guid.NewGuid();

        AddressNumber = addressNumber;

        AddressType = addressType;

        Line1 = line1;

        Line2 = line2;

        City = city;

        Parish = parish;

        Country = country;

        PostalCode = postalCode;

        Status = AddressStatus.Active;
    }

    public void Update(
        string line1,
        string? line2,
        string city,
        string parish,
        string country,
        string? postalCode)
    {
        Line1 = line1;

        Line2 = line2;

        City = city;

        Parish = parish;

        Country = country;

        PostalCode = postalCode;
    }

    public void Deactivate()
    {
        Status = AddressStatus.Inactive;
    }

    public void Activate()
    {
        Status = AddressStatus.Active;
    }
}
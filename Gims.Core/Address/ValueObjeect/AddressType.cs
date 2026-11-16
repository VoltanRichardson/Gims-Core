using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gims.Core.Address.ValueObject;

public sealed class AddressType
{
    public string Value { get; }

    private AddressType(string value)
    {
        Value = value;
    }

    public static AddressType Physical =>
        new("Physical");

    public static AddressType Mailing =>
        new("Mailing");

    public static AddressType Registered =>
        new("Registered");

    public override string ToString() => Value;
}

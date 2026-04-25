using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Gims.Core.Common.Extensions;

namespace Gims.Core.Policy.Entities;

public sealed record PolicyNumber(string Value)
{
    public static PolicyNumber Create(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new InvalidOperationException("PolicyNumber cannot be empty.");

        return new PolicyNumber(value);
    }

    public override string ToString() => Value;
}
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gims.Core.Common.Extensions;

public static class GuardExtensions
{
    public static void ThrowIfNull(this object? value, string name)
    {
        if (value is null) throw new InvalidOperationException($"{name} cannot be null.");
    }

    public static void ThrowIfNullOrWhiteSpace(this string? value, string name)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new InvalidOperationException($"{name} cannot be empty.");
    }
}

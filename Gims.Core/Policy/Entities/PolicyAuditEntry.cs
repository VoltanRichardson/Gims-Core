using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gims.Core.Policy.Entities.Policy;

public sealed class PolicyAuditEntry
{
    public Guid Id { get; private set; } = Guid.NewGuid();
    public string Action { get; private set; }
    public string? Details { get; private set; }
    public DateTime Timestamp { get; private set; }

    private PolicyAuditEntry() { } // EF

    public PolicyAuditEntry(string action, string? details, DateTime timestamp)
    {
        Action = action ?? throw new ArgumentNullException(nameof(action));
        Details = details;
        Timestamp = timestamp;
    }
}


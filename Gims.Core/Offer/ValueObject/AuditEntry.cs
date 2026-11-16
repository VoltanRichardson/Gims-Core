using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gims.Core.Offer.ValueObject
{
    public sealed class AuditEntry
    {
        public DateTime Timestamp { get; private set; }
        public string User { get; private set; }
        public string Action { get; private set; }
        public string Details { get; private set; }

        private AuditEntry() { }

        public AuditEntry(string user, string action, string details)
        {
            Timestamp = DateTime.UtcNow;
            User = user;
            Action = action;
            Details = details;
        }
    }
}


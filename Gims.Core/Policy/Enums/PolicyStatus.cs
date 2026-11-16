using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gims.Core.Policy.Enums;

public enum PolicyStatus
{
    Draft = 1,              // Created but not yet activated
    Active = 2,             // In force
    Expired = 3,            // Natural expiry
    Cancelled = 4,          // Terminated early
    Suspended = 5,          // Temporarily paused
    PendingReinstatement = 6,
    Reinstated = 7          // Coverage restored
}


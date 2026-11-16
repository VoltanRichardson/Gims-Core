using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gims.Core.Policy.Enums

{
    public enum EndorsementStatus
    {
        Draft = 1,        // Created but not approved
        Approved = 2,     // Underwriter approved
        Effective = 3,    // Activated by admin
        Rejected = 4,     // Underwriter rejected
        Cancelled = 5     // Cancelled before becoming effective
    }
}


using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gims.Core.Policy.Enums
{
    public enum EndorsementType
    {
        NewBusiness,        // First issue
        Renewal,            // Issued on renewal date
        Reissue,            // Expired policy issued at a different period
        MidTermAdjustment,  // Mid-term premium change
        Endorsement,        // Mid-term non-premium change
        Cancellation,       // Policy termination
        Reinstatement       // Grace-period recovery
    }
}



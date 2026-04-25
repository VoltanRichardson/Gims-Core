using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gims.Core.Policy.Enums;

public enum EndorsementCategory
{
    Issuance = 1,
    AddRisk = 2,
    ModifyRisk = 3,
    RemoveRisk = 4,
    Administrative = 5,
    Renewal = 6,
    Cancellation = 7,
    Reinstatement = 8,
    Composite = 9
}

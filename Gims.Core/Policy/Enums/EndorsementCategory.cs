using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gims.Core.Policy.Enums;

public enum EndorsementCategory
{
    AddRisk = 1,
    ModifyRisk = 2,
    RemoveRisk = 3,

    Administrative = 4,

    Renewal = 5,
    Reissue = 6,
    Cancellation = 7,
    Reinstatement = 8,

    Composite = 9,

    NewBusiness = 10
}
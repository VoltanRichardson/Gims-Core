using System;
using System.Collections.Generic;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Gims.Core.Policy.Entities.Risk;

namespace Gims.Core.Policy.Entities.Policy
{
    public sealed class PolicyRiskComparer : IEqualityComparer<Risk.RiskItem>
    {
        public bool Equals(Risk.RiskItem? x, Risk.RiskItem? y)
        {
            if (ReferenceEquals(x, y))
                return true;

            if (x is null || y is null)
                return false;

            return x.Id == y.Id &&
                   x.Description == y.Description &&
                   x.SumInsured == y.SumInsured;
        }

        public int GetHashCode(Risk.RiskItem obj)
        {
            return HashCode.Combine(obj.Id, obj.Description, obj.SumInsured);
        }
    }
}

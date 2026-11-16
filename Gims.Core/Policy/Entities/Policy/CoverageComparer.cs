using System.Collections.Generic;

namespace Gims.Core.Policy.Entities
{
    public sealed class CoverageComparer : IEqualityComparer<Coverage>
    {
        public bool Equals(Coverage? x, Coverage? y)
        {
            if (ReferenceEquals(x, y))
                return true;

            if (x is null || y is null)
                return false;

            return x.Id == y.Id &&
                   x.CoverageTypeId == y.CoverageTypeId &&
                   x.Name == y.Name &&
                   x.SumInsured == y.SumInsured &&
                   x.Premium == y.Premium;
        }

        public int GetHashCode(Coverage obj)
        {
            return HashCode.Combine(
                obj.Id,
                obj.CoverageTypeId,
                obj.Name,
                obj.SumInsured,
                obj.Premium
            );
        }
    }
}

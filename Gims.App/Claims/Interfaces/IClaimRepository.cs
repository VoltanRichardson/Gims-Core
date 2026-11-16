using Gims.Core.Claims.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gims.App.Claims.Interfaces
{
    public interface IClaimRepository
    {
        Task<Claim?> GetById(Guid id, CancellationToken ct);
        Task SaveChanges(CancellationToken ct);
        void AddHistory(ClaimHistory history);
    }
}

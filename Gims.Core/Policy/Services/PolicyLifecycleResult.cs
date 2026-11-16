using Gims.Core.Policy.Entities.Policy;
using Gims.Core.Policy.Entities.PolicyEndorsement;
using PolicyEntity = Gims.Core.Policy.Entities.Policy.Policy;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gims.Core.Policy.Services
{
    public sealed class PolicyLifecycleResult
    {
        public PolicyEntity Policy { get; }
        public PolicyVersion Version { get; }
        public Endorsement Endorsement { get; }
        public PolicySnapshot Snapshot { get; }
        public IReadOnlyList<string> Messages { get; }

        public PolicyLifecycleResult(
            PolicyEntity policy,
            PolicyVersion version,
            Endorsement endorsement,
            PolicySnapshot snapshot,
            IReadOnlyList<string>? messages = null)
        {
            Policy = policy;
            Version = version;
            Endorsement = endorsement;
            Snapshot = snapshot;
            Messages = messages ?? Array.Empty<string>();
        }
    }

}

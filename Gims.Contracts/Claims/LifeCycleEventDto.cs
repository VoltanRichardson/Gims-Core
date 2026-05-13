using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gims.Contracts.Claims
{
    public sealed class LifecycleEventDto
    {
        public string PreviousState { get; set; } = default!;
        public string NewState { get; set; } = default!;
        public DateTime Timestamp { get; set; }
        public string Actor { get; set; } = default!;
        public string? Rationale { get; set; }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gims.Contracts.Claims.Dtos
{
    public sealed class ClaimLifeCycleDto
    {
        public string CurrentState { get; set; } = default!;
        public List<LifecycleEventDto> History { get; set; } = new();
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gims.Contracts.Claims.Dtos
{
    public sealed class CapabilitiesDto
    {
        public bool CanAssess { get; set; }
        public bool CanAccept { get; set; }
        public bool CanDeny { get; set; }
        public bool CanClose { get; set; }
    }
}

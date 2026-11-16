using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gims.App.Policy
{
    public record ApplyEndorsementCommand(
        Guid PolicyId,
        Guid EndorsementId,
        string? PerformedBy = null
    );

}

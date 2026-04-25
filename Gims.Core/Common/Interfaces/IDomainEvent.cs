using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gims.Core.Common.Interfaces;

public interface IDomainEvent
{
    DateTimeOffset OccurredAt { get; }
}
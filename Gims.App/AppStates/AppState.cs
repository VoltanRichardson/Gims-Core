using Gims.Core.SysMan.Entities;
using Gims.Core.SysMan.Enums;

namespace Gims.App.AppState;

public class AppState
{
    public List<string> Roles { get; set; } = new();

    public GimsUser? CurrentUser { get; set; }

    public UserContextService UserContext { get; set; }

    public bool IsAuthenticated { get; set; } = false;

    public PortalType Portal { get; set; } = PortalType.Public;

    public List<ModuleMetaData> Modules { get; set; } = new();

    public List<string> RecentActivity { get; set; } = new();
    public List<string> Favorites { get; set; } = new();
    public string? LastVisitedModule { get; set; }

    public AppState(UserContextService userContext)
    {
        UserContext = userContext;
    }
}
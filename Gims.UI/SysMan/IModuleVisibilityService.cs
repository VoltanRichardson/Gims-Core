using Gims.UI.Registry;

namespace Gims.SysMan;

public interface IModuleVisibilityService
{
    IEnumerable<UiModule> GetVisibleModules();
}
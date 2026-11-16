using Gims.UI.Registry;

namespace Gims.SysMan;

public interface IModuleRegistry
{
    IEnumerable<UiModule> GetAllModules();
    UiModule? GetModule(string code);
}
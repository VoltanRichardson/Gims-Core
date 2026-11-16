using Gims.UI.Registry;
using System.Collections.Generic;
using System.Linq;

namespace Gims.SysMan;

public class UiModuleRegistry : IModuleRegistry
{
    private readonly List<UiModule> _modules = new();

    public IReadOnlyList<UiModule> Modules => _modules;

    public void Register(UiModule module)
    {
        _modules.Add(module);
    }

    // ✅ REQUIRED by interface
    public IEnumerable<UiModule> GetAllModules()
    {
        return _modules.OrderBy(m => m.Order);
    }

    // ✅ REQUIRED by interface
    public UiModule? GetModule(string code)
    {
        return _modules.FirstOrDefault(m => m.Code == code);
    }
}
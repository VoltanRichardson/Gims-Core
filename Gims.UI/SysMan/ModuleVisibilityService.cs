using Gims.UI.Registry;

namespace Gims.SysMan;

public class ModuleVisibilityService : IModuleVisibilityService
{
    private readonly IModuleRegistry _registry;
    private readonly IPermissionService _permissions;

    public ModuleVisibilityService(
        IModuleRegistry registry,
        IPermissionService permissions)
    {
        _registry = registry;
        _permissions = permissions;
    }

    public IEnumerable<UiModule> GetVisibleModules()
    {
        return _registry.GetAllModules()
            .Where(module =>
                module.RequiredPermissions == null
                || module.RequiredPermissions.All(p => _permissions.HasPermission(p))
            );
    }
}

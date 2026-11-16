namespace Gims.SysMan;

public class PermissionService : IPermissionService
{
    // TEMP: hardcoded or from your existing UserContextService
    private readonly HashSet<string> _permissions = new()
    {
        "billing.read",
        "claims.read",
        "policy.read"
    };

    public bool HasPermission(string permission)
    {
        return _permissions.Contains(permission);
    }
}
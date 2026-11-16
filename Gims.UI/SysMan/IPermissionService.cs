namespace Gims.SysMan;

public interface IPermissionService
{
    bool HasPermission(string permission);
}
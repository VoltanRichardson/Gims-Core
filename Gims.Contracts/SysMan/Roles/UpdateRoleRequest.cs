namespace Gims.Contracts.SysMan.Roles
{
    public record UpdateRoleRequest(
        Guid Id,
        string Code,
        string Name,
        string? Description
    );
}
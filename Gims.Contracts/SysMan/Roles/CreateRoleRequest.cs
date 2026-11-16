namespace Gims.Contracts.SysMan.Roles
{
    public record CreateRoleRequest(
        string Code,
        string Name,
        string? Description
    );
}
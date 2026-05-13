namespace Gims.App.SysMan.Dto
{
    public record CreateRoleRequest(
        string Code,
        string Name,
        string? Description
    );
}
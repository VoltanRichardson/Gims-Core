namespace Gims.Contracts.SysMan.Dto
{
    public record ModuleRegistryEntryDto(
        Guid ModuleId,
        string Name,
        string Icon,
        string Url,
        bool IsActive
    );
}
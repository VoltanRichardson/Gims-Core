using Gims.Contracts.Dto;

namespace Gims.Contracts.SysMan.Dto;

public class OpenModule
{
    public ModuleDto Metadata { get; }

    public Guid ModuleId => Metadata.Id;
    public string Name => Metadata.Name;
    public int TabPriority => Metadata.TabPriority;

    public OpenModule(ModuleDto dto)
    {
        Metadata = dto;
    }
}
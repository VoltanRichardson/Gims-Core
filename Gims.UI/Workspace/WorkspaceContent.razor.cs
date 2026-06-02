using Gims.UI.Workspace;
using Microsoft.AspNetCore.Components;

namespace Gims.UI.Workspace;

public partial class WorkspaceContent : ComponentBase
{
    [Inject] public WorkspaceController Workspace { get; set; }

    protected override void OnInitialized()
    {
        Workspace.OnChange += HandleWorkspaceChange;
    }

    private void HandleWorkspaceChange()
    {
        InvokeAsync(StateHasChanged);
    }
    public void Dispose()
    {
        Workspace.OnChange -= HandleWorkspaceChange;
    }

}
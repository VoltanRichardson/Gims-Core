namespace Gims.UI;

public class UiSessionState
{
    public HashSet<string> FavoriteModules { get; set; } = new();
    public List<string> RecentModules { get; set; } = new();
    public HashSet<string> UserPermissions { get; set; } = new();

    public List<string> RecentActivity { get; set; } = new();

    // ✅ NEW: Persisted workspace tabs (business modules)
    // Stores module codes in the order they were opened/sorted
    public List<string> OpenBusinessModuleCodes { get; set; } = new();

    // ✅ NEW: Persisted active tab/module code
    public string? CurrentModuleCode { get; set; }

    // Per-module state (moduleCode -> (key->value))
    public Dictionary<string, Dictionary<string, object?>> ModuleParameters { get; set; } = new();

    public bool UserHasPermissions(IEnumerable<string> required)
    {
        if (required is null || !required.Any())
            return true;

        return required.All(p => UserPermissions.Contains(p));
    }
}

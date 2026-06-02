using System;
using System.Collections.Generic;

namespace Gims.UI.Workspace;

/// <summary>
/// ModuleState is a thin helper around the current module's parameter bag.
/// It avoids in-place mutation of the dictionary (prevents render instability),
/// and provides typed get/set helpers.
/// </summary>
public sealed class ModuleState
{
    private readonly WorkspaceController _workspace;

    public ModuleState(WorkspaceController workspace)
    {
        _workspace = workspace;
    }

    /// <summary>
    /// Returns true if a key exists in the current module parameter bag.
    /// </summary>
    public bool Has(string key)
        => _workspace.CurrentParameters is not null && _workspace.CurrentParameters.ContainsKey(key);

    /// <summary>
    /// Get a value from the current module parameter bag, or defaultValue if not present/cast fails.
    /// </summary>
    public T? Get<T>(string key, T? defaultValue = default)
    {
        if (_workspace.CurrentParameters is null) return defaultValue;

        if (!_workspace.CurrentParameters.TryGetValue(key, out var value))
            return defaultValue;

        if (value is null) return defaultValue;

        // direct cast
        if (value is T t) return t;

        // common conversions (string -> Guid/int/bool/etc.)
        try
        {
            var targetType = typeof(T);

            if (targetType == typeof(Guid) && value is string sGuid && Guid.TryParse(sGuid, out var g))
                return (T)(object)g;

            if (targetType == typeof(int) && value is string sInt && int.TryParse(sInt, out var i))
                return (T)(object)i;

            if (targetType == typeof(bool) && value is string sBool && bool.TryParse(sBool, out var b))
                return (T)(object)b;

            return (T)Convert.ChangeType(value, typeof(T));
        }
        catch
        {
            return defaultValue;
        }
    }

    /// <summary>
    /// Set a value into the current module parameter bag using copy-on-write.
    /// This is the safe way to update module state.
    /// </summary>
    public void Set<T>(string key, T? value)
    {
        var snapshot = _workspace.CurrentParameters is null
            ? new Dictionary<string, object?>()
            : new Dictionary<string, object?>(_workspace.CurrentParameters);

        snapshot[key] = value;
        _workspace.SetCurrentParameters(snapshot);
    }

    /// <summary>
    /// Remove a key from the current module parameter bag using copy-on-write.
    /// </summary>
    public void Remove(string key)
    {
        if (_workspace.CurrentParameters is null) return;

        var snapshot = new Dictionary<string, object?>(_workspace.CurrentParameters);
        if (snapshot.Remove(key))
        {
            _workspace.SetCurrentParameters(snapshot);
        }
    }

    /// <summary>
    /// Replace the entire current module parameter bag (copy-on-write).
    /// </summary>
    public void Replace(Dictionary<string, object?> parameters)
    {
        _workspace.SetCurrentParameters(new Dictionary<string, object?>(parameters));
    }
}
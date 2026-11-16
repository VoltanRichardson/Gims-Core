using Gims.SysMan;
using Gims.UI.Registry;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using static Gims.UI.Workspace.WorkspaceShell;

namespace Gims.UI.Workspace;

public class WorkspaceController
{
    private readonly IJSRuntime _js; 
    private readonly UiModuleRegistry _registry;
    private readonly UiSessionState _uiState;
    private readonly IModuleVisibilityService _visibility;

    public Guid InstanceId { get; } = Guid.NewGuid();

    public event Action? OnChange;

    public UiModule? CurrentModule { get; private set; }

    public List<UiModule> PermanentModules { get; }
    public List<UiModule> OpenBusinessModules { get; }

    public bool IsPickerOpen { get; private set; }

    public IEnumerable<UiModule> Tabs =>
        PermanentModules.OrderBy(m => m.Order)
                        .Concat(OpenBusinessModules.OrderBy(m => m.Order));

    public IEnumerable<UiModule> AvailableModules =>
        _visibility.GetVisibleModules()
                 .Where(m => !m.IsPermanent)
                 .OrderBy(m => m.Order);
    // ✅ Always initialized so CurrentParameters can never throw
    private readonly Dictionary<string, Dictionary<string, object?>> _moduleParameters
        = new(StringComparer.OrdinalIgnoreCase);

    // ✅ Stable empty dictionary when no module is active (avoids allocations)
    private readonly Dictionary<string, object?> _emptyParameters = new();

    public Dictionary<string, object?> CurrentParameters
    {
        get
        {
            // No active module yet → return stable empty dictionary (never null)
            if (CurrentModule is null || string.IsNullOrWhiteSpace(CurrentModule.Code))
                return _emptyParameters;

            // Ensure per-module dictionary exists
            if (!_moduleParameters.TryGetValue(CurrentModule.Code, out var dict))
            {
                dict = new Dictionary<string, object?>();
                _moduleParameters[CurrentModule.Code] = dict;
            }

            return dict;
        }
    }

    // Snapshots "workspace state" at the moment of a tab switch
    private void PersistWorkspaceState()
    {
        // 1) Active tab/module
        _uiState.CurrentModuleCode = CurrentModule?.Code;

        // 2) Open business tabs (order matters for UX)
        _uiState.OpenBusinessModuleCodes = OpenBusinessModules
            .OrderBy(m => m.Order)
            .Select(m => m.Code)
            .ToList();

        // 3) Per-module parameters (claims filter, selected ids, etc.)
        // IMPORTANT: return a copy to avoid later mutation issues.
        _uiState.ModuleParameters = GetAllModuleParametersCopy();

        //Console.WriteLine($">>> PersistWorkspaceState: " +
        //                  $"Open=[{string.Join(",", _uiState.OpenBusinessModuleCodes)}], " +
        //                  $"Current={_uiState.CurrentModuleCode}, " +
        //                  $"ParamsModules={_uiState.ModuleParameters.Count}");
    }

    public Dictionary<string, Dictionary<string, object?>> GetAllModuleParameters()
    {
        // Return a copy so callers don't accidentally mutate controller state
        return _moduleParameters.ToDictionary(
            kvp => kvp.Key,
            kvp => new Dictionary<string, object?>(kvp.Value),
            StringComparer.OrdinalIgnoreCase
        );
    }

    public void SetAllModuleParameters(Dictionary<string, Dictionary<string, object?>>? parameters)
    {
        _moduleParameters.Clear();

        if (parameters is null) return;

        foreach (var (moduleCode, dict) in parameters)
        {
            _moduleParameters[moduleCode] = dict is null
                ? new Dictionary<string, object?>()
                : new Dictionary<string, object?>(dict);
        }
    }

    public void SetCurrentParameters(Dictionary<string, object?> parameters)
    {
        if (CurrentModule is null) return;

        // store parameters per module (so Claims does not overwrite Policy)
        _moduleParameters[CurrentModule.Code] = parameters ?? new Dictionary<string, object?>();

    }

    private Dictionary<string, Dictionary<string, object?>> GetAllModuleParametersCopy()
    {
        // Deep copy: moduleCode -> (copy of key/value pairs)
        return _moduleParameters.ToDictionary(
            kvp => kvp.Key,
            kvp => new Dictionary<string, object?>(kvp.Value),
            StringComparer.OrdinalIgnoreCase
        );
    }

    public WorkspaceController(
    IModuleVisibilityService visibility,
    UiSessionState uiState)
    {
        _visibility = visibility;
        _uiState = uiState;

        PermanentModules = new();
        OpenBusinessModules = new();
    }

    // ------------------------------------------------------------
    // Initialization
    // ------------------------------------------------------------

    public void Initialize()
    {
       Console.WriteLine($">>> WorkspaceController.Initialize - InstanceId: {InstanceId}");

        var modules = _visibility.GetVisibleModules();

        var permanent = modules
            .Where(m => m.IsPermanent)
            .OrderBy(m => m.Order)
            .ToList();

        PermanentModules.Clear();
        PermanentModules.AddRange(permanent);
        OpenBusinessModules.Clear();
        //Console.WriteLine($">>> WorkspaceController.Initialize - PermanentModules: {PermanentModules.Count}");

        // ✅ NEW: restore business tabs + active module from UiSessionState
        //RestoreWorkspaceState();
        //  RestoreFromState();
        //Console.WriteLine($">>> WorkspaceController.Initialize - CurrentModule: {CurrentModule?.Code}");

        Notify();
    }

    // ------------------------------------------------------------
    // Activation
    // ------------------------------------------------------------

    public void Activate(string code)
    {
        //Console.WriteLine($">>> WorkspaceController.Activate(string) - code: {code}, InstanceId: {InstanceId}");

        var module = _registry.Modules.FirstOrDefault(m => m.Code == code);
        if (module is not null)
            Activate(module);
        else
            Console.WriteLine($">>> WorkspaceController.Activate(string) - module NOT FOUND: {code}");
    }

    // ----------------------------------------------------------------------
    // Compatibility helpers for existing UI components
    // ----------------------------------------------------------------------

    public UiModule? ActiveTab => CurrentModule;

    public UiModule? GetModule(string code)
    {
        //Console.WriteLine($">>> WorkspaceController.GetModule - code: {code}, InstanceId: {InstanceId}");
        return _registry.Modules.FirstOrDefault(m => m.Code == code);
    }

    // ------------------------------------------------------------
    // Opening
    // ------------------------------------------------------------

    public void OpenModule(string code)
    {
        // ✅ Save current workspace + current module state BEFORE switching
        PersistWorkspaceState();
        //Console.WriteLine($">>> WorkspaceController.OpenModule - code: {code}, InstanceId: {InstanceId}");


        var mod = _visibility
               .GetVisibleModules()
               .FirstOrDefault(m => m.Code == code);
        if (mod is null)
        {
            Console.WriteLine($">>> WorkspaceController.OpenModule - module NOT FOUND: {code}");
            return;
        }

        if (mod.IsPermanent)
        {
            //Console.WriteLine($">>> WorkspaceController.OpenModule - permanent module: {mod.Code}");
            CurrentModule = mod;
        }
        else
        {
           // Console.WriteLine($">>> WorkspaceController.OpenModule - business module: {mod.Code}");

            if (!OpenBusinessModules.Any(m => m.Code == mod.Code))
            {
                OpenBusinessModules.Add(mod);
                OpenBusinessModules.Sort((a, b) => a.Order.CompareTo(b.Order));
               // Console.WriteLine($">>> WorkspaceController.OpenModule - OpenBusinessModules count: {OpenBusinessModules.Count}");
            }

            CurrentModule = mod;

            _uiState.RecentModules.Remove(code);
            _uiState.RecentModules.Add(code);
            if (_uiState.RecentModules.Count > 10)
                _uiState.RecentModules.RemoveAt(0);
        }

        IsPickerOpen = false;

        // ✅ Save again AFTER switching so active tab is current
        PersistWorkspaceState();

        Notify();
    }

    public void OpenModule(string code, Dictionary<string, object?> parameters)
    {
        if (string.IsNullOrWhiteSpace(code))
            return;

        // ✅ Ensure outer dictionary entry exists AND is not null
        if (!_moduleParameters.TryGetValue(code, out var target) || target == null)
        {
            target = new Dictionary<string, object?>();
            _moduleParameters[code] = target;
        }

        // ✅ Merge incoming parameters
        if (parameters != null)
        {
            foreach (var kv in parameters)
            {
                target[kv.Key] = kv.Value;
            }
        }

        // ✅ Update CurrentParameters safely
        //CurrentParameters.Clear();

        foreach (var kv in target)
        {
            CurrentParameters[kv.Key] = kv.Value;
        }

        OpenModule(code);
    }
    public void Open(string code) => OpenModule(code);

    public void Open(string code, Dictionary<string, object?> parameters)
        => OpenModule(code, parameters);

    public void Open(UiModule module) => OpenModule(module.Code);
    public void Close(UiModule module) => CloseBusinessModule(module.Code);
    public void Activate(UiModule module)
    {
     //   Console.WriteLine($">>> WorkspaceController.Activate(UiModule) - {module.Code}, InstanceId: {InstanceId}");
        OpenModule(module.Code);
    }

    // ------------------------------------------------------------
    // Closing
    // ------------------------------------------------------------

    public void CloseBusinessModule(string code)
    {
     //   Console.WriteLine($">>> WorkspaceController.CloseBusinessModule - code: {code}, InstanceId: {InstanceId}");

        var mod = OpenBusinessModules.FirstOrDefault(m => m.Code == code);
        if (mod is null)
        {
          //  Console.WriteLine($">>> WorkspaceController.CloseBusinessModule - module NOT FOUND in OpenBusinessModules: {code}");
            return;
        }

        OpenBusinessModules.Remove(mod);
      //  Console.WriteLine($">>> WorkspaceController.CloseBusinessModule - remaining OpenBusinessModules: {OpenBusinessModules.Count}");

        if (CurrentModule?.Code == code)
        {
            if (OpenBusinessModules.Any())
            {
                CurrentModule = OpenBusinessModules.Last();
      //          Console.WriteLine($">>> WorkspaceController.CloseBusinessModule - CurrentModule switched to last business: {CurrentModule.Code}");
            }
            else
            {
                CurrentModule = PermanentModules.FirstOrDefault();
      //          Console.WriteLine($">>> WorkspaceController.CloseBusinessModule - CurrentModule switched to first permanent: {CurrentModule?.Code}");
            }
        }
        PersistWorkspaceState();
        Notify();
    }

    public void CloseAllBusinessModules()
    {
     //   Console.WriteLine($">>> WorkspaceController.CloseAllBusinessModules - InstanceId: {InstanceId}");

        OpenBusinessModules.Clear();
        CurrentModule = PermanentModules.FirstOrDefault();
      //  Console.WriteLine($">>> WorkspaceController.CloseAllBusinessModules - CurrentModule: {CurrentModule?.Code}");
        PersistWorkspaceState();
        Notify();
    }

    public void CloseOtherModules(UiModule keep)
    {
      //  Console.WriteLine($">>> WorkspaceController.CloseOtherModules - keep: {keep.Code}, InstanceId: {InstanceId}");

        OpenBusinessModules.RemoveAll(m => m.Code != keep.Code);
        CurrentModule = keep;
      //  Console.WriteLine($">>> WorkspaceController.CloseOtherModules - remaining OpenBusinessModules: {OpenBusinessModules.Count}");
        PersistWorkspaceState();
        Notify();
    }

    // ------------------------------------------------------------
    // Picker
    // ------------------------------------------------------------

    public void ShowPicker()
    {
      //  Console.WriteLine($">>> WorkspaceController.ShowPicker - InstanceId: {InstanceId}");
        
        IsPickerOpen = true;
        Notify();
    }

    public void HidePicker()
    {
      //  Console.WriteLine($">>> WorkspaceController.HidePicker - InstanceId: {InstanceId}");
        IsPickerOpen = false;
        Notify();
    }

    // ------------------------------------------------------------
    // Reorder
    // ------------------------------------------------------------

    public void Reorder(int oldIndex, int newIndex)
    {
      //  Console.WriteLine($">>> WorkspaceController.Reorder - {oldIndex} -> {newIndex}, InstanceId: {InstanceId}");

        if (oldIndex < 0 || newIndex < 0) return;
        if (oldIndex >= OpenBusinessModules.Count || newIndex >= OpenBusinessModules.Count) return;

        var item = OpenBusinessModules[oldIndex];
        OpenBusinessModules.RemoveAt(oldIndex);
        OpenBusinessModules.Insert(newIndex, item);

        PersistWorkspaceState();
        Notify();
    }

    // ------------------------------------------------------------
    // Notify (UI-safe)
    // ------------------------------------------------------------

    private bool _suspendNotify = false;

    public void BeginBatch()
    {
        _suspendNotify = true;
    }

    public void EndBatch()
    {
        _suspendNotify = false;
        Notify();   // ✅ ONE render at end
    }

    public void Notify()
    {
        if (_suspendNotify) return;

        OnChange?.Invoke();
    }

    //private void RestoreWorkspaceState()

    //{
    //    // ✅ Defensive reset (clean start)
    //    OpenBusinessModules.Clear();

    //    // ✅ SAFE GUARDS
    //    _uiState.OpenBusinessModuleCodes ??= new List<string>();
    //    _uiState.ModuleParameters ??= new Dictionary<string, Dictionary<string, object?>>();

    //    // ✅ 0) Restore module parameters FIRST
    //    // (needed BEFORE opening modules so they receive correct state)
    //    SetAllModuleParameters(_uiState.ModuleParameters);

    //    // ✅ 1) Restore open business modules (tabs)
    //    if (_uiState.OpenBusinessModuleCodes.Count > 0)
    //    {
    //        foreach (var code in _uiState.OpenBusinessModuleCodes)
    //        {
    //            var mod = _registry.Modules.FirstOrDefault(m => m.Code == code);

    //            if (mod is not null
    //                && !mod.IsPermanent
    //                && !OpenBusinessModules.Any(x => x.Code == mod.Code))
    //            {
    //                OpenBusinessModules.Add(mod);
    //            }
    //        }

    //        OpenBusinessModules.Sort((a, b) => a.Order.CompareTo(b.Order));
    //    }

    //    // ✅ 2) Restore active module (current tab)
    //    if (!string.IsNullOrWhiteSpace(_uiState.CurrentModuleCode))
    //    {
    //        var current = _registry.Modules.FirstOrDefault(m => m.Code == _uiState.CurrentModuleCode);

    //        if (current is not null)
    //        {
    //            CurrentModule = current;
    //            return;
    //        }
    //    }

    //    // ✅ 3) Fallback: first permanent tab
    //    CurrentModule = PermanentModules.FirstOrDefault();
    //}

    public void RestoreFromState(WorkspaceStateDto state)
    {
        _suspendNotify = true;

        try
        {
            // ✅ Reset everything first
            OpenBusinessModules.Clear();

            // ✅ Safe guards
            state.Open ??= new();
            state.Parameters ??= new();

            // ✅ Restore stored state into session
            _uiState.OpenBusinessModuleCodes = state.Open;
            _uiState.CurrentModuleCode = state.Current;
            _uiState.ModuleParameters = state.Parameters;

            // ✅ Restore parameters FIRST
            SetAllModuleParameters(state.Parameters);

            // ✅ Restore open tabs
            foreach (var code in state.Open)
            {
                var mod = _registry.Modules.FirstOrDefault(m => m.Code == code);

                if (mod is not null && !mod.IsPermanent)
                {
                    OpenBusinessModules.Add(mod);
                }
            }

            OpenBusinessModules.Sort((a, b) => a.Order.CompareTo(b.Order));

            // ✅ Restore current module
            CurrentModule =
                _registry.Modules.FirstOrDefault(m => m.Code == state.Current)
                ?? PermanentModules.FirstOrDefault();
        }
        finally
        {
            _suspendNotify = false;
        }

        // ✅ ONE render only
        Notify();
    }
}
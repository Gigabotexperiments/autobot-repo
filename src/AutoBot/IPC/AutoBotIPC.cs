using ECommons.EzIpcManager;
using System;

namespace AutoBot.IPC;

public class AutoBotIPC : IDisposable
{
    private readonly AutoBot _plugin;
    private readonly EzIPC _ipc;

    public AutoBotIPC(AutoBot plugin)
    {
        _plugin = plugin;
        _ipc = new EzIPC("AutoBot");
        RegisterFunctions();
    }

    private void RegisterFunctions()
    {
        // Loop control
        _ipc.RegisterFunc("StartLoop", new Func<bool>(() =>
        {
            _plugin.Config.LoopEnabled = true;
            _plugin.LoopManager.Start();
            return true;
        }));

        _ipc.RegisterFunc("StopLoop", new Func<bool>(() =>
        {
            _plugin.Config.LoopEnabled = false;
            _plugin.LoopManager.Stop();
            return true;
        }));

        _ipc.RegisterFunc("PauseLoop", new Func<bool>(() =>
        {
            _plugin.LoopManager.Pause();
            return true;
        }));

        _ipc.RegisterFunc("ResumeLoop", new Func<bool>(() =>
        {
            _plugin.LoopManager.Resume();
            return true;
        }));

        _ipc.RegisterFunc("IsLoopRunning", new Func<bool>(() => _plugin.LoopManager.IsRunning));
        _ipc.RegisterFunc("IsLoopPaused", new Func<bool>(() => _plugin.LoopManager.IsPaused));
        _ipc.RegisterFunc("GetCurrentPhase", new Func<string>(() => _plugin.LoopManager.CurrentPhase.ToString()));
        _ipc.RegisterFunc("GetLoopIteration", new Func<int>(() => _plugin.LoopManager.LoopIteration));

        // Module toggles
        _ipc.RegisterFunc("SetGatheringEnabled", new Action<bool>(enabled =>
        {
            _plugin.Config.Gathering.Enabled = enabled;
            if (enabled) _plugin.Gathering.Start(); else _plugin.Gathering.Stop();
        }));

        _ipc.RegisterFunc("SetCraftingEnabled", new Action<bool>(enabled =>
        {
            _plugin.Config.Crafting.Enabled = enabled;
            if (enabled) _plugin.Crafting.Start(); else _plugin.Crafting.Stop();
        }));

        _ipc.RegisterFunc("SetRetainersEnabled", new Action<bool>(enabled =>
        {
            _plugin.Config.Retainers.Enabled = enabled;
            if (enabled) _plugin.Retainers.Start(); else _plugin.Retainers.Stop();
        }));

        _ipc.RegisterFunc("GetGatheringEnabled", new Func<bool>(() => _plugin.Config.Gathering.Enabled));
        _ipc.RegisterFunc("GetCraftingEnabled", new Func<bool>(() => _plugin.Config.Crafting.Enabled));
        _ipc.RegisterFunc("GetRetainersEnabled", new Func<bool>(() => _plugin.Config.Retainers.Enabled));

        // Statistics
        _ipc.RegisterFunc("GetItemsGathered", new Func<long>(() => _plugin.LoopManager.ItemsGathered));
        _ipc.RegisterFunc("GetItemsCrafted", new Func<long>(() => _plugin.LoopManager.ItemsCrafted));
        _ipc.RegisterFunc("GetGilEarned", new Func<long>(() => _plugin.LoopManager.GilEarned));
        _ipc.RegisterFunc("GetVenturesCompleted", new Func<int>(() => _plugin.LoopManager.VenturesCompleted));

        // Configuration
        _ipc.RegisterFunc("GetConfig", new Func<string>(() => 
        {
            return Newtonsoft.Json.JsonConvert.SerializeObject(_plugin.Config);
        }));

        _ipc.RegisterFunc("SetLoopCondition", new Action<string, string>((key, value) =>
        {
            // Parse and set loop condition
            SetLoopCondition(key, value);
        }));

        // Navigation
        _ipc.RegisterFunc("MoveTo", new Func<System.Numerics.Vector3, bool, bool>((dest, fly) =>
        {
            return _plugin.Navigation.MoveTo(dest, fly);
        }));

        _ipc.RegisterFunc("StopMovement", new Action(() =>
        {
            _plugin.Navigation.Stop();
        }));

        _ipc.RegisterFunc("IsNavReady", new Func<bool>(() => _plugin.Navigation.IsNavReady()));
    }

    private void SetLoopCondition(string key, string value)
    {
        var loop = _plugin.Config.LoopConditions;
        var props = typeof(AutoBotConfig.LoopConditions).GetProperties();

        foreach (var prop in props)
        {
            if (prop.Name.Equals(key, StringComparison.OrdinalIgnoreCase) && prop.CanWrite)
            {
                try
                {
                    var converted = Convert.ChangeType(value, prop.PropertyType);
                    prop.SetValue(loop, converted);
                    _plugin.Config.NotifyModified();
                    break;
                }
                catch
                {
                    // Ignore conversion errors
                }
            }
        }
    }

    public void Dispose()
    {
        _ipc?.Dispose();
    }
}
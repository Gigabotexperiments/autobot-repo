using Dalamud.Plugin.Services;

namespace AutoBot.Modules;

public interface IModule
{
    string Name { get; }
    bool IsInitialized { get; }
    bool IsRunning { get; }
    
    void Initialize(AutoBot plugin);
    void Update(IFramework framework);
    void Dispose();
    void Start();
    void Stop();
    void Pause();
    void Resume();
}

public abstract class ModuleBase : IModule
{
    public abstract string Name { get; }
    public bool IsInitialized { get; protected set; } = false;
    public bool IsRunning { get; protected set; } = false;
    public bool IsPaused { get; protected set; } = false;

    protected AutoBot Plugin { get; private set; } = null!;

    public virtual void Initialize(AutoBot plugin)
    {
        Plugin = plugin;
        OnInitialize();
        IsInitialized = true;
        DuoLog.Information($"Module {Name} initialized");
    }

    protected virtual void OnInitialize() { }

    public abstract void Update(IFramework framework);

    public virtual void Start()
    {
        if (!IsInitialized)
            return;
        
        IsRunning = true;
        IsPaused = false;
        OnStart();
        DuoLog.Information($"Module {Name} started");
    }

    protected virtual void OnStart() { }

    public virtual void Stop()
    {
        IsRunning = false;
        IsPaused = false;
        OnStop();
        DuoLog.Information($"Module {Name} stopped");
    }

    protected virtual void OnStop() { }

    public virtual void Pause()
    {
        if (!IsRunning)
            return;
        
        IsPaused = true;
        OnPause();
        DuoLog.Information($"Module {Name} paused");
    }

    protected virtual void OnPause() { }

    public virtual void Resume()
    {
        if (!IsRunning || !IsPaused)
            return;
        
        IsPaused = false;
        OnResume();
        DuoLog.Information($"Module {Name} resumed");
    }

    protected virtual void OnResume() { }

    public abstract void Dispose();
}
using Dalamud.Plugin.Services;
using ECommons.DalamudServices;
using ECommons.EzIpcManager;
using FFXIVClientStructs.FFXIV.Client.Game;
using System.Numerics;

namespace AutoBot.Modules.Navigation;

public class NavigationModule : ModuleBase
{
    public override string Name => "Navigation";

    // IPC for vnavmesh
    private EzIPC _vnavIpc = null!;
    private bool _vnavAvailable = false;

    // Movement state
    public bool IsPathing { get; private set; } = false;
    public bool IsPathGenerating { get; private set; } = false;
    public Vector3 CurrentDestination { get; private set; } = Vector3.Zero;
    public float DistanceToDestination { get; private set; } = float.MaxValue;

    // Pathfinding
    public bool FlyMode { get; set; } = false;

    public override void Initialize(AutoBot plugin)
    {
        base.Initialize(plugin);
        
        // Initialize vnavmesh IPC
        InitializeVNavIPC();
    }

    private void InitializeVNavIPC()
    {
        try
        {
            _vnavIpc = new EzIPC("vnavmesh");
            
            // Check if vnavmesh is available
            _vnavAvailable = _vnavIpc.IsApiAvailable();
            
            if (_vnavAvailable)
            {
                DuoLog.Information("vnavmesh IPC connected successfully");
            }
            else
            {
                DuoLog.Warning("vnavmesh IPC not available - navigation features disabled");
            }
        }
        catch (Exception ex)
        {
            DuoLog.Error($"Failed to initialize vnavmesh IPC: {ex}");
            _vnavAvailable = false;
        }
    }

    public override void Update(IFramework framework)
    {
        if (!_vnavAvailable)
            return;

        try
        {
            UpdateMovementState();
        }
        catch (Exception ex)
        {
            DuoLog.Error($"Error updating navigation state: {ex}");
        }
    }

    private void UpdateMovementState()
    {
        try
        {
            // Query vnavmesh for current pathing state
            IsPathing = _vnavIpc.Call<bool>("IsPathing");
            IsPathGenerating = _vnavIpc.Call<bool>("IsPathGenerating");
            CurrentDestination = _vnavIpc.Call<Vector3>("GetDestination");
            
            var player = Svc.ClientState.LocalPlayer;
            if (player != null && CurrentDestination != Vector3.Zero)
            {
                DistanceToDestination = Vector3.Distance(player.Position, CurrentDestination);
            }
        }
        catch
        {
            // IPC calls may fail if vnavmesh is busy
        }
    }

    public bool MoveTo(Vector3 destination, bool fly = false)
    {
        if (!_vnavAvailable)
        {
            DuoLog.Warning("Cannot move: vnavmesh not available");
            return false;
        }

        try
        {
            FlyMode = fly;
            var result = _vnavIpc.Call<bool>("MoveTo", destination, fly);
            return result;
        }
        catch (Exception ex)
        {
            DuoLog.Error($"Failed to move to {destination}: {ex}");
            return false;
        }
    }

    public bool MoveToTarget(bool fly = false)
    {
        if (!_vnavAvailable)
            return false;

        var target = Svc.Targets.Target;
        if (target == null)
        {
            DuoLog.Warning("No target selected");
            return false;
        }

        return MoveTo(target.Position, fly);
    }

    public bool MoveToFlag(bool fly = false)
    {
        if (!_vnavAvailable)
            return false;

        try
        {
            var result = _vnavIpc.Call<bool>("MoveToFlag", fly);
            return result;
        }
        catch (Exception ex)
        {
            DuoLog.Error($"Failed to move to flag: {ex}");
            return false;
        }
    }

    public void Stop()
    {
        if (!_vnavAvailable)
            return;

        try
        {
            _vnavIpc.Call("Stop");
            IsPathing = false;
            CurrentDestination = Vector3.Zero;
        }
        catch (Exception ex)
        {
            DuoLog.Error($"Failed to stop movement: {ex}");
        }
    }

    public bool IsNavReady()
    {
        if (!_vnavAvailable)
            return false;

        try
        {
            return _vnavIpc.Call<bool>("IsNavReady");
        }
        catch
        {
            return false;
        }
    }

    public bool QueryPath(Vector3 from, Vector3 to, bool fly, out List<Vector3>? path)
    {
        path = null;
        
        if (!_vnavAvailable)
            return false;

        try
        {
            path = _vnavIpc.Call<List<Vector3>>("QueryPath", from, to, fly);
            return path != null && path.Count > 0;
        }
        catch (Exception ex)
        {
            DuoLog.Error($"Failed to query path: {ex}");
            return false;
        }
    }

    public float GetDistanceToDestination()
    {
        return DistanceToDestination;
    }

    public Vector3 GetDestination()
    {
        return CurrentDestination;
    }

    public bool IsMoving()
    {
        return IsPathing && !IsPathGenerating;
    }

    public override void Start()
    {
        base.Start();
    }

    public override void Stop()
    {
        Stop();
        base.Stop();
    }

    public override void Dispose()
    {
        Stop();
        _vnavIpc?.Dispose();
        base.Dispose();
    }

    // Teleport using Lifestream if available
    public bool TeleportTo(string destination)
    {
        try
        {
            var lifestream = new EzIPC("Lifestream");
            if (lifestream.IsApiAvailable())
            {
                return lifestream.Call<bool>("ExecuteCommand", destination);
            }
        }
        catch (Exception ex)
        {
            DuoLog.Error($"Failed to teleport via Lifestream: {ex}");
        }
        return false;
    }

    // Aetheryte teleport
    public bool TeleportToAetheryte(uint aetheryteId)
    {
        try
        {
            var lifestream = new EzIPC("Lifestream");
            if (lifestream.IsApiAvailable())
            {
                return lifestream.Call<bool>("ExecuteCommand", $"aetheryte {aetheryteId}");
            }
        }
        catch (Exception ex)
        {
            DuoLog.Error($"Failed to teleport to aetheryte: {ex}");
        }
        return false;
    }
}
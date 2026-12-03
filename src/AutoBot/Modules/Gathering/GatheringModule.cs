using Dalamud.Plugin.Services;
using AutoBot.Modules.Navigation;
using ECommons.DalamudServices;
using System.Collections.Generic;
using System.Numerics;

namespace AutoBot.Modules.Gathering;

public class GatheringModule : ModuleBase
{
    public override string Name => "Gathering";

    // State
    public bool HasActiveTargets => _activeTargets.Count > 0;
    private readonly List<GatherTarget> _activeTargets = new();
    private long _itemsGatheredThisSession = 0;
    private DateTime _lastGatherTime = DateTime.MinValue;
    
    // AutoGather list management
    public List<GatherList> GatherLists { get; private set; } = new();
    public int ActiveListId { get; private set; } = -1;

    // Movement
    private NavigationModule? _navigation;

    public override void Initialize(AutoBot plugin)
    {
        base.Initialize(plugin);
        _navigation = plugin.Navigation;
        LoadGatherLists();
    }

    private void LoadGatherLists()
    {
        // Load from config
        foreach (var listConfig in Plugin.Config.Gathering.GatherLists)
        {
            if (listConfig.Enabled)
            {
                var list = new GatherList
                {
                    Id = listConfig.Id,
                    Name = listConfig.Name,
                    Priority = listConfig.Priority,
                    Items = listConfig.Items,
                    Conditions = listConfig.Conditions
                };
                GatherLists.Add(list);
            }
        }
        
        // Sort by priority
        GatherLists.Sort((a, b) => b.Priority.CompareTo(a.Priority));
    }

    public override void Start()
    {
        base.Start();
        
        // Select highest priority active list
        var activeList = GatherLists.Find(l => l.Enabled);
        if (activeList != null)
        {
            ActiveListId = activeList.Id;
            RefreshActiveTargets();
        }
    }

    public override void Stop()
    {
        base.Stop();
        _activeTargets.Clear();
        ActiveListId = -1;
        
        // Stop navigation
        _navigation?.Stop();
    }

    public override void Update(IFramework framework)
    {
        if (!IsRunning || IsPaused)
            return;

        try
        {
            UpdateGathering();
        }
        catch (Exception ex)
        {
            DuoLog.Error($"Error in gathering update: {ex}");
        }
    }

    private void UpdateGathering()
    {
        // Check if we're currently gathering
        if (Svc.Condition[ConditionFlag.Gathering])
        {
            _lastGatherTime = DateTime.Now;
            return;
        }

        // Check if we need to move to next target
        if (_activeTargets.Count > 0)
        {
            var target = _activeTargets[0];
            
            // Check if we're at the target
            var player = Svc.ClientState.LocalPlayer;
            if (player != null)
            {
                var distance = Vector3.Distance(player.Position, target.Position);
                
                if (distance < 3f)
                {
                    // At target, interact with node
                    InteractWithNode(target);
                }
                else if (!_navigation!.IsMoving())
                {
                    // Move to target
                    _navigation.MoveTo(target.Position);
                }
            }
        }
        else
        {
            // No active targets, refresh
            RefreshActiveTargets();
        }
    }

    private void RefreshActiveTargets()
    {
        _activeTargets.Clear();
        
        if (ActiveListId < 0)
            return;

        var list = GatherLists.Find(l => l.Id == ActiveListId);
        if (list == null)
            return;

        // Find nearby nodes for items in the list
        foreach (var item in list.Items)
        {
            if (!ShouldGatherItem(item))
                continue;

            var nodes = FindNodesForItem(item);
            foreach (var node in nodes)
            {
                _activeTargets.Add(new GatherTarget
                {
                    ItemId = item.ItemId,
                    ItemName = item.ItemName,
                    Position = node.Position,
                    TerritoryId = node.TerritoryId,
                    NodeId = node.NodeId,
                    IsCollectable = item.IsCollectable,
                    RequiredQuantity = item.Quantity
                });
            }
        }

        // Sort by distance
        var player = Svc.ClientState.LocalPlayer;
        if (player != null)
        {
            _activeTargets.Sort((a, b) => 
                Vector3.Distance(player.Position, a.Position)
                .CompareTo(Vector3.Distance(player.Position, b.Position)));
        }
    }

    private bool ShouldGatherItem(GatherItemConfig item)
    {
        // Check conditions
        foreach (var condition in ActiveList?.Conditions ?? new())
        {
            if (!CheckCondition(condition))
                return false;
        }
        return true;
    }

    private bool CheckCondition(GatherConditionConfig condition)
    {
        switch (condition.Type)
        {
            case ConditionType.Time:
                var now = DateTime.Now.TimeOfDay;
                if (condition.StartTime.HasValue && now < condition.StartTime.Value)
                    return false;
                if (condition.EndTime.HasValue && now > condition.EndTime.Value)
                    return false;
                break;
                
            case ConditionType.Weather:
                // Check current weather
                var currentWeather = GetCurrentWeather();
                if (condition.WeatherIds.Count > 0 && !condition.WeatherIds.Contains(currentWeather))
                    return false;
                break;
        }
        return true;
    }

    private int GetCurrentWeather()
    {
        // This would use the weather system from GatherBuddy
        return 0; // Placeholder
    }

    private List<NodeInfo> FindNodesForItem(GatherItemConfig item)
    {
        var nodes = new List<NodeInfo>();
        
        // This would query the game data for node locations
        // For now, return empty list - would be implemented with Lumina data
        
        return nodes;
    }

    private void InteractWithNode(GatherTarget target)
    {
        // Target the node
        var objects = Svc.Objects;
        foreach (var obj in objects)
        {
            if (obj.ObjectKind == Dalamud.Game.ClientState.Objects.Enums.ObjectKind.GatheringPoint 
                && obj.DataId == target.NodeId)
            {
                Svc.Targets.Target = obj;
                
                // Interact
                if (Svc.Targets.Target != null)
                {
                    // Use action to gather
                    var actionId = GetGatherAction(target.ItemId);
                    if (actionId > 0)
                    {
                        Svc.GameGui.ExecuteAction(actionId);
                        _itemsGatheredThisSession++;
                        _lastGatherTime = DateTime.Now;
                    }
                }
                break;
            }
        }
    }

    private uint GetGatherAction(uint itemId)
    {
        // Determine the correct gathering action based on item/type
        // This would use the action data from GatherBuddy
        return 0; // Placeholder
    }

    public long GetItemsGatheredThisSession()
    {
        var count = _itemsGatheredThisSession;
        _itemsGatheredThisSession = 0;
        return count;
    }

    public override void Dispose()
    {
        Stop();
        base.Dispose();
    }

    // Data structures
    public class GatherList
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public int Priority { get; set; }
        public List<GatherItemConfig> Items { get; set; } = new();
        public List<GatherConditionConfig> Conditions { get; set; } = new();
        public bool Enabled => Items.Count > 0;
    }

    public class GatherTarget
    {
        public uint ItemId { get; set; }
        public string ItemName { get; set; } = "";
        public Vector3 Position { get; set; }
        public uint TerritoryId { get; set; }
        public uint NodeId { get; set; }
        public bool IsCollectable { get; set; }
        public int RequiredQuantity { get; set; }
    }

    public class NodeInfo
    {
        public uint NodeId { get; set; }
        public Vector3 Position { get; set; }
        public uint TerritoryId { get; set; }
    }
}
using Dalamud.Plugin.Services;
using AutoBot.Modules.Navigation;
using ECommons.DalamudServices;
using System.Collections.Generic;
using FFXIVClientStructs.FFXIV.Client.Game;

namespace AutoBot.Modules.Crafting;

public class CraftingModule : ModuleBase
{
    public override string Name => "Crafting";

    // State
    public bool IsCrafting => Svc.Condition[ConditionFlag.Crafting];
    public bool IsEnduranceRunning { get; private set; } = false;
    public bool AllListsCompleted { get; private set; } = false;
    public long ItemsCraftedThisSession { get; private set; } = 0;
    
    // Lists
    public List<CraftList> CraftLists { get; private set; } = new();
    public List<int> ActiveListIds { get; private set; } = new();
    
    // Endurance
    public uint EnduranceRecipeId { get; private set; } = 0;
    public int EnduranceTargetQuantity { get; private set; } = 0;
    public int EnduranceCraftedCount { get; private set; } = 0;

    // Solver
    public SolverType ActiveSolver { get; private set; } = SolverType.Standard;

    public override void Initialize(AutoBot plugin)
    {
        base.Initialize(plugin);
        LoadCraftLists();
    }

    private void LoadCraftLists()
    {
        foreach (var listConfig in Plugin.Config.Crafting.CraftLists)
        {
            if (listConfig.Enabled)
            {
                var list = new CraftList
                {
                    Id = listConfig.Id,
                    Name = listConfig.Name,
                    Priority = listConfig.Priority,
                    Items = listConfig.Items,
                    Options = listConfig.Options
                };
                CraftLists.Add(list);
            }
        }
        
        CraftLists.Sort((a, b) => b.Priority.CompareTo(a.Priority));
    }

    public override void Start()
    {
        base.Start();
        AllListsCompleted = false;
    }

    public void StartLists(List<int> listIds)
    {
        ActiveListIds = listIds;
        AllListsCompleted = false;
        Start();
    }

    public void StartEndurance()
    {
        var endurance = Plugin.Config.Crafting.Endurance;
        if (endurance.Enabled && endurance.RecipeId > 0)
        {
            EnduranceRecipeId = endurance.RecipeId;
            EnduranceTargetQuantity = endurance.TargetQuantity;
            EnduranceCraftedCount = 0;
            IsEnduranceRunning = true;
            Start();
        }
    }

    public void StopEndurance()
    {
        IsEnduranceRunning = false;
        EnduranceRecipeId = 0;
        EnduranceTargetQuantity = 0;
    }

    public void StopLists()
    {
        ActiveListIds.Clear();
        AllListsCompleted = true;
    }

    public override void Stop()
    {
        base.Stop();
        IsEnduranceRunning = false;
        EnduranceRecipeId = 0;
        ActiveListIds.Clear();
    }

    public override void Update(IFramework framework)
    {
        if (!IsRunning || IsPaused)
            return;

        try
        {
            UpdateCrafting();
        }
        catch (Exception ex)
        {
            DuoLog.Error($"Error in crafting update: {ex}");
        }
    }

    private void UpdateCrafting()
    {
        if (IsEnduranceRunning)
        {
            UpdateEndurance();
        }
        else if (ActiveListIds.Count > 0)
        {
            UpdateCraftLists();
        }
    }

    private void UpdateEndurance()
    {
        if (!IsCrafting)
        {
            // Not currently crafting, start next craft
            if (EnduranceTargetQuantity > 0 && EnduranceCraftedCount >= EnduranceTargetQuantity)
            {
                DuoLog.Information($"Endurance target reached: {EnduranceCraftedCount}/{EnduranceTargetQuantity}");
                IsEnduranceRunning = false;
                return;
            }

            // Check inventory space
            if (!HasInventorySpace())
            {
                DuoLog.Warning("Inventory full, stopping endurance");
                IsEnduranceRunning = false;
                return;
            }

            // Start crafting the recipe
            if (StartCraft(EnduranceRecipeId))
            {
                EnduranceCraftedCount++;
                ItemsCraftedThisSession++;
            }
        }
    }

    private void UpdateCraftLists()
    {
        if (ActiveListIds.Count == 0)
        {
            AllListsCompleted = true;
            return;
        }

        var currentListId = ActiveListIds[0];
        var list = CraftLists.Find(l => l.Id == currentListId);
        
        if (list == null)
        {
            ActiveListIds.RemoveAt(0);
            return;
        }

        if (IsListCompleted(list))
        {
            DuoLog.Information($"Craft list completed: {list.Name}");
            ActiveListIds.RemoveAt(0);
            return;
        }

        if (!IsCrafting)
        {
            // Find next item to craft
            var nextItem = GetNextCraftItem(list);
            if (nextItem != null)
            {
                if (StartCraft(nextItem.RecipeId))
                {
                    ItemsCraftedThisSession++;
                    nextItem.CraftedCount++;
                }
            }
        }
    }

    private bool IsListCompleted(CraftList list)
    {
        return list.Items.All(item => item.CraftedCount >= item.Quantity);
    }

    private CraftItem? GetNextCraftItem(CraftList list)
    {
        return list.Items.Find(item => item.CraftedCount < item.Quantity);
    }

    private bool StartCraft(uint recipeId)
    {
        try
        {
            // Open crafting log
            if (!IsCraftingLogOpen())
            {
                OpenCraftingLog();
                return false; // Wait for next update
            }

            // Select recipe
            if (!SelectRecipe(recipeId))
            {
                return false;
            }

            // Start synthesis
            return StartSynthesis();
        }
        catch (Exception ex)
        {
            DuoLog.Error($"Failed to start craft for recipe {recipeId}: {ex}");
            return false;
        }
    }

    private bool IsCraftingLogOpen()
    {
        // Check if crafting log addon is visible
        return Svc.GameGui.GetAddonByName("RecipeNote", out _);
    }

    private void OpenCraftingLog()
    {
        // Use action to open crafting log
        var action = ActionManager.Instance()->GetAction(10017); // Crafting Log action
        if (action != null)
        {
            ActionManager.Instance()->UseAction(action->ActionID);
        }
    }

    private bool SelectRecipe(uint recipeId)
    {
        // This would interact with the RecipeNote addon
        // For now, placeholder
        return true;
    }

    private bool StartSynthesis()
    {
        // Use the synthesis action
        var action = ActionManager.Instance()->GetAction(5); // Synthesis
        if (action != null)
        {
            ActionManager.Instance()->UseAction(action->ActionID);
            return true;
        }
        return false;
    }

    private bool HasInventorySpace()
    {
        var inventory = Svc.ClientState.LocalPlayer?.GetInventoryContainer();
        if (inventory == null)
            return false;

        var usedSlots = inventory.Count(x => x.ItemId != 0);
        var totalSlots = inventory.Count(x => x.IsUnlocked);
        return usedSlots < totalSlots - 2; // Keep 2 slots free
    }

    public bool AllListsCompleted()
    {
        return AllListsCompleted;
    }

    public bool IsEnduranceComplete()
    {
        return !IsEnduranceRunning && EnduranceRecipeId > 0;
    }

    public long GetItemsCraftedThisSession()
    {
        var count = ItemsCraftedThisSession;
        ItemsCraftedThisSession = 0;
        return count;
    }

    public override void Dispose()
    {
        Stop();
        base.Dispose();
    }

    // Data structures
    public class CraftList
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public int Priority { get; set; }
        public List<CraftItem> Items { get; set; } = new();
        public CraftListOptions Options { get; set; } = new();
    }

    public class CraftItem
    {
        public uint RecipeId { get; set; }
        public string RecipeName { get; set; } = "";
        public int Quantity { get; set; } = 1;
        public int CraftedCount { get; set; } = 0;
        public bool HQ { get; set; } = false;
        public bool Collectable { get; set; } = false;
        public int MinCollectability { get; set; } = 0;
        public List<CraftItemOption> Options { get; set; } = new();
    }

    public class CraftItemOption
    {
        public string Key { get; set; } = "";
        public string Value { get; set; } = "";
    }
}
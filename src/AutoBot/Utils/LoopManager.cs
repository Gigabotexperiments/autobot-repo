using Dalamud.Plugin.Services;
using AutoBot.Modules.Gathering;
using AutoBot.Modules.Crafting;
using AutoBot.Modules.Retainer;
using AutoBot.Modules.Navigation;
using ECommons.DalamudServices;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AutoBot.Utils;

public enum LoopPhase
{
    Idle,
    Gathering,
    ReturningHome,
    ArrivedHome,
    Crafting,
    DepositingItems,
    AssigningVentures,
    GCDelivery,
    RepairingGear,
    RestockingConsumables,
    SellingJunk,
    StoringArmoire,
    StoringDresser,
    ExitingHousing,
    CheckingLoop,
    Error,
    Stopped
}

public class LoopManager
{
    private readonly AutoBot _plugin;
    
    public LoopPhase CurrentPhase { get; private set; } = LoopPhase.Idle;
    public LoopPhase PreviousPhase { get; private set; } = LoopPhase.Idle;
    
    public bool IsRunning { get; private set; } = false;
    public bool IsPaused { get; private set; } = false;
    
    public DateTime PhaseStartTime { get; private set; } = DateTime.Now;
    public DateTime LoopStartTime { get; private set; } = DateTime.Now;
    public int LoopIteration { get; private set; } = 0;
    public int TotalIterations { get; private set; } = 0;
    
    public int ConsecutiveErrors { get; private set; } = 0;
    public DateTime LastErrorTime { get; private set; } = DateTime.MinValue;
    public string LastErrorMessage { get; private set; } = "";
    
    // Statistics
    public long ItemsGathered { get; private set; } = 0;
    public long ItemsCrafted { get; private set; } = 0;
    public long GilEarned { get; private set; } = 0;
    public int VenturesCompleted { get; private set; } = 0;
    
    // Phase timeouts
    private readonly Dictionary<LoopPhase, TimeSpan> _phaseTimeouts = new()
    {
        { LoopPhase.Gathering, TimeSpan.FromHours(2) },
        { LoopPhase.ReturningHome, TimeSpan.FromMinutes(10) },
        { LoopPhase.Crafting, TimeSpan.FromHours(4) },
        { LoopPhase.DepositingItems, TimeSpan.FromMinutes(5) },
        { LoopPhase.AssigningVentures, TimeSpan.FromMinutes(5) },
        { LoopPhase.GCDelivery, TimeSpan.FromMinutes(5) },
        { LoopPhase.RepairingGear, TimeSpan.FromMinutes(3) },
        { LoopPhase.RestockingConsumables, TimeSpan.FromMinutes(3) },
        { LoopPhase.SellingJunk, TimeSpan.FromMinutes(3) },
        { LoopPhase.StoringArmoire, TimeSpan.FromMinutes(2) },
        { LoopPhase.StoringDresser, TimeSpan.FromMinutes(2) },
        { LoopPhase.ExitingHousing, TimeSpan.FromMinutes(3) }
    };

    public LoopManager(AutoBot plugin)
    {
        _plugin = plugin;
    }

    public void Start()
    {
        if (IsRunning)
            return;

        IsRunning = true;
        IsPaused = false;
        LoopIteration = 0;
        ConsecutiveErrors = 0;
        LoopStartTime = DateTime.Now;
        
        TransitionToPhase(LoopPhase.Gathering);
        DuoLog.Information("AutoBot loop started");
    }

    public void Stop()
    {
        if (!IsRunning)
            return;

        IsRunning = false;
        IsPaused = false;
        TransitionToPhase(LoopPhase.Stopped);
        DuoLog.Information("AutoBot loop stopped");
    }

    public void Pause()
    {
        if (!IsRunning || IsPaused)
            return;

        IsPaused = true;
        DuoLog.Information("AutoBot loop paused");
    }

    public void Resume()
    {
        if (!IsRunning || !IsPaused)
            return;

        IsPaused = false;
        DuoLog.Information("AutoBot loop resumed");
    }

    public void Update(IFramework framework)
    {
        if (!IsRunning || IsPaused)
            return;

        try
        {
            // Check phase timeout
            CheckPhaseTimeout();

            // Execute current phase logic
            ExecutePhase();

            // Check for loop continuation
            CheckLoopContinuation();
        }
        catch (Exception ex)
        {
            HandleError(ex);
        }
    }

    private void ExecutePhase()
    {
        switch (CurrentPhase)
        {
            case LoopPhase.Gathering:
                ExecuteGatheringPhase();
                break;
            case LoopPhase.ReturningHome:
                ExecuteReturningHomePhase();
                break;
            case LoopPhase.ArrivedHome:
                ExecuteArrivedHomePhase();
                break;
            case LoopPhase.Crafting:
                ExecuteCraftingPhase();
                break;
            case LoopPhase.DepositingItems:
                ExecuteDepositingPhase();
                break;
            case LoopPhase.AssigningVentures:
                ExecuteAssignVenturesPhase();
                break;
            case LoopPhase.GCDelivery:
                ExecuteGCDeliveryPhase();
                break;
            case LoopPhase.RepairingGear:
                ExecuteRepairPhase();
                break;
            case LoopPhase.RestockingConsumables:
                ExecuteRestockPhase();
                break;
            case LoopPhase.SellingJunk:
                ExecuteSellJunkPhase();
                break;
            case LoopPhase.StoringArmoire:
                ExecuteArmoirePhase();
                break;
            case LoopPhase.StoringDresser:
                ExecuteDresserPhase();
                break;
            case LoopPhase.ExitingHousing:
                ExecuteExitHousingPhase();
                break;
            case LoopPhase.CheckingLoop:
                ExecuteCheckLoopPhase();
                break;
            case LoopPhase.Error:
                ExecuteErrorPhase();
                break;
        }
    }

    private void ExecuteGatheringPhase()
    {
        if (!_plugin.Config.Gathering.Enabled)
        {
            TransitionToPhase(LoopPhase.ReturningHome);
            return;
        }

        // Check if gathering module is running
        if (!_plugin.Gathering.IsRunning)
        {
            _plugin.Gathering.Start();
        }

        // Check transition conditions
        var conditions = _plugin.Config.LoopConditions;
        
        // Check inventory full
        var inventory = Svc.ClientState.LocalPlayer?.GetInventoryContainer();
        if (inventory != null)
        {
            var usedSlots = inventory.Count(x => x.ItemId != 0);
            var totalSlots = inventory.Count(x => x.IsUnlocked);
            var percentFull = (float)usedSlots / totalSlots * 100;
            
            if (percentFull >= conditions.InventoryFullThresholdPercent)
            {
                DuoLog.Information($"Inventory {percentFull:F1}% full, returning home");
                TransitionToPhase(LoopPhase.ReturningHome);
                return;
            }
        }

        // Check if no more targets
        if (conditions.ReturnOnNoTargets && !_plugin.Gathering.HasActiveTargets())
        {
            DuoLog.Information("No active gather targets, returning home");
            TransitionToPhase(LoopPhase.ReturningHome);
            return;
        }

        // Check max gather time
        if (DateTime.Now - PhaseStartTime > conditions.MaxGatherTime)
        {
            DuoLog.Information("Max gather time reached, returning home");
            TransitionToPhase(LoopPhase.ReturningHome);
            return;
        }

        // Update stats
        ItemsGathered += _plugin.Gathering.GetItemsGatheredThisSession();
    }

    private void ExecuteReturningHomePhase()
    {
        var housing = _plugin.Config.Retainers.Housing;
        
        if (!housing.Enabled || !housing.AutoEnter)
        {
            // No housing configured, skip to crafting or depositing
            if (_plugin.Config.LoopConditions.AutoStartCraftingOnArrival && _plugin.Config.Crafting.Enabled)
            {
                TransitionToPhase(LoopPhase.Crafting);
            }
            else
            {
                TransitionToPhase(LoopPhase.DepositingItems);
            }
            return;
        }

        // Use housing module to return to inn room/apartment/house
        if (!_plugin.Retainers.IsReturningHome)
        {
            _plugin.Retainers.ReturnToHousing(housing.PreferredHousing);
        }

        // Check if arrived
        if (_plugin.Retainers.HasArrivedAtHousing)
        {
            TransitionToPhase(LoopPhase.ArrivedHome);
        }
    }

    private void ExecuteArrivedHomePhase()
    {
        var conditions = _plugin.Config.LoopConditions;
        
        if (conditions.AutoStartCraftingOnArrival && _plugin.Config.Crafting.Enabled)
        {
            TransitionToPhase(LoopPhase.Crafting);
        }
        else
        {
            TransitionToPhase(LoopPhase.DepositingItems);
        }
    }

    private void ExecuteCraftingPhase()
    {
        if (!_plugin.Config.Crafting.Enabled)
        {
            TransitionToPhase(LoopPhase.DepositingItems);
            return;
        }

        // Check if crafting module is running
        if (!_plugin.Crafting.IsRunning)
        {
            var listIds = _plugin.Config.LoopConditions.EnabledCraftingListIds;
            if (listIds.Count > 0)
            {
                _plugin.Crafting.StartLists(listIds);
            }
            else if (_plugin.Config.Crafting.Endurance.Enabled)
            {
                _plugin.Crafting.StartEndurance();
            }
        }

        // Check transition conditions
        var conditions = _plugin.Config.LoopConditions;
        
        // Check inventory full of crafted items
        var inventory = Svc.ClientState.LocalPlayer?.GetInventoryContainer();
        if (inventory != null)
        {
            var usedSlots = inventory.Count(x => x.ItemId != 0);
            var totalSlots = inventory.Count(x => x.IsUnlocked);
            var percentFull = (float)usedSlots / totalSlots * 100;
            
            if (percentFull >= conditions.CraftInventoryThresholdPercent)
            {
                DuoLog.Information($"Inventory {percentFull:F1}% full during crafting, stopping");
                
                if (conditions.StopEnduranceOnInventoryFull)
                    _plugin.Crafting.StopEndurance();
                if (conditions.StopListOnInventoryFull)
                    _plugin.Crafting.StopLists();
                
                TransitionToPhase(LoopPhase.DepositingItems);
                return;
            }
        }

        // Check if crafting lists completed
        if (_plugin.Crafting.AllListsCompleted())
        {
            DuoLog.Information("All crafting lists completed");
            TransitionToPhase(LoopPhase.DepositingItems);
            return;
        }

        // Check endurance completion
        if (_plugin.Config.Crafting.Endurance.Enabled && _plugin.Crafting.IsEnduranceComplete())
        {
            DuoLog.Information("Endurance crafting complete");
            _plugin.Crafting.StopEndurance();
            TransitionToPhase(LoopPhase.DepositingItems);
            return;
        }

        // Check max craft time
        if (DateTime.Now - PhaseStartTime > conditions.MaxCraftTime)
        {
            DuoLog.Information("Max craft time reached");
            TransitionToPhase(LoopPhase.DepositingItems);
            return;
        }

        // Update stats
        ItemsCrafted += _plugin.Crafting.GetItemsCraftedThisSession();
    }

    private void ExecuteDepositingPhase()
    {
        if (!_plugin.Retainers.IsDepositing)
        {
            _plugin.Retainers.DepositAllItems();
        }

        if (_plugin.Retainers.DepositComplete)
        {
            var conditions = _plugin.Config.LoopConditions;
            
            if (conditions.AutoAssignVentures)
            {
                TransitionToPhase(LoopPhase.AssigningVentures);
            }
            else if (conditions.AutoGCDelivery)
            {
                TransitionToPhase(LoopPhase.GCDelivery);
            }
            else
            {
                TransitionToPhase(LoopPhase.CheckingLoop);
            }
        }
    }

    private void ExecuteAssignVenturesPhase()
    {
        if (!_plugin.Retainers.IsAssigningVentures)
        {
            _plugin.Retainers.AssignAllVentures();
        }

        if (_plugin.Retainers.VentureAssignmentComplete)
        {
            var conditions = _plugin.Config.LoopConditions;
            
            if (conditions.AutoGCDelivery)
            {
                TransitionToPhase(LoopPhase.GCDelivery);
            }
            else
            {
                TransitionToPhase(LoopPhase.CheckingLoop);
            }
        }
    }

    private void ExecuteGCDeliveryPhase()
    {
        if (!_plugin.Retainers.IsDoingGCDelivery)
        {
            _plugin.Retainers.DoGCDelivery();
        }

        if (_plugin.Retainers.GCDeliveryComplete)
        {
            var conditions = _plugin.Config.LoopConditions;
            
            if (conditions.AutoRepairGear)
            {
                TransitionToPhase(LoopPhase.RepairingGear);
            }
            else if (conditions.AutoRestockConsumables)
            {
                TransitionToPhase(LoopPhase.RestockingConsumables);
            }
            else
            {
                TransitionToPhase(LoopPhase.CheckingLoop);
            }
        }
    }

    private void ExecuteRepairPhase()
    {
        if (!_plugin.Retainers.IsRepairing)
        {
            _plugin.Retainers.RepairAllGear();
        }

        if (_plugin.Retainers.RepairComplete)
        {
            var conditions = _plugin.Config.LoopConditions;
            
            if (conditions.AutoRestockConsumables)
            {
                TransitionToPhase(LoopPhase.RestockingConsumables);
            }
            else if (conditions.AutoSellJunk)
            {
                TransitionToPhase(LoopPhase.SellingJunk);
            }
            else if (conditions.AutoArmoire)
            {
                TransitionToPhase(LoopPhase.StoringArmoire);
            }
            else if (conditions.AutoDresser)
            {
                TransitionToPhase(LoopPhase.StoringDresser);
            }
            else
            {
                TransitionToPhase(LoopPhase.ExitingHousing);
            }
        }
    }

    private void ExecuteRestockPhase()
    {
        if (!_plugin.Retainers.IsRestocking)
        {
            _plugin.Retainers.RestockConsumables();
        }

        if (_plugin.Retainers.RestockComplete)
        {
            var conditions = _plugin.Config.LoopConditions;
            
            if (conditions.AutoSellJunk)
            {
                TransitionToPhase(LoopPhase.SellingJunk);
            }
            else if (conditions.AutoArmoire)
            {
                TransitionToPhase(LoopPhase.StoringArmoire);
            }
            else if (conditions.AutoDresser)
            {
                TransitionToPhase(LoopPhase.StoringDresser);
            }
            else
            {
                TransitionToPhase(LoopPhase.ExitingHousing);
            }
        }
    }

    private void ExecuteSellJunkPhase()
    {
        if (!_plugin.Retainers.IsSellingJunk)
        {
            _plugin.Retainers.SellJunkItems();
        }

        if (_plugin.Retainers.SellComplete)
        {
            var conditions = _plugin.Config.LoopConditions;
            
            if (conditions.AutoArmoire)
            {
                TransitionToPhase(LoopPhase.StoringArmoire);
            }
            else if (conditions.AutoDresser)
            {
                TransitionToPhase(LoopPhase.StoringDresser);
            }
            else
            {
                TransitionToPhase(LoopPhase.ExitingHousing);
            }
        }
    }

    private void ExecuteArmoirePhase()
    {
        if (!_plugin.Retainers.IsStoringArmoire)
        {
            _plugin.Retainers.StoreArmoireItems();
        }

        if (_plugin.Retainers.ArmoireComplete)
        {
            var conditions = _plugin.Config.LoopConditions;
            
            if (conditions.AutoDresser)
            {
                TransitionToPhase(LoopPhase.StoringDresser);
            }
            else
            {
                TransitionToPhase(LoopPhase.ExitingHousing);
            }
        }
    }

    private void ExecuteDresserPhase()
    {
        if (!_plugin.Retainers.IsStoringDresser)
        {
            _plugin.Retainers.StoreDresserItems();
        }

        if (_plugin.Retainers.DresserComplete)
        {
            TransitionToPhase(LoopPhase.ExitingHousing);
        }
    }

    private void ExecuteExitHousingPhase()
    {
        var housing = _plugin.Config.Retainers.Housing;
        
        if (housing.Enabled && housing.AutoExit)
        {
            if (!_plugin.Retainers.IsExitingHousing)
            {
                _plugin.Retainers.ExitHousing();
            }

            if (_plugin.Retainers.HasExitedHousing)
            {
                TransitionToPhase(LoopPhase.CheckingLoop);
            }
        }
        else
        {
            TransitionToPhase(LoopPhase.CheckingLoop);
        }
    }

    private void ExecuteCheckLoopPhase()
    {
        var conditions = _plugin.Config.LoopConditions;
        
        // Check if we should continue looping
        if (conditions.LoopIndefinitely || LoopIteration < conditions.MaxLoopIterations)
        {
            LoopIteration++;
            TotalIterations++;
            TransitionToPhase(LoopPhase.Gathering);
        }
        else
        {
            DuoLog.Information($"Loop completed {TotalIterations} iterations, stopping");
            Stop();
        }
    }

    private void ExecuteErrorPhase()
    {
        var conditions = _plugin.Config.LoopConditions;
        
        if (DateTime.Now - LastErrorTime > conditions.ErrorCooldown)
        {
            ConsecutiveErrors = 0;
            
            if (conditions.PauseOnError)
            {
                Pause();
            }
            else
            {
                TransitionToPhase(LoopPhase.CheckingLoop);
            }
        }
    }

    private void TransitionToPhase(LoopPhase newPhase)
    {
        if (CurrentPhase == newPhase)
            return;

        PreviousPhase = CurrentPhase;
        CurrentPhase = newPhase;
        PhaseStartTime = DateTime.Now;
        
        DuoLog.Information($"Loop phase: {PreviousPhase} -> {CurrentPhase}");
        
        // Notify UI
        _plugin.Config.NotifyModified();
        
        // Send notification if enabled
        if (_plugin.Config.Notifications.NotifyPhaseChange)
        {
            NotifyPhaseChange(CurrentPhase);
        }
    }

    private void CheckPhaseTimeout()
    {
        if (_phaseTimeouts.TryGetValue(CurrentPhase, out var timeout))
        {
            if (DateTime.Now - PhaseStartTime > timeout)
            {
                HandleError(new TimeoutException($"Phase {CurrentPhase} timed out after {timeout}"));
            }
        }
    }

    private void CheckLoopContinuation()
    {
        // Additional checks for loop continuation
        if (CurrentPhase == LoopPhase.Gathering && !_plugin.Config.Gathering.Enabled)
        {
            TransitionToPhase(LoopPhase.ReturningHome);
        }
    }

    private void HandleError(Exception ex)
    {
        ConsecutiveErrors++;
        LastErrorTime = DateTime.Now;
        LastErrorMessage = ex.Message;
        
        DuoLog.Error($"Loop error ({ConsecutiveErrors}): {ex}");
        
        var conditions = _plugin.Config.LoopConditions;
        
        if (ConsecutiveErrors >= conditions.MaxConsecutiveErrors)
        {
            DuoLog.Error($"Max consecutive errors reached ({conditions.MaxConsecutiveErrors}), stopping loop");
            Stop();
            return;
        }

        if (conditions.PauseOnError)
        {
            TransitionToPhase(LoopPhase.Error);
        }
        else
        {
            TransitionToPhase(LoopPhase.CheckingLoop);
        }
        
        if (_plugin.Config.Notifications.NotifyErrors)
        {
            NotifyError(ex.Message);
        }
    }

    private void NotifyPhaseChange(LoopPhase phase)
    {
        if (_plugin.Config.Notifications.EnableToastNotifications)
        {
            Svc.Toasts.ShowInfo($"AutoBot: {phase}");
        }
        
        if (_plugin.Config.Notifications.EnableChatNotifications)
        {
            Svc.Chat.Print($"[AutoBot] Phase: {phase}");
        }
    }

    private void NotifyError(string message)
    {
        if (_plugin.Config.Notifications.EnableToastNotifications)
        {
            Svc.Toasts.ShowError($"AutoBot Error: {message}");
        }
        
        if (_plugin.Config.Notifications.EnableChatNotifications)
        {
            Svc.Chat.Print($"[AutoBot] Error: {message}");
        }
    }

    public TimeSpan GetPhaseDuration()
    {
        return DateTime.Now - PhaseStartTime;
    }

    public TimeSpan GetLoopDuration()
    {
        return DateTime.Now - LoopStartTime;
    }

    public double GetPhaseProgress()
    {
        if (_phaseTimeouts.TryGetValue(CurrentPhase, out var timeout))
        {
            var elapsed = GetPhaseDuration().TotalSeconds;
            return Math.Min(elapsed / timeout.TotalSeconds, 1.0);
        }
        return 0.0;
    }

    public string GetStatusText()
    {
        return $"{CurrentPhase} (Iteration {LoopIteration}/{(_plugin.Config.LoopConditions.MaxLoopIterations > 0 ? _plugin.Config.LoopConditions.MaxLoopIterations.ToString() : "∞")})";
    }
}
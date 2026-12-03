using Dalamud.Plugin.Services;
using AutoBot.Modules.Navigation;
using ECommons.DalamudServices;
using ECommons.EzIpcManager;
using System.Collections.Generic;

namespace AutoBot.Modules.Retainer;

public class RetainerModule : ModuleBase
{
    public override string Name => "Retainer";

    // State
    public bool IsReturningHome { get; private set; } = false;
    public bool HasArrivedAtHousing { get; private set; } = false;
    public bool IsExitingHousing { get; private set; } = false;
    public bool HasExitedHousing { get; private set; } = false;
    public bool IsDepositing { get; private set; } = false;
    public bool DepositComplete { get; private set; } = false;
    public bool IsAssigningVentures { get; private set; } = false;
    public bool VentureAssignmentComplete { get; private set; } = false;
    public bool IsDoingGCDelivery { get; private set; } = false;
    public bool GCDeliveryComplete { get; private set; } = false;
    public bool IsRepairing { get; private set; } = false;
    public bool RepairComplete { get; private set; } = false;
    public bool IsRestocking { get; private set; } = false;
    public bool RestockComplete { get; private set; } = false;
    public bool IsSellingJunk { get; private set; } = false;
    public bool SellComplete { get; private set; } = false;
    public bool IsStoringArmoire { get; private set; } = false;
    public bool ArmoireComplete { get; private set; } = false;
    public bool IsStoringDresser { get; private set; } = false;
    public bool DresserComplete { get; private set; } = false;

    // AutoRetainer IPC
    private EzIPC _autoRetainerIpc = null!;
    private bool _autoRetainerAvailable = false;

    public override void Initialize(AutoBot plugin)
    {
        base.Initialize(plugin);
        InitializeAutoRetainerIPC();
    }

    private void InitializeAutoRetainerIPC()
    {
        try
        {
            _autoRetainerIpc = new EzIPC("AutoRetainer");
            _autoRetainerAvailable = _autoRetainerIpc.IsApiAvailable();
            
            if (_autoRetainerAvailable)
            {
                DuoLog.Information("AutoRetainer IPC connected successfully");
            }
            else
            {
                DuoLog.Warning("AutoRetainer IPC not available - retainer features limited");
            }
        }
        catch (Exception ex)
        {
            DuoLog.Error($"Failed to initialize AutoRetainer IPC: {ex}");
            _autoRetainerAvailable = false;
        }
    }

    public override void Start()
    {
        base.Start();
        ResetState();
    }

    private void ResetState()
    {
        IsReturningHome = false;
        HasArrivedAtHousing = false;
        IsExitingHousing = false;
        HasExitedHousing = false;
        IsDepositing = false;
        DepositComplete = false;
        IsAssigningVentures = false;
        VentureAssignmentComplete = false;
        IsDoingGCDelivery = false;
        GCDeliveryComplete = false;
        IsRepairing = false;
        RepairComplete = false;
        IsRestocking = false;
        RestockComplete = false;
        IsSellingJunk = false;
        SellComplete = false;
        IsStoringArmoire = false;
        ArmoireComplete = false;
        IsStoringDresser = false;
        DresserComplete = false;
    }

    public override void Update(IFramework framework)
    {
        if (!IsRunning || IsPaused)
            return;

        try
        {
            // Check if we're at a summoning bell for retainer interactions
            CheckRetainerAvailability();
        }
        catch (Exception ex)
        {
            DuoLog.Error($"Error in retainer update: {ex}");
        }
    }

    private void CheckRetainerAvailability()
    {
        // Check if we're at a summoning bell
        var condition = Svc.Condition[ConditionFlag.OccupiedSummoningBell];
        // Update state based on conditions
    }

    // ============ HOUSING ============

    public void ReturnToHousing(AutoBotConfig.HousingType housingType)
    {
        if (IsReturningHome)
            return;

        IsReturningHome = true;
        HasArrivedAtHousing = false;

        try
        {
            if (_autoRetainerAvailable)
            {
                // Use AutoRetainer's housing functions
                switch (housingType)
                {
                    case AutoBotConfig.HousingType.InnRoom:
                        _autoRetainerIpc.Call("EnterInnRoom");
                        break;
                    case AutoBotConfig.HousingType.Apartment:
                        _autoRetainerIpc.Call("EnterApartment");
                        break;
                    case AutoBotConfig.HousingType.FCEstate:
                        _autoRetainerIpc.Call("EnterFCEstate");
                        break;
                    case AutoBotConfig.HousingType.PersonalEstate:
                        _autoRetainerIpc.Call("EnterPersonalEstate");
                        break;
                }
            }
            else
            {
                // Fallback: use Lifestream or manual navigation
                UseLifestreamForHousing(housingType);
            }
        }
        catch (Exception ex)
        {
            DuoLog.Error($"Failed to return to housing: {ex}");
            IsReturningHome = false;
        }
    }

    private void UseLifestreamForHousing(AutoBotConfig.HousingType housingType)
    {
        var lifestream = new EzIPC("Lifestream");
        if (lifestream.IsApiAvailable())
        {
            string command = housingType switch
            {
                AutoBotConfig.HousingType.InnRoom => "inn",
                AutoBotConfig.HousingType.Apartment => "apartment",
                AutoBotConfig.HousingType.FCEstate => "fc",
                AutoBotConfig.HousingType.PersonalEstate => "house",
                _ => "inn"
            };
            lifestream.Call("ExecuteCommand", command);
        }
    }

    public void ExitHousing()
    {
        if (IsExitingHousing)
            return;

        IsExitingHousing = true;
        HasExitedHousing = false;

        try
        {
            if (_autoRetainerAvailable)
            {
                _autoRetainerIpc.Call("ExitHousing");
            }
            else
            {
                // Use Lifestream to exit
                var lifestream = new EzIPC("Lifestream");
                if (lifestream.IsApiAvailable())
                {
                    lifestream.Call("ExecuteCommand", "exit");
                }
            }
        }
        catch (Exception ex)
        {
            DuoLog.Error($"Failed to exit housing: {ex}");
            IsExitingHousing = false;
        }
    }

    // ============ RETAINER INTERACTIONS ============

    public void DepositAllItems()
    {
        if (IsDepositing)
            return;

        IsDepositing = true;
        DepositComplete = false;

        try
        {
            if (_autoRetainerAvailable)
            {
                _autoRetainerIpc.Call("DepositAllItems");
            }
            else
            {
                // Manual deposit logic would go here
                DepositComplete = true;
            }
        }
        catch (Exception ex)
        {
            DuoLog.Error($"Failed to deposit items: {ex}");
            IsDepositing = false;
            DepositComplete = true;
        }
    }

    public void AssignAllVentures()
    {
        if (IsAssigningVentures)
            return;

        IsAssigningVentures = true;
        VentureAssignmentComplete = false;

        try
        {
            if (_autoRetainerAvailable)
            {
                _autoRetainerIpc.Call("AssignAllVentures");
            }
            else
            {
                VentureAssignmentComplete = true;
            }
        }
        catch (Exception ex)
        {
            DuoLog.Error($"Failed to assign ventures: {ex}");
            IsAssigningVentures = false;
            VentureAssignmentComplete = true;
        }
    }

    public void DoGCDelivery()
    {
        if (IsDoingGCDelivery)
            return;

        IsDoingGCDelivery = true;
        GCDeliveryComplete = false;

        try
        {
            if (_autoRetainerAvailable)
            {
                _autoRetainerIpc.Call("DoGCDelivery");
            }
            else
            {
                GCDeliveryComplete = true;
            }
        }
        catch (Exception ex)
        {
            DuoLog.Error($"Failed to do GC delivery: {ex}");
            IsDoingGCDelivery = false;
            GCDeliveryComplete = true;
        }
    }

    public void RepairAllGear()
    {
        if (IsRepairing)
            return;

        IsRepairing = true;
        RepairComplete = false;

        try
        {
            if (_autoRetainerAvailable)
            {
                _autoRetainerIpc.Call("RepairAllGear");
            }
            else
            {
                RepairComplete = true;
            }
        }
        catch (Exception ex)
        {
            DuoLog.Error($"Failed to repair gear: {ex}");
            IsRepairing = false;
            RepairComplete = true;
        }
    }

    public void RestockConsumables()
    {
        if (IsRestocking)
            return;

        IsRestocking = true;
        RestockComplete = false;

        try
        {
            if (_autoRetainerAvailable)
            {
                _autoRetainerIpc.Call("RestockConsumables");
            }
            else
            {
                RestockComplete = true;
            }
        }
        catch (Exception ex)
        {
            DuoLog.Error($"Failed to restock consumables: {ex}");
            IsRestocking = false;
            RestockComplete = true;
        }
    }

    public void SellJunkItems()
    {
        if (IsSellingJunk)
            return;

        IsSellingJunk = true;
        SellComplete = false;

        try
        {
            if (_autoRetainerAvailable)
            {
                _autoRetainerIpc.Call("SellJunkItems");
            }
            else
            {
                SellComplete = true;
            }
        }
        catch (Exception ex)
        {
            DuoLog.Error($"Failed to sell junk items: {ex}");
            IsSellingJunk = false;
            SellComplete = true;
        }
    }

    public void StoreArmoireItems()
    {
        if (IsStoringArmoire)
            return;

        IsStoringArmoire = true;
        ArmoireComplete = false;

        try
        {
            if (_autoRetainerAvailable)
            {
                _autoRetainerIpc.Call("StoreArmoireItems");
            }
            else
            {
                ArmoireComplete = true;
            }
        }
        catch (Exception ex)
        {
            DuoLog.Error($"Failed to store armoire items: {ex}");
            IsStoringArmoire = false;
            ArmoireComplete = true;
        }
    }

    public void StoreDresserItems()
    {
        if (IsStoringDresser)
            return;

        IsStoringDresser = true;
        DresserComplete = false;

        try
        {
            if (_autoRetainerAvailable)
            {
                _autoRetainerIpc.Call("StoreDresserItems");
            }
            else
            {
                DresserComplete = true;
            }
        }
        catch (Exception ex)
        {
            DuoLog.Error($"Failed to store dresser items: {ex}");
            IsStoringDresser = false;
            DresserComplete = true;
        }
    }

    // ============ STATE CHECKS (called from IPC callbacks or polling) ============

    public void OnHousingEntered()
    {
        IsReturningHome = false;
        HasArrivedAtHousing = true;
    }

    public void OnHousingExited()
    {
        IsExitingHousing = false;
        HasExitedHousing = true;
    }

    public void OnDepositComplete()
    {
        IsDepositing = false;
        DepositComplete = true;
    }

    public void OnVentureAssignmentComplete()
    {
        IsAssigningVentures = false;
        VentureAssignmentComplete = true;
    }

    public void OnGCDeliveryComplete()
    {
        IsDoingGCDelivery = false;
        GCDeliveryComplete = true;
    }

    public void OnRepairComplete()
    {
        IsRepairing = false;
        RepairComplete = true;
    }

    public void OnRestockComplete()
    {
        IsRestocking = false;
        RestockComplete = true;
    }

    public void OnSellComplete()
    {
        IsSellingJunk = false;
        SellComplete = true;
    }

    public void OnArmoireComplete()
    {
        IsStoringArmoire = false;
        ArmoireComplete = true;
    }

    public void OnDresserComplete()
    {
        IsStoringDresser = false;
        DresserComplete = true;
    }

    public override void Dispose()
    {
        base.Dispose();
        _autoRetainerIpc?.Dispose();
    }
}
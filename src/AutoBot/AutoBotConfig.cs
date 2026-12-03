using Dalamud.Plugin;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Numerics;
using ECommons.Configuration;

namespace AutoBot;

public class AutoBotConfig : IEzConfig
{
    // Version for migration
    public int ConfigVersion { get; set; } = 1;

    // ============ LOOP SETTINGS ============
    public bool LoopEnabled { get; set; } = false;
    public LoopConditions LoopConditions { get; set; } = new();

    // ============ MODULE SETTINGS ============
    public GatheringConfig Gathering { get; set; } = new();
    public CraftingConfig Crafting { get; set; } = new();
    public RetainerConfig Retainers { get; set; } = new();
    public NavigationConfig Navigation { get; set; } = new();

    // ============ UI SETTINGS ============
    public UIConfig UI { get; set; } = new();

    // ============ NOTIFICATION SETTINGS ============
    public NotificationConfig Notifications { get; set; } = new();

    // ============ ADVANCED ============
    public bool DebugMode { get; set; } = false;
    public bool VerboseLogging { get; set; } = false;

    // Static load/save methods
    public static AutoBotConfig Load(IDalamudPluginInterface pluginInterface)
    {
        var configFile = pluginInterface.ConfigFile;
        if (File.Exists(configFile.FullName))
        {
            try
            {
                var json = File.ReadAllText(configFile.FullName);
                var config = JsonConvert.DeserializeObject<AutoBotConfig>(json) ?? new AutoBotConfig();
                config.Migrate();
                return config;
            }
            catch (Exception ex)
            {
                DuoLog.Error($"Failed to load config, using defaults: {ex}");
            }
        }
        return new AutoBotConfig();
    }

    public void Save(IDalamudPluginInterface pluginInterface)
    {
        var configFile = pluginInterface.ConfigFile;
        var directory = configFile.Directory;
        if (!directory.Exists)
            directory.Create();

        var json = JsonConvert.SerializeObject(this, Formatting.Indented, new JsonSerializerSettings
        {
            NullValueHandling = NullValueHandling.Ignore,
            DefaultValueHandling = DefaultValueHandling.Ignore
        });
        File.WriteAllText(configFile.FullName, json);
    }

    public void SaveIfDirty(ILocalFile configFile)
    {
        if (IsDirty)
        {
            Save(Svc.PluginInterface);
            IsDirty = false;
        }
    }

    public void SaveIfDirty(bool force = false)
    {
        if (IsDirty || force)
        {
            Save(Svc.PluginInterface);
            IsDirty = false;
        }
    }

    [JsonIgnore]
    public bool IsDirty { get; set; } = false;

    public void Migrate()
    {
        if (ConfigVersion < 1)
        {
            ConfigVersion = 1;
            IsDirty = true;
        }
    }

    public void NotifyModified() => IsDirty = true;
}

public class LoopConditions
{
    // Gather → Home triggers
    public int InventoryFullThresholdPercent { get; set; } = 90;
    public bool ReturnOnNoTargets { get; set; } = true;
    public TimeSpan MaxGatherTime { get; set; } = TimeSpan.FromHours(2);
    public bool ReturnOnDangerousConditions { get; set; } = true;

    // Home → Craft triggers
    public bool AutoStartCraftingOnArrival { get; set; } = true;
    public List<int> EnabledCraftingListIds { get; set; } = new();
    public bool RequireAllMaterials { get; set; } = false;

    // Craft → Retainer triggers
    public int CraftInventoryThresholdPercent { get; set; } = 80;
    public bool StopEnduranceOnInventoryFull { get; set; } = true;
    public bool StopListOnInventoryFull { get; set; } = true;
    public TimeSpan MaxCraftTime { get; set; } = TimeSpan.FromHours(4);

    // Retainer → Gather triggers
    public bool AutoAssignVentures { get; set; } = true;
    public bool AutoGCDelivery { get; set; } = true;
    public bool AutoRepairGear { get; set; } = true;
    public bool AutoRestockConsumables { get; set; } = true;
    public bool AutoSellJunk { get; set; } = false;
    public bool AutoArmoire { get; set; } = false;
    public bool AutoDresser { get; set; } = false;
    public TimeSpan RetainerProcessTimeout { get; set; } = TimeSpan.FromMinutes(10);

    // General loop settings
    public bool PauseOnError { get; set; } = true;
    public int MaxConsecutiveErrors { get; set; } = 3;
    public TimeSpan ErrorCooldown { get; set; } = TimeSpan.FromMinutes(5);
    public bool LoopIndefinitely { get; set; } = true;
    public int MaxLoopIterations { get; set; } = 0; // 0 = infinite
}

public class GatheringConfig
{
    public bool Enabled { get; set; } = true;

    // AutoGather lists
    public List<GatherListConfig> GatherLists { get; set; } = new();

    // General settings
    public bool UseTeleport { get; set; } = true;
    public bool UseAetherytes { get; set; } = true;
    public bool UseFlight { get; set; } = true;
    public bool UseMount { get; set; } = true;
    public bool UseSprint { get; set; } = true;

    // Fishing settings
    public FishingConfig Fishing { get; set; } = new();

    // Collectables
    public CollectablesConfig Collectables { get; set; } = new();

    // Repair/Restock
    public RepairRestockConfig RepairRestock { get; set; } = new();

    // Diadem
    public DiademConfig Diadem { get; set; } = new();

    // Safety
    public bool AvoidEnemies { get; set; } = true;
    public float EnemyAvoidanceRadius { get; set; } = 15f;
    public bool PauseOnPlayerNearby { get; set; } = false;
    public float PlayerNearbyRadius { get; set; } = 20f;
}

public class GatherListConfig
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public bool Enabled { get; set; } = true;
    public int Priority { get; set; } = 0;
    public List<GatherItemConfig> Items { get; set; } = new();
    public List<GatherConditionConfig> Conditions { get; set; } = new();
}

public class GatherItemConfig
{
    public uint ItemId { get; set; }
    public string ItemName { get; set; } = "";
    public int Quantity { get; set; } = 1;
    public bool IsCollectable { get; set; } = false;
    public int CollectableRating { get; set; } = 0;
    public GatheringType GatheringType { get; set; } = GatheringType.Mining;
    public List<uint> NodeIds { get; set; } = new();
    public List<uint> TerritoryIds { get; set; } = new();
}

public class GatherConditionConfig
{
    public ConditionType Type { get; set; } = ConditionType.Time;
    public TimeSpan? StartTime { get; set; }
    public TimeSpan? EndTime { get; set; }
    public List<int> WeatherIds { get; set; } = new();
    public List<string> WeatherNames { get; set; } = new();
    public bool RequireAllConditions { get; set; } = true;
}

public enum ConditionType
{
    Time,
    Weather,
    NodeUptime,
    HiddenNode,
    EphemeralNode
}

public enum GatheringType
{
    Mining,
    Botany,
    Fishing,
    Spearfishing
}

public class FishingConfig
{
    public bool AutoHook { get; set; } = false;
    public bool AutoMooch { get; set; } = true;
    public bool UsePatience { get; set; } = true;
    public bool UsePatience2 { get; set; } = false;
    public bool AutoChum { get; set; } = false;
    public int MaxFishPerSpot { get; set; } = 0; // 0 = unlimited
    public bool UseSpearfishing { get; set; } = false;
    public bool AutoGig { get; set; } = true;
    public int MinFishSize { get; set; } = 0;
}

public class CollectablesConfig
{
    public bool Enabled { get; set; } = true;
    public int MinCollectability { get; set; } = 600;
    public bool AutoTurnIn { get; set; } = true;
    public bool UseCollectableRotation { get; set; } = true;
    public string CollectableRotation { get; set; } = "Standard";
}

public class RepairRestockConfig
{
    public bool AutoRepair { get; set; } = true;
    public int RepairThresholdPercent { get; set; } = 30;
    public bool AutoRestockFood { get; set; } = true;
    public uint FoodItemId { get; set; } = 0;
    public int FoodThreshold { get; set; } = 5;
    public bool AutoRestockPotions { get; set; } = true;
    public uint PotionItemId { get; set; } = 0;
    public int PotionThreshold { get; set; } = 10;
    public bool AutoRestockBait { get; set; } = true;
    public List<uint> BaitItemIds { get; set; } = new();
    public int BaitThreshold { get; set; } = 20;
}

public class DiademConfig
{
    public bool Enabled { get; set; } = false;
    public bool AutoEnter { get; set; } = true;
    public bool AutoExit { get; set; } = true;
    public List<uint> TargetItems { get; set; } = new();
    public int EmergencyExitThreshold { get; set; } = 10; // % durability
}

public class CraftingConfig
{
    public bool Enabled { get; set; } = true;

    // Crafting lists
    public List<CraftListConfig> CraftLists { get; set; } = new();

    // Solver settings
    public SolverConfig Solver { get; set; } = new();

    // Endurance mode
    public EnduranceConfig Endurance { get; set; } = new();

    // Workshop
    public WorkshopConfig Workshop { get; set; } = new();

    // Repair/Restock
    public RepairRestockConfig RepairRestock { get; set; } = new();

    // General
    public bool UseQuickSynth { get; set; } = false;
    public bool AutoRepair { get; set; } = true;
    public int RepairThresholdPercent { get; set; } = 20;
}

public class CraftListConfig
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public bool Enabled { get; set; } = true;
    public int Priority { get; set; } = 0;
    public List<CraftItemConfig> Items { get; set; } = new();
    public CraftListOptions Options { get; set; } = new();
}

public class CraftItemConfig
{
    public uint RecipeId { get; set; }
    public string RecipeName { get; set; } = "";
    public int Quantity { get; set; } = 1;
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

public class CraftListOptions
{
    public bool Repair { get; set; } = true;
    public int RepairPercent { get; set; } = 20;
    public bool SkipIfEnough { get; set; } = false;
    public int SkipIfEnoughCount { get; set; } = 0;
    public bool UseSpecificSolver { get; set; } = false;
    public SolverType SolverType { get; set; } = SolverType.Standard;
    public int CustomSolverId { get; set; } = 0;
}

public enum SolverType
{
    Raphael,
    Expert,
    Standard,
    Macro,
    Script
}

public class SolverConfig
{
    public SolverType DefaultSolver { get; set; } = SolverType.Raphael;
    public RaphaelConfig Raphael { get; set; } = new();
    public ExpertConfig Expert { get; set; } = new();
    public StandardConfig Standard { get; set; } = new();
    public MacroConfig Macro { get; set; } = new();
    public ScriptConfig Script { get; set; } = new();
}

public class RaphaelConfig
{
    public string ExecutablePath { get; set; } = "";
    public int TimeoutMs { get; set; } = 5000;
    public bool UseCache { get; set; } = true;
    public int MaxSolutions { get; set; } = 10;
}

public class ExpertConfig
{
    public int ActiveProfileId { get; set; } = 0;
    public List<ExpertProfile> Profiles { get; set; } = new();
}

public class ExpertProfile
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public List<ExpertAction> Actions { get; set; } = new();
    public ExpertConditions Conditions { get; set; } = new();
}

public class ExpertAction
{
    public uint ActionId { get; set; }
    public string Name { get; set; } = "";
    public ExpertConditionType ConditionType { get; set; }
    public float ConditionValue { get; set; }
    public int Step { get; set; }
}

public class ExpertConditions
{
    public int MinProgress { get; set; } = 0;
    public int MaxProgress { get; set; } = 100;
    public int MinQuality { get; set; } = 0;
    public int MaxQuality { get; set; } = 100;
    public int MinDurability { get; set; } = 0;
    public int MaxCp { get; set; } = 600;
}

public enum ExpertConditionType
{
    Always,
    ProgressBelow,
    ProgressAbove,
    QualityBelow,
    QualityAbove,
    DurabilityBelow,
    CpAbove,
    ConditionGood,
    ConditionExcellent,
    ConditionPoor,
    StepEquals,
    StepGreaterThan,
    StepLessThan
}

public class StandardConfig
{
    public bool UseHqRotation { get; set; } = true;
    public bool UseQuickSynth { get; set; } = false;
}

public class MacroConfig
{
    public List<MacroEntry> Macros { get; set; } = new();
}

public class MacroEntry
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Content { get; set; } = "";
}

public class ScriptConfig
{
    public List<ScriptEntry> Scripts { get; set; } = new();
}

public class ScriptEntry
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Code { get; set; } = "";
}

public class EnduranceConfig
{
    public bool Enabled { get; set; } = false;
    public uint RecipeId { get; set; } = 0;
    public string RecipeName { get; set; } = "";
    public int TargetQuantity { get; set; } = 0; // 0 = infinite
    public bool HQ { get; set; } = false;
    public bool Collectable { get; set; } = false;
    public int MinCollectability { get; set; } = 0;
    public SolverType SolverType { get; set; } = SolverType.Standard;
    public int CustomSolverId { get; set; } = 0;
    public bool AutoRestock { get; set; } = true;
    public bool AutoRepair { get; set; } = true;
    public bool StopOnError { get; set; } = true;
}

public class WorkshopConfig
{
    public bool Enabled { get; set; } = false;
    public uint WorkshopId { get; set; } = 0;
    public bool AutoEnter { get; set; } = true;
    public bool AutoExit { get; set; } = true;
}

public class RetainerConfig
{
    public bool Enabled { get; set; } = true;

    // Retainer management
    public List<RetainerEntry> Retainers { get; set; } = new();

    // Venture settings
    public VentureConfig Ventures { get; set; } = new();

    // GC Handin
    public GCHandinConfig GCHandin { get; set; } = new();

    // Submarine/Voyage
    public SubmarineConfig Submarine { get; set; } = new();

    // Housing (HET)
    public HousingConfig Housing { get; set; } = new();

    // Item selling
    public ItemSellingConfig ItemSelling { get; set; } = new();

    // Armoire/Dresser
    public ArmoireConfig Armoire { get; set; } = new();
    public DresserConfig Dresser { get; set; } = new();

    // Multi-mode
    public MultiModeConfig MultiMode { get; set; } = new();
}

public class RetainerEntry
{
    public string Name { get; set; } = "";
    public uint RetainerId { get; set; } = 0;
    public bool Enabled { get; set; } = true;
    public List<VentureAssignment> VentureAssignments { get; set; } = new();
    public bool AutoDeposit { get; set; } = true;
    public bool AutoWithdraw { get; set; } = false;
    public List<uint> WithdrawItemIds { get; set; } = new();
}

public class VentureAssignment
{
    public uint VentureId { get; set; }
    public int Priority { get; set; } = 0;
    public List<uint> TargetItemIds { get; set; } = new();
}

public class VentureConfig
{
    public bool AutoAssign { get; set; } = true;
    public bool OptimizeForRewards { get; set; } = true;
    public bool PrioritizeExperience { get; set; } = false;
    public bool PrioritizeGil { get; set; } = true;
    public bool PrioritizeItems { get; set; } = false;
    public List<uint> PreferredVentureIds { get; set; } = new();
    public List<uint> BlacklistedVentureIds { get; set; } = new();
    public int MinVentureLevel { get; set; } = 1;
    public int MaxVentureDuration { get; set; } = 24; // hours
}

public class GCHandinConfig
{
    public bool Enabled { get; set; } = true;
    public bool AutoHandin { get; set; } = true;
    public int MinSeals { get; set; } = 10000;
    public bool ExpertDelivery { get; set; } = true;
    public List<uint> HandinItemIds { get; set; } = new();
    public List<uint> BlacklistedItemIds { get; set; } = new();
}

public class SubmarineConfig
{
    public bool Enabled { get; set; } = false;
    public bool AutoDeploy { get; set; } = true;
    public bool AutoRepair { get; set; } = true;
    public int RepairThresholdPercent { get; set; } = 50;
    public List<SubmarinePlan> Plans { get; set; } = new();
}

public class SubmarinePlan
{
    public string Name { get; set; } = "";
    public List<uint> SubmarineIds { get; set; } = new();
    public List<uint> RouteIds { get; set; } = new();
    public bool Enabled { get; set; } = true;
}

public class HousingConfig
{
    public bool Enabled { get; set; } = true;
    public HousingType PreferredHousing { get; set; } = HousingType.InnRoom;
    public bool AutoEnter { get; set; } = true;
    public bool AutoExit { get; set; } = true;
    public uint HouseId { get; set; } = 0;
    public string HouseAddress { get; set; } = "";
}

public enum HousingType
{
    InnRoom,
    Apartment,
    FCEstate,
    PersonalEstate
}

public class ItemSellingConfig
{
    public bool Enabled { get; set; } = false;
    public bool AutoSell { get; set; } = false;
    public List<uint> SellItemIds { get; set; } = new();
    public List<uint> KeepItemIds { get; set; } = new();
    public int MinItemLevel { get; set; } = 0;
    public int MaxItemLevel { get; set; } = 0;
    public bool SellToRetainer { get; set; } = true;
    public bool SellToVendor { get; set; } = false;
}

public class ArmoireConfig
{
    public bool Enabled { get; set; } = false;
    public bool AutoStore { get; set; } = false;
    public List<uint> StoreItemIds { get; set; } = new();
}

public class DresserConfig
{
    public bool Enabled { get; set; } = false;
    public bool AutoStore { get; set; } = false;
    public List<uint> StoreItemIds { get; set; } = new();
}

public class MultiModeConfig
{
    public bool Enabled { get; set; } = false;
    public List<CharacterConfig> Characters { get; set; } = new();
    public bool AutoRelog { get; set; } = false;
    public TimeSpan RelogDelay { get; set; } = TimeSpan.FromSeconds(30);
}

public class CharacterConfig
{
    public string Name { get; set; } = "";
    public string World { get; set; } = "";
    public bool Enabled { get; set; } = true;
    public List<int> EnabledGatherListIds { get; set; } = new();
    public List<int> EnabledCraftListIds { get; set; } = new();
    public List<string> EnabledRetainerNames { get; set; } = new();
}

public class NavigationConfig
{
    public bool Enabled { get; set; } = true;
    public bool UseVNavmesh { get; set; } = true;
    public bool FlyMode { get; set; } = false;
    public bool AlignCameraToMovement { get; set; } = false;
    public bool ShowDebugPath { get; set; } = false;
    public float PathfindingTimeout { get; set; } = 30f;
    public float StuckThreshold { get; set; } = 5f;
    public int MaxRetryAttempts { get; set; } = 3;
}

public class UIConfig
{
    public bool ShowMainWindowOnStart { get; set; } = false;
    public bool MinimizeToTray { get; set; } = false;
    public Vector2 MainWindowPosition { get; set; } = new(100, 100);
    public Vector2 MainWindowSize { get; set; } = new(800, 600);
    public int SelectedTabIndex { get; set; } = 0;
    public bool CompactMode { get; set; } = false;
    public bool ShowTooltips { get; set; } = true;
    public float UIScaling { get; set; } = 1.0f;
}

public class NotificationConfig
{
    public bool EnableToastNotifications { get; set; } = true;
    public bool EnableChatNotifications { get; set; } = true;
    public bool NotifyLoopStart { get; set; } = true;
    public bool NotifyLoopStop { get; set; } = true;
    public bool NotifyPhaseChange { get; set; } = true;
    public bool NotifyErrors { get; set; } = true;
    public bool NotifyInventoryFull { get; set; } = true;
    public bool NotifyVentureComplete { get; set; } = true;
    public bool NotifyCraftComplete { get; set; } = true;
    public bool PlaySoundOnNotification { get; set; } = false;
    public string NotificationSound { get; set; } = "";
}
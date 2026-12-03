using Dalamud.Game.Command;
using Dalamud.Interface.Windowing;
using Dalamud.Plugin;
using Dalamud.Plugin.Services;
using AutoBot.Modules.Gathering;
using AutoBot.Modules.Crafting;
using AutoBot.Modules.Retainer;
using AutoBot.Modules.Navigation;
using AutoBot.UI;
using AutoBot.UI.Tabs;
using AutoBot.IPC;
using AutoBot.Utils;
using ECommons.DalamudServices;
using ECommons.Logging;

namespace AutoBot;

public sealed class AutoBot : IDalamudPlugin
{
    public const string InternalName = "AutoBot";
    public const string CommandName = "/autobot";

    public static string Name => InternalName;
    internal static readonly string Version = typeof(AutoBot).Assembly.GetName().Version?.ToString() ?? "1.0.0.0";

    public static AutoBotConfig Config { get; private set; } = null!;
    public static PluginLog Log { get; private set; } = null!;

    // Module instances
    public static GatheringModule Gathering { get; private set; } = null!;
    public static CraftingModule Crafting { get; private set; } = null!;
    public static RetainerModule Retainers { get; private set; } = null!;
    public static NavigationModule Navigation { get; private set; } = null!;

    // Loop manager
    public static LoopManager LoopManager { get; private set; } = null!;

    // IPC
    public static AutoBotIPC IPC { get; private set; } = null!;

    // UI
    private readonly WindowSystem _windowSystem = new(InternalName);
    private readonly MainWindow _mainWindow;
    private readonly LoopTab _loopTab;
    private readonly GatheringTab _gatheringTab;
    private readonly CraftingTab _craftingTab;
    private readonly RetainerTab _retainerTab;
    private readonly NavigationTab _navigationTab;
    private readonly SettingsTab _settingsTab;

    public AutoBot(IDalamudPluginInterface pluginInterface)
    {
        try
        {
            // Initialize Dalamud services
            Svc.PluginInterface = pluginInterface;
            Log = new PluginLog(InternalName);
            DuoLog.Information($"AutoBot v{Version} initializing...");

            // Load configuration
            Config = AutoBotConfig.Load(pluginInterface.ConfigFile);
            Config.Modified += () => Config.Save(pluginInterface.ConfigFile);

            // Initialize modules
            InitializeModules();

            // Initialize IPC
            IPC = new AutoBotIPC(this);

            // Initialize UI
            InitializeUI();

            // Register command
            Svc.Commands.AddHandler(CommandName, new CommandInfo(OnCommand)
            {
                HelpMessage = GetHelpMessage(),
                ShowInHelp = true
            });

            // Register update tick
            Svc.Framework.Update += OnFrameworkUpdate;

            // Register UI drawing
            Svc.PluginInterface.UiBuilder.Draw += DrawUI;
            Svc.PluginInterface.UiBuilder.OpenConfigUi += OpenSettings;
            Svc.PluginInterface.UiBuilder.OpenMainUi += ToggleMainWindow;

            // Check for vnavmesh
            CheckForVNavmesh();

            DuoLog.Information($"AutoBot v{Version} initialized successfully!");
        }
        catch (Exception ex)
        {
            DuoLog.Error($"Failed to initialize AutoBot: {ex}");
            ((IDisposable)this).Dispose();
            throw;
        }
    }

    private void InitializeModules()
    {
        DuoLog.Information("Initializing modules...");

        Navigation = new NavigationModule();
        Gathering = new GatheringModule(this);
        Crafting = new CraftingModule(this);
        Retainers = new RetainerModule(this);
        LoopManager = new LoopManager(this);

        DuoLog.Information("All modules initialized");
    }

    private void InitializeUI()
    {
        _loopTab = new LoopTab(this);
        _gatheringTab = new GatheringTab(this);
        _craftingTab = new CraftingTab(this);
        _retainerTab = new RetainerTab(this);
        _navigationTab = new NavigationTab(this);
        _settingsTab = new SettingsTab(this);

        _mainWindow = new MainWindow(this);

        _windowSystem.AddWindow(_mainWindow);
        _windowSystem.AddWindow(_loopTab);
        _windowSystem.AddWindow(_gatheringTab);
        _windowSystem.AddWindow(_craftingTab);
        _windowSystem.AddWindow(_retainerTab);
        _windowSystem.AddWindow(_navigationTab);
        _windowSystem.AddWindow(_settingsTab);
    }

    private void CheckForVNavmesh()
    {
        var plugins = Svc.PluginInterface.InstalledPlugins;
        foreach (var plugin in plugins)
        {
            if (plugin.InternalName.Contains("vnavmesh", StringComparison.OrdinalIgnoreCase) && plugin.IsLoaded)
            {
                DuoLog.Information("vnavmesh detected - navigation features enabled");
                return;
            }
        }
        DuoLog.Warning("vnavmesh not found or not loaded - auto-navigation will not work. Please install vnavmesh plugin.");
    }

    private void OnFrameworkUpdate(IFramework framework)
    {
        try
        {
            Config.SaveIfDirty();

            // Update modules
            Navigation.Update(framework);
            Gathering.Update(framework);
            Crafting.Update(framework);
            Retainers.Update(framework);

            // Update loop manager (handles the main automation loop)
            if (Config.LoopEnabled)
            {
                LoopManager.Update(framework);
            }
        }
        catch (Exception ex)
        {
            DuoLog.Error($"Error in framework update: {ex}");
        }
    }

    private void DrawUI()
    {
        _windowSystem.Draw();
    }

    private void OnCommand(string command, string arguments)
    {
        var args = arguments.Split(' ', StringSplitOptions.RemoveEmptyEntries);

        if (args.Length == 0)
        {
            ToggleMainWindow();
            return;
        }

        var subCommand = args[0].ToLowerInvariant();

        switch (subCommand)
        {
            case "loop":
            case "start":
                if (args.Length > 1 && args[1].ToLowerInvariant() == "stop")
                {
                    Config.LoopEnabled = false;
                    LoopManager.Stop();
                    DuoLog.Information("AutoBot loop stopped");
                }
                else
                {
                    Config.LoopEnabled = true;
                    LoopManager.Start();
                    DuoLog.Information("AutoBot loop started");
                }
                break;

            case "stop":
                Config.LoopEnabled = false;
                LoopManager.Stop();
                DuoLog.Information("AutoBot loop stopped");
                break;

            case "gather":
                Config.Gathering.Enabled = !Config.Gathering.Enabled;
                DuoLog.Information($"Gathering {(Config.Gathering.Enabled ? "enabled" : "disabled")}");
                break;

            case "craft":
                Config.Crafting.Enabled = !Config.Crafting.Enabled;
                DuoLog.Information($"Crafting {(Config.Crafting.Enabled ? "enabled" : "disabled")}");
                break;

            case "retainer":
            case "retainers":
                Config.Retainers.Enabled = !Config.Retainers.Enabled;
                DuoLog.Information($"Retainers {(Config.Retainers.Enabled ? "enabled" : "disabled")}");
                break;

            case "settings":
            case "config":
                OpenSettings();
                break;

            case "help":
                Svc.Chat.Print(GetHelpMessage());
                break;

            default:
                ToggleMainWindow();
                break;
        }
    }

    private void ToggleMainWindow() => _mainWindow.IsOpen = !_mainWindow.IsOpen;

    private void OpenSettings() => _settingsTab.IsOpen = true;

    private string GetHelpMessage() => $"""
        AutoBot v{Version} - Unified FFXIV Automation
        
        Commands:
        /autobot                    - Toggle main window
        /autobot loop [start|stop]  - Start/stop the automation loop
        /autobot gather             - Toggle gathering module
        /autobot craft              - Toggle crafting module
        /autobot retainer           - Toggle retainer module
        /autobot settings           - Open settings window
        /autobot help               - Show this help
        
        The main window (/autobot) contains tabs for:
        - Loop Control: Start/stop loop, view status & statistics
        - Gathering: Configure gather lists, conditions, auto-gather
        - Crafting: Configure craft lists, solvers, endurance mode
        - Retainers: Configure ventures, GC handins, housing access
        - Navigation: vnavmesh status and pathfinding debug
        - Settings: General configuration and loop conditions
        """;

    public void Dispose()
    {
        DuoLog.Information("Disposing AutoBot...");

        Config?.SaveIfDirty(force: true);

        // Stop loop first
        LoopManager?.Stop();

        // Dispose modules
        Retainers?.Dispose();
        Crafting?.Dispose();
        Gathering?.Dispose();
        Navigation?.Dispose();

        // Dispose IPC
        IPC?.Dispose();

        // Unregister events
        Svc.Framework.Update -= OnFrameworkUpdate;
        Svc.PluginInterface.UiBuilder.Draw -= DrawUI;
        Svc.PluginInterface.UiBuilder.OpenConfigUi -= OpenSettings;
        Svc.PluginInterface.UiBuilder.OpenMainUi -= ToggleMainWindow;

        // Remove command
        Svc.Commands.RemoveHandler(CommandName);

        // Dispose UI
        _windowSystem.RemoveAllWindows();

        DuoLog.Information("AutoBot disposed");
    }
}
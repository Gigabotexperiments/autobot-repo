using Dalamud.Interface.Windowing;
using ImGuiNET;
using System.Numerics;
using AutoBot.UI.Tabs;

namespace AutoBot.UI;

public class MainWindow : Window, IDisposable
{
    private readonly AutoBot _plugin;
    private readonly LoopTab _loopTab;
    private readonly GatheringTab _gatheringTab;
    private readonly CraftingTab _craftingTab;
    private readonly RetainerTab _retainerTab;
    private readonly NavigationTab _navigationTab;
    private readonly SettingsTab _settingsTab;
    private readonly HelpTab _helpTab;

    private int _selectedTab = 0;
    private readonly string[] _tabNames = 
    {
        "Loop Control",
        "Gathering",
        "Crafting",
        "Retainers",
        "Navigation",
        "Settings",
        "Help & Guide"
    };

    public MainWindow(AutoBot plugin) : base("AutoBot##MainWindow")
    {
        _plugin = plugin;
        
        // Get tab instances from plugin
        _loopTab = new LoopTab(plugin);
        _gatheringTab = new GatheringTab(plugin);
        _craftingTab = new CraftingTab(plugin);
        _retainerTab = new RetainerTab(plugin);
        _navigationTab = new NavigationTab(plugin);
        _settingsTab = new SettingsTab(plugin);
        _helpTab = new HelpTab(plugin);

        SizeConstraints = new WindowSizeConstraints
        {
            MinimumSize = new Vector2(600, 400),
            MaximumSize = new Vector2(1200, 900)
        };
        
        Size = new Vector2(_plugin.Config.UI.MainWindowSize.X, _plugin.Config.UI.MainWindowSize.Y);
        Position = new Vector2(_plugin.Config.UI.MainWindowPosition.X, _plugin.Config.UI.MainWindowPosition.Y);
        
        Flags = ImGuiWindowFlags.NoScrollbar | ImGuiWindowFlags.NoScrollWithMouse;
    }

    public override void Draw()
    {
        // Save window position/size
        _plugin.Config.UI.MainWindowPosition = Position;
        _plugin.Config.UI.MainWindowSize = Size;

        // Tab bar
        if (ImGui.BeginTabBar("##AutoBotTabs"))
        {
            for (int i = 0; i < _tabNames.Length; i++)
            {
                bool selected = _selectedTab == i;
                if (ImGui.BeginTabItem(_tabNames[i], ref selected))
                {
                    _selectedTab = i;
                    _plugin.Config.UI.SelectedTabIndex = i;
                    _plugin.Config.NotifyModified();
                    ImGui.EndTabItem();
                }
            }
            ImGui.EndTabBar();
        }

        // Tab content
        ImGui.Spacing();
        
        switch (_selectedTab)
        {
            case 0:
                DrawLoopTab();
                break;
            case 1:
                DrawGatheringTab();
                break;
            case 2:
                DrawCraftingTab();
                break;
            case 3:
                DrawRetainerTab();
                break;
            case 4:
                DrawNavigationTab();
                break;
            case 5:
                DrawSettingsTab();
                break;
            case 6:
                DrawHelpTab();
                break;
        }
    }

    private void DrawLoopTab()
    {
        _loopTab.DrawContent();
    }

    private void DrawGatheringTab()
    {
        _gatheringTab.DrawContent();
    }

    private void DrawCraftingTab()
    {
        _craftingTab.DrawContent();
    }

    private void DrawRetainerTab()
    {
        _retainerTab.DrawContent();
    }

    private void DrawNavigationTab()
    {
        _navigationTab.DrawContent();
    }

    private void DrawSettingsTab()
    {
        _settingsTab.DrawContent();
    }

    private void DrawHelpTab()
    {
        _helpTab.DrawContent();
    }

    public void Dispose()
    {
        _loopTab?.Dispose();
        _gatheringTab?.Dispose();
        _craftingTab?.Dispose();
        _retainerTab?.Dispose();
        _navigationTab?.Dispose();
        _settingsTab?.Dispose();
        _helpTab?.Dispose();
    }
}
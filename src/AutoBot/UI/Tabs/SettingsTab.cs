using Dalamud.Interface.Windowing;
using ImGuiNET;
using System.Numerics;

namespace AutoBot.UI.Tabs;

public class SettingsTab : Window, IDisposable
{
    private readonly AutoBot _plugin;

    public SettingsTab(AutoBot plugin) : base("AutoBot Settings##SettingsTab")
    {
        _plugin = plugin;
        SizeConstraints = new WindowSizeConstraints
        {
            MinimumSize = new Vector2(500, 300),
            MaximumSize = new Vector2(800, 600)
        };
        Flags = ImGuiWindowFlags.NoScrollbar;
        IsOpen = false;
    }

    public void DrawContent()
    {
        DrawGeneralSettings();
        ImGui.Separator();
        DrawLoopSettings();
        ImGui.Separator();
        DrawUISettings();
        ImGui.Separator();
        DrawNotificationSettings();
        ImGui.Separator();
        DrawAdvancedSettings();
        ImGui.Separator();
        DrawConfigManagement();
    }

    public override void Draw()
    {
        DrawContent();
    }

    private void DrawGeneralSettings()
    {
        if (!ImGui.CollapsingHeader("General Settings", ImGuiTreeNodeFlags.DefaultOpen))
            return;

        var config = _plugin.Config;

        ImGui.Indent();
        
        ImGui.Checkbox("Debug Mode", ref config.DebugMode);
        ImGui.Checkbox("Verbose Logging", ref config.VerboseLogging);
        
        ImGui.Spacing();
        
        if (ImGui.Button("Open Config Folder"))
        {
            System.Diagnostics.Process.Start("explorer.exe", _plugin.PluginInterface.ConfigDirectory.FullName);
        }
        ImGui.SameLine();
        if (ImGui.Button("Open Log Folder"))
        {
            System.Diagnostics.Process.Start("explorer.exe", _plugin.PluginInterface.LogDirectory.FullName);
        }

        ImGui.Unindent();
    }

    private void DrawLoopSettings()
    {
        if (!ImGui.CollapsingHeader("Loop Settings"))
            return;

        var loop = _plugin.Config.LoopConditions;

        ImGui.Indent();
        
        // Gather -> Home
        if (ImGui.CollapsingHeader("Gather -> Home Transition"))
        {
            ImGui.Indent();
            ImGui.SliderInt("Inventory Full Threshold %", ref loop.InventoryFullThresholdPercent, 50, 100);
            ImGui.Checkbox("Return on No Targets", ref loop.ReturnOnNoTargets);
            
            var maxGatherHours = (int)loop.MaxGatherTime.TotalHours;
            var maxGatherMinutes = (int)loop.MaxGatherTime.TotalMinutes % 60;
            if (ImGui.SliderInt("Max Gather Hours", ref maxGatherHours, 0, 24))
            {
                loop.MaxGatherTime = TimeSpan.FromHours(maxGatherHours) + TimeSpan.FromMinutes(maxGatherMinutes);
                _plugin.Config.NotifyModified();
            }
            if (ImGui.SliderInt("Max Gather Minutes", ref maxGatherMinutes, 0, 59))
            {
                loop.MaxGatherTime = TimeSpan.FromHours(maxGatherHours) + TimeSpan.FromMinutes(maxGatherMinutes);
                _plugin.Config.NotifyModified();
            }
            ImGui.Checkbox("Return on Dangerous Conditions", ref loop.ReturnOnDangerousConditions);
            ImGui.Unindent();
        }

        // Home -> Craft
        if (ImGui.CollapsingHeader("Home -> Craft Transition"))
        {
            ImGui.Indent();
            ImGui.Checkbox("Auto Start Crafting on Arrival", ref loop.AutoStartCraftingOnArrival);
            ImGui.Checkbox("Require All Materials", ref loop.RequireAllMaterials);
            if (ImGui.Button("Select Enabled Craft Lists"))
            {
                // Open list selector
            }
            ImGui.Text($"Enabled Lists: {loop.EnabledCraftingListIds.Count}");
            ImGui.Unindent();
        }

        // Craft -> Retainer
        if (ImGui.CollapsingHeader("Craft -> Retainer Transition"))
        {
            ImGui.Indent();
            ImGui.SliderInt("Craft Inventory Threshold %", ref loop.CraftInventoryThresholdPercent, 50, 100);
            ImGui.Checkbox("Stop Endurance on Inventory Full", ref loop.StopEnduranceOnInventoryFull);
            ImGui.Checkbox("Stop Lists on Inventory Full", ref loop.StopListOnInventoryFull);
            
            var maxCraftHours = (int)loop.MaxCraftTime.TotalHours;
            var maxCraftMinutes = (int)loop.MaxCraftTime.TotalMinutes % 60;
            if (ImGui.SliderInt("Max Craft Hours", ref maxCraftHours, 0, 24))
            {
                loop.MaxCraftTime = TimeSpan.FromHours(maxCraftHours) + TimeSpan.FromMinutes(maxCraftMinutes);
                _plugin.Config.NotifyModified();
            }
            if (ImGui.SliderInt("Max Craft Minutes", ref maxCraftMinutes, 0, 59))
            {
                loop.MaxCraftTime = TimeSpan.FromHours(maxCraftHours) + TimeSpan.FromMinutes(maxCraftMinutes);
                _plugin.Config.NotifyModified();
            }
            ImGui.Unindent();
        }

        // Retainer -> Gather
        if (ImGui.CollapsingHeader("Retainer -> Gather Transition"))
        {
            ImGui.Indent();
            ImGui.Checkbox("Auto Assign Ventures", ref loop.AutoAssignVentures);
            ImGui.Checkbox("Auto GC Delivery", ref loop.AutoGCDelivery);
            ImGui.Checkbox("Auto Repair Gear", ref loop.AutoRepairGear);
            ImGui.Checkbox("Auto Restock Consumables", ref loop.AutoRestockConsumables);
            ImGui.Checkbox("Auto Sell Junk", ref loop.AutoSellJunk);
            ImGui.Checkbox("Auto Armoire", ref loop.AutoArmoire);
            ImGui.Checkbox("Auto Dresser", ref loop.AutoDresser);
            
            var timeoutMinutes = (int)loop.RetainerProcessTimeout.TotalMinutes;
            if (ImGui.SliderInt("Retainer Process Timeout (minutes)", ref timeoutMinutes, 1, 60))
            {
                loop.RetainerProcessTimeout = TimeSpan.FromMinutes(timeoutMinutes);
                _plugin.Config.NotifyModified();
            }
            ImGui.Unindent();
        }

        // General
        if (ImGui.CollapsingHeader("General Loop Behavior"))
        {
            ImGui.Indent();
            ImGui.Checkbox("Pause on Error", ref loop.PauseOnError);
            ImGui.SliderInt("Max Consecutive Errors", ref loop.MaxConsecutiveErrors, 1, 10);
            
            var cooldownMinutes = (int)loop.ErrorCooldown.TotalMinutes;
            if (ImGui.SliderInt("Error Cooldown (minutes)", ref cooldownMinutes, 1, 60))
            {
                loop.ErrorCooldown = TimeSpan.FromMinutes(cooldownMinutes);
                _plugin.Config.NotifyModified();
            }
            
            ImGui.Checkbox("Loop Indefinitely", ref loop.LoopIndefinitely);
            if (!loop.LoopIndefinitely)
            {
                ImGui.Indent();
                ImGui.SliderInt("Max Iterations", ref loop.MaxLoopIterations, 1, 1000);
                ImGui.Unindent();
            }
            ImGui.Unindent();
        }

        ImGui.Unindent();
    }

    private void DrawUISettings()
    {
        if (!ImGui.CollapsingHeader("UI Settings"))
            return;

        var ui = _plugin.Config.UI;

        ImGui.Indent();
        
        ImGui.Checkbox("Show Main Window on Start", ref ui.ShowMainWindowOnStart);
        ImGui.Checkbox("Minimize to Tray", ref ui.MinimizeToTray);
        ImGui.Checkbox("Compact Mode", ref ui.CompactMode);
        ImGui.Checkbox("Show Tooltips", ref ui.ShowTooltips);
        
        ImGui.Spacing();
        
        ImGui.SliderFloat("UI Scaling", ref ui.UIScaling, 0.5f, 2.0f, "%.2f");
        
        ImGui.Unindent();
    }

    private void DrawNotificationSettings()
    {
        if (!ImGui.CollapsingHeader("Notification Settings"))
            return;

        var notif = _plugin.Config.Notifications;

        ImGui.Indent();
        
        ImGui.Checkbox("Enable Toast Notifications", ref notif.EnableToastNotifications);
        ImGui.Checkbox("Enable Chat Notifications", ref notif.EnableChatNotifications);
        
        ImGui.Spacing();
        ImGui.Separator();
        ImGui.Text("Notify On:");
        ImGui.Separator();
        
        ImGui.Checkbox("Loop Start", ref notif.NotifyLoopStart);
        ImGui.Checkbox("Loop Stop", ref notif.NotifyLoopStop);
        ImGui.Checkbox("Phase Change", ref notif.NotifyPhaseChange);
        ImGui.Checkbox("Errors", ref notif.NotifyErrors);
        ImGui.Checkbox("Inventory Full", ref notif.NotifyInventoryFull);
        ImGui.Checkbox("Venture Complete", ref notif.NotifyVentureComplete);
        ImGui.Checkbox("Craft Complete", ref notif.NotifyCraftComplete);
        
        ImGui.Spacing();
        
        ImGui.Checkbox("Play Sound", ref notif.PlaySoundOnNotification);
        if (notif.PlaySoundOnNotification)
        {
            ImGui.Indent();
            ImGui.InputText("Sound File", ref notif.NotificationSound, 256);
            ImGui.SameLine();
            if (ImGui.Button("Test"))
            {
                // Play test sound
            }
            ImGui.Unindent();
        }

        ImGui.Unindent();
    }

    private void DrawAdvancedSettings()
    {
        if (!ImGui.CollapsingHeader("Advanced Settings"))
            return;

        ImGui.Indent();
        
        ImGui.TextWrapped("These settings affect core plugin behavior. Change with caution.");
        ImGui.Spacing();
        
        if (ImGui.Button("Reset All Settings to Default"))
        {
            if (ImGui.BeginPopupModal("Confirm Reset##SettingsReset"))
            {
                ImGui.Text("Are you sure you want to reset ALL settings to default?");
                ImGui.Separator();
                
                if (ImGui.Button("Yes, Reset Everything"))
                {
                    _plugin.Config = new AutoBotConfig();
                    _plugin.Config.Save(_plugin.PluginInterface);
                    ImGui.CloseCurrentPopup();
                }
                ImGui.SameLine();
                if (ImGui.Button("Cancel"))
                {
                    ImGui.CloseCurrentPopup();
                }
                ImGui.EndPopup();
            }
            else
            {
                ImGui.OpenPopup("Confirm Reset##SettingsReset");
            }
        }
        
        ImGui.SameLine();
        if (ImGui.Button("Reload Config from Disk"))
        {
            _plugin.Config = AutoBotConfig.Load(_plugin.PluginInterface);
        }

        ImGui.Unindent();
    }

    private void DrawConfigManagement()
    {
        if (!ImGui.CollapsingHeader("Configuration Management"))
            return;

        ImGui.Indent();
        
        ImGui.Text("Import/Export Configuration");
        ImGui.Separator();
        
        if (ImGui.Button("Export Config to File"))
        {
            // Export to JSON file
            var dialog = new System.Windows.Forms.SaveFileDialog
            {
                Filter = "JSON Files (*.json)|*.json",
                FileName = "AutoBot_Config.json"
            };
            if (dialog.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                var json = Newtonsoft.Json.JsonConvert.SerializeObject(_plugin.Config, Newtonsoft.Json.Formatting.Indented);
                System.IO.File.WriteAllText(dialog.FileName, json);
            }
        }
        
        ImGui.SameLine();
        if (ImGui.Button("Import Config from File"))
        {
            var dialog = new System.Windows.Forms.OpenFileDialog
            {
                Filter = "JSON Files (*.json)|*.json"
            };
            if (dialog.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                var json = System.IO.File.ReadAllText(dialog.FileName);
                var imported = Newtonsoft.Json.JsonConvert.DeserializeObject<AutoBotConfig>(json);
                if (imported != null)
                {
                    _plugin.Config = imported;
                    _plugin.Config.Save(_plugin.PluginInterface);
                }
            }
        }

        ImGui.Spacing();
        ImGui.Separator();
        ImGui.Text("Migration from Other Plugins");
        ImGui.Separator();
        
        if (ImGui.Button("Import from GatherBuddy Reborn"))
        {
            // Import GatherBuddy settings
        }
        ImGui.SameLine();
        if (ImGui.Button("Import from Artisan"))
        {
            // Import Artisan settings
        }
        ImGui.SameLine();
        if (ImGui.Button("Import from AutoRetainer"))
        {
            // Import AutoRetainer settings
        }

        ImGui.Unindent();
    }

    public void Dispose() { }
}
using Dalamud.Interface.Windowing;
using ImGuiNET;
using AutoBot.Modules.Gathering;
using System.Numerics;

namespace AutoBot.UI.Tabs;

public class GatheringTab : Window, IDisposable
{
    private readonly AutoBot _plugin;

    public GatheringTab(AutoBot plugin) : base("AutoBot Gathering##GatheringTab")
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
        DrawGatherLists();
        ImGui.Separator();
        DrawGatheringSettings();
        ImGui.Separator();
        DrawFishingSettings();
        ImGui.Separator();
        DrawCollectablesSettings();
        ImGui.Separator();
        DrawRepairRestockSettings();
    }

    public override void Draw()
    {
        DrawContent();
    }

    private void DrawGatherLists()
    {
        ImGui.Text("Gather Lists");
        ImGui.Separator();

        var gathering = _plugin.Gathering;
        var config = _plugin.Config.Gathering;

        // Master toggle
        bool enabled = config.Enabled;
        if (ImGui.Checkbox("Enable Gathering Module", ref enabled))
        {
            config.Enabled = enabled;
            _plugin.Config.NotifyModified();
            
            if (enabled)
                gathering.Start();
            else
                gathering.Stop();
        }

        ImGui.Spacing();

        // List management
        if (ImGui.BeginTable("##GatherListsTable", 5, ImGuiTableFlags.Borders | ImGuiTableFlags.RowBg | ImGuiTableFlags.Resizable))
        {
            ImGui.TableSetupColumn("ID", ImGuiTableColumnFlags.WidthFixed, 40);
            ImGui.TableSetupColumn("Name", ImGuiTableColumnFlags.WidthStretch);
            ImGui.TableSetupColumn("Priority", ImGuiTableColumnFlags.WidthFixed, 80);
            ImGui.TableSetupColumn("Items", ImGuiTableColumnFlags.WidthFixed, 60);
            ImGui.TableSetupColumn("Actions", ImGuiTableColumnFlags.WidthFixed, 150);
            ImGui.TableHeadersRow();

            foreach (var list in gathering.GatherLists)
            {
                ImGui.TableNextRow();
                
                ImGui.TableSetColumnIndex(0);
                ImGui.Text(list.Id.ToString());
                
                ImGui.TableSetColumnIndex(1);
                bool listEnabled = list.Enabled;
                if (ImGui.Checkbox($"##enable_{list.Id}", ref listEnabled))
                {
                    // Toggle list
                }
                ImGui.SameLine();
                ImGui.Text(list.Name);
                
                ImGui.TableSetColumnIndex(2);
                ImGui.Text(list.Priority.ToString());
                
                ImGui.TableSetColumnIndex(3);
                ImGui.Text(list.Items.Count.ToString());
                
                ImGui.TableSetColumnIndex(4);
                if (ImGui.Button($"Edit##{list.Id}"))
                {
                    // Open list editor
                }
                ImGui.SameLine();
                if (ImGui.Button($"Delete##{list.Id}"))
                {
                    // Delete list
                }
            }
            ImGui.EndTable();
        }

        ImGui.Spacing();
        if (ImGui.Button("Add New List"))
        {
            // Open list creator
        }
        ImGui.SameLine();
        if (ImGui.Button("Import from GatherBuddy"))
        {
            // Import logic
        }
    }

    private void DrawGatheringSettings()
    {
        if (!ImGui.CollapsingHeader("General Settings", ImGuiTreeNodeFlags.DefaultOpen))
            return;

        var config = _plugin.Config.Gathering;

        ImGui.Indent();
        
        ImGui.Checkbox("Use Teleport", ref config.UseTeleport);
        ImGui.Checkbox("Use Aetherytes", ref config.UseAetherytes);
        ImGui.Checkbox("Use Flight", ref config.UseFlight);
        ImGui.Checkbox("Use Mount", ref config.UseMount);
        ImGui.Checkbox("Use Sprint", ref config.UseSprint);

        ImGui.Spacing();
        
        ImGui.Checkbox("Avoid Enemies", ref config.AvoidEnemies);
        if (config.AvoidEnemies)
        {
            ImGui.Indent();
            ImGui.SliderFloat("Avoidance Radius", ref config.EnemyAvoidanceRadius, 5f, 50f);
            ImGui.Unindent();
        }

        ImGui.Checkbox("Pause on Player Nearby", ref config.PauseOnPlayerNearby);
        if (config.PauseOnPlayerNearby)
        {
            ImGui.Indent();
            ImGui.SliderFloat("Player Detection Radius", ref config.PlayerNearbyRadius, 10f, 50f);
            ImGui.Unindent();
        }

        ImGui.Unindent();
    }

    private void DrawFishingSettings()
    {
        if (!ImGui.CollapsingHeader("Fishing Settings"))
            return;

        var fishing = _plugin.Config.Gathering.Fishing;

        ImGui.Indent();
        
        ImGui.Checkbox("Auto Hook", ref fishing.AutoHook);
        ImGui.Checkbox("Auto Mooch", ref fishing.AutoMooch);
        ImGui.Checkbox("Use Patience", ref fishing.UsePatience);
        ImGui.Checkbox("Use Patience II", ref fishing.UsePatience2);
        ImGui.Checkbox("Auto Chum", ref fishing.AutoChum);

        ImGui.Spacing();
        
        ImGui.Checkbox("Use Spearfishing", ref fishing.UseSpearfishing);
        if (fishing.UseSpearfishing)
        {
            ImGui.Indent();
            ImGui.Checkbox("Auto Gig", ref fishing.AutoGig);
            ImGui.SliderInt("Min Fish Size", ref fishing.MinFishSize, 0, 100);
            ImGui.Unindent();
        }

        ImGui.Spacing();
        
        ImGui.SliderInt("Max Fish Per Spot (0=unlimited)", ref fishing.MaxFishPerSpot, 0, 100);

        ImGui.Unindent();
    }

    private void DrawCollectablesSettings()
    {
        if (!ImGui.CollapsingHeader("Collectables Settings"))
            return;

        var collectables = _plugin.Config.Gathering.Collectables;

        ImGui.Indent();
        
        ImGui.Checkbox("Enable Collectables", ref collectables.Enabled);
        ImGui.SliderInt("Min Collectability", ref collectables.MinCollectability, 0, 1000);
        ImGui.Checkbox("Auto Turn-In", ref collectables.AutoTurnIn);
        ImGui.Checkbox("Use Collectable Rotation", ref collectables.UseCollectableRotation);
        
        if (collectables.UseCollectableRotation)
        {
            ImGui.Indent();
            ImGui.Combo("Rotation", ref _rotationIndex, new[] { "Standard", "High Quality", "Max Yield" }, 3);
            ImGui.Unindent();
        }

        ImGui.Unindent();
    }

    private int _rotationIndex = 0;

    private void DrawRepairRestockSettings()
    {
        if (!ImGui.CollapsingHeader("Repair & Restock Settings"))
            return;

        var repair = _plugin.Config.Gathering.RepairRestock;

        ImGui.Indent();
        
        ImGui.Checkbox("Auto Repair", ref repair.AutoRepair);
        if (repair.AutoRepair)
        {
            ImGui.Indent();
            ImGui.SliderInt("Repair Threshold %", ref repair.RepairThresholdPercent, 1, 100);
            ImGui.Unindent();
        }

        ImGui.Spacing();
        
        ImGui.Checkbox("Auto Restock Food", ref repair.AutoRestockFood);
        if (repair.AutoRestockFood)
        {
            ImGui.Indent();
            ImGui.InputScalar("Food Item ID", ImGuiDataType.U32, ref repair.FoodItemId);
            ImGui.SliderInt("Food Threshold", ref repair.FoodThreshold, 1, 99);
            ImGui.Unindent();
        }

        ImGui.Checkbox("Auto Restock Potions", ref repair.AutoRestockPotions);
        if (repair.AutoRestockPotions)
        {
            ImGui.Indent();
            ImGui.InputScalar("Potion Item ID", ImGuiDataType.U32, ref repair.PotionItemId);
            ImGui.SliderInt("Potion Threshold", ref repair.PotionThreshold, 1, 99);
            ImGui.Unindent();
        }

        ImGui.Checkbox("Auto Restock Bait", ref repair.AutoRestockBait);
        if (repair.AutoRestockBait)
        {
            ImGui.Indent();
            ImGui.SliderInt("Bait Threshold", ref repair.BaitThreshold, 1, 999);
            ImGui.Unindent();
        }

        ImGui.Unindent();
    }

    public void Dispose() { }
}
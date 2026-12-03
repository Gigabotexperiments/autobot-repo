using Dalamud.Interface.Windowing;
using ImGuiNET;
using AutoBot.Modules.Crafting;
using System.Numerics;

namespace AutoBot.UI.Tabs;

public class CraftingTab : Window, IDisposable
{
    private readonly AutoBot _plugin;

    public CraftingTab(AutoBot plugin) : base("AutoBot Crafting##CraftingTab")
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
        DrawCraftLists();
        ImGui.Separator();
        DrawSolverSettings();
        ImGui.Separator();
        DrawEnduranceSettings();
        ImGui.Separator();
        DrawWorkshopSettings();
        ImGui.Separator();
        DrawRepairRestockSettings();
    }

    public override void Draw()
    {
        DrawContent();
    }

    private void DrawCraftLists()
    {
        ImGui.Text("Craft Lists");
        ImGui.Separator();

        var crafting = _plugin.Crafting;
        var config = _plugin.Config.Crafting;

        // Master toggle
        bool enabled = config.Enabled;
        if (ImGui.Checkbox("Enable Crafting Module", ref enabled))
        {
            config.Enabled = enabled;
            _plugin.Config.NotifyModified();
            
            if (enabled)
                crafting.Start();
            else
                crafting.Stop();
        }

        ImGui.Spacing();

        // List management
        if (ImGui.BeginTable("##CraftListsTable", 6, ImGuiTableFlags.Borders | ImGuiTableFlags.RowBg | ImGuiTableFlags.Resizable))
        {
            ImGui.TableSetupColumn("ID", ImGuiTableColumnFlags.WidthFixed, 40);
            ImGui.TableSetupColumn("Name", ImGuiTableColumnFlags.WidthStretch);
            ImGui.TableSetupColumn("Priority", ImGuiTableColumnFlags.WidthFixed, 80);
            ImGui.TableSetupColumn("Items", ImGuiTableColumnFlags.WidthFixed, 60);
            ImGui.TableSetupColumn("Solver", ImGuiTableColumnFlags.WidthFixed, 100);
            ImGui.TableSetupColumn("Actions", ImGuiTableColumnFlags.WidthFixed, 200);
            ImGui.TableHeadersRow();

            foreach (var list in crafting.CraftLists)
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
                ImGui.Text(list.Options.UseSpecificSolver ? list.Options.SolverType.ToString() : "Default");
                
                ImGui.TableSetColumnIndex(5);
                if (ImGui.Button($"Edit##{list.Id}"))
                {
                    // Open list editor
                }
                ImGui.SameLine();
                if (ImGui.Button($"Start##{list.Id}"))
                {
                    crafting.StartLists(new List<int> { list.Id });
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
        if (ImGui.Button("Import from Artisan"))
        {
            // Import logic
        }
    }

    private void DrawSolverSettings()
    {
        if (!ImGui.CollapsingHeader("Solver Settings", ImGuiTreeNodeFlags.DefaultOpen))
            return;

        var solver = _plugin.Config.Crafting.Solver;

        ImGui.Indent();
        
        // Default solver
        var solverNames = Enum.GetNames(typeof(SolverType));
        int currentSolver = (int)solver.DefaultSolver;
        if (ImGui.Combo("Default Solver", ref currentSolver, solverNames, solverNames.Length))
        {
            solver.DefaultSolver = (SolverType)currentSolver;
            _plugin.Config.NotifyModified();
        }

        ImGui.Spacing();
        ImGui.Separator();
        ImGui.Spacing();

        // Raphael settings
        if (ImGui.CollapsingHeader("Raphael Solver"))
        {
            ImGui.Indent();
            ImGui.InputText("Executable Path", ref solver.Raphael.ExecutablePath, 256);
            ImGui.SliderInt("Timeout (ms)", ref solver.Raphael.TimeoutMs, 1000, 30000);
            ImGui.Checkbox("Use Cache", ref solver.Raphael.UseCache);
            ImGui.SliderInt("Max Solutions", ref solver.Raphael.MaxSolutions, 1, 50);
            ImGui.Unindent();
        }

        // Expert settings
        if (ImGui.CollapsingHeader("Expert Solver"))
        {
            ImGui.Indent();
            ImGui.SliderInt("Active Profile", ref solver.Expert.ActiveProfileId, 0, 100);
            if (ImGui.Button("Open Profile Editor"))
            {
                // Open expert profile editor
            }
            ImGui.Unindent();
        }

        // Standard settings
        if (ImGui.CollapsingHeader("Standard Solver"))
        {
            ImGui.Indent();
            ImGui.Checkbox("Use HQ Rotation", ref solver.Standard.UseHqRotation);
            ImGui.Checkbox("Use Quick Synth", ref solver.Standard.UseQuickSynth);
            ImGui.Unindent();
        }

        // Macro settings
        if (ImGui.CollapsingHeader("Macro Solver"))
        {
            ImGui.Indent();
            if (ImGui.Button("Open Macro Editor"))
            {
                // Open macro editor
            }
            ImGui.Unindent();
        }

        // Script settings
        if (ImGui.CollapsingHeader("Script Solver"))
        {
            ImGui.Indent();
            if (ImGui.Button("Open Script Editor"))
            {
                // Open script editor
            }
            ImGui.Unindent();
        }

        ImGui.Unindent();
    }

    private void DrawEnduranceSettings()
    {
        if (!ImGui.CollapsingHeader("Endurance Mode"))
            return;

        var endurance = _plugin.Config.Crafting.Endurance;
        var crafting = _plugin.Crafting;

        ImGui.Indent();
        
        bool enabled = endurance.Enabled;
        if (ImGui.Checkbox("Enable Endurance Mode", ref enabled))
        {
            endurance.Enabled = enabled;
            _plugin.Config.NotifyModified();
        }

        if (enabled)
        {
            ImGui.Spacing();
            ImGui.InputScalar("Recipe ID", ImGuiDataType.U32, ref endurance.RecipeId);
            ImGui.SameLine();
            if (ImGui.Button("Select Recipe"))
            {
                // Open recipe selector
            }
            
            if (endurance.RecipeId > 0)
            {
                ImGui.Text($"Recipe: {endurance.RecipeName}");
            }

            ImGui.Spacing();
            ImGui.SliderInt("Target Quantity (0=infinite)", ref endurance.TargetQuantity, 0, 10000);
            ImGui.Checkbox("HQ", ref endurance.HQ);
            ImGui.Checkbox("Collectable", ref endurance.Collectable);
            if (endurance.Collectable)
            {
                ImGui.Indent();
                ImGui.SliderInt("Min Collectability", ref endurance.MinCollectability, 0, 1000);
                ImGui.Unindent();
            }

            ImGui.Spacing();
            int solverType = (int)endurance.SolverType;
            if (ImGui.Combo("Solver", ref solverType, Enum.GetNames(typeof(SolverType))))
            {
                endurance.SolverType = (SolverType)solverType;
                _plugin.Config.NotifyModified();
            }

            ImGui.Checkbox("Auto Restock", ref endurance.AutoRestock);
            ImGui.Checkbox("Auto Repair", ref endurance.AutoRepair);
            ImGui.Checkbox("Stop on Error", ref endurance.StopOnError);

            ImGui.Spacing();
            
            if (!crafting.IsEnduranceRunning)
            {
                if (ImGui.Button("Start Endurance", new Vector2(150, 40)))
                {
                    crafting.StartEndurance();
                }
            }
            else
            {
                ImGui.PushStyleColor(ImGuiCol.Button, new Vector4(0.8f, 0.2f, 0.2f, 1.0f));
                if (ImGui.Button("Stop Endurance", new Vector2(150, 40)))
                {
                    crafting.StopEndurance();
                }
                ImGui.PopStyleColor();
                
                ImGui.SameLine();
                ImGui.Text($"Crafted: {crafting.EnduranceCraftedCount} / {(endurance.TargetQuantity > 0 ? endurance.TargetQuantity.ToString() : "∞")}");
            }
        }

        ImGui.Unindent();
    }

    private void DrawWorkshopSettings()
    {
        if (!ImGui.CollapsingHeader("FC Workshop"))
            return;

        var workshop = _plugin.Config.Crafting.Workshop;

        ImGui.Indent();
        
        ImGui.Checkbox("Enable Workshop", ref workshop.Enabled);
        if (workshop.Enabled)
        {
            ImGui.Indent();
            ImGui.InputScalar("Workshop ID", ImGuiDataType.U32, ref workshop.WorkshopId);
            ImGui.Checkbox("Auto Enter", ref workshop.AutoEnter);
            ImGui.Checkbox("Auto Exit", ref workshop.AutoExit);
            ImGui.Unindent();
        }

        ImGui.Unindent();
    }

    private void DrawRepairRestockSettings()
    {
        if (!ImGui.CollapsingHeader("Repair & Restock"))
            return;

        var repair = _plugin.Config.Crafting.RepairRestock;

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
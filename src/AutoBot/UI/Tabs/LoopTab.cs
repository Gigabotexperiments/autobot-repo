using Dalamud.Interface.Windowing;
using ImGuiNET;
using AutoBot.Utils;
using System;
using System.Numerics;

namespace AutoBot.UI.Tabs;

public class LoopTab : Window, IDisposable
{
    private readonly AutoBot _plugin;

    public LoopTab(AutoBot plugin) : base("AutoBot Loop Control##LoopTab")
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
        DrawLoopControl();
        ImGui.Separator();
        DrawLoopStatus();
        ImGui.Separator();
        DrawStatistics();
        ImGui.Separator();
        DrawPhaseDetails();
    }

    public override void Draw()
    {
        DrawContent();
    }

    private void DrawLoopControl()
    {
        ImGui.Text("Loop Control");
        ImGui.Separator();

        var loopManager = _plugin.LoopManager;
        var config = _plugin.Config.LoopConditions;

        // Main Start/Stop button
        var buttonSize = new Vector2(200, 50);
        ImGui.SetCursorPosX((ImGui.GetWindowWidth() - buttonSize.X) * 0.5f);

        if (!loopManager.IsRunning)
        {
            if (ImGui.Button("START LOOP", buttonSize))
            {
                _plugin.Config.LoopEnabled = true;
                loopManager.Start();
            }
            
            if (ImGui.IsItemHovered())
                ImGui.SetTooltip("Start the full automation loop: Gather -> Home -> Craft -> Deposit -> Repeat");
        }
        else if (loopManager.IsPaused)
        {
            ImGui.PushStyleColor(ImGuiCol.Button, new Vector4(1.0f, 0.8f, 0.0f, 1.0f));
            if (ImGui.Button("RESUME LOOP", buttonSize))
            {
                loopManager.Resume();
            }
            ImGui.PopStyleColor();
            
            ImGui.SameLine();
            if (ImGui.Button("STOP", new Vector2(80, 50)))
            {
                _plugin.Config.LoopEnabled = false;
                loopManager.Stop();
            }
        }
        else
        {
            ImGui.PushStyleColor(ImGuiCol.Button, new Vector4(0.8f, 0.2f, 0.2f, 1.0f));
            if (ImGui.Button("STOP LOOP", buttonSize))
            {
                _plugin.Config.LoopEnabled = false;
                loopManager.Stop();
            }
            ImGui.PopStyleColor();
            
            ImGui.SameLine();
            ImGui.PushStyleColor(ImGuiCol.Button, new Vector4(1.0f, 0.8f, 0.0f, 1.0f));
            if (ImGui.Button("PAUSE", new Vector2(80, 50)))
            {
                loopManager.Pause();
            }
            ImGui.PopStyleColor();
        }

        ImGui.Spacing();

        // Quick toggles
        ImGui.Text("Module Toggles");
        ImGui.Separator();
        
        bool gatheringEnabled = _plugin.Config.Gathering.Enabled;
        if (ImGui.Checkbox("Gathering", ref gatheringEnabled))
        {
            _plugin.Config.Gathering.Enabled = gatheringEnabled;
            _plugin.Config.NotifyModified();
        }
        ImGui.SameLine();
        
        bool craftingEnabled = _plugin.Config.Crafting.Enabled;
        if (ImGui.Checkbox("Crafting", ref craftingEnabled))
        {
            _plugin.Config.Crafting.Enabled = craftingEnabled;
            _plugin.Config.NotifyModified();
        }
        ImGui.SameLine();
        
        bool retainerEnabled = _plugin.Config.Retainers.Enabled;
        if (ImGui.Checkbox("Retainers", ref retainerEnabled))
        {
            _plugin.Config.Retainers.Enabled = retainerEnabled;
            _plugin.Config.NotifyModified();
        }
        ImGui.SameLine();
        
        bool navigationEnabled = _plugin.Config.Navigation.Enabled;
        if (ImGui.Checkbox("Navigation", ref navigationEnabled))
        {
            _plugin.Config.Navigation.Enabled = navigationEnabled;
            _plugin.Config.NotifyModified();
        }

        ImGui.Spacing();
        
        // Help button
        if (ImGui.Button("Open Help & Guide", new Vector2(-1, 30)))
        {
            _plugin.Config.UI.SelectedTabIndex = 6;
            _plugin.Config.NotifyModified();
        }
        if (ImGui.IsItemHovered())
            ImGui.SetTooltip("Opens the Help & Guide tab with tutorials, loop patterns, and troubleshooting");
    }

    private void DrawLoopStatus()
    {
        ImGui.Text("Loop Status");
        ImGui.Separator();

        var loopManager = _plugin.LoopManager;

        // Current phase with colored indicator
        ImGui.Text("Current Phase: ");
        ImGui.SameLine();
        
        var phaseColor = GetPhaseColor(loopManager.CurrentPhase);
        ImGui.PushStyleColor(ImGuiCol.Text, phaseColor);
        ImGui.Text(loopManager.CurrentPhase.ToString());
        ImGui.PopStyleColor();

        // Progress bar for current phase
        var progress = loopManager.GetPhaseProgress();
        ImGui.ProgressBar((float)progress, new Vector2(-1, 20), $"{progress * 100:F1}%");

        // Phase timer
        var phaseDuration = loopManager.GetPhaseDuration();
        ImGui.Text($"Phase Time: {phaseDuration:hh\\:mm\\:ss}");

        // Loop timer
        var loopDuration = loopManager.GetLoopDuration();
        ImGui.Text($"Loop Time: {loopDuration:hh\\:mm\\:ss}");

        // Iteration counter
        var maxIter = config.MaxLoopIterations > 0 ? config.MaxLoopIterations.ToString() : "∞";
        ImGui.Text($"Iteration: {loopManager.LoopIteration} / {maxIter}");

        // Error count
        if (loopManager.ConsecutiveErrors > 0)
        {
            ImGui.PushStyleColor(ImGuiCol.Text, new Vector4(1.0f, 0.3f, 0.3f, 1.0f));
            ImGui.Text($"Consecutive Errors: {loopManager.ConsecutiveErrors}");
            if (loopManager.LastErrorMessage != "")
            {
                ImGui.TextWrapped($"Last Error: {loopManager.LastErrorMessage}");
            }
            ImGui.PopStyleColor();
        }
    }

    private void DrawStatistics()
    {
        ImGui.Text("Session Statistics");
        ImGui.Separator();

        var loopManager = _plugin.LoopManager;

        ImGui.Columns(2, "##StatsColumns", false);
        ImGui.SetColumnWidth(0, 200);

        ImGui.Text("Items Gathered"); ImGui.NextColumn();
        ImGui.Text(loopManager.ItemsGathered.ToString("N0")); ImGui.NextColumn();
        
        ImGui.Text("Items Crafted"); ImGui.NextColumn();
        ImGui.Text(loopManager.ItemsCrafted.ToString("N0")); ImGui.NextColumn();
        
        ImGui.Text("Gil Earned"); ImGui.NextColumn();
        ImGui.Text(loopManager.GilEarned.ToString("N0")); ImGui.NextColumn();
        
        ImGui.Text("Ventures Completed"); ImGui.NextColumn();
        ImGui.Text(loopManager.VenturesCompleted.ToString("N0")); ImGui.NextColumn();
        
        ImGui.Text("Total Loop Iterations"); ImGui.NextColumn();
        ImGui.Text(loopManager.TotalIterations.ToString("N0")); ImGui.NextColumn();

        ImGui.Columns(1);
    }

    private void DrawPhaseDetails()
    {
        ImGui.Text("Phase Details");
        ImGui.Separator();

        var config = _plugin.Config.LoopConditions;

        if (ImGui.CollapsingHeader("Gather -> Home Conditions"))
        {
            ImGui.Indent();
            ImGui.Text($"Inventory Threshold: {config.InventoryFullThresholdPercent}%");
            ImGui.Text($"Return on No Targets: {config.ReturnOnNoTargets}");
            ImGui.Text($"Max Gather Time: {config.MaxGatherTime}");
            ImGui.Unindent();
        }

        if (ImGui.CollapsingHeader("Home -> Craft Conditions"))
        {
            ImGui.Indent();
            ImGui.Text($"Auto Start Crafting: {config.AutoStartCraftingOnArrival}");
            ImGui.Text($"Enabled Lists: {config.EnabledCraftingListIds.Count}");
            ImGui.Text($"Require All Materials: {config.RequireAllMaterials}");
            ImGui.Unindent();
        }

        if (ImGui.CollapsingHeader("Craft -> Retainer Conditions"))
        {
            ImGui.Indent();
            ImGui.Text($"Inventory Threshold: {config.CraftInventoryThresholdPercent}%");
            ImGui.Text($"Stop Endurance on Full: {config.StopEnduranceOnInventoryFull}");
            ImGui.Text($"Stop Lists on Full: {config.StopListOnInventoryFull}");
            ImGui.Text($"Max Craft Time: {config.MaxCraftTime}");
            ImGui.Unindent();
        }

        if (ImGui.CollapsingHeader("Retainer -> Gather Conditions"))
        {
            ImGui.Indent();
            ImGui.Text($"Auto Assign Ventures: {config.AutoAssignVentures}");
            ImGui.Text($"Auto GC Delivery: {config.AutoGCDelivery}");
            ImGui.Text($"Auto Repair Gear: {config.AutoRepairGear}");
            ImGui.Text($"Auto Restock Consumables: {config.AutoRestockConsumables}");
            ImGui.Text($"Auto Sell Junk: {config.AutoSellJunk}");
            ImGui.Text($"Auto Armoire: {config.AutoArmoire}");
            ImGui.Text($"Auto Dresser: {config.AutoDresser}");
            ImGui.Text($"Retainer Timeout: {config.RetainerProcessTimeout}");
            ImGui.Unindent();
        }

        if (ImGui.CollapsingHeader("General Loop Settings"))
        {
            ImGui.Indent();
            ImGui.Text($"Pause on Error: {config.PauseOnError}");
            ImGui.Text($"Max Consecutive Errors: {config.MaxConsecutiveErrors}");
            ImGui.Text($"Error Cooldown: {config.ErrorCooldown}");
            ImGui.Text($"Loop Indefinitely: {config.LoopIndefinitely}");
            ImGui.Text($"Max Iterations: {(config.MaxLoopIterations > 0 ? config.MaxLoopIterations.ToString() : "Infinite")}");
            ImGui.Unindent();
        }
    }

    private Vector4 GetPhaseColor(LoopPhase phase)
    {
        return phase switch
        {
            LoopPhase.Idle => new Vector4(0.5f, 0.5f, 0.5f, 1.0f),
            LoopPhase.Gathering => new Vector4(0.2f, 0.8f, 0.2f, 1.0f),
            LoopPhase.ReturningHome => new Vector4(0.2f, 0.6f, 1.0f, 1.0f),
            LoopPhase.ArrivedHome => new Vector4(0.0f, 1.0f, 1.0f, 1.0f),
            LoopPhase.Crafting => new Vector4(1.0f, 0.6f, 0.0f, 1.0f),
            LoopPhase.DepositingItems => new Vector4(0.8f, 0.4f, 1.0f, 1.0f),
            LoopPhase.AssigningVentures => new Vector4(1.0f, 0.8f, 0.0f, 1.0f),
            LoopPhase.GCDelivery => new Vector4(0.4f, 0.8f, 0.4f, 1.0f),
            LoopPhase.RepairingGear => new Vector4(0.6f, 0.6f, 0.6f, 1.0f),
            LoopPhase.RestockingConsumables => new Vector4(0.2f, 0.8f, 0.8f, 1.0f),
            LoopPhase.SellingJunk => new Vector4(0.8f, 0.8f, 0.2f, 1.0f),
            LoopPhase.StoringArmoire => new Vector4(1.0f, 0.4f, 0.6f, 1.0f),
            LoopPhase.StoringDresser => new Vector4(1.0f, 0.4f, 0.8f, 1.0f),
            LoopPhase.ExitingHousing => new Vector4(0.5f, 0.5f, 1.0f, 1.0f),
            LoopPhase.CheckingLoop => new Vector4(0.7f, 0.7f, 0.7f, 1.0f),
            LoopPhase.Error => new Vector4(1.0f, 0.2f, 0.2f, 1.0f),
            LoopPhase.Stopped => new Vector4(0.3f, 0.3f, 0.3f, 1.0f),
            _ => new Vector4(1.0f, 1.0f, 1.0f, 1.0f)
        };
    }

    public void Dispose() { }
}
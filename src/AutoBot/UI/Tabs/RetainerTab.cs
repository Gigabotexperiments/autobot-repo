using Dalamud.Interface.Windowing;
using ImGuiNET;
using AutoBot.Modules.Retainer;
using System.Numerics;

namespace AutoBot.UI.Tabs;

public class RetainerTab : Window, IDisposable
{
    private readonly AutoBot _plugin;

    public RetainerTab(AutoBot plugin) : base("AutoBot Retainers##RetainerTab")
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
        DrawRetainerList();
        ImGui.Separator();
        DrawVentureSettings();
        ImGui.Separator();
        DrawGCDeliverySettings();
        ImGui.Separator();
        DrawSubmarineSettings();
        ImGui.Separator();
        DrawHousingSettings();
        ImGui.Separator();
        DrawItemSellingSettings();
        ImGui.Separator();
        DrawArmoireDresserSettings();
        ImGui.Separator();
        DrawMultiModeSettings();
    }

    public override void Draw()
    {
        DrawContent();
    }

    private void DrawRetainerList()
    {
        ImGui.Text("Retainer Management");
        ImGui.Separator();

        var config = _plugin.Config.Retainers;

        bool enabled = config.Enabled;
        if (ImGui.Checkbox("Enable Retainer Module", ref enabled))
        {
            config.Enabled = enabled;
            _plugin.Config.NotifyModified();
        }

        ImGui.Spacing();

        if (ImGui.BeginTable("##RetainerTable", 6, ImGuiTableFlags.Borders | ImGuiTableFlags.RowBg | ImGuiTableFlags.Resizable))
        {
            ImGui.TableSetupColumn("Name", ImGuiTableColumnFlags.WidthStretch);
            ImGui.TableSetupColumn("Enabled", ImGuiTableColumnFlags.WidthFixed, 70);
            ImGui.TableSetupColumn("Auto Deposit", ImGuiTableColumnFlags.WidthFixed, 100);
            ImGui.TableSetupColumn("Auto Withdraw", ImGuiTableColumnFlags.WidthFixed, 100);
            ImGui.TableSetupColumn("Ventures", ImGuiTableColumnFlags.WidthFixed, 80);
            ImGui.TableSetupColumn("Actions", ImGuiTableColumnFlags.WidthFixed, 120);
            ImGui.TableHeadersRow();

            foreach (var retainer in config.Retainers)
            {
                ImGui.TableNextRow();
                
                ImGui.TableSetColumnIndex(0);
                ImGui.Text(retainer.Name);
                
                ImGui.TableSetColumnIndex(1);
                bool rEnabled = retainer.Enabled;
                if (ImGui.Checkbox($"##ret_enable_{retainer.Name}", ref rEnabled))
                {
                    retainer.Enabled = rEnabled;
                    _plugin.Config.NotifyModified();
                }
                
                ImGui.TableSetColumnIndex(2);
                bool autoDeposit = retainer.AutoDeposit;
                if (ImGui.Checkbox($"##ret_deposit_{retainer.Name}", ref autoDeposit))
                {
                    retainer.AutoDeposit = autoDeposit;
                    _plugin.Config.NotifyModified();
                }
                
                ImGui.TableSetColumnIndex(3);
                bool autoWithdraw = retainer.AutoWithdraw;
                if (ImGui.Checkbox($"##ret_withdraw_{retainer.Name}", ref autoWithdraw))
                {
                    retainer.AutoWithdraw = autoWithdraw;
                    _plugin.Config.NotifyModified();
                }
                
                ImGui.TableSetColumnIndex(4);
                ImGui.Text(retainer.VentureAssignments.Count.ToString());
                
                ImGui.TableSetColumnIndex(5);
                if (ImGui.Button($"Config##{retainer.Name}"))
                {
                    // Open retainer config
                }
            }
            ImGui.EndTable();
        }

        ImGui.Spacing();
        if (ImGui.Button("Add Retainer"))
        {
            // Add new retainer entry
        }
        ImGui.SameLine();
        if (ImGui.Button("Refresh from AutoRetainer"))
        {
            // Refresh from AutoRetainer plugin
        }
    }

    private void DrawVentureSettings()
    {
        if (!ImGui.CollapsingHeader("Venture Settings", ImGuiTreeNodeFlags.DefaultOpen))
            return;

        var ventures = _plugin.Config.Retainers.Ventures;

        ImGui.Indent();
        
        ImGui.Checkbox("Auto Assign Ventures", ref ventures.AutoAssign);
        ImGui.Checkbox("Optimize for Rewards", ref ventures.OptimizeForRewards);
        
        ImGui.Spacing();
        
        if (ImGui.RadioButton("Prioritize Gil", ventures.PrioritizeGil))
        {
            ventures.PrioritizeGil = true;
            ventures.PrioritizeExperience = false;
            ventures.PrioritizeItems = false;
            _plugin.Config.NotifyModified();
        }
        ImGui.SameLine();
        if (ImGui.RadioButton("Prioritize Experience", ventures.PrioritizeExperience))
        {
            ventures.PrioritizeGil = false;
            ventures.PrioritizeExperience = true;
            ventures.PrioritizeItems = false;
            _plugin.Config.NotifyModified();
        }
        ImGui.SameLine();
        if (ImGui.RadioButton("Prioritize Items", ventures.PrioritizeItems))
        {
            ventures.PrioritizeGil = false;
            ventures.PrioritizeExperience = false;
            ventures.PrioritizeItems = true;
            _plugin.Config.NotifyModified();
        }

        ImGui.Spacing();
        
        ImGui.SliderInt("Min Venture Level", ref ventures.MinVentureLevel, 1, 100);
        ImGui.SliderInt("Max Venture Duration (hours)", ref ventures.MaxVentureDuration, 1, 72);

        ImGui.Spacing();
        
        if (ImGui.Button("Manage Preferred Ventures"))
        {
            // Open preferred ventures editor
        }
        ImGui.SameLine();
        if (ImGui.Button("Manage Blacklisted Ventures"))
        {
            // Open blacklisted ventures editor
        }

        ImGui.Unindent();
    }

    private void DrawGCDeliverySettings()
    {
        if (!ImGui.CollapsingHeader("GC Handin Settings"))
            return;

        var gc = _plugin.Config.Retainers.GCHandin;

        ImGui.Indent();
        
        ImGui.Checkbox("Enable GC Handin", ref gc.Enabled);
        ImGui.Checkbox("Auto Handin", ref gc.AutoHandin);
        ImGui.Checkbox("Expert Delivery", ref gc.ExpertDelivery);
        
        ImGui.Spacing();
        
        ImGui.SliderInt("Min Seals Before Handin", ref gc.MinSeals, 0, 100000);
        
        ImGui.Spacing();
        
        if (ImGui.Button("Manage Handin Items"))
        {
            // Open handin items editor
        }
        ImGui.SameLine();
        if (ImGui.Button("Manage Blacklisted Items"))
        {
            // Open blacklisted items editor
        }

        ImGui.Unindent();
    }

    private void DrawSubmarineSettings()
    {
        if (!ImGui.CollapsingHeader("Submarine/Voyage Settings"))
            return;

        var sub = _plugin.Config.Retainers.Submarine;

        ImGui.Indent();
        
        ImGui.Checkbox("Enable Submarine Management", ref sub.Enabled);
        if (sub.Enabled)
        {
            ImGui.Indent();
            ImGui.Checkbox("Auto Deploy", ref sub.AutoDeploy);
            ImGui.Checkbox("Auto Repair", ref sub.AutoRepair);
            ImGui.SliderInt("Repair Threshold %", ref sub.RepairThresholdPercent, 1, 100);
            
            ImGui.Spacing();
            
            if (ImGui.Button("Manage Plans"))
            {
                // Open plans editor
            }
            
            ImGui.Unindent();
        }
        ImGui.Unindent();
    }

    private void DrawHousingSettings()
    {
        if (!ImGui.CollapsingHeader("Housing (HET) Settings", ImGuiTreeNodeFlags.DefaultOpen))
            return;

        var housing = _plugin.Config.Retainers.Housing;

        ImGui.Indent();
        
        ImGui.Checkbox("Enable Housing", ref housing.Enabled);
        if (housing.Enabled)
        {
            ImGui.Indent();
            
            var housingNames = Enum.GetNames(typeof(AutoBotConfig.HousingType));
            int currentHousing = (int)housing.PreferredHousing;
            if (ImGui.Combo("Preferred Housing", ref currentHousing, housingNames, housingNames.Length))
            {
                housing.PreferredHousing = (AutoBotConfig.HousingType)currentHousing;
                _plugin.Config.NotifyModified();
            }
            
            ImGui.Checkbox("Auto Enter", ref housing.AutoEnter);
            ImGui.Checkbox("Auto Exit", ref housing.AutoExit);
            
            if (housing.PreferredHousing == AutoBotConfig.HousingType.PersonalEstate || 
                housing.PreferredHousing == AutoBotConfig.HousingType.FCEstate)
            {
                ImGui.InputScalar("House ID", ImGuiDataType.U32, ref housing.HouseId);
                ImGui.InputText("House Address", ref housing.HouseAddress, 256);
            }
            
            ImGui.Unindent();
        }
        ImGui.Unindent();
    }

    private void DrawItemSellingSettings()
    {
        if (!ImGui.CollapsingHeader("Item Selling Settings"))
            return;

        var selling = _plugin.Config.Retainers.ItemSelling;

        ImGui.Indent();
        
        ImGui.Checkbox("Enable Item Selling", ref selling.Enabled);
        if (selling.Enabled)
        {
            ImGui.Indent();
            ImGui.Checkbox("Auto Sell", ref selling.AutoSell);
            ImGui.Checkbox("Sell to Retainer", ref selling.SellToRetainer);
            ImGui.Checkbox("Sell to Vendor", ref selling.SellToVendor);
            
            ImGui.Spacing();
            
            ImGui.SliderInt("Min Item Level", ref selling.MinItemLevel, 0, 1000);
            ImGui.SliderInt("Max Item Level (0=any)", ref selling.MaxItemLevel, 0, 1000);
            
            ImGui.Spacing();
            
            if (ImGui.Button("Manage Sell List"))
            {
                // Open sell list editor
            }
            ImGui.SameLine();
            if (ImGui.Button("Manage Keep List"))
            {
                // Open keep list editor
            }
            
            ImGui.Unindent();
        }
        ImGui.Unindent();
    }

    private void DrawArmoireDresserSettings()
    {
        if (!ImGui.CollapsingHeader("Armoire & Dresser Settings"))
            return;

        var armoire = _plugin.Config.Retainers.Armoire;
        var dresser = _plugin.Config.Retainers.Dresser;

        ImGui.Indent();
        
        if (ImGui.CollapsingHeader("Armoire"))
        {
            ImGui.Indent();
            ImGui.Checkbox("Enable Armoire Storage", ref armoire.Enabled);
            if (armoire.Enabled)
            {
                ImGui.Checkbox("Auto Store", ref armoire.AutoStore);
                if (ImGui.Button("Manage Store List"))
                {
                    // Open armoire store list editor
                }
            }
            ImGui.Unindent();
        }

        if (ImGui.CollapsingHeader("Glamour Dresser"))
        {
            ImGui.Indent();
            ImGui.Checkbox("Enable Dresser Storage", ref dresser.Enabled);
            if (dresser.Enabled)
            {
                ImGui.Checkbox("Auto Store", ref dresser.AutoStore);
                if (ImGui.Button("Manage Store List"))
                {
                    // Open dresser store list editor
                }
            }
            ImGui.Unindent();
        }
        
        ImGui.Unindent();
    }

    private void DrawMultiModeSettings()
    {
        if (!ImGui.CollapsingHeader("Multi-Character Mode"))
            return;

        var multi = _plugin.Config.Retainers.MultiMode;

        ImGui.Indent();
        
        ImGui.Checkbox("Enable Multi-Mode", ref multi.Enabled);
        if (multi.Enabled)
        {
            ImGui.Indent();
            ImGui.Checkbox("Auto Relog", ref multi.AutoRelog);
            ImGui.SliderInt("Relog Delay (seconds)", ref (int)multi.RelogDelay.TotalSeconds, 5, 300);
            
            ImGui.Spacing();
            
            if (ImGui.BeginTable("##CharactersTable", 5, ImGuiTableFlags.Borders | ImGuiTableFlags.RowBg))
            {
                ImGui.TableSetupColumn("Name", ImGuiTableColumnFlags.WidthStretch);
                ImGui.TableSetupColumn("World", ImGuiTableColumnFlags.WidthStretch);
                ImGui.TableSetupColumn("Enabled", ImGuiTableColumnFlags.WidthFixed, 70);
                ImGui.TableSetupColumn("Gather Lists", ImGuiTableColumnFlags.WidthFixed, 100);
                ImGui.TableSetupColumn("Craft Lists", ImGuiTableColumnFlags.WidthFixed, 100);
                ImGui.TableHeadersRow();

                foreach (var character in multi.Characters)
                {
                    ImGui.TableNextRow();
                    
                    ImGui.TableSetColumnIndex(0);
                    ImGui.Text(character.Name);
                    
                    ImGui.TableSetColumnIndex(1);
                    ImGui.Text(character.World);
                    
                    ImGui.TableSetColumnIndex(2);
                    bool cEnabled = character.Enabled;
                    if (ImGui.Checkbox($"##char_enable_{character.Name}", ref cEnabled))
                    {
                        character.Enabled = cEnabled;
                        _plugin.Config.NotifyModified();
                    }
                    
                    ImGui.TableSetColumnIndex(3);
                    ImGui.Text(character.EnabledGatherListIds.Count.ToString());
                    
                    ImGui.TableSetColumnIndex(4);
                    ImGui.Text(character.EnabledCraftListIds.Count.ToString());
                }
                ImGui.EndTable();
            }
            
            ImGui.Spacing();
            if (ImGui.Button("Add Character"))
            {
                // Add character
            }
            
            ImGui.Unindent();
        }
        ImGui.Unindent();
    }

    public void Dispose() { }
}
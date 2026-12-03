using Dalamud.Interface.Windowing;
using Dalamud.Interface.Utility.Raii;
using ImGuiNET;
using System.Numerics;

namespace AutoBot.UI.Tabs;

public class HelpTab : Window, IDisposable
{
    private readonly AutoBot _plugin;
    private int _selectedCategory = 0;
    private readonly string[] _categories = 
    {
        "Overview",
        "Getting Started",
        "Loop Configuration",
        "Gather → Craft → Deposit",
        "Advanced Loops",
        "Module Integration",
        "Troubleshooting",
        "FAQ"
    };

    public HelpTab(AutoBot plugin) : base("AutoBot Help & Guide##HelpTab")
    {
        _plugin = plugin;
        SizeConstraints = new WindowSizeConstraints
        {
            MinimumSize = new Vector2(700, 500),
            MaximumSize = new Vector2(1000, 800)
        };
        Flags = ImGuiWindowFlags.NoScrollbar;
        IsOpen = false;
    }

    public void DrawContent()
    {
        DrawCategorySidebar();
        ImGui.SameLine();
        ImGui.BeginGroup();
        DrawCategoryContent();
        ImGui.EndGroup();
    }

    public override void Draw()
    {
        DrawContent();
    }

    private void DrawCategorySidebar()
    {
        ImGui.BeginChild("##CategorySidebar", new Vector2(200, -1), true);
        
        ImGui.Text("Documentation");
        ImGui.Separator();

        for (int i = 0; i < _categories.Length; i++)
        {
            bool selected = _selectedCategory == i;
            if (ImGui.Selectable(_categories[i], selected, ImGuiSelectableFlags.SpanAllColumns))
            {
                _selectedCategory = i;
            }
        }

        ImGui.EndChild();
    }

    private void DrawCategoryContent()
    {
        ImGui.BeginChild("##CategoryContent", new Vector2(-1, -1), true);

        switch (_selectedCategory)
        {
            case 0: DrawOverview(); break;
            case 1: DrawGettingStarted(); break;
            case 2: DrawLoopConfiguration(); break;
            case 3: DrawGatherCraftDeposit(); break;
            case 4: DrawAdvancedLoops(); break;
            case 5: DrawModuleIntegration(); break;
            case 6: DrawTroubleshooting(); break;
            case 7: DrawFAQ(); break;
        }

        ImGui.EndChild();
    }

    private void DrawOverview()
    {
        ImGui.Text("AutoBot - Unified FFXIV Automation");
        ImGui.Separator();
        ImGui.Spacing();

        ImGui.TextWrapped(@"
AutoBot combines four powerful FFXIV plugins into a single unified addon:

• GatherBuddy Reborn - Automated gathering, fishing, node tracking
• Artisan - Automated crafting with multiple solvers (Raphael, Expert, Standard, Macro, Script)
• AutoRetainer - Retainer ventures, GC handins, housing, submarines, multi-character
• vnavmesh - Navigation mesh pathfinding for movement

The key innovation: AutoBot synchronizes these modules into a continuous automation loop that was impossible with separate plugins.
");

        ImGui.Spacing();
        ImGui.Text("What's New in AutoBot:");
        ImGui.Separator();
        ImGui.BulletText("Single command: /autobot opens everything");
        ImGui.BulletText("Unified Loop: Gather → Return Home → Craft → Deposit → Assign Ventures → Repeat");
        ImGui.BulletText("Cross-module awareness: Crafting knows what materials gathering collected");
        ImGui.BulletText("Smart transitions: Inventory full → auto-return home → auto-deposit → auto-craft");
        ImGui.BulletText("Persistent state: Loop survives game restarts, disconnections, character switches");
        ImGui.BulletText("Multi-character coordination: Loop can continue on alt characters via Multi-Mode");

        ImGui.Spacing();
        ImGui.Text("Previous Limitations (Now Solved):");
        ImGui.Separator();
        
        ImGui.Columns(2, "##Limitations", false);
        ImGui.SetColumnWidth(0, 300);
        
        ImGui.Text("Before AutoBot"); ImGui.NextColumn();
        ImGui.Text("With AutoBot"); ImGui.NextColumn();
        
        ImGui.Text("GatherBuddy stops when inventory full"); ImGui.NextColumn();
        ImGui.Text("Auto-returns home, deposits, continues"); ImGui.NextColumn();
        
        ImGui.Text("Artisan can't gather its own materials"); ImGui.NextColumn();
        ImGui.Text("Loop gathers materials, then crafts them"); ImGui.NextColumn();
        
        ImGui.Text("AutoRetainer requires manual interaction"); ImGui.NextColumn();
        ImGui.Text("Fully automated in loop sequence"); ImGui.NextColumn();
        
        ImGui.Text("No coordination between plugins"); ImGui.NextColumn();
        ImGui.Text("Shared state, unified config, IPC sync"); ImGui.NextColumn();
        
        ImGui.Text("Single character only"); ImGui.NextColumn();
        ImGui.Text("Multi-Mode: loop across alts"); ImGui.NextColumn();
        
        ImGui.Text("Loop stops on error/crash"); ImGui.NextColumn();
        ImGui.Text("Error recovery, state persistence, auto-resume"); ImGui.NextColumn();
        
        ImGui.Columns(1);
    }

    private void DrawGettingStarted()
    {
        ImGui.Text("Getting Started");
        ImGui.Separator();
        ImGui.Spacing();

        DrawStep("1. Install Dependencies", @"
• Ensure vnavmesh is installed and enabled (required for navigation)
• Install Lifestream plugin (recommended for teleportation)
• Have Dalamud updated to latest version
");

        DrawStep("2. First Launch", @"
1. Type /autobot in chat to open the main window
2. Go to the Settings tab → Configuration Management
3. Click 'Import from GatherBuddy Reborn', 'Import from Artisan', 'Import from AutoRetainer'
4. Review imported settings in each tab
5. Enable modules you want: Gathering, Crafting, Retainers
");

        DrawStep("3. Configure Your First Loop", @"
1. Loop Control tab → Set up Gather Lists (Gathering tab)
2. Add Craft Lists with recipes you want to make (Crafting tab)
3. Configure Retainers with ventures (Retainers tab)
4. Set Housing to 'Inn Room' for automatic return
5. Adjust Loop Conditions in Settings tab if needed
");

        DrawStep("4. Test Run", @"
1. Go to Loop Control tab
2. Click 'START LOOP'
3. Watch the phase indicator: Gathering → Returning Home → Crafting → Depositing...
4. Check statistics update in real-time
5. Click 'STOP LOOP' when satisfied
");

        DrawStep("5. Enable Auto-Start (Optional)", @"
• Settings → Loop Settings → General → 'Loop Indefinitely'
• Settings → General → 'Show Main Window on Start' (disable for background)
• The loop will auto-start on login if configured
");

        ImGui.Spacing();
        ImGui.Text("Quick Commands:");
        ImGui.Separator();
        ImGui.Text("/autobot           - Toggle main window");
        ImGui.Text("/autobot loop start - Start automation loop");
        ImGui.Text("/autobot loop stop  - Stop automation loop");
        ImGui.Text("/autobot gather     - Toggle gathering");
        ImGui.Text("/autobot craft      - Toggle crafting");
        ImGui.Text("/autobot retainer   - Toggle retainers");
        ImGui.Text("/autobot settings   - Open settings");
        ImGui.Text("/autobot help       - Show this help");
    }

    private void DrawStep(string title, string content)
    {
        if (ImGui.CollapsingHeader(title, ImGuiTreeNodeFlags.DefaultOpen))
        {
            ImGui.Indent();
            ImGui.TextWrapped(content);
            ImGui.Unindent();
            ImGui.Spacing();
        }
    }

    private void DrawLoopConfiguration()
    {
        ImGui.Text("Loop Configuration Deep Dive");
        ImGui.Separator();
        ImGui.Spacing();

        DrawPhaseConfig("Gather → Home Transition", @"
Triggers that cause the bot to stop gathering and return to housing:

1. Inventory Full Threshold (default 90%)
   - When inventory reaches this %, immediately return home
   - Set lower (80-85%) for safety, higher (95%) for efficiency

2. No Active Targets
   - If all gather list items are on cooldown/unavailable
   - Enable 'Return on No Targets' to trigger return

3. Max Gather Time (default 2 hours)
   - Safety timeout to prevent infinite gathering
   - Set based on your play session length

4. Dangerous Conditions
   - Returns if enemies/players detected nearby (if enabled)
   - Configured in Gathering tab → Safety settings
", "Settings → Loop Settings → Gather → Home Transition");

        DrawPhaseConfig("Home → Craft Transition", @"
What happens when you arrive at your housing:

1. Auto Start Crafting on Arrival
   - Immediately begins enabled craft lists
   - Requires at least one craft list enabled

2. Enabled Craft Lists
   - Select which lists run in the loop (Settings → Loop Settings)
   - Lists run in priority order (higher priority first)

3. Require All Materials
   - If enabled, won't start crafting if materials missing
   - If disabled, crafts what it can, gathers rest next cycle
", "Settings → Loop Settings → Home → Craft Transition");

        DrawPhaseConfig("Craft → Retainer Transition", @"
When crafting finishes or inventory fills:

1. Craft Inventory Threshold (default 80%)
   - Stops crafting when inventory reaches this %

2. Stop Endurance on Full
   - Endurance mode (single recipe repeat) stops at threshold

3. Stop Lists on Full
   - Craft lists pause at threshold, resume after deposit

4. Max Craft Time (default 4 hours)
   - Safety timeout for crafting sessions
", "Settings → Loop Settings → Craft → Retainer Transition");

        DrawPhaseConfig("Retainer → Gather Transition", @"
Post-deposit actions before next gather cycle:

1. Auto Assign Ventures - Sends retainers on ventures
2. Auto GC Delivery - Turns in seals for GC credits
3. Auto Repair Gear - Repairs all equipped gear
4. Auto Restock Consumables - Buys food/potions/bait
5. Auto Sell Junk - Sells vendor trash
6. Auto Armoire/Dresser - Stores glamour items
7. Retainer Process Timeout (default 10 min)
   - Aborts if retainer interactions take too long
", "Settings → Loop Settings → Retainer → Gather Transition");
    }

    private void DrawPhaseConfig(string title, string content, string settingsPath)
    {
        if (ImGui.CollapsingHeader(title, ImGuiTreeNodeFlags.DefaultOpen))
        {
            ImGui.Indent();
            ImGui.TextWrapped(content);
            ImGui.Spacing();
            ImGui.TextColored(new Vector4(0.5f, 0.8f, 1.0f, 1.0f), $"Configure: {settingsPath}");
            ImGui.Unindent();
            ImGui.Spacing();
        }
    }

    private void DrawGatherCraftDeposit()
    {
        ImGui.Text("Classic Loop: Gather → Craft → Deposit");
        ImGui.Separator();
        ImGui.Spacing();

        ImGui.TextWrapped(@"
This is the most common loop pattern. Here's how to set it up:

USE CASE: Crafting items from gathered materials
EXAMPLE: Gather minerals → Craft ingots → Deposit to retainer → Repeat
");

        ImGui.Spacing();
        ImGui.Text("Setup Checklist:");
        ImGui.Separator();

        DrawChecklistItem("Gathering Tab", new[]
        {
            "Create a Gather List with materials needed (e.g., Iron Ore, Carbonized Matter)",
            "Set quantities to match crafting needs",
            "Enable conditions (time/weather) if materials are timed nodes",
            "Set Priority higher for rare materials"
        });

        DrawChecklistItem("Crafting Tab", new[]
        {
            "Create a Craft List with recipes using gathered materials",
            "Set quantities matching what you want to produce",
            "Choose Solver: Raphael (optimal) or Expert (custom rotations)",
            "Enable 'Auto Repair' and 'Auto Restock' for unattended runs"
        });

        DrawChecklistItem("Retainers Tab", new[]
        {
            "Configure at least one retainer with 'Auto Deposit' enabled",
            "Set up Ventures for passive income while crafting",
            "Enable GC Handin for seal income",
            "Set Housing to 'Inn Room' (cheapest/fastest)"
        });

        DrawChecklistItem("Settings → Loop Conditions", new[]
        {
            "Gather → Home: Inventory 90%, Max Time 2hr",
            "Home → Craft: Auto-start enabled, select your craft list IDs",
            "Craft → Retainer: Inventory 80%, stop endurance on full",
            "Retainer → Gather: Enable all (ventures, GC, repair, restock)"
        });

        ImGui.Spacing();
        ImGui.Text("Pro Tips:");
        ImGui.Separator();
        ImGui.BulletText("Use 'Skip If Enough' on craft items to avoid overproduction");
        ImGui.BulletText("Set gather quantities slightly higher than craft needs (buffer for HQ/breaks)");
        ImGui.BulletText("Enable 'Require All Materials' if you want perfect craft cycles");
        ImGui.BulletText("Use Collectable rotation for scrip farming during gather phase");
    }

    private void DrawChecklistItem(string category, string[] items)
    {
        if (ImGui.CollapsingHeader(category))
        {
            ImGui.Indent();
            foreach (var item in items)
            {
                ImGui.BulletText(item);
            }
            ImGui.Unindent();
        }
    }

    private void DrawAdvancedLoops()
    {
        ImGui.Text("Advanced Loop Patterns");
        ImGui.Separator();
        ImGui.Spacing();

        // Pattern 1
        if (ImGui.CollapsingHeader("Pattern 1: Multi-Character Resource Empire", ImGuiTreeNodeFlags.DefaultOpen))
        {
            ImGui.Indent();
            ImGui.TextWrapped(@"
Run coordinated loops across multiple characters:

CHARACTER 1 (Main Crafter):
• Gathering: Disabled
• Crafting: Enabled (high-level recipes)
• Retainers: Enabled (ventures, GC, repair)
• Loop: Craft → Deposit → Repeat

CHARACTER 2 (Gatherer):
• Gathering: Enabled (all materials)
• Crafting: Disabled
• Retainers: Enabled (deposit only)
• Loop: Gather → Deposit → Repeat

CHARACTER 3 (Venture Specialist):
• Gathering: Disabled
• Crafting: Disabled  
• Retainers: Enabled (optimized ventures)
• Loop: Ventures only (no gather/craft)

SETUP: Enable Multi-Mode in Retainers tab, add all characters, assign roles.
The loop manager coordinates: when Crafter needs materials, Gatherer deposits to shared retainer.
");
            ImGui.Unindent();
        }

        // Pattern 2
        if (ImGui.CollapsingHeader("Pattern 2: Timed Node + Crafting Schedule"))
        {
            ImGui.Indent();
            ImGui.TextWrapped(@"
Synchronize with node uptimes:

1. Gather List Conditions:
   - Add 'Time' condition: 12:00-14:00 Eorzean (for specific nodes)
   - Add 'Weather' condition: 'Gloom' for Folklore nodes
   - Add 'Node Uptime' condition for Ephemeral nodes

2. Loop Timing:
   - Max Gather Time: Set to node window duration
   - Return on No Targets: Enabled (auto-returns when window closes)
   - Craft Phase: Runs during downtime between node windows

3. Example: Folklore nodes up 12-14 ET → Gather → Craft during 14-12 next day
");
            ImGui.Unindent();
        }

        // Pattern 3
        if (ImGui.CollapsingHeader("Pattern 3: Endurance Crafting + Material Gathering"))
        {
            ImGui.Indent();
            ImGui.TextWrapped(@"
Continuous single-recipe crafting with material gathering:

1. Crafting Tab → Endurance:
   - Enable Endurance Mode
   - Set Recipe: e.g., 'Grade 4 Strength Materia'
   - Target Quantity: 0 (infinite) or specific number
   - Solver: Standard or Raphael

2. Gathering Tab:
   - Create list with exact materials for recipe
   - Quantities: Calculate per-craft needs × batch size

3. Loop Behavior:
   - Gathers until materials for ~100 crafts
   - Returns home, crafts until materials exhausted
   - Deposits, repeats

4. Use Case: Materia farming, relic materials, housing items
");
            ImGui.Unindent();
        }

        // Pattern 4
        if (ImGui.CollapsingHeader("Pattern 4: Diadem/Island Sanction Loop"))
        {
            ImGui.Indent();
            ImGui.TextWrapped(@"
Specialized content loops:

DIADIEM:
• Enable Diadem in Gathering tab
• Set target items (Island Green Tea, etc.)
• Loop: Enter Diadem → Gather → Exit → Deposit → Craft → Repeat

ISLAND SANCTUARY:
• Configure gathering for Island materials
• Auto-deposit to retainer
• Craft Island items (Island Works, etc.)

OCEAN FISHING:
• Enable Fishing in Gathering tab
• Set Spearfishing if needed
• Loop coordinates with Ocean Fishing schedule
");
            ImGui.Unindent();
        }

        // Pattern 5
        if (ImGui.CollapsingHeader("Pattern 5: Relic Tool / Mastercraft Loop"))
        {
            ImGui.Indent();
            ImGui.TextWrapped(@"
For complex multi-step crafting chains:

1. Use Artisan's Premade Lists (Relic Tool Premade Lists)
2. Configure multiple Craft Lists in sequence:
   - List 1: Base materials → Subcomponents
   - List 2: Subcomponents → Intermediate
   - List 3: Intermediate → Final product

3. Loop Conditions:
   - Enable 'Require All Materials' for each list
   - Loop runs lists in priority order
   - Auto-switches when list completes

4. Retainer integration:
   - Deposits completed relics
   - Withdraws needed subcomponents
   - Manages venture rewards for rare materials
");
            ImGui.Unindent();
        }
    }

    private void DrawModuleIntegration()
    {
        ImGui.Text("How Modules Work Together");
        ImGui.Separator();
        ImGui.Spacing();

        ImGui.Text("Shared State & Communication:");
        ImGui.Separator();
        ImGui.BulletText("LoopManager is the central coordinator - tracks phase, stats, errors");
        ImGui.BulletText("All modules reference AutoBot.Config for unified settings");
        ImGui.BulletText("IPC (Inter-Process Communication) bridges to external plugins");
        ImGui.BulletText("vnavmesh IPC used by Gathering for pathfinding");
        ImGui.BulletText("AutoRetainer IPC used by Retainer module for ventures/housing");
        ImGui.BulletText("Lifestream IPC used by Navigation for teleportation");

        ImGui.Spacing();
        ImGui.Text("Data Flow in Loop:");
        ImGui.Separator();

        ImGui.Text("1. GATHERING PHASE");
        ImGui.Indent();
        ImGui.BulletText("GatheringModule reads Gather Lists from Config");
        ImGui.BulletText("NavigationModule paths to nodes via vnavmesh");
        ImGui.BulletText("Items gathered → inventory → LoopManager.ItemsGathered++");
        ImGui.Unindent();

        ImGui.Text("2. RETURN HOME PHASE");
        ImGui.Indent();
        ImGui.BulletText("RetainerModule uses AutoRetainer IPC → Enter Inn Room");
        ImGui.BulletText("NavigationModule teleports via Lifestream if needed");
        ImGui.Unindent();

        ImGui.Text("3. CRAFTING PHASE");
        ImGui.Indent();
        ImGui.BulletText("CraftingModule reads Craft Lists from Config");
        ImGui.BulletText("Checks inventory for materials (gathered in phase 1)");
        ImGui.BulletText("Solvers (Raphael/Expert) calculate optimal rotations");
        ImGui.BulletText("Items crafted → inventory → LoopManager.ItemsCrafted++");
        ImGui.Unindent();

        ImGui.Text("4. DEPOSIT/RETAINER PHASE");
        ImGui.Indent();
        ImGui.BulletText("RetainerModule: DepositAllItems → AssignVentures → GCDelivery");
        ImGui.BulletText("Repair/Restock/Sell/Armoire/Dresser as configured");
        ImGui.BulletText("LoopManager.VenturesCompleted++, GilEarned updated");
        ImGui.Unindent();

        ImGui.Text("5. CHECK LOOP PHASE");
        ImGui.Indent();
        ImGui.BulletText("Evaluates LoopConditions.LoopIndefinitely / MaxLoopIterations");
        ImGui.BulletText("Saves state to disk (StatePersistence) for crash recovery");
        ImGui.BulletText("Transitions back to GATHERING or STOPPED");
        ImGui.Unindent();

        ImGui.Spacing();
        ImGui.Text("Error Recovery:");
        ImGui.Separator();
        ImGui.BulletText("Each phase has timeout (configurable in Loop Conditions)");
        ImGui.BulletText("Consecutive errors tracked → PauseOnError after threshold");
        ImGui.BulletText("Error cooldown prevents rapid failure loops");
        ImGui.BulletText("State auto-saved every phase transition");
        ImGui.BulletText("On restart: LoadLoopState() offers to resume from last phase");
    }

    private void DrawTroubleshooting()
    {
        ImGui.Text("Troubleshooting Common Issues");
        ImGui.Separator();
        ImGui.Spacing();

        DrawTroubleshootItem("Loop won't start", new[]
        {
            "Check all modules enabled (Gathering, Crafting, Retainers tabs)",
            "Verify at least one Gather List AND one Craft List enabled",
            "Ensure vnavmesh is installed and 'Nav Ready' shows green (Navigation tab)",
            "Check Loop Conditions: Inventory threshold not already met",
            "Look at Loop Control tab for error messages in red"
        });

        DrawTroubleshootItem("Gathering not working", new[]
        {
            "Gathering tab: 'Enable Gathering Module' checked?",
            "Gather List has items with valid Item IDs?",
            "Conditions not blocking (wrong time/weather)?",
            "Navigation tab: vnavmesh connected? Pathfinding working?",
            "Inventory not full? (Check threshold in Loop Conditions)"
        });

        DrawTroubleshootItem("Crafting not starting", new[]
        {
            "Crafting tab: 'Enable Crafting Module' checked?",
            "Craft List enabled with valid Recipe IDs?",
            "Loop Conditions → Home→Craft: 'Auto Start Crafting' enabled?",
            "Loop Conditions → Enabled Crafting List IDs: your list IDs added?",
            "Materials in inventory? (Or 'Require All Materials' disabled?)",
            "Crafting log accessible? (Not in combat/duty)"
        });

        DrawTroubleshootItem("Retainer actions failing", new[]
        {
            "Retainers tab: 'Enable Retainer Module' checked?",
            "At least one retainer configured with 'Auto Deposit'?",
            "AutoRetainer plugin installed and enabled? (Check Navigation tab)",
            "Housing configured? (Inn Room requires FC rank/house access)",
            "At summoning bell? (AutoRetainer requires bell interaction)",
            "Ventures: retainer level sufficient for selected ventures?"
        });

        DrawTroubleshootItem("Navigation/pathfinding issues", new[]
        {
            "vnavmesh plugin installed and loaded? (Check Navigation tab)",
            "Current zone has navmesh? (Run /vnav rebuild in zone)",
            "Fly mode correct? (Fly for flying zones, walk for ground)",
            "Stuck? Click 'Stop' in Navigation tab, then retry",
            "Lifestream for teleportation? (Install if missing)"
        });

        DrawTroubleshootItem("Loop stops unexpectedly", new[]
        {
            "Check Loop Control tab: Error count / Last Error Message",
            "Phase timeout reached? (Increase in Loop Conditions)",
            "Inventory full during crafting? (Lower threshold or more retainers)",
            "Game disconnection? (Enable auto-resume in Settings)",
            "Max iterations reached? (Set Loop Indefinitely or increase Max)"
        });

        ImGui.Spacing();
        ImGui.Text("Debug Tools:");
        ImGui.Separator();
        ImGui.BulletText("Navigation tab → Pathfinding Debug: Query path to target");
        ImGui.BulletText("Loop Control tab: Real-time phase/progress/stats");
        ImGui.BulletText("Settings tab → Debug Mode: Verbose logging to Dalamud log");
        ImGui.BulletText("/autobot debug: Toggle debug output in chat");
        ImGui.BulletText("StatePersistence: loop_state.json in config/AutoBotState/");
    }

    private void DrawTroubleshootItem(string title, string[] solutions)
    {
        if (ImGui.CollapsingHeader($"🔧 {title}"))
        {
            ImGui.Indent();
            foreach (var sol in solutions)
                ImGui.BulletText(sol);
            ImGui.Unindent();
        }
    }

    private void DrawFAQ()
    {
        ImGui.Text("Frequently Asked Questions");
        ImGui.Separator();
        ImGui.Spacing();

        DrawFAQItem("Can I run AutoBot alongside GatherBuddy/Artisan/AutoRetainer?",
            "No. AutoBot replaces all three. Disable/uninstall the original plugins to avoid conflicts. AutoBot imports their settings.");

        DrawFAQItem("Does AutoBot require vnavmesh?",
            "Yes, for automated movement between nodes and navigation. Install vnavmesh plugin and ensure it shows 'Connected' in Navigation tab.");

        DrawFAQItem("Can I use AutoBot for just gathering (or just crafting)?",
            "Yes! Disable unwanted modules in their respective tabs. The loop will skip disabled phases.");

        DrawFAQItem("How does Multi-Mode work with the loop?",
            "Enable Multi-Mode in Retainers tab. Add characters with assigned roles (Gatherer, Crafter, Venture). The loop coordinates: Gatherer deposits → Crafter withdraws → crafts → deposits.");

        DrawFAQItem("What happens if the game crashes / I disconnect?",
            "Loop state auto-saves at every phase transition. On reload, AutoBot detects saved state and offers to resume from the last phase.");

        DrawFAQItem("Can I customize the loop phases?",
            "Yes! Settings → Loop Conditions lets you enable/disable each transition phase and set thresholds. Disable phases you don't need.");

        DrawFAQItem("How do I gather for specific craft recipes?",
            "In Gathering tab, create a list with exact materials needed. In Crafting tab, note the recipe ingredients. Set gather quantities to match craft needs (add 10-20% buffer).");

        DrawFAQItem("Does it work with Island Sanctuary / Diadem / Ocean Fishing?",
            "Yes. Enable Diadem in Gathering tab. For Ocean Fishing, configure fishing list with schedule. Island materials gathered like regular nodes.");

        DrawFAQItem("Can I run multiple craft lists in sequence?",
            "Yes. Loop Conditions → Enabled Crafting List IDs: add multiple list IDs. They run in priority order (set in Crafting tab).");

        DrawFAQItem("What's the difference between Endurance and Craft Lists?",
            "Endurance: Single recipe, infinite repeat (or target qty). Craft Lists: Multiple recipes, each with qty, runs once per loop cycle.");

        DrawFAQItem("How do I update AutoBot?",
            "Download latest release, replace AutoBot.dll in Dalamud plugins folder. Config is preserved. Check Settings → Config Management for version.");

        DrawFAQItem("Is there a performance impact?",
            "Minimal. Modules only run during their phase. Disable unused modules. Navigation tab shows real-time performance metrics.");

        DrawFAQItem("Can I use my existing Artisan macros/solvers?",
            "Yes. Import from Artisan in Settings tab. Custom macros, Expert profiles, Raphael cache all migrate automatically.");
    }

    private void DrawFAQItem(string question, string answer)
    {
        if (ImGui.CollapsingHeader($"❓ {question}"))
        {
            ImGui.Indent();
            ImGui.TextWrapped(answer);
            ImGui.Unindent();
        }
    }

    public void Dispose() { }
}
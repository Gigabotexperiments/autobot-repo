# AutoBot - Unified FFXIV Automation Plugin

![AutoBot](https://img.shields.io/badge/Version-1.0.0-blue)
![Dalamud](https://img.shields.io/badge/Dalamud-10.0+-purple)
![Platform](https://img.shields.io/badge/Platform-Windows%20%7C%20Linux-green)

**One plugin to rule them all: Gather, Craft, Deposit, Repeat.**

AutoBot combines **GatherBuddy Reborn**, **Artisan**, **AutoRetainer**, and **vnavmesh** into a single unified addon with a continuous automation loop.

## ✨ Features

| Module | Capabilities |
|--------|--------------|
| **🔄 Unified Loop** | Gather → Return Home → Craft → Deposit → Ventures → GC → Repeat |
| **⛏️ Gathering** | Auto-gather, fishing, spearfishing, collectables, timed nodes, Diadem |
| **🔨 Crafting** | 5 solvers (Raphael, Expert, Standard, Macro, Script), Endurance mode |
| **📦 Retainers** | Ventures, GC handins, housing (inn/apt/FC), submarines, multi-character |
| **🧭 Navigation** | vnavmesh pathfinding, Lifestream teleport, auto-unstuck |
| **📚 Help & Guide** | In-game documentation, tutorials, troubleshooting, FAQ |

## 🎮 In-Game Usage

```
/autobot              - Open main window (7 tabs)
/autobot loop start   - Start automation loop
/autobot loop stop    - Stop automation loop
/autobot gather       - Toggle gathering
/autobot craft        - Toggle crafting
/autobot retainer     - Toggle retainers
/autobot settings     - Open settings
/autobot help         - Show help
```

## 📥 Installation

### For Non-Technical Users (Recommended)

**Zero coding required - just clicks!**

1. **Create GitHub repo** from this template (or upload files)
2. **GitHub Actions builds automatically** (3 min, free cloud Windows)
3. **Download `AutoBot.dll`** from Releases page
4. **Drag into `/xlplugins`** in-game

📖 **Full guide**: [`INSTALL_NON_TECHNICAL.md`](INSTALL_NON_TECHNICAL.md)

### For Developers

```bash
# Windows with FFXIV+Dalamud
set DALAMUD_HOME=%APPDATA%\xivlauncher\addon\Hooks\dev\
dotnet restore src/AutoBot/AutoBot.csproj
dotnet build src/AutoBot/AutoBot.csproj -c Release
# Output: src/AutoBot/bin/Release/AutoBot.dll
```

See [`BUILD_ON_UBUNTU.md`](BUILD_ON_UBUNTU.md) for Linux build options.

## 🖥️ Platform Support

| OS | Status |
|----|--------|
| Windows 10/11 | ✅ Native |
| Ubuntu/Linux | ✅ Via Steam Proton / Wine / native XIV Launcher |
| macOS | ⚠️ Via CrossOver / Parallels |

**Compile once on Windows → Run anywhere FFXIV runs.**

## 📸 Main Window (7 Tabs)

1. **Loop Control** - Start/Stop, live stats, phase progress
2. **Gathering** - Lists, conditions, fishing, collectables, repair
3. **Crafting** - Lists, solvers, endurance, workshop, repair
4. **Retainers** - Ventures, GC, housing, submarines, multi-mode
5. **Navigation** - vnavmesh status, pathfinding debug, teleport
6. **Settings** - Loop conditions, UI, notifications, import/export
7. **Help & Guide** - Tutorials, advanced loops, troubleshooting, FAQ

## 🔄 Advanced Loop Patterns

- **Multi-Character Empire**: Gatherer alt → Crafter main → Venture specialist
- **Timed Node Schedule**: Folklore nodes → Craft during downtime
- **Endurance + Gathering**: Infinite single-recipe with auto-material gather
- **Diadem/Island/Ocean**: Specialized content loops
- **Relic/Mastercraft**: Multi-step crafting chains

## ⚙️ Requirements

| Plugin | Required? | Purpose |
|--------|-----------|---------|
| **vnavmesh** | ✅ Yes | Pathfinding/navigation |
| **Lifestream** | Recommended | Fast teleportation |
| **NotificationMaster** | Optional | Better notifications |
| **GlamourLog** | Optional | Dresser/armoire support |

**Conflicts with**: GatherBuddy, GatherBuddyReborn, Artisan, AutoRetainer (disable them)

## 📦 Repository Structure

```
AutoBot/
├── .github/workflows/build.yml    # Auto-build on GitHub Actions
├── AutoBot.json                   # Plugin manifest for installer
├── AutoBot.sln                    # VS Solution
├── INSTALL_NON_TECHNICAL.md       # User-friendly install guide
├── BUILD_ON_UBUNTU.md             # Linux build guide
└── src/AutoBot/
    ├── AutoBot.cs                 # Main plugin entry
    ├── AutoBotConfig.cs           # Unified configuration
    ├── AutoBotIPC.cs              # IPC API
    ├── Modules/
    │   ├── Gathering/             # GatherBuddy functionality
    │   ├── Crafting/              # Artisan functionality
    │   ├── Retainer/              # AutoRetainer functionality
    │   └── Navigation/            # vnavmesh IPC
    ├── UI/Tabs/                   # 7-tab main window
    └── Utils/
        ├── LoopManager.cs         # State machine (17 phases)
        └── StatePersistence.cs    # Crash recovery
```

## 🤝 Contributing

1. Fork → Create feature branch → PR
2. Follow existing code style
3. Test on Windows + Linux
4. Update documentation

## 📄 License

MIT License - See LICENSE file

## 🙏 Credits

Built by unifying features from:
- **GatherBuddy Reborn** (Combat Reborn Team)
- **Artisan** (PunishXIV)
- **AutoRetainer** (PunishXIV / NightmareXIV)
- **vnavmesh** (awgil)

---

**Questions?** Open `/autobot` → Help & Guide tab → FAQ & Troubleshooting
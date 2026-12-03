// This file provides the Svc static class for Dalamud services
// In ECommons, this is generated automatically, but we define it here for clarity

using Dalamud.Plugin;
using Dalamud.Plugin.Services;
using Dalamud.Game.Command;
using Dalamud.Game.Gui;
using Dalamud.Game.Text.SeStringHandling;
using Dalamud.Interface.Windowing;
using Dalamud.Game.ClientState;
using Dalamud.Game.ClientState.Conditions;
using Dalamud.Game.ClientState.Objects;
using Dalamud.Game.ClientState.Objects.Types;
using Dalamud.Game.ClientState.Party;
using Dalamud.Game.Gui.Toast;
using Dalamud.Utility.Signatures;
using Dalamud.Interface;
using Dalamud.Interface.Utility;
using Dalamud.Interface.Utility.Raii;
using Dalamud.Interface.Colors;
using Dalamud.Interface.Styles;
using Dalamud.Interface.Components;
using Dalamud.Game.Inventory;
using Dalamud.Game.Addon.Lifecycle;
using Dalamud.Game.Addon.Lifecycle.AddonArgTypes;
using Dalamud.Game.ClientState.Statuses;
using Dalamud.Game.Data;
using Dalamud.Data;
using Dalamud.Bindings.ImGui;
using Dalamud.Bindings.ImGuiNET;
using System.Numerics;
using FFXIVClientStructs.FFXIV.Client.Game;
using FFXIVClientStructs.FFXIV.Client.Game.Control;
using FFXIVClientStructs.FFXIV.Client.UI;
using FFXIVClientStructs.FFXIV.Client.UI.Agent;
using FFXIVClientStructs.FFXIV.Client.UI.Misc;
using FFXIVClientStructs.FFXIV.Component.GUI;

namespace AutoBot;

// This class is provided by ECommons.DalamudServices
// It's included here for reference - the actual implementation comes from ECommons
public static partial class Svc
{
    // These are initialized by ECommonsMain.Init()
    public static IDalamudPluginInterface PluginInterface { get; internal set; } = null!;
    public static ICommandManager Commands { get; internal set; } = null!;
    public static IDataManager Data { get; internal set; } = null!;
    public static IClientState ClientState { get; internal set; } = null!;
    public static IObjectTable Objects { get; internal set; } = null!;
    public static IPlayerState PlayerState { get; internal set; } = null!;
    public static IChatGui Chat { get; internal set; } = null!;
    public static IFramework Framework { get; internal set; } = null!;
    public static ICondition Condition { get; internal set; } = null!;
    public static IGameGui GameGui { get; internal set; } = null!;
    public static ITargetManager Targets { get; internal set; } = null!;
    public static IGameInteropProvider Interop { get; internal set; } = null!;
    public static ITextureProvider Textures { get; internal set; } = null!;
    public static IContextMenu ContextMenu { get; internal set; } = null!;
    public static INotificationManager Notifications { get; internal set; } = null!;
    public static IPluginLog Log { get; internal set; } = null!;
    public static IAddonLifecycle AddonLifecycle { get; internal set; } = null!;
    public static IGameInventory GameInventory { get; internal set; } = null!;
    public static ISigScanner SigScanner { get; internal set; } = null!;
    public static IToastGui ToastGui { get; internal set; } = null!;
    public static IKeyState Keys { get; internal set; } = null!;
    public static IGameConfig GameConfig { get; internal set; } = null!;
    public static IGameInteropProvider Hooking { get; internal set; } = null!;

    // Helper properties
    public static IGameGui Gui => GameGui;
    public static ICondition Conditions => Condition;
}
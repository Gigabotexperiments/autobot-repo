using Dalamud.Interface.Windowing;
using ImGuiNET;
using AutoBot.Modules.Navigation;
using System.Numerics;

namespace AutoBot.UI.Tabs;

public class NavigationTab : Window, IDisposable
{
    private readonly AutoBot _plugin;

    public NavigationTab(AutoBot plugin) : base("AutoBot Navigation##NavigationTab")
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
        DrawNavigationStatus();
        ImGui.Separator();
        DrawMovementControls();
        ImGui.Separator();
        DrawPathfindingDebug();
        ImGui.Separator();
        DrawNavigationSettings();
    }

    public override void Draw()
    {
        DrawContent();
    }

    private void DrawNavigationStatus()
    {
        ImGui.Text("Navigation Status");
        ImGui.Separator();

        var nav = _plugin.Navigation;

        // vnavmesh connection status
        ImGui.Text("vnavmesh: ");
        ImGui.SameLine();
        if (nav.GetType().GetField("_vnavAvailable", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)?.GetValue(nav) is bool available)
        {
            if (available)
            {
                ImGui.PushStyleColor(ImGuiCol.Text, new Vector4(0.2f, 1.0f, 0.2f, 1.0f));
                ImGui.Text("Connected");
                ImGui.PopStyleColor();
            }
            else
            {
                ImGui.PushStyleColor(ImGuiCol.Text, new Vector4(1.0f, 0.2f, 0.2f, 1.0f));
                ImGui.Text("Disconnected");
                ImGui.PopStyleColor();
            }
        }

        // Nav ready status
        ImGui.Text("Nav Ready: ");
        ImGui.SameLine();
        if (nav.IsNavReady())
        {
            ImGui.PushStyleColor(ImGuiCol.Text, new Vector4(0.2f, 1.0f, 0.2f, 1.0f));
            ImGui.Text("Ready");
            ImGui.PopStyleColor();
        }
        else
        {
            ImGui.PushStyleColor(ImGuiCol.Text, new Vector4(1.0f, 0.8f, 0.0f, 1.0f));
            ImGui.Text("Not Ready");
            ImGui.PopStyleColor();
        }

        // Movement state
        ImGui.Text("Pathing: ");
        ImGui.SameLine();
        if (nav.IsMoving())
        {
            ImGui.PushStyleColor(ImGuiCol.Text, new Vector4(0.2f, 1.0f, 0.2f, 1.0f));
            ImGui.Text("Yes");
            ImGui.PopStyleColor();
        }
        else
        {
            ImGui.Text("No");
        }

        ImGui.Text("Path Generating: ");
        ImGui.SameLine();
        var isGenerating = nav.GetType().GetField("IsPathGenerating", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)?.GetValue(nav) as bool? ?? false;
        if (isGenerating == true)
        {
            ImGui.PushStyleColor(ImGuiCol.Text, new Vector4(1.0f, 0.8f, 0.0f, 1.0f));
            ImGui.Text("Yes");
            ImGui.PopStyleColor();
        }
        else
        {
            ImGui.Text("No");
        }

        // Current destination
        var destination = nav.GetDestination();
        if (destination != Vector3.Zero)
        {
            ImGui.Text($"Destination: ({destination.X:F1}, {destination.Y:F1}, {destination.Z:F1})");
            ImGui.Text($"Distance: {nav.GetDistanceToDestination():F1} yalms");
        }
    }

    private void DrawMovementControls()
    {
        ImGui.Text("Movement Controls");
        ImGui.Separator();

        var nav = _plugin.Navigation;

        ImGui.Text("Manual Movement");
        ImGui.Separator();

        // Coordinate inputs
        ImGui.InputFloat3("Destination", ref _destX, "%.1f");
        
        ImGui.SameLine();
        if (ImGui.Button("Move To"))
        {
            nav.MoveTo(new Vector3(_destX, _destY, _destZ), _flyMode);
        }
        
        ImGui.SameLine();
        ImGui.Checkbox("Fly", ref _flyMode);

        ImGui.Spacing();

        if (ImGui.Button("Move to Target"))
        {
            nav.MoveToTarget(_flyMode);
        }
        ImGui.SameLine();
        if (ImGui.Button("Move to Flag"))
        {
            nav.MoveToFlag(_flyMode);
        }
        ImGui.SameLine();
        if (ImGui.Button("Stop"))
        {
            nav.Stop();
        }

        ImGui.Spacing();
        ImGui.Separator();
        ImGui.Text("Teleport");
        ImGui.Separator();

        ImGui.InputText("Lifestream Command", ref _teleportCommand, 256);
        ImGui.SameLine();
        if (ImGui.Button("Execute"))
        {
            nav.TeleportTo(_teleportCommand);
        }

        ImGui.Spacing();
        ImGui.InputScalar("Aetheryte ID", ImGuiDataType.U32, ref _aetheryteId);
        ImGui.SameLine();
        if (ImGui.Button("Teleport to Aetheryte"))
        {
            nav.TeleportToAetheryte(_aetheryteId);
        }
    }

    private float _destX = 0, _destY = 0, _destZ = 0;
    private bool _flyMode = false;
    private string _teleportCommand = "";
    private uint _aetheryteId = 0;

    private void DrawPathfindingDebug()
    {
        if (!ImGui.CollapsingHeader("Pathfinding Debug"))
            return;

        var nav = _plugin.Navigation;

        ImGui.Indent();
        
        if (ImGui.Button("Query Path to Target"))
        {
            var target = Svc.Targets.Target;
            if (target != null)
            {
                var player = Svc.ClientState.LocalPlayer;
                if (player != null)
                {
                    if (nav.QueryPath(player.Position, target.Position, _flyMode, out var path))
                    {
                        _debugPath = path;
                        _debugPathTarget = target.Position;
                        DuoLog.Information($"Path found with {path.Count} nodes");
                    }
                    else
                    {
                        _debugPath = null;
                        DuoLog.Warning("No path found");
                    }
                }
            }
        }

        if (_debugPath != null && _debugPath.Count > 0)
        {
            ImGui.Text($"Path Nodes: {_debugPath.Count}");
            ImGui.Text($"Target: ({_debugPathTarget.X:F1}, {_debugPathTarget.Y:F1}, {_debugPathTarget.Z:F1})");
            
            if (ImGui.BeginTable("##PathNodes", 4, ImGuiTableFlags.Borders | ImGuiTableFlags.RowBg))
            {
                ImGui.TableSetupColumn("Index", ImGuiTableColumnFlags.WidthFixed, 50);
                ImGui.TableSetupColumn("X", ImGuiTableColumnFlags.WidthFixed, 100);
                ImGui.TableSetupColumn("Y", ImGuiTableColumnFlags.WidthFixed, 100);
                ImGui.TableSetupColumn("Z", ImGuiTableColumnFlags.WidthFixed, 100);
                ImGui.TableHeadersRow();

                for (int i = 0; i < Math.Min(_debugPath.Count, 20); i++)
                {
                    var node = _debugPath[i];
                    ImGui.TableNextRow();
                    ImGui.TableSetColumnIndex(0); ImGui.Text(i.ToString());
                    ImGui.TableSetColumnIndex(1); ImGui.Text(node.X.ToString("F1"));
                    ImGui.TableSetColumnIndex(2); ImGui.Text(node.Y.ToString("F1"));
                    ImGui.TableSetColumnIndex(3); ImGui.Text(node.Z.ToString("F1"));
                }
                ImGui.EndTable();
            }
        }

        ImGui.Unindent();
    }

    private List<Vector3>? _debugPath = null;
    private Vector3 _debugPathTarget = Vector3.Zero;

    private void DrawNavigationSettings()
    {
        if (!ImGui.CollapsingHeader("Navigation Settings"))
            return;

        var config = _plugin.Config.Navigation;

        ImGui.Indent();
        
        ImGui.Checkbox("Enable Navigation", ref config.Enabled);
        ImGui.Checkbox("Use vnavmesh", ref config.UseVNavmesh);
        ImGui.Checkbox("Fly Mode", ref config.FlyMode);
        ImGui.Checkbox("Align Camera to Movement", ref config.AlignCameraToMovement);
        ImGui.Checkbox("Show Debug Path", ref config.ShowDebugPath);

        ImGui.Spacing();
        
        ImGui.SliderFloat("Pathfinding Timeout (s)", ref config.PathfindingTimeout, 5f, 120f);
        ImGui.SliderFloat("Stuck Threshold (yalms)", ref config.StuckThreshold, 1f, 20f);
        ImGui.SliderInt("Max Retry Attempts", ref config.MaxRetryAttempts, 1, 10);

        ImGui.Unindent();
    }

    public void Dispose() { }
}
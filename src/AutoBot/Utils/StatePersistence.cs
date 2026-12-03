using Newtonsoft.Json;
using System;
using System.IO;

namespace AutoBot.Utils;

public static class StatePersistence
{
    private static string GetStatePath(string fileName)
    {
        var configDir = Svc.PluginInterface.ConfigDirectory;
        var stateDir = Path.Combine(configDir.FullName, "AutoBotState");
        
        if (!Directory.Exists(stateDir))
            Directory.CreateDirectory(stateDir);
            
        return Path.Combine(stateDir, fileName);
    }

    public static void SaveLoopState(LoopManager loopManager)
    {
        try
        {
            var state = new LoopState
            {
                CurrentPhase = loopManager.CurrentPhase,
                PreviousPhase = loopManager.PreviousPhase,
                LoopIteration = loopManager.LoopIteration,
                TotalIterations = loopManager.TotalIterations,
                LoopStartTime = loopManager.LoopStartTime,
                PhaseStartTime = loopManager.PhaseStartTime,
                ConsecutiveErrors = loopManager.ConsecutiveErrors,
                LastErrorTime = loopManager.LastErrorTime,
                LastErrorMessage = loopManager.LastErrorMessage,
                ItemsGathered = loopManager.ItemsGathered,
                ItemsCrafted = loopManager.ItemsCrafted,
                GilEarned = loopManager.GilEarned,
                VenturesCompleted = loopManager.VenturesCompleted
            };

            var json = JsonConvert.SerializeObject(state, Formatting.Indented);
            File.WriteAllText(GetStatePath("loop_state.json"), json);
        }
        catch (Exception ex)
        {
            DuoLog.Error($"Failed to save loop state: {ex}");
        }
    }

    public static LoopState? LoadLoopState()
    {
        try
        {
            var path = GetStatePath("loop_state.json");
            if (File.Exists(path))
            {
                var json = File.ReadAllText(path);
                return JsonConvert.DeserializeObject<LoopState>(json);
            }
        }
        catch (Exception ex)
        {
            DuoLog.Error($"Failed to load loop state: {ex}");
        }
        return null;
    }

    public static void ClearLoopState()
    {
        try
        {
            var path = GetStatePath("loop_state.json");
            if (File.Exists(path))
                File.Delete(path);
        }
        catch (Exception ex)
        {
            DuoLog.Error($"Failed to clear loop state: {ex}");
        }
    }

    public class LoopState
    {
        public LoopPhase CurrentPhase { get; set; } = LoopPhase.Idle;
        public LoopPhase PreviousPhase { get; set; } = LoopPhase.Idle;
        public int LoopIteration { get; set; } = 0;
        public int TotalIterations { get; set; } = 0;
        public DateTime LoopStartTime { get; set; } = DateTime.Now;
        public DateTime PhaseStartTime { get; set; } = DateTime.Now;
        public int ConsecutiveErrors { get; set; } = 0;
        public DateTime LastErrorTime { get; set; } = DateTime.MinValue;
        public string LastErrorMessage { get; set; } = "";
        public long ItemsGathered { get; set; } = 0;
        public long ItemsCrafted { get; set; } = 0;
        public long GilEarned { get; set; } = 0;
        public int VenturesCompleted { get; set; } = 0;
    }
}
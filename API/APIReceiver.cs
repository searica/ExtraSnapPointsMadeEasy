
using ExtraSnapsMadeEasy.ExtraSnapPoints;
using ExtraSnapsMadeEasy.Patches;
using UnityEngine;

namespace AdvancedHeightMap.API;

public static class APIReceiver
{
    internal const int ApiVersion = 1;

    public static int GetApiVersion() => ApiVersion;

    /// <summary>
    ///     Public API so other mods can rescan piece tables and add
    ///     extra snap points after dynamically adding/removing pieces
    ///     from piece tables.
    /// </summary>
    public static bool ReInitExtraSnapPoints()
    {
        string msg = $"External mod triggered a re-initialization, updating extra snap points";
        ExtraSnapsAdder.AddExtraSnapPoints(msg, true);
        return true;
    }

    /// <summary>
    ///     Public API to try getting the currently selected snap point for the piece being placed. 
    ///     Returns false if the current placement mode is Automatic snapping and returns true if the current 
    ///     placement mode is any of the snapping modes provided by ExtraSnapMadeEasy
    /// </summary>
    /// <param name="snapPoint"></param>
    /// <returns></returns>
    public static bool TryGetSelectedSourceSnapPoint(out Transform snapPoint)
    {
        if (SnapModeManager.IsAutoSnapMode)
        {
            snapPoint = null;
            return false;
        }
        snapPoint = SnapModeManager.CurrentSourceSnapPoint;
        return true;
    }

    /// <summary>
    ///     Public API to try getting the currently selected snap point for the piece being targeted. 
    ///     Returns false if the current placement mode is Automatic snapping and returns true if the current 
    ///     placement mode is any of the snapping modes provided by ExtraSnapMadeEasy
    /// </summary>
    /// <param name="snapPoint"></param>
    /// <returns></returns>
    public static bool TryGetSelectedTargetSnapPoint(out Transform snapPoint)
    {
        if (SnapModeManager.IsAutoSnapMode)
        {
            snapPoint = null;
            return false;
        }
        snapPoint = SnapModeManager.CurrentTargetSnapPoint;
        return true;
    }
}

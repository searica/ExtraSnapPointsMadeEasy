using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

namespace ExtraSnapsMadeEasy.API;


public static class ExtraSnapsMadeEasyInfo
{
    /// <summary>
    ///     AdvancedHeightMap BepInEx GUID for soft dependencies.
    /// </summary>
    public const string PluginGUID = "Searica.Valheim.ExtraSnapsMadeEasy";
}

public static class ExtraSnapsMadeEasyAPI
{
    /// <summary>
    /// True when ExtraSnapsMadeEasy is installed. Decided the first time any member of
    /// this class is used, so do not touch it before the mod has loaded (see the soft
    /// dependency above).
    /// </summary>
    public static bool IsAvailable => APIReceiver != null;


    /// <summary>The API version the installed verion of AdvancedHeightMap provides, 0 when it is not installed.</summary>
    public static int ReceiverApiVersion => getApiVersion != null ? getApiVersion() : 0;


    private const string ReceiverTypeName = "ExtraSnapsMadeEasy.API.APIReceiver";
    private const string ReceiverAssemblyName = "ExtraSnapsMadeEasy";


    private static readonly Type APIReceiver;
    private static readonly List<string> Unbound = [];

    private static readonly Func<int> getApiVersion;

    private static readonly Func<bool> reInitExtraSnapPoints;

    private delegate TResult TryGetFunc<TInput, out TResult>(out TInput input);
    private static readonly TryGetFunc<Transform, bool> tryGetSelectedSourceSnap;
    private static readonly TryGetFunc<Transform, bool> tryGetSelectedTargetSnap;

    
    static ExtraSnapsMadeEasyAPI()
    {
        APIReceiver = FindReceiver();
        if (APIReceiver == null) { return; }

        getApiVersion = Bind<Func<int>>("GetApiVersion");
        reInitExtraSnapPoints = Bind<Func<bool>>("ReInitExtraSnapPoints");
        tryGetSelectedSourceSnap = Bind<TryGetFunc<Transform, bool>>("TryGetSelectedSourceSnapPoint");
        tryGetSelectedTargetSnap = Bind<TryGetFunc<Transform, bool>>("TryGetSelectedTargetSnapPoint");
    }

    private static Type FindReceiver()
    {
        Type type = null;
        try
        {
            type = Type.GetType(ReceiverTypeName + ", " + ReceiverAssemblyName, false);
        }
        catch (Exception)
        {
            // Some runtimes still throw while resolving the assembly; the scan below covers it.
        }

        if (type != null) { return type; }

        foreach (Assembly assembly in AppDomain.CurrentDomain.GetAssemblies())
        {
            if (assembly.GetName().Name != ReceiverAssemblyName) { continue; }

            type = assembly.GetType(ReceiverTypeName, false);
            if (type != null) { return type; }
        }

        return null;
    }

    // Binds by name and by the delegate's exact signature, once. A member the receiver lacks,
    // or has with another shape, stays null and is listed in UnboundMembers.
    private static T Bind<T>(string name) where T : class
    {
        MethodInfo invoke = typeof(T).GetMethod("Invoke");
        ParameterInfo[] parameters = invoke.GetParameters();
        Type[] types = new Type[parameters.Length];
        for (int i = 0; i < parameters.Length; i++) { types[i] = parameters[i].ParameterType; }

        MethodInfo method = APIReceiver.GetMethod(name, BindingFlags.Public | BindingFlags.Static, null, types, null);
        T bound = method != null && method.ReturnType == invoke.ReturnType
            ? Delegate.CreateDelegate(typeof(T), method, false) as T
            : null;

        if (bound == null) { Unbound.Add(name); }
        return bound;
    }


    /// <summary>
    ///     Public API so other mods can rescan piece tables and add
    ///     extra snap points after dynamically adding/removing pieces
    ///     from piece tables. Returns true is successful.
    /// </summary>
    public static bool TryReInitExtraSnapPoints()
    {
        return reInitExtraSnapPoints != null ? reInitExtraSnapPoints() : false;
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
        snapPoint = null;
        return tryGetSelectedSourceSnap != null ? tryGetSelectedSourceSnap(out snapPoint) : false;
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
        snapPoint = null;
        return tryGetSelectedTargetSnap != null ? tryGetSelectedTargetSnap(out snapPoint) : false;
    }

}

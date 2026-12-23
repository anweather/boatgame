using UnityEngine;

// The birds' roosts handed to whoever plants home's hill (#202, HomePlanted.RoostsOf), so the trees the terns sleep in are kept; as the assemblies load, before home is begun.
public static class RoostsHanded
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterAssembliesLoaded)]
    public static void Fill() => HomePlanted.RoostsOf = Colony.RoostsOf;
}

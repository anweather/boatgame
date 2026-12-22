// Unity's start-up call (RuntimeInitializeOnLoadMethod) for the core: the game's code a core assembly compiles hands itself to the plain code below it as the game does when it loads (HomeLaneFilled handing NearestCity to HomeLane), each such method run once as the assembly loads, in Unity's order of their load types (a face's reset before its filling).
using System.Reflection;
using System.Runtime.CompilerServices;

namespace UnityEngine
{
    public enum RuntimeInitializeLoadType
    {
        AfterSceneLoad,
        BeforeSceneLoad,
        AfterAssembliesLoaded,
        BeforeSplashScreen,
        SubsystemRegistration,
    }

    [System.AttributeUsage(System.AttributeTargets.Method)]
    public sealed class RuntimeInitializeOnLoadMethodAttribute : System.Attribute
    {
        public readonly RuntimeInitializeLoadType loadType;

        public RuntimeInitializeOnLoadMethodAttribute() : this(RuntimeInitializeLoadType.AfterSceneLoad) { }

        public RuntimeInitializeOnLoadMethodAttribute(RuntimeInitializeLoadType loadType) => this.loadType = loadType;
    }

    static class RuntimeInitializeInTheCore
    {
        static readonly RuntimeInitializeLoadType[] InUnitysOrder =
        {
            RuntimeInitializeLoadType.SubsystemRegistration,
            RuntimeInitializeLoadType.AfterAssembliesLoaded,
            RuntimeInitializeLoadType.BeforeSplashScreen,
            RuntimeInitializeLoadType.BeforeSceneLoad,
            RuntimeInitializeLoadType.AfterSceneLoad,
        };

        [ModuleInitializer]
        internal static void RunEach()
        {
            const BindingFlags any = BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;
            var each = new System.Collections.Generic.List<(RuntimeInitializeLoadType when, MethodInfo method)>();
            foreach (var type in typeof(RuntimeInitializeInTheCore).Assembly.GetTypes())
                foreach (var method in type.GetMethods(any))
                {
                    var asked = method.GetCustomAttribute<RuntimeInitializeOnLoadMethodAttribute>();
                    if (asked != null && method.GetParameters().Length == 0) each.Add((asked.loadType, method));
                }
            foreach (var when in InUnitysOrder)
                foreach (var (at, method) in each)
                    if (at == when) method.Invoke(null, null);
        }
    }
}

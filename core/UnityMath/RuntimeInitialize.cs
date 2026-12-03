// Unity's start-up call (RuntimeInitializeOnLoadMethod) for the core: the game's code a core assembly compiles hands itself to the plain code below it as the game does when it loads (HomeLaneFilled handing NearestCity to HomeLane), each such method run once as the assembly loads.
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
        [ModuleInitializer]
        internal static void RunEach()
        {
            const BindingFlags any = BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;
            foreach (var type in typeof(RuntimeInitializeInTheCore).Assembly.GetTypes())
                foreach (var method in type.GetMethods(any))
                    if (method.GetCustomAttribute<RuntimeInitializeOnLoadMethodAttribute>() != null && method.GetParameters().Length == 0)
                        method.Invoke(null, null);
        }
    }
}

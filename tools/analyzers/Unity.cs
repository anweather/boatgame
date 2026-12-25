// What the boat game's analyzers know of Unity's types and of our assemblies (only a Boat.* assembly is checked, not a module's tests nor their kit, R26: Unity hands an analyzer to every assembly that stands on one listing Boat.Analyzers, Assembly-CSharp too): which classes are components or assets, which calls touch the engine, which reads are the clock's.
using System.Linq;
using Microsoft.CodeAnalysis;

namespace Boat.Analyzers
{
    static class Unity
    {
        public static readonly string[] Components = { "UnityEngine.MonoBehaviour", "UnityEngine.ScriptableObject" };

        public static bool IsNamed(ITypeSymbol type, string full) => type != null && type.ToDisplayString() == full;

        public static bool DerivesFrom(ITypeSymbol type, params string[] bases)
        {
            for (var t = type?.BaseType; t != null; t = t.BaseType)
                if (bases.Contains(t.OriginalDefinition.ToDisplayString())) return true;
            return false;
        }

        public static bool IsComponent(ITypeSymbol type) => DerivesFrom(type, Components);

        public static bool IsEngineObject(ITypeSymbol type) => IsNamed(type, "UnityEngine.Object") || DerivesFrom(type, "UnityEngine.Object");

        public static bool Ours(Compilation c) => c.AssemblyName != null && c.AssemblyName.StartsWith("Boat.") && !IsTests(c.AssemblyName);

        public static bool IsTests(string name) => name.EndsWith(".Tests") || name == "Boat.TestKit";

        public static string FileEnd(SyntaxTree tree) => (tree?.FilePath ?? "").Replace('\\', '/');
    }
}

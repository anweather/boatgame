// BOAT003 (unity/CLAUDE.md, "One MonoBehaviour a file, named as the file"): a MonoBehaviour or ScriptableObject that a scene or an asset can hold is the one of its file and named as the file (a partial one in that file and others beside it), or it is lost from a build and its scene will not load ("level0 is corrupted").
using System.Collections.Immutable;
using System.IO;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Boat.Analyzers
{
    [DiagnosticAnalyzer(LanguageNames.CSharp)]
    public sealed class ComponentFileAnalyzer : DiagnosticAnalyzer
    {
        public static readonly DiagnosticDescriptor Rule = new DiagnosticDescriptor(
            "BOAT003", "One component a file, named as the file",
            "{0} is a {1} in {2}: put it in a file of its own named {0}.cs",
            "Boat", DiagnosticSeverity.Error, true);

        public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => ImmutableArray.Create(Rule);

        public override void Initialize(AnalysisContext context)
        {
            context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
            context.EnableConcurrentExecution();
            context.RegisterCompilationStartAction(start => { if (Unity.Ours(start.Compilation)) start.RegisterSymbolAction(Check, SymbolKind.NamedType); });
        }

        static void Check(SymbolAnalysisContext context)
        {
            var type = (INamedTypeSymbol)context.Symbol;
            if (type.TypeKind != TypeKind.Class || type.IsAbstract || type.IsGenericType || !Unity.IsComponent(type)) return;
            string kind = Unity.DerivesFrom(type, "UnityEngine.MonoBehaviour") ? "MonoBehaviour" : "ScriptableObject";
            bool ownFile = type.ContainingType == null && type.Locations.Any(at => at.IsInSource && Path.GetFileNameWithoutExtension(at.SourceTree.FilePath) == type.Name);
            if (ownFile) return;
            foreach (var at in type.Locations)
            {
                if (!at.IsInSource) continue;
                context.ReportDiagnostic(Diagnostic.Create(Rule, at, type.Name, kind, Path.GetFileName(at.SourceTree.FilePath)));
            }
        }
    }
}

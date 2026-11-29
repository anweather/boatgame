// BOAT004 (unity/CLAUDE.md, "Every Update, LateUpdate, FixedUpdate and OnGUI of ours"): each such method of a MonoBehaviour opens with using var cost = Cost.Of("Class.Method"), so the frame meter and the bench say what it costs.
using System.Collections.Immutable;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Boat.Analyzers
{
    [DiagnosticAnalyzer(LanguageNames.CSharp)]
    public sealed class CostAnalyzer : DiagnosticAnalyzer
    {
        public static readonly DiagnosticDescriptor Rule = new DiagnosticDescriptor(
            "BOAT004", "Open a frame's method with its cost line",
            "{0}.{1} does not open with using var cost = Cost.Of(\"{0}.{1}\")",
            "Boat", DiagnosticSeverity.Error, true);

        static readonly string[] Framed = { "Update", "LateUpdate", "FixedUpdate", "OnGUI" };

        public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => ImmutableArray.Create(Rule);

        public override void Initialize(AnalysisContext context)
        {
            context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
            context.EnableConcurrentExecution();
            context.RegisterCompilationStartAction(start => { if (Unity.Ours(start.Compilation)) start.RegisterSyntaxNodeAction(Check, SyntaxKind.MethodDeclaration); });
        }

        static void Check(SyntaxNodeAnalysisContext context)
        {
            var method = (MethodDeclarationSyntax)context.Node;
            if (!Framed.Contains(method.Identifier.Text) || method.ParameterList.Parameters.Count > 0 || method.Modifiers.Any(SyntaxKind.StaticKeyword) || method.Modifiers.Any(SyntaxKind.AbstractKeyword)) return;
            if (!(context.SemanticModel.GetDeclaredSymbol(method.Parent) is INamedTypeSymbol owner) || !Unity.DerivesFrom(owner, "UnityEngine.MonoBehaviour")) return;
            if (OpensWithCost(method, context.SemanticModel)) return;
            context.ReportDiagnostic(Diagnostic.Create(Rule, method.Identifier.GetLocation(), owner.Name, method.Identifier.Text));
        }

        static bool OpensWithCost(MethodDeclarationSyntax method, SemanticModel model)
        {
            if (!(method.Body?.Statements.FirstOrDefault() is LocalDeclarationStatementSyntax first) || first.UsingKeyword == default) return false;
            var value = first.Declaration.Variables.FirstOrDefault()?.Initializer?.Value as InvocationExpressionSyntax;
            if (value == null || !(model.GetSymbolInfo(value).Symbol is IMethodSymbol called)) return false;
            return called.Name == "Of" && called.ContainingType?.Name == "Cost";
        }
    }
}

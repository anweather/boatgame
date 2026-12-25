// BOAT002 (T33, B209, the lint's "initializer" rule held by the compiler): a field of a MonoBehaviour or ScriptableObject is not set where it is declared from something that touches Unity (a new engine object, a Find, a Load, Instantiate, Camera.main, Application, Screen, QualitySettings, SystemInfo): Unity runs the initializer as it deserializes the component and leaves the other fields empty.
using System.Collections.Immutable;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Operations;

namespace Boat.Analyzers
{
    [DiagnosticAnalyzer(LanguageNames.CSharp)]
    public sealed class InitializerAnalyzer : DiagnosticAnalyzer
    {
        public static readonly DiagnosticDescriptor Rule = new DiagnosticDescriptor(
            "BOAT002", "Set a component's Unity field in Awake",
            "{0} in a field initializer of {1} runs as Unity deserializes it and leaves the other fields empty (T33): set it in Awake or OnEnable",
            "Boat", DiagnosticSeverity.Error, true);

        static readonly string[] Made = { "UnityEngine.MaterialPropertyBlock", "UnityEngine.Rendering.CommandBuffer", "UnityEngine.ComputeBuffer", "UnityEngine.GraphicsBuffer" };
        static readonly string[] Engine = { "UnityEngine.Application", "UnityEngine.Screen", "UnityEngine.QualitySettings", "UnityEngine.SystemInfo", "UnityEngine.Resources" };

        public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => ImmutableArray.Create(Rule);

        public override void Initialize(AnalysisContext context)
        {
            context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
            context.EnableConcurrentExecution();
            context.RegisterCompilationStartAction(start => { if (Unity.Ours(start.Compilation)) start.RegisterSyntaxNodeAction(Check, SyntaxKind.FieldDeclaration); });
        }

        static void Check(SyntaxNodeAnalysisContext context)
        {
            var field = (FieldDeclarationSyntax)context.Node;
            if (field.Modifiers.Any(SyntaxKind.ConstKeyword)) return;
            if (!(context.SemanticModel.GetDeclaredSymbol(field.Parent) is INamedTypeSymbol owner) || !Unity.IsComponent(owner)) return;
            foreach (var v in field.Declaration.Variables)
            {
                if (v.Initializer == null) continue;
                var op = context.SemanticModel.GetOperation(v.Initializer.Value, context.CancellationToken);
                string touch = op == null ? null : Touch(op);
                if (touch != null) context.ReportDiagnostic(Diagnostic.Create(Rule, v.Initializer.Value.GetLocation(), touch, owner.Name));
            }
        }

        static string Touch(IOperation op)
        {
            foreach (var o in new[] { op }.Concat(op.Descendants()))
            {
                switch (o)
                {
                    case IObjectCreationOperation c when c.Type != null && (Made.Contains(c.Type.ToDisplayString()) || Unity.IsEngineObject(c.Type)):
                        return "new " + c.Type.Name;
                    case IInvocationOperation i when i.TargetMethod.IsStatic && Touches(i.TargetMethod.ContainingType, i.TargetMethod.Name):
                        return i.TargetMethod.ContainingType.Name + "." + i.TargetMethod.Name;
                    case IPropertyReferenceOperation p when p.Property.IsStatic && Touches(p.Property.ContainingType, p.Property.Name):
                        return p.Property.ContainingType.Name + "." + p.Property.Name;
                }
            }
            return null;
        }

        static bool Touches(ITypeSymbol type, string name)
        {
            if (type == null) return false;
            if (Engine.Contains(type.ToDisplayString())) return true;
            if (!Unity.IsEngineObject(type)) return false;
            return name.StartsWith("Find") || name == "Instantiate" || name == "main";
        }
    }
}

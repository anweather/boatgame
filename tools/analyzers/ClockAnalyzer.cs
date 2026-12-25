// BOAT001 (D17, the lint's "clock" rule held by the compiler): the game tells the time by GameClock, never by Unity's Time, real time, DateTime.Now, a Stopwatch or Environment.TickCount, but in the clock's own files.
using System.Collections.Immutable;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Operations;

namespace Boat.Analyzers
{
    [DiagnosticAnalyzer(LanguageNames.CSharp)]
    public sealed class ClockAnalyzer : DiagnosticAnalyzer
    {
        public static readonly DiagnosticDescriptor Rule = new DiagnosticDescriptor(
            "BOAT001", "Read the time from GameClock",
            "{0} reads the time past GameClock (D17): read it from GameClock",
            "Boat", DiagnosticSeverity.Error, true);

        public static readonly string[] ClockFiles = { "/World/GameClock.cs", "/World/Cost.cs" };

        public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => ImmutableArray.Create(Rule);

        public override void Initialize(AnalysisContext context)
        {
            context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
            context.EnableConcurrentExecution();
            context.RegisterCompilationStartAction(start => { if (Unity.Ours(start.Compilation)) start.RegisterOperationAction(Check, OperationKind.PropertyReference, OperationKind.FieldReference, OperationKind.Invocation, OperationKind.ObjectCreation, OperationKind.MethodReference); });
        }

        static void Check(OperationAnalysisContext context)
        {
            string file = Unity.FileEnd(context.Operation.Syntax.SyntaxTree);
            if (ClockFiles.Any(file.EndsWith)) return;
            ISymbol member;
            ITypeSymbol type;
            switch (context.Operation)
            {
                case IPropertyReferenceOperation p: member = p.Property; type = p.Property.ContainingType; break;
                case IFieldReferenceOperation f: member = f.Field; type = f.Field.ContainingType; break;
                case IInvocationOperation i: member = i.TargetMethod; type = i.TargetMethod.ContainingType; break;
                case IMethodReferenceOperation m: member = m.Method; type = m.Method.ContainingType; break;
                case IObjectCreationOperation o: member = o.Constructor; type = o.Type; break;
                default: return;
            }
            string name = Read(type, member);
            if (name != null) context.ReportDiagnostic(Diagnostic.Create(Rule, context.Operation.Syntax.GetLocation(), name));
        }

        static string Read(ITypeSymbol type, ISymbol member)
        {
            if (type == null || member == null) return null;
            string t = type.ToDisplayString();
            if (t == "UnityEngine.Time") return "Time." + member.Name;
            if (t == "System.Diagnostics.Stopwatch") return "Stopwatch";
            if (t == "UnityEngine.WaitForSecondsRealtime") return "WaitForSecondsRealtime";
            if (t == "System.DateTime" && (member.Name == "Now" || member.Name == "UtcNow")) return "DateTime." + member.Name;
            if (t == "System.Environment" && member.Name.StartsWith("TickCount")) return "Environment." + member.Name;
            return null;
        }
    }
}

using System.Globalization;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

// The numbers a person may turn by hand: every public const float (or double) of the files that run, and every number a settings record begins with (a class of public fields and nothing it does), each with the place in its file where it is written, whether anything that runs asks for it, and its file's first words.
public static class Numbers
{
    public static object[] Of(Reached reached, IEnumerable<ISymbol> handed)
    {
        var asked = new HashSet<ISymbol>(reached.asked.Concat(handed), SymbolEqualityComparer.Default);
        var files = reached.bodies.Keys.Concat<ISymbol>(reached.types).SelectMany(s => s.DeclaringSyntaxReferences).Select(r => r.SyntaxTree).Where(t => t.FilePath.Contains("/Scripts/") || t.FilePath.Contains("\\Scripts\\")).Distinct().OrderBy(t => t.FilePath, StringComparer.Ordinal);
        return files.Select(t => (file: t, all: In(reached.Model(t), t.GetRoot(), asked).ToArray())).Where(f => f.all.Length > 0).Select(f => (object)new { file = f.file.FilePath, says = Says(f.file), numbers = f.all }).ToArray();
    }

    static string Says(SyntaxTree t) => string.Join(" ", t.GetRoot().DescendantTrivia().Where(v => v.IsKind(SyntaxKind.SingleLineCommentTrivia)).Select(v => v.ToString().TrimStart('/').Trim()));

    static IEnumerable<object> In(SemanticModel model, SyntaxNode root, HashSet<ISymbol> asked)
    {
        foreach (var d in root.DescendantNodes().OfType<FieldDeclarationSyntax>())
            foreach (var v in d.Declaration.Variables)
            {
                if (model.GetDeclaredSymbol(v) is not IFieldSymbol { DeclaredAccessibility: Accessibility.Public } f || f.Type.SpecialType is not (SpecialType.System_Single or SpecialType.System_Double)) continue;
                bool setting = !f.IsStatic && v.Initializer != null && Settings(f.ContainingType);
                if (!f.IsConst && !setting) continue;
                var at = v.Initializer.Value;
                var plain = at is PrefixUnaryExpressionSyntax { RawKind: (int)SyntaxKind.UnaryMinusExpression } m ? m.Operand : at;
                double value = Convert.ToDouble(model.GetConstantValue(at).Value ?? double.NaN, CultureInfo.InvariantCulture);
                if (!double.IsFinite(value)) continue;
                yield return new
                {
                    type = f.ContainingType.Name, name = f.Name, at = at.SpanStart, text = at.ToString(), value = f.Type.SpecialType == SpecialType.System_Single ? double.Parse(((float)value).ToString("R", CultureInfo.InvariantCulture), CultureInfo.InvariantCulture) : value,
                    whole = f.Type.SpecialType == SpecialType.System_Double, turns = plain is LiteralExpressionSyntax, setting, asked = setting || asked.Contains(f),
                };
            }
    }

    static bool Settings(INamedTypeSymbol t) => t.TypeKind == TypeKind.Class && !t.GetMembers().Any(m => !m.IsImplicitlyDeclared && m is IPropertySymbol or IMethodSymbol { MethodKind: MethodKind.Ordinary });
}

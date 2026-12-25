using Microsoft.CodeAnalysis;

// A generic of the game's own is written once, for all it is given: which types those are, so that a value is copied if one of them is copied, and what an empty one is said only where it is the same for each. A symbol is known by its definition, whatever it was given here.
public sealed class Generics
{
    [ThreadStatic] public static Generics Now;

    readonly Dictionary<ITypeParameterSymbol, HashSet<ITypeSymbol>> given = new(SymbolEqualityComparer.Default);

    public static ISymbol Defined(ISymbol s) => s is INamedTypeSymbol { IsTupleType: true } || s?.ContainingType is { IsTupleType: true } || !Reached.Ours(s) ? s : s.OriginalDefinition;

    public IEnumerable<ITypeSymbol> Learn(ISymbol s)
    {
        var fresh = new List<ITypeSymbol>();
        if (s is IMethodSymbol m) Pairs(m.TypeParameters, m.TypeArguments, fresh);
        for (var t = s as INamedTypeSymbol ?? s.ContainingType; t != null; t = t.ContainingType) Pairs(t.TypeParameters, t.TypeArguments, fresh);
        return fresh;
    }

    void Pairs(IReadOnlyList<ITypeParameterSymbol> of, IReadOnlyList<ITypeSymbol> with, List<ITypeSymbol> fresh)
    {
        for (int i = 0; i < of.Count; i++)
        {
            var one = of[i].OriginalDefinition;
            if (SymbolEqualityComparer.Default.Equals(one, with[i])) continue;
            if (!given.TryGetValue(one, out var all)) given[one] = all = new(SymbolEqualityComparer.Default);
            if (all.Add(with[i])) fresh.Add(with[i]);
        }
    }

    public ITypeSymbol[] Of(ITypeSymbol t)
    {
        var all = new HashSet<ITypeSymbol>(SymbolEqualityComparer.Default);
        var seen = new HashSet<ITypeSymbol>(SymbolEqualityComparer.Default);
        void Each(ITypeSymbol one)
        {
            if (!seen.Add(one)) return;
            if (one is not ITypeParameterSymbol p) all.Add(one);
            else if (given.TryGetValue(p.OriginalDefinition, out var them)) foreach (var by in them) Each(by);
        }
        Each(t);
        return all.ToArray();
    }

    public static bool All(ITypeSymbol t, Func<ITypeSymbol, bool> each) => t is ITypeParameterSymbol ? Now.Of(t).All(each) : each(t);

    public void Mixed(Refused refused)
    {
        foreach (var p in given.Keys.Where(Reached.Ours))
        {
            var all = Of(p);
            if (all.Any(t => t.IsTupleType) && all.Any(t => t is IArrayTypeSymbol || !t.IsTupleType && t.AllInterfaces.Any(i => i.Name == "IEnumerable") && t.SpecialType != SpecialType.System_String)) refused.Say(p, "a generic given both tuples and rows");
        }
    }

    public sealed class ByDefinition : IEqualityComparer<ISymbol>
    {
        public static readonly ByDefinition Same = new();
        public bool Equals(ISymbol a, ISymbol b) => SymbolEqualityComparer.Default.Equals(Defined(a), Defined(b));
        public int GetHashCode(ISymbol s) => SymbolEqualityComparer.Default.GetHashCode(Defined(s));
    }
}

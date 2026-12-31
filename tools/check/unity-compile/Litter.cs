// The part of Health that finds litter: what the game throws away while it is played, for Mono to sweep up. It walks from all that Unity calls at every frame, the render passes too, through interfaces, overrides and functions handed on, and says of each thing made there how often a second and how many bytes, by a rule of thumb that only ranks.
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Operations;

static class Litter
{
    sealed class Made { public string What, Path; public int Line, Bytes; public double Often; }
    sealed class Work { public string Name; public double Root; public List<Made> Things = new(); public List<(string to, double often)> Calls = new(); }

    const double Frames = 60.0, Steps = 50.0, Round = 10.0, Branch = 0.3, Timed = 4.0 / Frames, Changed = 0.1, Said = 0.02, Seldom = 1.0, Most = 6000.0;
    const int Text = 80, Handed = 112, UnknownArray = 256;
    static readonly ConcurrentDictionary<string, Work> Works = new();
    static readonly ConcurrentDictionary<string, ConcurrentBag<string>> Does = new();
    static readonly ConcurrentDictionary<string, double> Asked = new();

    static readonly Dictionary<string, double> Roots = new() { ["Update"] = Frames, ["LateUpdate"] = Frames, ["FixedUpdate"] = Steps, ["OnGUI"] = Frames, ["OnRenderObject"] = Frames, ["OnPreRender"] = Frames, ["OnPostRender"] = Frames, ["OnPreCull"] = Frames, ["OnWillRenderObject"] = Frames, ["OnCollisionStay"] = Steps, ["OnTriggerStay"] = Steps, ["OnAnimatorIK"] = Frames, ["OnAnimatorMove"] = Frames };
    static readonly HashSet<string> Drawing = new("RecordRenderGraph AddRenderPasses SetupRenderPasses OnCameraSetup OnCameraCleanup Execute Configure".Split(' '));
    static readonly HashSet<string> FreshText = new("Format Concat Join Substring Replace Split ToUpper ToLower ToUpperInvariant ToLowerInvariant Trim Insert Remove PadLeft PadRight ToString".Split(' '));
    static readonly HashSet<string> FreshLists = new("ToArray ToList GetRange FindAll ConvertAll Clone GetInvocationList GetNames GetValues".Split(' '));

    static string At(SyntaxNode node) => $"{node.SyntaxTree.FilePath}:{node.SpanStart}";

    static bool Ours(ISymbol symbol) => symbol.Locations.Any(l => l.IsInSource);

    static bool Is(ITypeSymbol type, string name)
    {
        for (var t = type; t != null; t = t.BaseType) if (t.Name == name && (t.ContainingNamespace?.ToString() ?? "").StartsWith("UnityEngine", StringComparison.Ordinal)) return true;
        return false;
    }

    static int Size(ITypeSymbol type, int deep = 0) => type switch
    {
        null or { IsReferenceType: true } => 8,
        { TypeKind: TypeKind.Enum } => 4,
        { SpecialType: SpecialType.System_Boolean or SpecialType.System_Byte or SpecialType.System_SByte } => 1,
        { SpecialType: SpecialType.System_Int16 or SpecialType.System_UInt16 or SpecialType.System_Char } => 2,
        { SpecialType: SpecialType.System_Int32 or SpecialType.System_UInt32 or SpecialType.System_Single } => 4,
        { SpecialType: SpecialType.System_Int64 or SpecialType.System_UInt64 or SpecialType.System_Double or SpecialType.System_IntPtr } => 8,
        _ => deep > 4 ? 8 : Math.Max(1, Held(type, deep + 1)),
    };

    static int Held(ITypeSymbol type, int deep = 0) => type.GetMembers().OfType<IFieldSymbol>().Where(f => !f.IsStatic && !f.IsConst).Sum(f => Size(f.Type, deep));

    static int Body(ITypeSymbol type)
    {
        int sum = 16;
        for (var t = type; t != null && t.SpecialType != SpecialType.System_Object; t = t.BaseType) sum += Held(t);
        return (sum + 7) / 8 * 8;
    }

    sealed class Walk
    {
        public Work into;
        public string path;
        public SemanticModel model;
        public SyntaxNode whole;

        void Makes(IOperation op, string what, int bytes, double often)
        {
            if (often > 0.0) into.Things.Add(new Made { What = what, Path = path, Line = op.Syntax.SyntaxTree.GetLineSpan(op.Syntax.Span).StartLinePosition.Line + 1, Bytes = bytes, Often = often });
        }

        void Goes(string to, double often)
        {
            if (to != null && often > 0.0) into.Calls.Add((to, often));
        }

        public void Children(IOperation op, double often)
        {
            foreach (var child in op.ChildOperations) Read(child, often);
        }

        static bool Leaves(IOperation op) => op switch
        {
            IBlockOperation b => b.Operations.Length > 0 && Leaves(b.Operations[^1]),
            IReturnOperation or IBranchOperation or IThrowOperation => true,
            IExpressionStatementOperation { Operation: IThrowOperation } => true,
            _ => false,
        };

        static IOperation Plain(IOperation op)
        {
            while (op is IConversionOperation { IsImplicit: true } c) op = c.Operand;
            return op is IParenthesizedOperation p ? Plain(p.Operand) : op;
        }

        static bool Names(IOperation condition, params string[] names) => condition.DescendantsAndSelf().Any(o => o is IInvocationOperation call && names.Contains(call.TargetMethod.Name));

        static bool Missing(IOperation condition) => Plain(condition) switch
        {
            IBinaryOperation { OperatorKind: BinaryOperatorKind.Equals } b => Plain(b.RightOperand).ConstantValue is { HasValue: true, Value: null } || Plain(b.LeftOperand).ConstantValue is { HasValue: true, Value: null },
            IIsPatternOperation { Pattern: IConstantPatternOperation { Value: { ConstantValue: { HasValue: true, Value: null } } } } => true,
            IUnaryOperation { OperatorKind: UnaryOperatorKind.Not } not => Names(not.Operand, "TryGetValue", "ContainsKey", "TryPop", "Contains", "Same", "Is"),
            IBinaryOperation { OperatorKind: BinaryOperatorKind.ConditionalAnd or BinaryOperatorKind.ConditionalOr } both => Missing(both.LeftOperand) || Missing(both.RightOperand),
            _ => false,
        };

        static ISymbol Field(IOperation op) => op switch
        {
            IFieldReferenceOperation f => f.Field,
            IPropertyReferenceOperation { Property: { IsIndexer: false } } p => p.Property,
            IArrayElementReferenceOperation e => Field(e.ArrayReference),
            IPropertyReferenceOperation { Instance: { } on } => Field(on),
            _ => null,
        };

        static IEnumerable<IOperation> Parts(IOperation op) => op is ITupleOperation t ? t.Elements.SelectMany(Parts) : new[] { op };

        static bool Compares(IOperation o) => o is IBinaryOperation { OperatorKind: BinaryOperatorKind.LessThan or BinaryOperatorKind.LessThanOrEqual or BinaryOperatorKind.GreaterThan or BinaryOperatorKind.GreaterThanOrEqual };

        static double? Remembered(IOperation condition, IEnumerable<IOperation> then)
        {
            var asked = condition.DescendantsAndSelf().Select(o => (o, field: Field(o))).Where(a => a.field != null).ToArray();
            if (asked.Length == 0) return null;
            var sets = then.SelectMany(t => t.DescendantsAndSelf()).OfType<ISimpleAssignmentOperation>().SelectMany(a => Parts(a.Target).Select(t => (field: Field(t), a.Value))).Where(a => a.field != null).ToArray();
            double? times = null;
            foreach (var (op, field) in asked)
                foreach (var (to, value) in sets)
                {
                    if (!SymbolEqualityComparer.Default.Equals(field, to)) continue;
                    bool timed = false;
                    for (var up = op.Parent; up != null && up != condition.Parent; up = up.Parent) timed |= Compares(up);
                    times = Math.Max(times ?? 0.0, timed ? Timed : value.ConstantValue is { HasValue: true, Value: false } ? Changed : 0.0);
                }
            return times;
        }

        static double Then(IOperation condition, IOperation then) => Missing(condition) ? 0.0 : Names(condition, "Reached", "Due") ? Timed : Remembered(condition, new[] { then }) ?? Branch;

        static bool Kept(IOperation condition) => Plain(condition) switch
        {
            IBinaryOperation { OperatorKind: BinaryOperatorKind.NotEquals } b => Plain(b.RightOperand).ConstantValue is { HasValue: true, Value: null },
            IIsPatternOperation { Pattern: INegatedPatternOperation or IRecursivePatternOperation or IDeclarationPatternOperation } => true,
            IInvocationOperation { TargetMethod: { Name: "TryGetValue" or "ContainsKey" or "TryPop" or "Contains" or "Same" or "Is" } } => true,
            IBinaryOperation { OperatorKind: BinaryOperatorKind.ConditionalAnd } both => Kept(both.LeftOperand) || Kept(both.RightOperand),
            IBinaryOperation { OperatorKind: BinaryOperatorKind.ConditionalOr } either => Kept(either.LeftOperand) || Kept(either.RightOperand),
            _ => false,
        };

        static double Past(IOperation condition)
        {
            if (Kept(condition)) return 0.0;
            if (Missing(condition)) return 1.0;
            if (Names(condition, "Reached", "Due")) return Timed;
            return Plain(condition) is IBinaryOperation { OperatorKind: BinaryOperatorKind.Equals } ? Changed : 1.0;
        }

        void InOrder(IEnumerable<IOperation> statements, double often)
        {
            var all = statements.ToArray();
            for (int i = 0; i < all.Length; i++)
            {
                Read(all[i], often);
                var guards = all[i] is ILoopOperation loop ? loop.Body.DescendantsAndSelf().OfType<IConditionalOperation>().Where(g => g.WhenTrue.DescendantsAndSelf().Any(o => o is IReturnOperation)) : all[i] is IConditionalOperation { WhenFalse: null } one && Leaves(one.WhenTrue) ? new[] { one } : Array.Empty<IConditionalOperation>();
                foreach (var guard in guards)
                {
                    double past = Remembered(guard.Condition, all.Skip(i + 1)) ?? (all[i] is ILoopOperation ? 1.0 : Past(guard.Condition));
                    often *= past;
                }
            }
        }

        void Boxes(IConversionOperation c, double often)
        {
            var from = c.Operand.Type;
            if (c.OperatorMethod == null && c.Parent is not IBinaryOperation { Type: { SpecialType: SpecialType.System_String } } && from is { IsValueType: true } && c.Type is { IsReferenceType: true } && !c.ConstantValue.HasValue && c.Operand is not IDefaultValueOperation) Makes(c, $"boxes a {from.Name}", 16 + Size(from), often);
        }

        static string Answers(IOperation value) => Plain(value) switch
        {
            IDelegateCreationOperation d => Answers(d.Target),
            IMethodReferenceOperation m => Health.Key(m.Method),
            IAnonymousFunctionOperation f => At(f.Syntax),
            _ => null,
        };

        void Hands(ISymbol to, IOperation value)
        {
            string by = Answers(value);
            if (by == null || to == null) return;
            Does.GetOrAdd(Health.Key(to), _ => new()).Add(by);
            if (Plain(value) is IDelegateCreationOperation { Target: IAnonymousFunctionOperation f }) Apart(f, by, path, model);
            string of = to.ContainingType?.Name ?? "";
            if (of == "RenderPipelineManager" || of == "Camera" && to.Name.StartsWith("onP", StringComparison.Ordinal) || of == "Application" && to.Name == "onBeforeRender") Asked[by] = Frames;
        }

        static bool OnceOrAside(IDelegateCreationOperation d)
        {
            IOperation by = d.Parent;
            while (by is IArgumentOperation or IConversionOperation) by = by.Parent;
            return by is IObjectCreationOperation { Type: { Name: "Lazy" or "Thread" } } || by is IInvocationOperation { TargetMethod: { } to } && (to.ContainingType.Name is "LowWork" or "Task" or "TaskFactory" or "ThreadPool" or "Parallel" || to.Name is "GetOrAdd");
        }

        void Delegates(IDelegateCreationOperation d, double often)
        {
            double inside = OnceOrAside(d) ? 0.0 : often;
            if (d.Target is IMethodReferenceOperation m)
            {
                Makes(d, "makes a function of a method's name", Handed, often);
                Goes(m.Method.MethodKind == MethodKind.LocalFunction ? At(m.Method.DeclaringSyntaxReferences[0].GetSyntax()) : Health.Key(m.Method), inside);
                if (m.Instance != null) Read(m.Instance, often);
                return;
            }
            if (d.Target is not IAnonymousFunctionOperation f) { Children(d, often); return; }
            var (held, self) = Captured(f);
            if (held.Count > 0) Makes(d, $"makes a function that holds {string.Join(", ", held.Select(h => h.Name).Take(3))}", Handed, often);
            else if (self) Makes(d, "makes a function that holds its own object", Handed, often);
            Read(f.Body, inside);
        }

        (List<ISymbol> held, bool self) Captured(IAnonymousFunctionOperation f)
        {
            var held = new HashSet<ISymbol>(SymbolEqualityComparer.Default);
            bool self = false;
            foreach (var o in f.Body.DescendantsAndSelf())
            {
                var s = o switch { ILocalReferenceOperation l => (ISymbol)l.Local, IParameterReferenceOperation p => p.Parameter, _ => null };
                if (s is ILocalSymbol { IsConst: true }) continue;
                if (o is IInstanceReferenceOperation { ReferenceKind: InstanceReferenceKind.ContainingTypeInstance }) self = true;
                if (s != null && !s.Locations.Any(l => l.SourceSpan.IntersectsWith(f.Syntax.Span) && l.SourceTree == f.Syntax.SyntaxTree)) held.Add(s);
            }
            return (held.ToList(), self);
        }

        void Rooms(SyntaxNode scope, IOperation at, double often)
        {
            var names = new List<ISymbol>();
            foreach (var f in Lambdas) foreach (var s in f.held) if (Scope(s) == scope && !names.Contains(s, SymbolEqualityComparer.Default)) names.Add(s);
            if (names.Count > 0) Makes(at, $"makes a room for {string.Join(", ", names.Select(n => n.Name).Take(3))}, which a function holds", 16 + 8 * names.Count, often);
        }

        SyntaxNode Scope(ISymbol s)
        {
            if (s is IParameterSymbol) return whole;
            for (var n = s.DeclaringSyntaxReferences.FirstOrDefault()?.GetSyntax()?.Parent; n != null; n = n.Parent)
                if (n is BlockSyntax or ForStatementSyntax or CommonForEachStatementSyntax or SwitchStatementSyntax || n == whole) return n;
            return whole;
        }

        List<(IAnonymousFunctionOperation f, List<ISymbol> held)> lambdas;
        IOperation top;
        List<(IAnonymousFunctionOperation f, List<ISymbol> held)> Lambdas => lambdas ??= top.DescendantsAndSelf().OfType<IAnonymousFunctionOperation>().Select(f => (f, Captured(f).held)).Concat(FromLocals()).ToList();

        IEnumerable<(IAnonymousFunctionOperation, List<ISymbol>)> FromLocals()
        {
            foreach (var m in top.DescendantsAndSelf().OfType<IMethodReferenceOperation>().Where(m => m.Method.MethodKind == MethodKind.LocalFunction))
            {
                var syntax = m.Method.DeclaringSyntaxReferences[0].GetSyntax();
                if (model.GetOperation(syntax) is not ILocalFunctionOperation local) continue;
                yield return (null, local.Descendants().Select(o => o switch { ILocalReferenceOperation l => (ISymbol)l.Local, IParameterReferenceOperation p => p.Parameter, _ => null }).Where(s => s != null && s is not ILocalSymbol { IsConst: true } && !s.Locations.Any(l => l.SourceSpan.IntersectsWith(syntax.Span))).Distinct(SymbolEqualityComparer.Default).ToList());
            }
        }

        public void Begin(IOperation op, double often)
        {
            top = op;
            if (op.Syntax != whole) Rooms(whole, op, often);
            Read(op, often);
        }

        void Calls(IInvocationOperation call, double often)
        {
            var to = call.TargetMethod;
            string home = to.ContainingType?.ToString() ?? "", space = to.ContainingNamespace?.ToString() ?? "";
            if (to.MethodKind == MethodKind.DelegateInvoke)
            {
                var held = Plain(call.Instance) switch { IFieldReferenceOperation f => (ISymbol)f.Field, IPropertyReferenceOperation p => p.Property, IEventReferenceOperation e => e.Event, _ => null };
                if (held != null) Goes(Health.Key(held), often);
            }
            else if (to.MethodKind == MethodKind.LocalFunction) Goes(At(to.DeclaringSyntaxReferences[0].GetSyntax()), often);
            else if (Ours(to) || space.StartsWith("Boat", StringComparison.Ordinal) || space.Length == 0) Goes(Health.Key(to), often);
            if (home == "System.Linq.Enumerable") Makes(call, $"asks Linq ({to.Name})", 120, often);
            else if (space.StartsWith("System", StringComparison.Ordinal))
            {
                if (to.ReturnType.SpecialType == SpecialType.System_String && FreshText.Contains(to.Name) && !(to.Name == "ToString" && to.ContainingType.SpecialType == SpecialType.System_String)) Makes(call, $"makes a string ({to.Name})", Text, often);
                else if (FreshLists.Contains(to.Name) || to.Name == "Split") Makes(call, $"makes a list ({to.Name})", UnknownArray, often);
                else if (to.Name == "HasFlag" && to.ContainingType.SpecialType == SpecialType.System_Enum) Makes(call, "boxes a flag (HasFlag)", 40, often);
            }
            else if (space.StartsWith("UnityEngine", StringComparison.Ordinal) && to.ReturnType is IArrayTypeSymbol && !to.Name.EndsWith("NonAlloc", StringComparison.Ordinal)) Makes(call, $"{to.Name} hands a new array", UnknownArray, often);
            Keys(call, to.ContainingType, to.Name, often);
        }

        void Keys(IOperation at, INamedTypeSymbol of, string name, double often)
        {
            if (of is not { IsGenericType: true } || of.ContainingNamespace?.ToString() != "System.Collections.Generic" || of.Name is not ("Dictionary" or "HashSet" or "List")) return;
            if (of.Name == "List" && name is not ("Contains" or "IndexOf" or "Remove") || name is "Clear" or "GetEnumerator") return;
            var key = of.TypeArguments[0];
            if (key is { IsValueType: true, SpecialType: SpecialType.None, TypeKind: TypeKind.Struct } && !key.AllInterfaces.Any(i => i.Name == "IEquatable")) Makes(at, $"boxes a {key.Name} to compare it", 2 * (16 + Size(key)), often);
        }

        void Read(IOperation op, double often)
        {
            if (op == null || often <= 0.0) return;
            switch (op)
            {
                case IThrowOperation or ILocalFunctionOperation or INameOfOperation or ITypeOfOperation: return;
                case IBlockOperation block:
                    Rooms(block.Syntax, block, block.Syntax == whole ? 0.0 : often);
                    InOrder(block.Operations, often);
                    return;
                case IConditionalOperation either:
                    Read(either.Condition, often);
                    bool once = Missing(either.Condition);
                    if (once && !Leaves(either.WhenTrue) || !once) Read(either.WhenTrue, often * Then(either.Condition, either.WhenTrue));
                    Read(either.WhenFalse, often * (once ? 1.0 : Branch));
                    return;
                case ICoalesceAssignmentOperation: return;
                case ICoalesceOperation maybe:
                    Read(maybe.Value, often);
                    Read(maybe.WhenNull, often * Changed);
                    return;
                case IBinaryOperation { OperatorKind: BinaryOperatorKind.ConditionalAnd or BinaryOperatorKind.ConditionalOr } both:
                    Read(both.LeftOperand, often);
                    Read(both.RightOperand, often * (Names(both.LeftOperand, "Reached", "Due") ? Timed : 0.7));
                    return;
                case IBinaryOperation { OperatorKind: BinaryOperatorKind.Add } sum when sum.Type?.SpecialType == SpecialType.System_String:
                    if (!sum.ConstantValue.HasValue && Plain(sum.Parent) is not IBinaryOperation { OperatorKind: BinaryOperatorKind.Add }) Makes(sum, "makes a string", Text, often);
                    Children(sum, often);
                    return;
                case IForEachLoopOperation each:
                    Read(each.Collection, often);
                    Walks(each, often);
                    Rooms(each.Syntax, each, often * Round);
                    Read(each.Body, often * Round);
                    return;
                case IForLoopOperation count:
                    foreach (var b in count.Before) Read(b, often);
                    Rooms(count.Syntax, count, often);
                    Read(count.Condition, often * Round);
                    foreach (var b in count.AtLoopBottom) Read(b, often * Round);
                    Read(count.Body, often * Round);
                    return;
                case IWhileLoopOperation still:
                    Read(still.Condition, often * Round);
                    Read(still.Body, often * Round);
                    return;
                case ISwitchOperation many:
                    Read(many.Value, often);
                    foreach (var c in many.Cases) InOrder(c.Body, often * Branch);
                    return;
                case ISwitchExpressionOperation arms:
                    Read(arms.Value, often);
                    foreach (var a in arms.Arms) Read(a.Value, often * Branch);
                    return;
                case ICatchClauseOperation: return;
                case IDelegateCreationOperation d: Delegates(d, often); return;
                case IEventAssignmentOperation on:
                    if (on.EventReference is IEventReferenceOperation ev) Hands(ev.Event, on.HandlerValue);
                    Read(on.HandlerValue, often);
                    return;
                case ISimpleAssignmentOperation set:
                    Assigned(set.Target, set.Value);
                    if (set.Target is IPropertyReferenceOperation { Property: { SetMethod: { } setter } } to)
                    {
                        Goes(Health.Key(setter), often);
                        Children(to, often);
                    }
                    else Read(set.Target, often);
                    Read(set.Value, often);
                    return;
                case ICompoundAssignmentOperation more:
                    Assigned(more.Target, more.Value);
                    if (more.Type?.SpecialType == SpecialType.System_String) Makes(more, "makes a string", Text, often);
                    Children(more, often);
                    return;
                case IInvocationOperation call:
                    double told = call.TargetMethod.ContainingType?.Name == "Debug" ? often * Said : often;
                    Calls(call, told);
                    Children(call, told);
                    return;
                case IPropertyReferenceOperation read:
                    if (read.Property.GetMethod is { } get) Goes(Health.Key(get), often);
                    Fresh(read, often);
                    if (read.Property.IsIndexer) Keys(read, read.Property.ContainingType, "this", often);
                    Children(read, often);
                    return;
                case IObjectCreationOperation made:
                    if (made.Type is { IsReferenceType: true } type)
                    {
                        Makes(made, $"makes a new {type.Name}", Body(type), often);
                        Goes(Begun(type), often);
                    }
                    if (made.Constructor != null) Goes(Health.Key(made.Constructor), often);
                    Children(made, often);
                    return;
                case IAnonymousObjectCreationOperation nameless:
                    Makes(nameless, "makes a new nameless object", 40, often);
                    Children(nameless, often);
                    return;
                case IArrayCreationOperation array:
                    double long_ = array.DimensionSizes.Aggregate(1.0, (n, d) => n * (d.ConstantValue is { HasValue: true, Value: int k } ? k : double.NaN));
                    if (long_ != 0.0) Makes(array, array.IsImplicit ? "makes an array for what is handed over" : "makes a new array", double.IsNaN(long_) ? UnknownArray : (int)Math.Min(32 + long_ * Size(((IArrayTypeSymbol)array.Type).ElementType), 1 << 24), often);
                    Children(array, often);
                    return;
                case IInterpolatedStringOperation said:
                    if (!said.ConstantValue.HasValue) Makes(said, "makes a string", Text, often);
                    Children(said, often);
                    return;
                case IConversionOperation c:
                    Boxes(c, often);
                    Children(c, often);
                    return;
                default: Children(op, often); return;
            }
        }

        void Assigned(IOperation target, IOperation value)
        {
            if (target is ITupleOperation many && Plain(value) is ITupleOperation values) for (int i = 0; i < many.Elements.Length && i < values.Elements.Length; i++) Assigned(many.Elements[i], values.Elements[i]);
            var to = target switch { IFieldReferenceOperation f => (ISymbol)f.Field, IPropertyReferenceOperation p => p.Property, IEventReferenceOperation e => e.Event, _ => null };
            if (to != null) Hands(to, value);
        }

        void Fresh(IPropertyReferenceOperation read, double often)
        {
            if (read.Parent is IAssignmentOperation set && set.Target == read || !(read.Property.ContainingNamespace?.ToString() ?? "").StartsWith("UnityEngine", StringComparison.Ordinal)) return;
            if (read.Property.Type is IArrayTypeSymbol || read.Property.Name is "name" or "tag" && Is(read.Property.ContainingType, "Object") || read.Property.Name is "material") Makes(read, $"reads {read.Property.ContainingType.Name}.{read.Property.Name}, which is made afresh", read.Property.Type is IArrayTypeSymbol ? UnknownArray : Text, often);
        }

        void Walks(IForEachLoopOperation each, double often)
        {
            if (model.GetForEachStatementInfo((CommonForEachStatementSyntax)each.Syntax).GetEnumeratorMethod is not { } begins) return;
            var from = Plain(each.Collection).Type;
            if (from is IArrayTypeSymbol || from?.SpecialType == SpecialType.System_String) return;
            Goes(Health.Key(begins), often);
            if (begins.ReturnType.IsReferenceType) Makes(each, $"walks a {from?.Name} by an object made for it", 48, often);
        }
    }

    static string Begun(ITypeSymbol type) => $"begun {Health.Key(type)}";

    static void Apart(IAnonymousFunctionOperation f, string key, string path, SemanticModel model)
    {
        var work = new Work { Name = "a function handed on" };
        if (!Works.TryAdd(key, work)) return;
        new Walk { into = work, path = path, model = model, whole = f.Syntax }.Begin(f.Body, 1.0);
    }

    static void ReadBody(SyntaxNode node, SyntaxNode body, IMethodSymbol symbol, string key, SemanticModel model, string path)
    {
        if (key == null || model.GetOperation(body) is not { } op) return;
        while (op.Parent is not null && op.Parent.Syntax == body) op = op.Parent;
        var work = new Work { Name = $"{symbol.ContainingType.Name}.{(symbol.AssociatedSymbol ?? symbol).Name}" };
        if (!Works.TryAdd(key, work)) return;
        if (Roots.TryGetValue(symbol.Name, out double often) && Is(symbol.ContainingType, "MonoBehaviour")) work.Root = often;
        if (Drawing.Contains(symbol.Name) && (Is(symbol.ContainingType, "ScriptableRenderPass") || Is(symbol.ContainingType, "ScriptableRendererFeature"))) work.Root = Frames;
        if (body.DescendantNodes(n => n is not LocalFunctionStatementSyntax).Any(n => n is YieldStatementSyntax)) work.Things.Add(new Made { What = "makes the walker of what it hands out one by one", Path = path, Line = Health.LineOf(node), Bytes = 80, Often = 1.0 });
        if (symbol.IsAsync) work.Things.Add(new Made { What = "makes a waiting task", Path = path, Line = Health.LineOf(node), Bytes = 120, Often = 1.0 });
        new Walk { into = work, path = path, model = model, whole = node }.Begin(op, 1.0);
        foreach (var local in body.DescendantNodes().OfType<LocalFunctionStatementSyntax>())
            if (((SyntaxNode)local.Body ?? local.ExpressionBody) is { } inner && model.GetOperation(inner) is { } its)
            {
                var part = new Work { Name = $"{work.Name}'s {local.Identifier.Text}" };
                if (Works.TryAdd(At(local), part)) new Walk { into = part, path = path, model = model, whole = local }.Begin(its, 1.0);
            }
        if (symbol.IsOverride) for (var o = symbol.OverriddenMethod; o != null; o = o.OverriddenMethod) Does.GetOrAdd(Health.Key(o), _ => new()).Add(key);
        foreach (var face in symbol.ContainingType.AllInterfaces.Where(Ours))
            foreach (var m in face.GetMembers().OfType<IMethodSymbol>())
                if (SymbolEqualityComparer.Default.Equals(symbol.ContainingType.FindImplementationForInterfaceMember(m), symbol)) Does.GetOrAdd(Health.Key(m), _ => new()).Add(key);
    }

    public static void Read(SyntaxTree tree, SemanticModel model, string path)
    {
        foreach (var node in tree.GetRoot().DescendantNodes())
        {
            switch (node)
            {
                case BaseMethodDeclarationSyntax method when ((SyntaxNode)method.Body ?? method.ExpressionBody) is { } body && model.GetDeclaredSymbol(method) is IMethodSymbol symbol: ReadBody(method, body, symbol, Health.Key(symbol), model, path); break;
                case AccessorDeclarationSyntax part when ((SyntaxNode)part.Body ?? part.ExpressionBody) is { } got && model.GetDeclaredSymbol(part) is IMethodSymbol accessor: ReadBody(part, got, accessor, Health.Key(accessor), model, path); break;
                case PropertyDeclarationSyntax { ExpressionBody: { } said } property when model.GetDeclaredSymbol(property) is IPropertySymbol { GetMethod: { } arrow }: ReadBody(property, said, arrow, Health.Key(arrow), model, path); break;
                case IndexerDeclarationSyntax { ExpressionBody: { } given } indexer when model.GetDeclaredSymbol(indexer) is IPropertySymbol { GetMethod: { } ask }: ReadBody(indexer, given, ask, Health.Key(ask), model, path); break;
                case EqualsValueClauseSyntax first when Kept(first, model) is { } field && model.GetOperation(first) is { } begun:
                    if (first.Value is LambdaExpressionSyntax && model.GetOperation(first.Value) is IAnonymousFunctionOperation f)
                    {
                        Does.GetOrAdd(Health.Key(field), _ => new()).Add(At(f.Syntax));
                        Apart(f, At(f.Syntax), path, model);
                    }
                    if (field.IsStatic) break;
                    var work = Works.GetOrAdd(Begun(field.ContainingType), _ => new Work { Name = $"a new {field.ContainingType.Name}" });
                    var aside = new Work();
                    new Walk { into = aside, path = path, model = model, whole = first }.Begin(begun, 1.0);
                    lock (work)
                    {
                        work.Things.AddRange(aside.Things);
                        work.Calls.AddRange(aside.Calls);
                    }
                    break;
            }
        }
    }

    static ISymbol Kept(EqualsValueClauseSyntax first, SemanticModel model) => first.Parent switch
    {
        VariableDeclaratorSyntax v => model.GetDeclaredSymbol(v) is IFieldSymbol { IsConst: false } f ? f : null,
        PropertyDeclarationSyntax p => model.GetDeclaredSymbol(p),
        _ => null,
    };

    public static List<object> Found()
    {
        foreach (var (key, often) in Asked) if (Works.TryGetValue(key, out var w)) w.Root = often;
        var found = new Dictionary<string, (Made thing, double often, string way, SortedSet<string> from)>();
        foreach (var root in Works.Values.Where(w => w.Root > 0.0).OrderBy(w => w.Name, StringComparer.Ordinal))
        {
            var best = new Dictionary<Work, double>();
            var todo = new PriorityQueue<(Work at, double often, string way), double>();
            todo.Enqueue((root, root.Root, root.Name), -root.Root);
            while (todo.TryDequeue(out var next, out _))
            {
                var (at, often, way) = next;
                if (!best.TryAdd(at, often)) continue;
                foreach (var t in at.Things)
                {
                    double times = Math.Min(Most, often * t.Often);
                    if (times < Seldom) continue;
                    string id = $"{t.Path}:{t.Line} {t.What}";
                    var from = found.TryGetValue(id, out var was) ? was.from : new SortedSet<string>(StringComparer.Ordinal);
                    from.Add(root.Name);
                    if (was.thing == null || times > was.often) found[id] = (t, times, way, from);
                }
                foreach (var (to, share) in at.Calls)
                {
                    double times = Math.Min(Most, often * share);
                    if (times < Seldom) continue;
                    foreach (string one in Does.TryGetValue(to, out var many) ? many.Distinct().Append(to) : new[] { to })
                        if (Works.TryGetValue(one, out var called) && !best.ContainsKey(called)) todo.Enqueue((called, times, way.Count(c => c == '>') < 8 ? $"{way} > {called.Name}" : way), -times);
                }
            }
        }
        return found.Values.OrderByDescending(f => f.often * f.thing.Bytes).ThenBy(f => f.thing.Path, StringComparer.Ordinal).ThenBy(f => f.thing.Line).Select(f => (object)new { path = f.thing.Path, line = f.thing.Line, what = f.thing.What, bytes = f.thing.Bytes, often = Math.Round(f.often, 1), f.way, from = f.from.ToArray() }).ToList();
    }
}

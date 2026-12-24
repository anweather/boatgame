using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Operations;

// Numbers at their own widths: a float's sum is rounded once, as the machine does it; an int wraps; a cast cuts as .NET 8 cuts on a PC.
public sealed partial class Writer
{
    string Sum(BinaryOperatorKind kind, ITypeSymbol type, string a, string b, IOperation left, IOperation right, bool strict, IOperation at)
    {
        var k = Kind(type);
        if (kind is BinaryOperatorKind.Equals or BinaryOperatorKind.NotEquals)
        {
            bool none = right.ConstantValue is { HasValue: true, Value: null } || left.ConstantValue is { HasValue: true, Value: null };
            if (!none && left.Type is { IsValueType: true } l && !Plain(l) || NotHeld(left.Type)) return Say(at, $"{left.Type} compared");
            return $"({a} {(kind == BinaryOperatorKind.Equals ? "==" : "!=")}{(none ? "" : "=")} {b})";
        }
        if (kind is BinaryOperatorKind.LessThan or BinaryOperatorKind.LessThanOrEqual or BinaryOperatorKind.GreaterThan or BinaryOperatorKind.GreaterThanOrEqual)
        {
            if (NotHeld(left.Type)) return Say(at, $"a {left.Type}");
            return $"({a} {(kind switch { BinaryOperatorKind.LessThan => "<", BinaryOperatorKind.LessThanOrEqual => "<=", BinaryOperatorKind.GreaterThan => ">", _ => ">=" })} {b})";
        }
        if (kind == BinaryOperatorKind.ConditionalAnd) return $"({a} && {b})";
        if (kind == BinaryOperatorKind.ConditionalOr) return $"({a} || {b})";
        if (strict) return Say(at, "a checked sum");
        string sign = kind switch
        {
            BinaryOperatorKind.Add => "+", BinaryOperatorKind.Subtract => "-", BinaryOperatorKind.Multiply => "*", BinaryOperatorKind.Divide => "/", BinaryOperatorKind.Remainder => "%",
            BinaryOperatorKind.And => "&", BinaryOperatorKind.Or => "|", BinaryOperatorKind.ExclusiveOr => "^", BinaryOperatorKind.LeftShift => "<<", BinaryOperatorKind.RightShift => ">>", _ => null,
        };
        if (sign == null) return Say(at, $"the operator {kind}");
        bool whole = sign is "&" or "|" or "^" or "<<" or ">>";
        if (k == SpecialType.System_Single && !whole) return $"$f({a} {sign} {b})";
        if (k == SpecialType.System_Double && !whole) return $"({a} {sign} {b})";
        if (k == SpecialType.System_Boolean && sign is "&" or "|" or "^" && k == SpecialType.System_Boolean) return sign == "^" ? $"({a} !== {b})" : $"!!({a} {sign} {b})";
        if (Long(k))
        {
            string held = k == SpecialType.System_Int64 ? "$l" : "$lu";
            return sign is "<<" or ">>" ? $"{held}({a} {sign} BigInt({b} & 63))" : sign is "/" or "%" ? $"$ldiv{(k == SpecialType.System_Int64 ? "" : "u")}({a}, {b}, {(sign == "%" ? "true" : "false")})" : whole ? $"({a} {sign} {b})" : $"{held}({a} {sign} {b})";
        }
        bool over = right?.ConstantValue is { HasValue: true, Value: int and not 0 or uint and not 0u };
        if (k == SpecialType.System_Int32 || type.TypeKind == TypeKind.Enum && Small(k))
            return sign switch { "*" => $"Math.imul({a}, {b})", "/" => over ? $"({a} / {b} | 0)" : $"$div({a}, {b})", "%" => over ? $"({a} % {b} | 0)" : $"$rem({a}, {b})", _ when whole => $"({a} {sign} {b})", _ => $"({a} {sign} {b} | 0)" };
        if (k == SpecialType.System_UInt32)
            return sign switch { "*" => $"(Math.imul({a}, {b}) >>> 0)", "/" => over ? $"({a} / {b} >>> 0)" : $"$divu({a}, {b})", "%" => over ? $"({a} % {b})" : $"$remu({a}, {b})", ">>" => $"({a} >>> {b})", _ when whole => $"(({a} {sign} {b}) >>> 0)", _ => $"({a} {sign} {b} >>> 0)" };
        return Say(at, $"a sum of {type.ToDisplayString()}");
    }

    static bool Long(SpecialType k) => k is SpecialType.System_Int64 or SpecialType.System_UInt64;

    string Unary(IUnaryOperation u)
    {
        string v = Expression(u.Operand);
        if (u.OperatorMethod is { } own && Reached.Ours(own)) return $"{MethodName(own)}({v})";
        var k = Kind(u.Type);
        bool real = k is SpecialType.System_Single or SpecialType.System_Double;
        if (u.IsLifted || u.IsChecked && !real) return Say(u, "a sign of an odd kind");
        return u.OperatorKind switch
        {
            UnaryOperatorKind.Not => $"!{v}",
            UnaryOperatorKind.Plus => v,
            UnaryOperatorKind.Minus when real => $"(-{v})",
            UnaryOperatorKind.Minus when k == SpecialType.System_Int32 => $"(-{v} | 0)",
            UnaryOperatorKind.Minus when k == SpecialType.System_Int64 => $"$l(-{v})",
            UnaryOperatorKind.BitwiseNegation when Long(k) => $"{(k == SpecialType.System_Int64 ? "$l" : "$lu")}(~{v})",
            UnaryOperatorKind.BitwiseNegation when k == SpecialType.System_Int32 => $"(~{v})",
            UnaryOperatorKind.BitwiseNegation when k == SpecialType.System_UInt32 => $"(~{v} >>> 0)",
            _ => Say(u, $"the sign {u.OperatorKind} on {u.Type.ToDisplayString()}"),
        };
    }

    string Converted(IConversionOperation c)
    {
        if (c.OperatorMethod is { } span && IsSpan(c.Type) && (c.Operand.Type is IArrayTypeSymbol || Spans(c.Operand.Type) != null)) return $"$span({Expression(c.Operand)})";
        if (c.OperatorMethod is { } own) return Reached.Ours(own) ? $"{MethodName(own)}({Expression(c.Operand)})" : Say(c, own.ToDisplayString());
        if (c.IsTryCast)
        {
            string t = Temp();
            return $"({t} = {Expression(c.Operand)}, {Question(t, c.Type, c)} ? {t} : null)";
        }
        if (Boxed(c.Operand) is { } inside && (Same(inside, c.Type) || Kind(inside) != SpecialType.None && Kind(inside) == Kind(c.Type))) return Expression(c.Operand);
        if (c is { IsImplicit: false } && Reached.Ours(c.Type) && c.Operand.Type is { IsValueType: false } from && !c.Type.IsValueType && !reached.all.ClassifyCommonConversion(from, c.Type).IsImplicit)
        {
            string t = Temp();
            return $"({t} = {Expression(c.Operand)}, {t} == null || {Question(t, c.Type, c)} ? {t} : $throw('InvalidCastException'))";
        }
        return Cast(Expression(c.Operand), c.Operand.Type, c.Type, c);
    }

    string Cast(string v, ITypeSymbol from, ITypeSymbol to, IOperation at)
    {
        if (from == null || to == null || Same(from, to)) return v;
        static ITypeSymbol Held(ITypeSymbol t) => t is INamedTypeSymbol { OriginalDefinition.SpecialType: SpecialType.System_Nullable_T } n ? n.TypeArguments[0] : null;
        if (Held(from) is { } inner) return Held(to) != null ? Same(inner, Held(to)) ? v : Say(at, "a missing number cast") : Cast($"$val({v})", inner, to, at);
        if (Held(to) is { } within) return Cast(v, from, within, at);
        SpecialType a = Kind(from), b = Kind(to);
        if (a == b && a != SpecialType.None) return v;
        bool real = a is SpecialType.System_Single or SpecialType.System_Double;
        if (Long(a))
        {
            string cut = a == SpecialType.System_Int64 ? "" : "u";
            switch (b)
            {
                case SpecialType.System_Int64: return $"$l({v})";
                case SpecialType.System_UInt64: return $"$lu({v})";
                case SpecialType.System_Double: return $"Number({v})";
                case SpecialType.System_Single: return cut == "" ? $"$lf({v})" : $"$f(Number({v}))";
                case SpecialType.System_Int32: return $"Number(BigInt.asIntN(32, {v}))";
                case SpecialType.System_UInt32: return $"Number(BigInt.asUintN(32, {v}))";
                case SpecialType.System_Char or SpecialType.System_UInt16: return $"Number(BigInt.asUintN(16, {v}))";
                case SpecialType.System_Byte: return $"Number(BigInt.asUintN(8, {v}))";
                case SpecialType.System_Int16: return $"Number(BigInt.asIntN(16, {v}))";
            }
        }
        if (b == SpecialType.System_Int64 && real) return $"$dl({v})";
        if (real && b is SpecialType.System_Byte or SpecialType.System_SByte or SpecialType.System_Int16 or SpecialType.System_UInt16 or SpecialType.System_Char) return Cast($"$i({v})", reached.all.GetSpecialType(SpecialType.System_Int32), to, at);
        if (real && b == SpecialType.System_UInt32) return $"Number(BigInt.asUintN(32, $dl({v})))";
        if (Long(b) && (a == SpecialType.System_UInt32 || Small(a))) return b == SpecialType.System_UInt64 && a != SpecialType.System_UInt32 ? $"$lu(BigInt({v}))" : $"BigInt({v})";
        if (real || a == SpecialType.System_UInt32 || Small(a))
            switch (b)
            {
                case SpecialType.System_Double: return v;
                case SpecialType.System_Single: return a == SpecialType.System_Double || a is SpecialType.System_Int32 or SpecialType.System_UInt32 ? $"$f({v})" : v;
                case SpecialType.System_Int32: return real ? $"$i({v})" : a == SpecialType.System_UInt32 ? $"({v} | 0)" : v;
                case SpecialType.System_UInt32 when !real: return $"({v} >>> 0)";
                case SpecialType.System_Char or SpecialType.System_UInt16 when !real: return $"({v} & 65535)";
                case SpecialType.System_Byte when !real: return $"({v} & 255)";
                case SpecialType.System_Int16 when !real: return $"({v} << 16 >> 16)";
                case SpecialType.System_SByte when !real: return $"({v} << 24 >> 24)";
            }
        if (from.IsValueType && Reached.Ours(from) && from.TypeKind == TypeKind.Struct && to.TypeKind == TypeKind.Interface) return $"$copy({v})";
        if (!from.IsValueType && !to.IsValueType && at is not IConversionOperation { IsImplicit: false }) return v;
        if (from is INamedTypeSymbol { IsTupleType: true } x && to is INamedTypeSymbol { IsTupleType: true } y && x.TupleElements.Zip(y.TupleElements).All(p => Same(p.First.Type, p.Second.Type))) return v;
        if (!from.IsValueType && !to.IsValueType && reached.all.ClassifyCommonConversion(from, to).IsImplicit) return v;
        return Say(at, $"{from.ToDisplayString()} taken as {to.ToDisplayString()}");
    }
}

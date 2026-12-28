using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

// The meteors' plain rules in play (D41, X23; Meteors plays them): the spell's and the strike's rules read from their files and warmed, the casts' methods compiled ahead (a player compiled ahead whole, the Mac's, has nothing left to compile), a rogue wave running written as a line and read back for a player joining, and the flights that land this tick.
public static class MeteorRules
{
    public static (int ready, int left) Compiled(System.Reflection.Assembly assembly)
    {
        const System.Reflection.BindingFlags Declared = System.Reflection.BindingFlags.DeclaredOnly | System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic;
        int ready = 0, left = 0;
        if (!System.Runtime.CompilerServices.RuntimeFeature.IsDynamicCodeCompiled) return (ready, left);
        System.Type[] types;
        try
        {
            types = assembly.GetTypes();
        }
        catch (System.Reflection.ReflectionTypeLoadException e)
        {
            types = e.Types;
        }
        var closed = new List<System.Type>();
        foreach (var type in types)
        {
            if (type == null || type.ContainsGenericParameters) continue;
            closed.Add(type);
            foreach (var field in type.GetFields(Declared))
                if (field.FieldType.IsGenericType && !field.FieldType.ContainsGenericParameters && !closed.Contains(field.FieldType)) closed.Add(field.FieldType);
        }
        foreach (var type in closed)
        {
            var methods = new List<System.Reflection.MethodBase>(type.GetMethods(Declared));
            methods.AddRange(type.GetConstructors(Declared));
            foreach (var method in methods)
            {
                if (method.IsAbstract || method.ContainsGenericParameters || method.GetMethodBody() == null) continue;
                try
                {
                    System.Runtime.CompilerServices.RuntimeHelpers.PrepareMethod(method.MethodHandle);
                    ready++;
                }
                catch (System.Exception e) when (e is System.ArgumentException || e is System.NotSupportedException || e is System.TypeLoadException || e is System.BadImageFormatException)
                {
                    left++;
                }
            }
        }
        return (ready, left);
    }

    public static (StrikeSpell spell, StrikeRules rules) Read(string folder)
    {
        var spell = MeteorSpell.FromRules(File.ReadAllText(Path.Combine(folder, MeteorSpell.SpellsFile)), File.ReadAllText(Path.Combine(folder, MeteorSpell.SimFile)));
        var rules = StrikeRules.FromJson(File.ReadAllText(Path.Combine(folder, StrikeRules.FileName)));
        return (spell, rules);
    }

    public static (StrikeSpell spell, StrikeRules rules) Warmed((StrikeSpell spell, StrikeRules rules) read)
    {
        var cast = new MeteorCast(0.0, 0.0, 0.0, 100.0, 0);
        MeteorStrike.Landing(cast, read.rules);
        RogueWave.Focus(cast, read.rules);
        RogueWave.Of(cast, read.rules, read.spell.TicksPerSecond).HeightAt(0.0, 0.0, 6.0);
        LightningStrike.Aim(cast, read.rules);
        LightningStrike.StrikeTick(cast, read.rules);
        var berg = Iceberg.Of(cast, read.rules, read.spell.TicksPerSecond);
        System.Linq.Enumerable.Count(berg.Outline(berg.X, berg.Z));
        return read;
    }

    public static string RunningLine(Vector3 from, Vector3 aim, long tick, int on, ulong fate) =>
        string.Join(" ", new[] { from.x, from.y, from.z, aim.x, aim.y, aim.z }.Select(f => f.ToString("R", System.Globalization.CultureInfo.InvariantCulture))) + $" {tick} {on} {fate}";

    public static bool RunningOf(string line, out Vector3 from, out Vector3 aim, out long tick, out int on, out ulong fate)
    {
        from = aim = Vector3.zero;
        tick = 0;
        on = 0;
        fate = 0UL;
        var p = line.Split(' ');
        if (p.Length != 8 && p.Length != 9) return false;
        float F(int i) => float.Parse(p[i], System.Globalization.CultureInfo.InvariantCulture);
        from = new Vector3(F(0), F(1), F(2));
        aim = new Vector3(F(3), F(4), F(5));
        tick = long.Parse(p[6], System.Globalization.CultureInfo.InvariantCulture);
        on = int.Parse(p[7], System.Globalization.CultureInfo.InvariantCulture);
        fate = p.Length > 8 ? ulong.Parse(p[8], System.Globalization.CultureInfo.InvariantCulture) : 0UL;
        return true;
    }

    public static bool Contains(IReadOnlyList<MeteorFlight> flying, MeteorFlight one)
    {
        for (int i = 0; i < flying.Count; i++)
            if (flying[i] == one) return true;
        return false;
    }

    public static bool Landings(MeteorPlay play, long tick, List<(double x, double z, double reach)> landings)
    {
        landings.Clear();
        foreach (var flight in play.Flying)
        {
            if (flight.Fall.LandsAt > tick) continue;
            var (x, z, _) = MeteorStrike.Landing(flight.Cast, play.Rules);
            landings.Add((x, z, MeteorStrike.BurstRadiusOf(play.Spell, flight.Cast.Charge, play.Rules)));
        }
        return landings.Count > 0;
    }
}

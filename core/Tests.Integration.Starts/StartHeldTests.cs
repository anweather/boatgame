// A start stays light in plain memory: the island one wakes on and home, made as the game makes them with every part a player has, hold no more than their share before their meshes are handed over, and once let go only home's plan with its broken rock stays, for its world still stands (the birds' memory of islands has a limit and a test of its own, ColonyKnownTests), however many threads made them. A failure names what holds the most. tools/start-weight says the same of any world, of one island and of the switches given it.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using NUnit.Framework;

[NonParallelizable, Property("Alone", "weighs the whole process's memory")]
public class StartHeldTests
{
    const float MostOfTheCay = 20f, MostOfHome = 320f, MostLeftBehind = 100f;

    static float Kept() => HeapLives.Bytes() / 1e6f;

    [Test]
    public void SmallThingsAreWeighedOnce()
    {
        const int things = 50000, each = 1000;
        long before = HeapLives.Bytes();
        var small = new byte[things][];
        for (int k = 0; k < things; k++) small[k] = new byte[each];
        long held = HeapLives.Bytes() - before;
        GC.KeepAlive(small);
        Assert.That(held, Is.EqualTo((long)things * each).Within(10).Percent);
    }

    static RaisedIsland Made(IslandPlan plan)
    {
        var island = new RaisedIsland(plan, plan.seed);
        IslandPlan.MakingBegins();
        try { RaisingStep.MakeAll(island, () => 0.0); }
        finally { IslandPlan.MakingEnds(); }
        return island;
    }

    static string WhoHolds(RaisedIsland island)
    {
        const BindingFlags own = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
        var states = (Dictionary<Type, object>)typeof(RaisedIsland).GetField("state", own).GetValue(island);
        var walk = new HeapWalk();
        walk.KeepsOutOf(island);
        walk.KeepsOutOf(island.plan);
        foreach (object state in states.Values) walk.KeepsOutOf(state);
        var parts = states.SelectMany(s => s.Key.GetFields(own).Select(f => ($"{s.Key.FullName}.{f.Name}", f.GetValue(s.Value)))).Concat(typeof(RaisedIsland).GetFields(own).Where(f => f.Name != "state" && f.Name != "plan").Select(f => (f.Name, f.GetValue(island))));
        return string.Join(", ", parts.Select(p => (p.Item1, mb: walk.Paths(p.Item2, 1).bytes / 1e6)).OrderByDescending(p => p.mb).Take(8).Select(p => $"{p.Item1} {p.mb:0.0} MB"));
    }

    static string WhoKeeps()
    {
        const BindingFlags any = BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly;
        var walk = new HeapWalk();
        var statics = typeof(RaisedIsland).Assembly.GetTypes().Where(t => !t.ContainsGenericParameters).SelectMany(t => t.GetFields(any)).Where(f => !f.IsLiteral && !f.FieldType.IsPrimitive && !f.IsDefined(typeof(ThreadStaticAttribute), false));
        return string.Join(", ", statics.Select(f => (name: f.DeclaringType.FullName + "." + f.Name, mb: walk.Paths(f.GetValue(null), 1).bytes / 1e6)).OrderByDescending(p => p.mb).Take(8).Select(p => $"{p.name} {p.mb:0.0} MB"));
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    static void Weighed(string name, Func<IslandWorld, IslandPlan> which, float most, float before)
    {
        var world = AsAPlayerStarts.Tell(new IslandWorld());
        var island = Made(which(world));
        float held = Kept() - before;
        string who = WhoHolds(island);
        TestContext.Out?.WriteLine($"{name}: {held:0} MB of plain memory once made; {who}");
        Assert.Less(held, most, $"{name} holds more than its share: {who}");
        GC.KeepAlive(world);
    }

    [TestCase("the island one wakes on", MostOfTheCay)]
    [TestCase("home", MostOfHome)]
    public void WhatAStartMakesStaysInItsShareAndIsGivenBack(string name, float most)
    {
        float before = Kept();
        Weighed(name, w => name == "home" ? w.Home(1) : w.Wreck(1), most, before);
        Colony.Forget();
        float left = Kept() - before;
        string who = WhoKeeps();
        TestContext.Out?.WriteLine($"{name}: {left:0} MB left behind once it is let go, {LowWork.Threads.Count} threads having made it; kept for good: {who}");
        Assert.Less(left, MostLeftBehind, $"{name} let go is not given back; kept for good: {who}");
    }
}

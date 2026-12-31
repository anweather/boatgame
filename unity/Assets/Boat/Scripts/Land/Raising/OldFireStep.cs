using System.Collections.Generic;
using UnityEngine;

// The old fire behind a great fall in play (646, -great-fall): while one is within a stone's throw of it the torches in hands heat its sticks by the game's own rule (OldFireBurns), and once they burn it is a gathering's fire like any other, with that fire's light, flames and place on the ground's light; let go of with its island.
public sealed partial class RiverRaisingStep
{
    public const float OldFireWithin = 60f, OldFireSize = 0.45f;

    public sealed partial class Made
    {
        internal OldFireBurns oldFire;
        internal GatheringFire burning;
    }

    readonly List<Vector3> torchHeads = new();

    void OldFires(RaisedIsland island, Vector3 eye)
    {
        var g = island.Of<Made>();
        if (g.land.great?.old is not { } old) return;
        bool near = (eye - old.at).sqrMagnitude < OldFireWithin * OldFireWithin;
        if (!near && g.burning == null) return;
        var root = island.root.transform;
        g.oldFire ??= new OldFireBurns(old.at, old.laid);
        torchHeads.Clear();
        foreach (var t in Torch.All)
            if (t != null && t.Burning) torchHeads.Add(t.Head - root.position);
        g.oldFire.Step(GameClock.Step, Around(root.position + old.at), torchHeads, VillagePatches.TorchReach);
        if (g.burning == null && !g.oldFire.Burning) return;
        if (Village.Instance is not { } home || home.FlameMaterial == null) return;
        g.burning ??= new GatheringFire(home, root, root.position + old.at + Vector3.up * 0.12f, OldFireSize, 9);
        bool lit = near && g.oldFire.Burning;
        g.burning.Burns(lit, lit);
        if (lit)
        {
            g.burning.Grows(Mathf.Lerp(0.45f, 1f, g.oldFire.Burns));
            g.burning.Shines(true);
        }
        else Darkens(g);
    }

    static PatchAir Around(Vector3 at)
    {
        var (sky, sea) = (SkyInScene.Handed, SeaInScene.Handed);
        float rain = 0f;
        if (sky.Here)
        {
            var here = sky.WeatherAt(new Vector2(at.x, at.z));
            rain = Mathf.Max(here.Rain, here.rainSheet);
        }
        return new PatchAir(rain, 0f, sea.Here ? sea.WindAt(at) : Vector3.zero);
    }

    static void Darkens(Made g)
    {
        if (g.burning != null && g.burning.LetsGo()) FireLights.Drop(FireLights.VillageFire);
    }

    static void PutsAway(Made g)
    {
        Darkens(g);
        (g.oldFire, g.burning) = (null, null);
    }
}

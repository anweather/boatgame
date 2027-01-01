using System.Collections.Generic;
using UnityEngine;

// The old fire behind a great fall in play (646, -great-fall): the torches in hands heat its sticks by the game's own rule (OldFireBurns), the one who keeps the world works it out for all and a save holds it (688, OldFireKept); once they burn it is a gathering's fire like any other, with that fire's light, flames and place on the ground's light, let go of with its island; and sticks burnt through lie no longer in their ring.
public sealed partial class RiverRaisingStep
{
    public const float OldFireWithin = 60f, OldFireSize = 0.45f;

    public sealed partial class Made
    {
        internal GatheringFire burning;
    }

    readonly List<Vector3> torchHeads = new();
    static OldFireKept oldFire;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void OldFireBegins() => oldFire = IslandWorld.Current.GreatFalls && IslandWorld.Current.TornFalls && RiverSwitch.OnIn(CommandLine.Given) ? new OldFireKept(new OverTheNetwork()) : null;

    sealed class OverTheNetwork : OldFireKept.IToTheOthers
    {
        public bool Keeper => Shared.Keeper;
        public bool Together => Shared.Together && Shared.Joined;
        public bool Crew => Shared.Crew;
        public void Patches(byte[] message) => Shared.Send.ThingPatches(OldFireKept.Name, message);
        public void Ask() => Shared.Send.ThingPatchesAsk(OldFireKept.Name);
        public void Flame(Vector3 at) => Shared.Send.ThingDeed(OldFireKept.Name, OldFireKept.DeedFlame, at);
    }

    void OldFireKeeps()
    {
        if (oldFire == null) return;
        torchHeads.Clear();
        var air = new PatchAir(0f, 0f, Vector3.zero);
        if (near?.Of<Made>().land.great?.old is { } old)
        {
            var at = near.root.transform.position + old.at;
            foreach (var t in Torch.All)
                if (t != null && t.Burning) torchHeads.Add(t.Head - at);
            air = Around(at);
        }
        oldFire.Step(GameClock.Step, air, torchHeads);
    }

    void OldFires(RaisedIsland island, Vector3 eye)
    {
        var g = island.Of<Made>();
        if (oldFire == null || g.land.great?.old is not { } old) return;
        bool near = (eye - old.at).sqrMagnitude < OldFireWithin * OldFireWithin;
        if (near && oldFire.BurntDown) Sinks(g, old.at.y);
        if (g.burning == null && !(near && oldFire.Burning)) return;
        if (Village.Instance is not { } home || home.FlameMaterial == null) return;
        var root = island.root.transform;
        g.burning ??= new GatheringFire(home, root, root.position + old.at + Vector3.up * 0.12f, OldFireSize, 9);
        bool lit = near && oldFire.Burning;
        g.burning.Burns(lit, lit);
        if (lit)
        {
            g.burning.Grows(Mathf.Lerp(0.45f, 1f, oldFire.burns.Burns));
            g.burning.Shines(true);
        }
        else Darkens(g);
    }

    static void Sinks(Made g, float ground)
    {
        foreach (var shown in g.shown.Values)
        {
            if (shown.burnsTo <= shown.burnsFrom || shown.mesh == null) continue;
            var at = shown.mesh.vertices;
            for (int k = shown.burnsFrom; k < shown.burnsTo; k++) at[k].y = ground - 0.3f;
            shown.mesh.vertices = at;
            shown.burnsTo = shown.burnsFrom;
        }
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
        g.burning = null;
    }
}

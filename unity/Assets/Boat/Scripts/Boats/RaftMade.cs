using System.Collections.Generic;
using UnityEngine;

// The raft as the crew has made her (#1656, behind -raft-made), drawn in her own frame from what she has (RaftDressed): her hull, oars and seat as RaftParts lays them, her lashings drawn lighter where nobody sees them whole, and over them the eight steps, the small things people gave, and what the sea has done to her. Over is what is laid over the game's own raft, all but the sail's mark, which moves with the cloth.
public static class RaftMade
{
    const int Seed = 1656;
    const float Rope = BuiltParts.Rope;

    public static float U(int i, int k) => Seeded.Unit(Seed, i, k);

    public static float Off(int i, int k) => U(i, k) * 2f - 1f;

    public static RaftParts.Raft TheRaft => RaftKeeps.Hull;

    public static float DeckAt(float x) => TheRaft.Top(x, 0.02f);

    public static RaftSkins Build(RaftDressed d)
    {
        var all = new RaftSkins();
        all.Take(Logs(d));
        Oars(all, d);
        Rig(all, d);
        AnchorGear(all, d);
        if (d.Has(RaftStep.PaintedSail)) RaftSailMark.Lay(all, d);
        all.Take(Over(d));
        return all;
    }

    public static RaftSkins Over(RaftDressed d)
    {
        var all = new RaftSkins();
        if (d.Has(RaftStep.MatAndBox)) RaftMadeStores.MatAndBox(all, d);
        if (d.Has(RaftStep.CargoRack)) RaftMadeStores.Rack(all, d);
        if (d.Has(RaftStep.Shelter)) RaftMadeShelter.Lay(all, d);
        if (d.Has(RaftStep.Lamp)) RaftMadeLamp.Lamp(all, d);
        else if (d.poleWaits) RaftMadeLamp.Pole(all);
        if (d.Has(RaftStep.FishLine)) RaftMadeLamp.FishLine(all, d);
        if (d.Has(RaftStep.CarvedPost)) RaftMadeGifts.CarvedPost(all, d);
        RaftMadeGifts.Gifts(all, d);
        RaftMadeGrowth.Lay(all, d);
        return all;
    }

    public static RaftSkins Logs(RaftDressed d)
    {
        var s = new RaftSkins();
        var r = TheRaft;
        foreach (var p in RaftParts.Hull(r))
            if (p.kind != BuiltParts.Kind.Collar) s.Add(p);
        for (int b = 0; b < 2; b++)
        {
            float z = RaftCrossBeams.Middle(b, r.length), t = r.BeamThick;
            for (int i = 0; i < r.logs; i++) Crossing(s, r, i, z, t);
        }
        float wet = RaftSea.WetTo(d.waterline, d.seaOverDeck);
        s.CutBelow(CityLooks.Log, CityLooks.WetLog, v => wet >= -0.001f ? 1f : wet + 0.012f * Mathf.Sin(v.z * 5.1f + v.x * 9f) + 0.01f * Mathf.Sin(v.z * 13f));
        return s;
    }

    static void Crossing(RaftSkins s, RaftParts.Raft r, int i, float z, float t)
    {
        float x = r.LogX(i), d = r.LogThick(i);
        const float thick = Rope * 1.15f;
        for (int k = 0; k < 4; k++)
            s.Bound(CityLooks.Rope, new Vector3(x + (k - 1.5f) * thick * 1.05f, r.BeamY, z), Vector3.forward, Vector3.up, t, t, thick, 10, 2, -30f, 210f);
        foreach (float side in new[] { -1f, 1f })
        {
            for (int k = 0; k < 2; k++)
                s.Bound(CityLooks.Rope, new Vector3(x, -d * 0.5f, z + side * (t * 0.5f + Rope * 1.6f + k * thick * 1.05f)), Vector3.right, Vector3.up, d, d, thick, 10, 2, 5f, 175f);
            var lean = Quaternion.Euler(0f, 90f + side * RaftParts.Frap, 0f);
            float top = r.BeamY + t * 0.5f, off = d * 0.5f * 0.35f;
            s.Turn(CityLooks.Rope, new Vector3(x, r.BeamY, z), lean * Vector3.right, Vector3.up, t * 1.32f, (top - r.BeamY) * 2f + Rope * (side > 0f ? 3f : 2.2f) + off, thick, 9, 3, -20f, 200f);
        }
    }

    static void Oars(RaftSkins s, RaftDressed d)
    {
        var r = TheRaft;
        float half = r.beam * 0.5f;
        foreach (int side in new[] { -1, 1 })
        {
            foreach (var p in RaftParts.OarRest(r, side, half)) Lighter(s, p);
            var oar = new RaftSkins();
            foreach (var p in RaftParts.Oar(side, Mathf.Clamp(r.beam * 1.4f, 2f, 4.2f) * 0.8f)) oar.Add(p);
            s.Take(oar.Turned(Quaternion.identity, RaftParts.OarPivot(r, side, half)));
        }
        foreach (var p in RaftParts.SteerRest(r)) Lighter(s, p);
        foreach (var p in RaftParts.Seat(new Vector3(0f, 0f, -0.45f))) Lighter(s, p);
        var helm = new RaftSkins();
        foreach (var p in RaftParts.Tiller(0.9f * 0.7f)) Lighter(helm, p);
        const float loom = 1.5f, blade = RaftParts.SteerBladeLong;
        foreach (var p in RaftParts.SteeringOar(loom, Mathf.Asin(0.27f / (loom - blade * 0.5f)) * Mathf.Rad2Deg)) helm.Add(p);
        s.Take(helm.Turned(Quaternion.Euler(0f, d.helm, 0f), RaftParts.SteerPivot(r)));
        s.CutBelow(CityLooks.Pole, CityLooks.OldLog, _ => d.waterline);
    }

    static void Lighter(RaftSkins s, BuiltParts.Part p)
    {
        if (p.shape == BuiltParts.Shape.Torus) s.Turn(CityLooks.Rope, p.at, p.Right, p.Up, p.size.x - 2f * p.size.z, p.size.y - 2f * p.size.z, p.size.z, 9, 3);
        else if (p.shape == BuiltParts.Shape.Band) s.Bound(CityLooks.Rope, p.at, p.Right, p.Up, p.size.x * 1.12f, p.size.y * 1.12f, p.size.z, 9);
        else s.Add(p);
    }

    static void Rig(RaftSkins s, RaftDressed d)
    {
        var r = TheRaft;
        float z = RaftKeeps.Design.mastForward, top = RaftKeeps.SailFoot + RaftKeeps.Tall + 0.4f;
        foreach (var p in RaftParts.MastPartner(r, z, RaftKeeps.MastWidth)) Lighter(s, p);
        s.Rod(CityLooks.Pole, new Vector3(0f, -0.2f, z), new Vector3(0f, top, z), RaftKeeps.MastWidth, 8);
        var turn = RaftKeeps.SailTurn(d.boom);
        var mast = new Vector3(0f, 0f, z);
        float yard = RaftKeeps.Wide * 0.54f, high = RaftKeeps.SailFoot + RaftKeeps.Tall, ahead = (d.boom < 0f ? -1f : 1f) * (RaftKeeps.MastWidth * 0.5f + RaftKeeps.YardRound * 0.5f);
        s.Rod(CityLooks.Pole, mast + turn * new Vector3(ahead, high, -yard), mast + turn * new Vector3(ahead, high, yard), RaftKeeps.YardRound, 7);
        s.Lashed(CityLooks.Rope, mast + turn * new Vector3(ahead * 0.5f, high, 0f), Vector3.up, 0.12f, 3, 0.02f);
        var sail = RaftKeeps.Sail(d.boom, d.fill, false, d.tuck);
        if (d.tuck > 0f) s.Rod(CityLooks.Rope, sail[SailShape.Across / 2], mast + turn * new Vector3(ahead, high, 0f), 0.02f, 5);
        const int across = SailShape.Across, up = SailShape.Up;
        Vector3 At(int i, int j) => sail[j * (across + 1) + i];
        s.Sheet(CityLooks.SailLook, (u, v) => At(Mathf.RoundToInt(u * across), Mathf.RoundToInt(v * up)), across, up, RaftKeeps.Wide, RaftKeeps.Tall);
        var edge = new List<Vector3>();
        for (int j = up; j > 0; j -= 2) edge.Add(At(0, j));
        for (int i = 0; i < across; i += 2) edge.Add(At(i, 0));
        for (int j = 0; j <= up; j += 2) edge.Add(At(across, j));
        s.Along(CityLooks.Rope, edge, _ => 0.011f, 3, false);
        for (int i = 1; i < across; i += 3) s.Turn(CityLooks.Rope, mast + turn * new Vector3(ahead, high - 0.02f, (0.5f - i / (float)across) * RaftKeeps.Wide), turn * Vector3.right, Vector3.up, 0.08f, 0.1f, 0.012f, 6, 3);
        var (port, starboard) = RaftKeeps.Clews(sail);
        foreach (int side in new[] { -1, 1 })
        {
            var cleat = RaftKeeps.Cleat(side);
            s.Rope(CityLooks.Rope, 0.02f, 4, cleat, side < 0 ? port : starboard);
            s.Box(CityLooks.WornPlank, cleat, new Vector3(0.12f, 0.05f, 0.05f));
        }
        s.Rope(CityLooks.Rope, 0.016f, 3, new Vector3(0.1f, 0.05f, z), new Vector3(0.07f, high, z));
        s.Rod(CityLooks.Log, new Vector3(0.42f, 0.045f, -1.4f), new Vector3(0.42f, 0.045f, 1f), 0.09f, 7);
        var wind = new Vector3(0.45f, -0.05f, 0.9f).normalized;
        s.Sheet(CityLooks.Cloth, (u, v) => new Vector3(0f, top - 0.02f - 0.07f * v, z) + wind * (0.34f * u) + Vector3.right * (0.02f * Mathf.Sin(u * 7f)), 4, 1, 0.34f, 0.07f);
        s.Rod(CityLooks.Log, new Vector3(-0.55f, -0.06f, -1.65f), new Vector3(-0.55f, 0.18f, -1.65f), 0.05f);
        s.Round(CityLooks.Tarred, new Vector3(-0.42f, 0.03f, 0.42f), Quaternion.Euler(90f, 0f, 0f), new[] { (0f, 0.02f), (0.12f, 0.04f), (0.3f, 0.075f) }, 8);
    }

    static void AnchorGear(RaftSkins s, RaftDressed d)
    {
        float z = RaftSteps.PostZ;
        if (!d.Has(RaftStep.CarvedPost)) s.Rod(CityLooks.Pole, new Vector3(0f, -0.08f, z), new Vector3(0f, 0.43f, z), 0.09f, 8);
        for (int k = 0; k < 4; k++) s.Turn(CityLooks.Rope, new Vector3(0f, 0.03f + (k % 2) * 0.03f, z), Vector3.right, Vector3.forward, 0.2f + 0.06f * (k / 2), 0.2f + 0.06f * (k / 2), 0.032f, 10, 3);
        float waist = d.Has(RaftStep.CarvedPost) ? 0.17f : 0.12f;
        s.Turn(CityLooks.Rope, new Vector3(0f, d.Has(RaftStep.CarvedPost) ? 0.225f : 0.34f, z), Vector3.right, Vector3.forward, waist, waist, 0.03f, 8, 3);
        s.Add(CityLooks.Damp, BuiltParts.Shape.Cask, new Vector3(0.35f, 0.1f, 1.65f), new Vector3(0.3f, 0.24f, 0.3f), Quaternion.Euler(0f, 90f, 0f));
        s.Turn(CityLooks.Rope, new Vector3(0.35f, 0.1f, 1.65f), Vector3.right, Vector3.up, 0.36f, 0.29f, 0.03f, 10, 3);
        s.Turn(CityLooks.Rope, new Vector3(0.35f, 0.1f, 1.65f), Vector3.forward, Vector3.up, 0.35f, 0.29f, 0.03f, 10, 3);
        for (int k = 0; k < 3; k++) s.Turn(CityLooks.Rope, new Vector3(-0.4f, 0.02f + 0.018f * k, 1.63f), Vector3.right, Vector3.forward, 0.2f - 0.02f * k, 0.2f - 0.02f * k, 0.026f, 10, 3);
    }

    public static Vector3 LampHook => new(RaftSteps.LampX - 0.2f, RaftSteps.LampPole - 0.055f, RaftSteps.LampZ);

    public static Vector3 LampAt => new(RaftSteps.LampX - 0.2f, RaftSteps.LampHangs, RaftSteps.LampZ);
}

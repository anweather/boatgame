using System.Collections.Generic;
using UnityEngine;

// A thing's patches (D38, X11): small squares of one material each, laid in skins (a deck, a side of the hull, a mast, a sail, a roof), each patch with its neighbours in its skin and links to the patches of other skins it touches. Each step (StepSeconds) wets and dries a step at a time, passes heat from every burning patch to its neighbours at its material's rate (twice as much upward, half as much downward), cools every patch a little, lights a patch whose heat reaches its catch (a damp patch is held there smoking while the heat drives the damp off, a soaked one never catches), burns it for its time and leaves it burnt through. No roll anywhere: whole-number sums in a fixed order, so the same start gives the same fire on any machine and any thread (Hash). Knows nothing of boats or huts: BoatPatches and BuildingPatches cut them, in the shapes PatchShapes gives; ShapeHash is a cut's own hash. Plain C#, built in the core.
public sealed class Patches
{
    public const float StepSeconds = 0.25f;
    public const int CoolShift = 5, JitterSteps = 8, JitterBase = 28, JitterOne = 32;

    public sealed class Skin
    {
        public readonly string name;
        public readonly int index, first, cols, rows;
        public readonly PatchMaterial material;
        public readonly bool wraps;
        public int Count { get; internal set; }
        internal int[] map;

        internal Skin(string name, int index, int first, PatchMaterial material, int cols, int rows, bool wraps)
        {
            this.name = name;
            this.index = index;
            this.first = first;
            this.material = material;
            this.cols = cols;
            this.rows = rows;
            this.wraps = wraps;
            map = new int[cols * rows];
            System.Array.Fill(map, -1);
        }

        public int End => first + Count;
        public int At(int col, int row) => col < 0 || row < 0 || col >= cols || row >= rows ? -1 : map[row * cols + col];
        public override string ToString() => $"{name}: {Count} patches of {material}";
    }

    public delegate bool Place(int col, int row, out Vector3 at);

    readonly List<Skin> skins = new();
    readonly List<PatchMaterial> materials = new();
    readonly List<int> skinOf = new(), materialOf = new(), colOf = new(), rowOf = new();
    readonly List<Vector3> placeOf = new();
    readonly List<float> sizeOf = new();
    readonly List<(int from, int to, int weight)> pending = new();
    readonly HashSet<long> linked = new();

    int[] linkStart = new int[1], linkTo = new int[0], linkWeight = new int[0];
    int[] heat = new int[0], inflow = new int[0], burnStep = new int[0], dryMs = new int[0], catchShare = new int[0], mat = new int[0];
    byte[] wet = new byte[0];
    bool[] burning = new bool[0], burnt = new bool[0], scorched = new bool[0];
    PatchMaterial[] matTable = new PatchMaterial[0];
    readonly List<int> burningNow = new();

    public int Count => skinOf.Count;
    public int Links => linkTo.Length;
    public IReadOnlyList<Skin> Skins => skins;
    public long Steps { get; private set; }
    public double Seconds => Steps * (double)StepSeconds;
    public int BurningCount { get; private set; }

    public Skin AddSkin(string name, PatchMaterial material, int cols, int rows, float size, Place place, bool wraps = false, float linkReach = 0f)
    {
        var s = new Skin(name, skins.Count, Count, material, cols, rows, wraps);
        skins.Add(s);
        int m = materials.IndexOf(material);
        if (m < 0)
        {
            m = materials.Count;
            materials.Add(material);
        }
        for (int r = 0; r < rows; r++)
            for (int c = 0; c < cols; c++)
            {
                if (!place(c, r, out var at)) continue;
                s.map[r * cols + c] = Count;
                skinOf.Add(s.index);
                materialOf.Add(m);
                placeOf.Add(at);
                sizeOf.Add(size);
                colOf.Add(c);
                rowOf.Add(r);
                s.Count++;
            }
        if (linkReach > 0f)
        {
            LinkWithin(s.first, s.End, s.first, s.End, linkReach);
            return s;
        }
        for (int r = 0; r < rows; r++)
            for (int c = 0; c < cols; c++)
            {
                int i = s.At(c, r);
                if (i < 0) continue;
                int right = wraps && c + 1 == cols && cols > 2 ? 0 : c + 1, left = wraps && c == 0 && cols > 2 ? cols - 1 : c - 1;
                Link(i, s.At(right, r));
                Link(i, s.At(c, r + 1));
                Link(i, s.At(right, r + 1));
                Link(i, s.At(left, r + 1));
            }
        return s;
    }

    public Skin AddGrid(string name, PatchMaterial material, Vector3 corner, Vector3 across, Vector3 along, int cols, int rows) =>
        AddSkin(name, material, cols, rows, Mathf.Sqrt(across.magnitude * along.magnitude), (int c, int r, out Vector3 at) =>
        {
            at = corner + across * (c + 0.5f) + along * (r + 0.5f);
            return true;
        });

    public static int WeightOf(Vector3 from, Vector3 to, float reach)
    {
        var d = to - from;
        float dist = d.magnitude;
        if (dist < 1e-4f) return PatchMaterial.WeightOne;
        float s = d.y / dist, up = s > 0f ? 1f + s : 1f + 0.5f * s;
        return Mathf.Max(1, Mathf.RoundToInt(PatchMaterial.WeightOne * Mathf.Min(1f, reach / dist) * up));
    }

    public bool Link(int a, int b)
    {
        if (a < 0 || b < 0 || a == b) return false;
        long key = a < b ? ((long)a << 32) | (uint)b : ((long)b << 32) | (uint)a;
        if (!linked.Add(key)) return false;
        float reach = (sizeOf[a] + sizeOf[b]) * 0.5f;
        pending.Add((a, b, WeightOf(placeOf[a], placeOf[b], reach)));
        pending.Add((b, a, WeightOf(placeOf[b], placeOf[a], reach)));
        return true;
    }

    public int LinkWithin(int fromFirst, int fromEnd, int toFirst, int toEnd, float reach)
    {
        var cells = new Dictionary<(int, int, int), List<int>>();
        (int, int, int) Cell(Vector3 p) => (Mathf.FloorToInt(p.x / reach), Mathf.FloorToInt(p.y / reach), Mathf.FloorToInt(p.z / reach));
        for (int j = toFirst; j < toEnd; j++)
        {
            var k = Cell(placeOf[j]);
            if (!cells.TryGetValue(k, out var list)) cells[k] = list = new List<int>();
            list.Add(j);
        }
        int made = 0;
        float reach2 = reach * reach;
        for (int i = fromFirst; i < fromEnd; i++)
        {
            var (cx, cy, cz) = Cell(placeOf[i]);
            for (int x = cx - 1; x <= cx + 1; x++)
                for (int y = cy - 1; y <= cy + 1; y++)
                    for (int z = cz - 1; z <= cz + 1; z++)
                        if (cells.TryGetValue((x, y, z), out var list))
                            foreach (int j in list)
                                if ((placeOf[j] - placeOf[i]).sqrMagnitude <= reach2 && Link(i, j)) made++;
        }
        return made;
    }

    public int LinkSkins(Skin a, Skin b, float reach) => LinkWithin(a.first, a.End, b.first, b.End, reach);

    public void Finish()
    {
        int n = Count;
        linkStart = new int[n + 1];
        foreach (var l in pending) linkStart[l.from + 1]++;
        for (int i = 0; i < n; i++) linkStart[i + 1] += linkStart[i];
        linkTo = new int[pending.Count];
        linkWeight = new int[pending.Count];
        var fill = new int[n];
        foreach (var l in pending)
        {
            int k = linkStart[l.from] + fill[l.from]++;
            linkTo[k] = l.to;
            linkWeight[k] = l.weight;
        }
        heat = new int[n];
        inflow = new int[n];
        burnStep = new int[n];
        dryMs = new int[n];
        catchShare = new int[n];
        mat = materialOf.ToArray();
        wet = new byte[n];
        burning = new bool[n];
        burnt = new bool[n];
        scorched = new bool[n];
        matTable = materials.ToArray();
        for (int i = 0; i < n; i++) catchShare[i] = JitterBase + (int)(((uint)(colOf[i] * 7 + rowOf[i] * 13 + skinOf[i] * 31) * 2654435761u) >> 29) % JitterSteps;
        burningNow.Clear();
    }

    public static int DryingPerStep(float drying) => Mathf.Max(0, Mathf.RoundToInt(drying * StepSeconds * 1000f));

    public static float Drying(float sun, float wind) => 0.15f + 0.5f * Mathf.Clamp01(sun) + 0.35f * Mathf.Clamp01(wind / 9f);

    public void Step(float drying) => Step(DryingPerStep(drying));

    public void Step(int dryingMs)
    {
        int n = Count;
        foreach (int p in burningNow)
        {
            int give = matTable[mat[p]].give;
            for (int k = linkStart[p]; k < linkStart[p + 1]; k++)
            {
                int q = linkTo[k];
                if (!burning[q] && !burnt[q]) inflow[q] += give * linkWeight[k] / PatchMaterial.WeightOne;
            }
        }
        burningNow.Clear();
        for (int i = 0; i < n; i++)
        {
            var m = matTable[mat[i]];
            int h = heat[i] + inflow[i];
            inflow[i] = 0;
            h -= h >> CoolShift;
            var w = (Wetness)wet[i];
            if (w == Wetness.Soaked) h = Mathf.Min(h, m.catchAt / 2);
            heat[i] = h;
            if (burning[i])
            {
                if (++burnStep[i] >= m.burnSteps)
                {
                    burning[i] = false;
                    burnt[i] = true;
                }
                else burningNow.Add(i);
                continue;
            }
            if (burnt[i]) continue;
            if (h >= m.catchAt * 3 / 4) scorched[i] = true;
            if (h >= CatchOf(i, w))
            {
                if (w == Wetness.Damp && (dryMs[i] += m.heatDriesMs) < m.dampDryMs) continue;
                Catch(i);
                continue;
            }
            if (w != Wetness.Dry && dryingMs > 0 && (dryMs[i] += dryingMs) >= m.DriesInMs(w))
            {
                wet[i] = (byte)(w - 1);
                dryMs[i] = 0;
            }
        }
        BurningCount = burningNow.Count;
        Steps++;
    }

    int CatchOf(int i, Wetness w)
    {
        int at = matTable[mat[i]].CatchAt(w);
        return at == int.MaxValue ? at : at * catchShare[i] / JitterOne;
    }

    void Catch(int i)
    {
        burning[i] = true;
        scorched[i] = true;
        wet[i] = (byte)Wetness.Dry;
        dryMs[i] = 0;
        heat[i] = Mathf.Max(heat[i], matTable[mat[i]].catchAt);
        burningNow.Add(i);
    }

    public bool Light(int i)
    {
        if (burning[i] || burnt[i] || (Wetness)wet[i] != Wetness.Dry) return false;
        Catch(i);
        BurningCount = burningNow.Count;
        return true;
    }

    public void Heat(int i, float amount) => heat[i] += Mathf.RoundToInt(amount * PatchMaterial.HeatScale);

    public void Wet(int i, Wetness to)
    {
        if (to <= (Wetness)wet[i]) return;
        if (to == Wetness.Soaked && burning[i]) Douse(i);
        else if (!burning[i])
        {
            wet[i] = (byte)to;
            dryMs[i] = 0;
        }
    }

    public void Douse(int i)
    {
        if (burning[i]) burningNow.Remove(i);
        burning[i] = false;
        wet[i] = (byte)Wetness.Soaked;
        dryMs[i] = 0;
        heat[i] = 0;
        BurningCount = burningNow.Count;
    }

    public Wetness WetnessOf(int i) => (Wetness)wet[i];
    public float HeatOf(int i) => heat[i] / (float)PatchMaterial.HeatScale;
    public bool Burning(int i) => burning[i];
    public bool BurntThrough(int i) => burnt[i];
    public bool Caught(int i) => burning[i] || burnt[i];
    public float BurntShare(int i) => burnt[i] ? 1f : burnStep[i] / (float)matTable[mat[i]].burnSteps;
    public bool Scorched(int i) => scorched[i];
    public bool Smokes(int i) => !burnt[i] && (burning[i] || (Wetness)wet[i] != Wetness.Soaked && heat[i] >= matTable[mat[i]].catchAt / 2);
    public bool Steams(int i) => (Wetness)wet[i] == Wetness.Soaked && heat[i] >= matTable[mat[i]].catchAt / 4;
    public bool CouldCatch(int i) => !burning[i] && !burnt[i] && (Wetness)wet[i] != Wetness.Soaked;
    public PatchMaterial MaterialOf(int i) => matTable[mat[i]];
    public Skin SkinOf(int i) => skins[skinOf[i]];
    public Vector3 PlaceOf(int i) => placeOf[i];
    public float SizeOf(int i) => sizeOf[i];
    public (int col, int row) SpotOf(int i) => (colOf[i], rowOf[i]);

    public int LinksOf(int i, List<int> into)
    {
        into.Clear();
        for (int k = linkStart[i]; k < linkStart[i + 1]; k++) into.Add(linkTo[k]);
        return into.Count;
    }

    public int CountOf(System.Func<int, bool> which, Skin skin = null)
    {
        int from = skin?.first ?? 0, to = skin?.End ?? Count, c = 0;
        for (int i = from; i < to; i++) if (which(i)) c++;
        return c;
    }

    public ulong ShapeHash()
    {
        ulong h = 14695981039346656037UL;
        void Mix(int v)
        {
            for (int b = 0; b < 4; b++)
            {
                h ^= (byte)(v >> (8 * b));
                h *= 1099511628211UL;
            }
        }
        foreach (var s in skins)
        {
            foreach (char ch in s.name) Mix(ch);
            Mix(s.first);
            Mix(s.Count);
            Mix(s.cols);
            Mix(s.rows);
            Mix(materials.IndexOf(s.material));
        }
        for (int i = 0; i < Count; i++)
        {
            var p = placeOf[i];
            Mix(Mathf.RoundToInt(p.x * 1000f));
            Mix(Mathf.RoundToInt(p.y * 1000f));
            Mix(Mathf.RoundToInt(p.z * 1000f));
            Mix(colOf[i]);
            Mix(rowOf[i]);
            for (int k = linkStart[i]; k < linkStart[i + 1]; k++)
            {
                Mix(linkTo[k]);
                Mix(linkWeight[k]);
            }
        }
        return h;
    }

    public ulong Hash()
    {
        ulong h = 14695981039346656037UL;
        void Mix(int v)
        {
            for (int b = 0; b < 4; b++)
            {
                h ^= (byte)(v >> (8 * b));
                h *= 1099511628211UL;
            }
        }
        for (int i = 0; i < Count; i++)
        {
            Mix(heat[i]);
            Mix(wet[i] | (burning[i] ? 4 : 0) | (burnt[i] ? 8 : 0) | (scorched[i] ? 16 : 0));
            Mix(burnStep[i]);
            Mix(dryMs[i]);
        }
        return h;
    }
}

public enum Wetness : byte { Dry, Damp, Soaked }

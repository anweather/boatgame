using System.Collections.Generic;
using UnityEngine;

// A thing's patches (D38, X11): small squares of one material each, laid in skins (a deck, a side of the hull, a mast, a sail, a roof), each patch with its neighbours in its skin and links to the patches of other skins it touches. Every number is data (X19): Rules (the file's, PatchRules) and the dials on the thing and on each skin (PatchDials: how readily it catches, how fast it spreads, how fast it dries; a curse, a tarred hull, a blessing) are worked into whole numbers a step for each skin whenever one changes, so a change acts from the next step and the past stays as it was. Each step (StepSeconds) wets and dries a step at a time, passes heat from every burning patch to its neighbours at its material's rate (twice as much upward, half as much downward), cools every patch a little, lights a patch whose heat reaches its catch (a damp patch is held there smoking while the heat drives the damp off, a soaked one never catches), burns it for its time and leaves it burnt through; a patch broken (Break: burst by lightning through wet wood, stoved in) is open at once, takes no heat and never burns, and harms as one burnt through does. A step walks only the patches awake (#1674): hot, wet, burning or just touched, in their order, so a cold dry one costs nothing; whoever follows the set (Follow, PatchChanges) is told which patches' looks changed. No roll anywhere: whole-number sums in a fixed order, so the same start gives the same fire on any machine and any thread (Hash). Knows nothing of boats or huts: BoatPatches and BuildingPatches cut them, in the shapes PatchShapes gives; ShapeHash is a cut's own hash. Plain C#, built in the core.
public sealed class Patches
{
    public const int JitterOne = 32, ShareOne = 16;

    struct Tuned
    {
        public int catchAt, burnSteps, give, dampDryMs, soakedDryMs, heatDriesMs, smokeAt, scorchAt, steamAt, soakedCap, dryStep;
        public float dries;
    }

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
    readonly List<int> skinOf = new(), colOf = new(), rowOf = new();
    readonly List<Vector3> placeOf = new();
    readonly List<float> sizeOf = new();
    readonly List<(int from, int to)> pending = new();
    readonly HashSet<long> linked = new();

    int[] linkStart = new int[1], linkTo = new int[0], linkWeight = new int[0];
    int[] heat = new int[0], inflow = new int[0], burnStep = new int[0], dryMs = new int[0], catchShare = new int[0], sk = new int[0];
    byte[] wet = new byte[0], pitch = new byte[0];
    bool[] burning = new bool[0], burnt = new bool[0], scorched = new bool[0], broken = new bool[0];
    Tuned[] tuned = new Tuned[0];
    readonly List<PatchDials> skinDials = new();
    readonly List<int> burningNow = new();
    PatchRules rules = PatchRules.Default, weighedBy;
    PatchDials dials = PatchDials.One;
    int coolShift, lastDryingMs = -1;
    bool finished;
    ulong[] awake = new ulong[0];
    readonly List<PatchChanges> followers = new();

    public int Count => skinOf.Count;
    public int Links => linkTo.Length;
    public IReadOnlyList<Skin> Skins => skins;
    public long Steps { get; private set; }
    public double Seconds { get; private set; }
    public int Settles { get; private set; }
    public int BurningCount { get; private set; }
    public int Breaks { get; private set; }
    public float StepSeconds => rules[PatchRule.StepSeconds];

    public PatchRules Rules
    {
        get => rules;
        set
        {
            if (value == null || value.Equals(rules)) return;
            rules = value;
            Retune();
        }
    }

    public PatchDials Dials
    {
        get => dials;
        set
        {
            if (value.Equals(dials)) return;
            dials = value;
            Retune();
        }
    }

    public PatchDials DialsOf(Skin skin) => skinDials[skin.index];

    public void SetDials(Skin skin, PatchDials to)
    {
        if (skinDials[skin.index].Equals(to)) return;
        skinDials[skin.index] = to;
        Retune();
    }

    public Skin AddSkin(string name, PatchMaterial material, int cols, int rows, float size, Place place, bool wraps = false, float linkReach = 0f)
    {
        var s = new Skin(name, skins.Count, Count, material, cols, rows, wraps);
        skins.Add(s);
        skinDials.Add(PatchDials.One);
        if (!materials.Contains(material)) materials.Add(material);
        for (int r = 0; r < rows; r++)
            for (int c = 0; c < cols; c++)
            {
                if (!place(c, r, out var at)) continue;
                s.map[r * cols + c] = Count;
                skinOf.Add(s.index);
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

    public static int WeightOf(Vector3 from, Vector3 to, float reach, float upward = 2f, float downward = 0.5f)
    {
        var d = to - from;
        float dist = d.magnitude;
        if (dist < 1e-4f) return PatchMaterial.WeightOne;
        float s = d.y / dist, up = s > 0f ? 1f + (upward - 1f) * s : 1f + (1f - downward) * s;
        return Mathf.Max(1, Mathf.RoundToInt(PatchMaterial.WeightOne * Mathf.Min(1f, reach / dist) * up));
    }

    int WeightBetween(int a, int b) => WeightOf(placeOf[a], placeOf[b], (sizeOf[a] + sizeOf[b]) * 0.5f, rules[PatchRule.Up], rules[PatchRule.Down]);

    public bool Link(int a, int b)
    {
        if (a < 0 || b < 0 || a == b) return false;
        long key = a < b ? ((long)a << 32) | (uint)b : ((long)b << 32) | (uint)a;
        if (!linked.Add(key)) return false;
        pending.Add((a, b));
        pending.Add((b, a));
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
        foreach (var l in pending) linkTo[linkStart[l.from] + fill[l.from]++] = l.to;
        heat = new int[n];
        inflow = new int[n];
        burnStep = new int[n];
        dryMs = new int[n];
        catchShare = new int[n];
        sk = skinOf.ToArray();
        wet = new byte[n];
        pitch = new byte[n];
        burning = new bool[n];
        burnt = new bool[n];
        scorched = new bool[n];
        broken = new bool[n];
        tuned = new Tuned[skins.Count + 1];
        awake = new ulong[(n + 63) / 64];
        burningNow.Clear();
        finished = true;
        weighedBy = null;
        Retune();
    }

    void Retune()
    {
        if (!finished) return;
        var r = rules;
        if (weighedBy == null || weighedBy[PatchRule.Up] != r[PatchRule.Up] || weighedBy[PatchRule.Down] != r[PatchRule.Down])
            for (int i = 0; i < Count; i++)
                for (int k = linkStart[i]; k < linkStart[i + 1]; k++) linkWeight[k] = WeightBetween(i, linkTo[k]);
        if (weighedBy == null || weighedBy[PatchRule.RaggedFrom] != r[PatchRule.RaggedFrom] || weighedBy[PatchRule.RaggedSteps] != r[PatchRule.RaggedSteps])
        {
            int from = Mathf.RoundToInt(r[PatchRule.RaggedFrom] * JitterOne);
            uint steps = (uint)Mathf.Clamp(Mathf.RoundToInt(r[PatchRule.RaggedSteps]), 1, 8);
            for (int i = 0; i < Count; i++) catchShare[i] = from + (int)((ulong)((uint)(colOf[i] * 7 + rowOf[i] * 13 + skinOf[i] * 31) * 2654435761u) * steps >> 32);
        }
        weighedBy = r;
        coolShift = Mathf.Clamp(Mathf.RoundToInt(r[PatchRule.CoolShift]), 1, 30);
        float step = r[PatchRule.StepSeconds], pace = Mathf.Max(1e-3f, r[PatchRule.FirePace]);
        int smokes = Mathf.RoundToInt(r[PatchRule.SmokesAt] * ShareOne), scorch = Mathf.RoundToInt(r[PatchRule.ScorchedAt] * ShareOne);
        int steams = Mathf.RoundToInt(r[PatchRule.SteamsAt] * ShareOne), soaked = Mathf.RoundToInt(r[PatchRule.SoakedHolds] * ShareOne);
        for (int s = 0; s <= skins.Count; s++)
        {
            var m = r.Of(s < skins.Count ? skins[s].material : PatchMaterial.Pitch);
            var d = s < skins.Count ? dials.Times(skinDials[s]) : dials;
            int catchAt = Mathf.RoundToInt(m.catchHeat * PatchMaterial.HeatScale / Mathf.Max(1e-3f, d.catches));
            tuned[s] = new Tuned
            {
                catchAt = catchAt,
                burnSteps = Mathf.Max(1, Mathf.RoundToInt(m.burnSeconds / (step * pace))),
                give = Mathf.Max(1, Mathf.RoundToInt(m.heatOut * step * PatchMaterial.HeatScale * d.spreads * pace)),
                dampDryMs = Mathf.RoundToInt(m.dampDries * 1000f),
                soakedDryMs = Mathf.RoundToInt(m.soakedDries * 1000f),
                heatDriesMs = Mathf.Max(1, Mathf.RoundToInt(m.dampDries / Mathf.Max(m.dampHolds / pace, step) * step * 1000f)),
                smokeAt = catchAt * smokes / ShareOne,
                scorchAt = catchAt * scorch / ShareOne,
                steamAt = catchAt * steams / ShareOne,
                soakedCap = catchAt * soaked / ShareOne,
                dries = d.dries * r[PatchRule.DryPace],
            };
        }
        lastDryingMs = -1;
        for (int i = 0; i < Count; i++) Touch(i);
    }

    public PatchChanges Follow()
    {
        var changes = new PatchChanges(Count);
        followers.Add(changes);
        return changes;
    }

    void Wake(int i) => awake[i >> 6] |= 1UL << i;

    void Show(int i)
    {
        for (int f = 0; f < followers.Count; f++) followers[f].Mark(i);
    }

    void Touch(int i)
    {
        Wake(i);
        Show(i);
    }

    public static int DryingPerStep(float drying, float stepSeconds = 0.25f) => Mathf.Max(0, Mathf.RoundToInt(drying * stepSeconds * 1000f));

    public static float Drying(float sun, float wind) => PatchRules.Default.Drying(sun, wind);

    public void Step(float drying) => Step(DryingPerStep(drying, StepSeconds));

    public void Step(int dryingMs)
    {
        if (dryingMs != lastDryingMs)
        {
            for (int s = 0; s < tuned.Length; s++) tuned[s].dryStep = Mathf.Max(0, Mathf.RoundToInt(dryingMs * tuned[s].dries));
            lastDryingMs = dryingMs;
        }
        foreach (int p in burningNow)
        {
            int give = tuned[sk[p]].give;
            for (int k = linkStart[p]; k < linkStart[p + 1]; k++)
            {
                int q = linkTo[k];
                if (burning[q] || burnt[q] || broken[q]) continue;
                inflow[q] += give * linkWeight[k] / PatchMaterial.WeightOne;
                Wake(q);
            }
        }
        burningNow.Clear();
        for (int word = 0; word < awake.Length; word++)
        {
            ulong left = awake[word];
            for (int i = word << 6; left != 0; i++, left >>= 1)
            {
                if ((left & 1) == 0) continue;
                if (!StepOne(i)) awake[word] &= ~(1UL << i);
            }
        }
        BurningCount = burningNow.Count;
        Steps++;
        Seconds += StepSeconds;
    }

    bool StepOne(int i)
    {
        ref readonly Tuned m = ref tuned[sk[i]];
        int was = heat[i], h = was + inflow[i];
        inflow[i] = 0;
        h -= h >> coolShift;
        var w = (Wetness)wet[i];
        if (w == Wetness.Soaked && pitch[i] == 0) h = Mathf.Min(h, m.soakedCap);
        heat[i] = h;
        bool cools = h >> coolShift != 0;
        if (h != was || burning[i]) Show(i);
        if (burning[i])
        {
            if (++burnStep[i] < m.burnSteps)
            {
                burningNow.Add(i);
                return true;
            }
            burning[i] = false;
            burnt[i] = true;
            return cools;
        }
        if (burnt[i] || broken[i]) return cools;
        if (h >= m.scorchAt && !scorched[i])
        {
            scorched[i] = true;
            Show(i);
        }
        if (h >= CatchOf(i, w))
        {
            if (w == Wetness.Damp && pitch[i] == 0 && (dryMs[i] += m.heatDriesMs) < m.dampDryMs) return true;
            Catch(i);
            return true;
        }
        if (w == Wetness.Dry) return cools;
        if (m.dryStep > 0 && (dryMs[i] += m.dryStep) >= (w == Wetness.Damp ? m.dampDryMs : m.soakedDryMs))
        {
            wet[i] = (byte)(w - 1);
            dryMs[i] = 0;
            Show(i);
        }
        return true;
    }

    int CatchOf(int i, Wetness w) => w == Wetness.Soaked && pitch[i] == 0 ? int.MaxValue : tuned[sk[i]].catchAt * catchShare[i] / JitterOne;

    void Catch(int i)
    {
        burning[i] = true;
        scorched[i] = true;
        wet[i] = (byte)Wetness.Dry;
        dryMs[i] = 0;
        heat[i] = Mathf.Max(heat[i], tuned[sk[i]].catchAt);
        burningNow.Add(i);
        Touch(i);
    }

    public bool Light(int i)
    {
        if (burning[i] || burnt[i] || broken[i] || (Wetness)wet[i] != Wetness.Dry && pitch[i] == 0) return false;
        Catch(i);
        BurningCount = burningNow.Count;
        return true;
    }

    public void Heat(int i, float amount)
    {
        heat[i] += Mathf.RoundToInt(amount * PatchMaterial.HeatScale);
        Touch(i);
    }

    public bool Break(int i)
    {
        if (broken[i]) return false;
        if (burning[i])
        {
            burning[i] = false;
            burningNow.Remove(i);
            BurningCount = burningNow.Count;
        }
        broken[i] = true;
        Breaks++;
        Touch(i);
        return true;
    }

    public void Wet(int i, Wetness to)
    {
        if (to < (Wetness)wet[i]) return;
        if (to == (Wetness)wet[i])
        {
            if (to != Wetness.Dry) dryMs[i] = 0;
            return;
        }
        if (to == Wetness.Soaked && burning[i]) Douse(i);
        else if (!burning[i])
        {
            wet[i] = (byte)to;
            dryMs[i] = 0;
            Touch(i);
        }
    }

    public void Pitch(int i)
    {
        if (burnt[i]) return;
        pitch[i] = (byte)Mathf.Clamp(Mathf.RoundToInt(rules[PatchRule.PitchDouses]), 1, 255);
        sk[i] = skins.Count;
        Touch(i);
    }

    public bool Pitched(int i) => pitch[i] > 0;

    public void Douse(int i)
    {
        if (burning[i] && pitch[i] > 1)
        {
            pitch[i]--;
            dryMs[i] = 0;
            return;
        }
        if (burning[i] && pitch[i] > 0)
        {
            pitch[i] = 0;
            sk[i] = skinOf[i];
        }
        if (burning[i]) burningNow.Remove(i);
        burning[i] = false;
        wet[i] = (byte)Wetness.Soaked;
        dryMs[i] = 0;
        heat[i] = 0;
        BurningCount = burningNow.Count;
        Touch(i);
    }

    public Wetness WetnessOf(int i) => (Wetness)wet[i];
    public float HeatOf(int i) => heat[i] / (float)PatchMaterial.HeatScale;
    public bool Burning(int i) => burning[i];
    public bool BurntThrough(int i) => burnt[i];
    public bool Caught(int i) => burning[i] || burnt[i];
    public bool Broken(int i) => broken[i];
    public bool Open(int i) => burnt[i] || broken[i];
    public float BurntShare(int i) => burnt[i] ? 1f : Mathf.Min(1f, burnStep[i] / (float)tuned[sk[i]].burnSteps);
    public bool Scorched(int i) => scorched[i];
    public bool Smokes(int i) => !burnt[i] && !broken[i] && (burning[i] || ((Wetness)wet[i] != Wetness.Soaked || pitch[i] > 0) && heat[i] >= tuned[sk[i]].smokeAt);
    public bool Glows(int i) => !burnt[i] && !broken[i] && !burning[i] && heat[i] >= tuned[sk[i]].scorchAt;
    public bool Steams(int i) => (Wetness)wet[i] == Wetness.Soaked && heat[i] >= tuned[sk[i]].steamAt;
    public bool CouldCatch(int i) => !burning[i] && !burnt[i] && !broken[i] && ((Wetness)wet[i] != Wetness.Soaked || pitch[i] > 0);
    public PatchMaterial MaterialOf(int i) => rules.Of(skins[skinOf[i]].material);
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

    public PatchState StateOf(int i) => new(heat[i], (Wetness)wet[i], burning[i], burnt[i], scorched[i], pitch[i], burnStep[i], dryMs[i], broken[i]);

    public void Put(int i, in PatchState s)
    {
        heat[i] = s.heat;
        wet[i] = (byte)s.wet;
        burning[i] = s.burning;
        burnt[i] = s.burnt;
        scorched[i] = s.scorched;
        pitch[i] = s.pitch;
        burnStep[i] = s.burnStep;
        dryMs[i] = s.dryMs;
        if (broken[i] != s.broken) Breaks++;
        broken[i] = s.broken;
        inflow[i] = 0;
        sk[i] = s.pitch > 0 ? skins.Count : skinOf[i];
        Touch(i);
    }

    public void Settle(long steps, double seconds)
    {
        Steps = steps;
        Seconds = seconds;
        Settles++;
        burningNow.Clear();
        for (int i = 0; i < Count; i++)
            if (burning[i]) burningNow.Add(i);
        BurningCount = burningNow.Count;
    }

    public List<PaceRecord.Named> DialsRecord()
    {
        var list = new List<PaceRecord.Named>();
        void Add(string at, PatchDials d)
        {
            list.Add(new PaceRecord.Named { name = at + "catches", value = d.catches });
            list.Add(new PaceRecord.Named { name = at + "spreads", value = d.spreads });
            list.Add(new PaceRecord.Named { name = at + "dries", value = d.dries });
        }
        Add("", dials);
        foreach (var s in skins)
            if (!skinDials[s.index].Equals(PatchDials.One)) Add(s.name + "/", skinDials[s.index]);
        return list;
    }

    public void UseDials(List<PaceRecord.Named> record)
    {
        var thing = PatchDials.One;
        var bySkin = new PatchDials[skins.Count];
        System.Array.Fill(bySkin, PatchDials.One);
        foreach (var n in record ?? new List<PaceRecord.Named>())
        {
            int cut = n.name.LastIndexOf('/');
            string what = cut < 0 ? n.name : n.name.Substring(cut + 1);
            int s = cut < 0 ? -1 : skins.FindIndex(x => x.name == n.name.Substring(0, cut));
            if (cut >= 0 && s < 0) continue;
            ref var d = ref (s < 0 ? ref thing : ref bySkin[s]);
            if (what == "catches") d.catches = n.value;
            else if (what == "spreads") d.spreads = n.value;
            else if (what == "dries") d.dries = n.value;
        }
        dials = thing;
        for (int s = 0; s < skins.Count; s++) skinDials[s] = bySkin[s];
        Retune();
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
            Mix(wet[i] | (burning[i] ? 4 : 0) | (burnt[i] ? 8 : 0) | (scorched[i] ? 16 : 0) | (pitch[i] << 5) | (broken[i] ? 1 << 13 : 0));
            Mix(burnStep[i]);
            Mix(dryMs[i]);
        }
        return h;
    }
}

public enum Wetness : byte { Dry, Damp, Soaked }

public readonly struct PatchState : System.IEquatable<PatchState>
{
    public readonly int heat, burnStep, dryMs;
    public readonly Wetness wet;
    public readonly bool burning, burnt, scorched, broken;
    public readonly byte pitch;

    public PatchState(int heat, Wetness wet, bool burning, bool burnt, bool scorched, byte pitch, int burnStep, int dryMs, bool broken = false)
    {
        this.broken = broken;
        this.heat = heat;
        this.wet = wet;
        this.burning = burning;
        this.burnt = burnt;
        this.scorched = scorched;
        this.pitch = pitch;
        this.burnStep = burnStep;
        this.dryMs = dryMs;
    }

    public PatchState DriedBy(int ms) => new(heat, wet, burning, burnt, scorched, pitch, burnStep, dryMs + ms, broken);

    public bool Untouched => heat == 0 && wet == Wetness.Dry && !burning && !burnt && !scorched && !broken && pitch == 0 && burnStep == 0 && dryMs == 0;

    public bool Equals(PatchState o) => heat == o.heat && wet == o.wet && burning == o.burning && burnt == o.burnt && scorched == o.scorched && broken == o.broken && pitch == o.pitch && burnStep == o.burnStep && dryMs == o.dryMs;

    public override bool Equals(object o) => o is PatchState s && Equals(s);

    public override int GetHashCode() => System.HashCode.Combine(heat, wet, burning, burnt, scorched, broken, pitch, System.HashCode.Combine(burnStep, dryMs));
}

[System.Serializable]
public struct PatchDials : System.IEquatable<PatchDials>
{
    public float catches, spreads, dries;

    public PatchDials(float catches, float spreads, float dries)
    {
        this.catches = catches;
        this.spreads = spreads;
        this.dries = dries;
    }

    public static readonly PatchDials One = new(1f, 1f, 1f);

    public static PatchDials Flammable(float times) => new(times, times, 1f);

    public PatchDials Times(PatchDials o) => new(catches * o.catches, spreads * o.spreads, dries * o.dries);

    public bool Equals(PatchDials o) => catches == o.catches && spreads == o.spreads && dries == o.dries;

    public override bool Equals(object o) => o is PatchDials d && Equals(d);

    public override int GetHashCode() => System.HashCode.Combine(catches, spreads, dries);

    public override string ToString() => $"catches x{catches:0.##}, spreads x{spreads:0.##}, dries x{dries:0.##}";
}

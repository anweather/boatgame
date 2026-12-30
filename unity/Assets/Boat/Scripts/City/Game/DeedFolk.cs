using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

// The few people of a deed in a town (the chair in the Light, hold the rope) drawn as the villages' are: their shapes read from a folder of Resources (people.txt, bodies.txt, a far figure a build and near ones, near-*) and made ready on a worker, the far ones and everybody's shadow by VillageCrowd, those near the eye whole with their faces (VillagerShown), and all of them solid to one's own feet. Who stands where and does what is the deed's; it is handed over a person at a time.
public sealed class DeedFolk<T>
{
    public const float WholeTo = 16f;

    public sealed class Made
    {
        public PeopleRows rows;
        public PersonActing acting;
        public T deed;
        public List<LivePerson> people;
        public readonly Dictionary<string, CrowdPacked> packed = new();
        public readonly Dictionary<string, CrowdBake> bakes = new();
        public readonly Dictionary<string, PersonShape> near = new();
    }

    readonly Transform under;
    readonly int seed;
    readonly Shader crowdLook;
    readonly List<Vector3> solid = new();
    readonly List<FaceNear> faces = new();
    readonly Dictionary<int, VillagerShown> whole = new();
    readonly object owner;
    VillageCrowd drawn;
    Material look;
    Vector3 eye, middle;
    float dt;

    public Task<Made> making;
    public Made made;
    public readonly Material letters;

    DeedFolk(Transform under, int seed, VillagePeople like, object owner) => (this.under, this.seed, crowdLook, letters, this.owner) = (under, seed, like.crowdLook, like.talkLetters, owner);

    public delegate (T deed, List<LivePerson> people, IEnumerable<PersonAct> acts) Casts(PeopleRows rows, IReadOnlyDictionary<string, PersonFrame> frames, PersonActing acting);

    public static DeedFolk<T> Begin(Transform under, string folder, int seed, object owner, Casts casts)
    {
        var like = Object.FindObjectsByType<VillagePeople>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        string rows = Text(folder + "people"), frames = Text(folder + "bodies");
        if (like.Length == 0 || rows == null || frames == null)
        {
            Debug.LogError($"DEED nobody can be drawn: {like.Length} peoples in the scene, Resources/{folder}");
            return null;
        }
        var folk = new DeedFolk<T>(under, seed, like[0], owner);
        var moves = System.Array.ConvertAll(like[0].moves, a => (a.name, a.bytes));
        var shapes = System.Array.ConvertAll(Resources.LoadAll<TextAsset>(folder), a => (a.name, a.bytes));
        folk.making = LowWork.Run(() => Make(rows, frames, moves, shapes, casts));
        return folk;
    }

    static string Text(string name) => Resources.Load<TextAsset>(name) is { } t ? t.text : null;

    static Made Make(string rows, string frames, (string name, byte[] data)[] moves, (string name, byte[] data)[] shapes, Casts casts)
    {
        const string near = "near-";
        var all = new PersonMoves();
        foreach (var (name, data) in moves) all.Add(name, data);
        var m = new Made { rows = new PeopleRows(rows, ""), acting = new PersonActing(all) };
        var (deed, people, every) = casts(m.rows, PersonFrame.Read(frames), m.acting);
        (m.deed, m.people) = (deed, people);
        var wear = people.ConvertAll(p => p.row);
        var acts = new List<PersonAct>(every);
        foreach (var (name, data) in shapes)
        {
            if (name is "people" or "bodies") continue;
            if (name.StartsWith(near))
            {
                string model = name.Substring(near.Length);
                VillagerMeshes.Pack(m.near[model] = new PersonShape(model, data), people.Find(p => p.row.model == model).frame);
                continue;
            }
            if (!wear.Exists(r => r.model == name)) continue;
            m.packed[name] = new CrowdPacked(new PersonShape(name, data), m.rows, wear);
            m.bakes[name] = new CrowdBake(people.Find(p => p.row.model == name).frame, m.acting, acts);
        }
        return m;
    }

    public bool Ready(out bool failed)
    {
        failed = false;
        if (made != null) return true;
        if (making is not { IsCompleted: true }) return false;
        if (making.IsFaulted)
        {
            Debug.LogException(making.Exception);
            failed = true;
            return false;
        }
        made = making.Result;
        look = PeopleLooks.Unpainted(KitDrawn.Paint(KitLook.Cloth));
        drawn = new VillageCrowd(crowdLook, look, made.packed, made.bakes, made.people);
        return true;
    }

    public void Begin(Vector3 middle, Vector3 eye, float dt)
    {
        (this.middle, this.eye, this.dt) = (middle, eye, dt);
        if (drawn.Waits) drawn.Step();
        else if (VillagerMeshes.Waits) VillagerMeshes.Step();
        drawn.Begin();
        solid.Clear();
        faces.Clear();
    }

    public void Person(int i, LiveNow n, bool mayBeWhole, bool stands, LiveBody laid = null, bool hat = false)
    {
        if (!n.seen) return;
        n.at += middle;
        if (n.looks is { } looks) n.looks = looks + middle;
        float far = (n.at - eye).magnitude;
        if (Whole(i, n, mayBeWhole && far < WholeTo, laid, hat)) drawn.Shadow(i, n, hat);
        else drawn.Person(i, n, hat, far);
        if (far > SolidFolk.Near || !stands) return;
        solid.Add(n.at);
        faces.Add(new FaceNear { at = n.at + Vector3.up * made.people[i].frame.EyeHeight, turn = n.turn, size = 1f, who = i });
    }

    bool Whole(int i, LiveNow n, bool wanted, LiveBody laid, bool hat)
    {
        string model = made.people[i].row.model;
        wanted = wanted && made.near.ContainsKey(model) && VillagerMeshes.Wanted(model, false);
        if (!whole.TryGetValue(i, out var body))
        {
            if (!wanted) return false;
            whole[i] = body = new VillagerShown(under, made.people[i], made.near[model], made.rows, made.acting, look, seed + i, true);
        }
        body.Show(wanted);
        if (!wanted) return false;
        if (laid != null) body.Lies(laid, middle, eye, hat);
        else body.Step(n, GameClock.Time, dt, eye, hat);
        return true;
    }

    public void Draw(int layer)
    {
        drawn.Draw(layer);
        SolidFolk.Stand(owner, solid, faces);
    }

    public void Dispose()
    {
        SolidFolk.Stand(owner, null);
        drawn?.Dispose();
        foreach (var b in whole.Values) b.Dispose();
        if (look != null) Object.Destroy(look);
    }
}

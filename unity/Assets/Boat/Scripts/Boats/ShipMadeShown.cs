using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

// The ship made as a home drawn in play (-ship-made, ShipMade), for ShipLook to hang on the pivots her old look has: her story's dress (ShipStory) laid out and her sails' pictures painted on a worker (ShipLaid, ShipSailPaint), the meshes made a few a frame and put in the old ones' place all at once, or at once where she is wanted and nothing of her is there yet. Each frame it shows what the eye is near enough to see: her whole outside or her lighter one (ShipLight; all but her hull each one draw in the kit's palette), each room or the dark in its ways (ShipRooms), a stay only while the masts that hold it stand; turns her pennants with the boat's own; and lays the pictures on the game's cloth as it is set and swung. A renderer out of sight is left enabled and not drawn (forceRenderingOff), so the boat's stand-ins and her stowing see her as they always did.
public sealed class ShipMadeShown
{
    public const int SkinsAFrame = 8;
    public const uint InARoom = 1u | KitDrawn.IndoorFar;
    public const float ShareStep = 0.004f, AwaitedWithin = 1000f;

    static readonly int MarkId = Shader.PropertyToID("_SailMark"), MarkedId = Shader.PropertyToID("_SailMarked"), StainedId = Shader.PropertyToID("_SailStained");

    sealed class Shown
    {
        public ShipLaid.Part part;
        public GameObject root;
        public readonly List<Renderer> drawn = new();
        public bool off = true;
    }

    sealed class Work
    {
        public ShipLaid laid;
        public Color32[][] sails;
    }

    readonly Boat boat;
    readonly ShipLook look;
    System.Func<int, bool> fallen;
    readonly ShipStory story;
    readonly ShipLampsShown lamps;
    readonly bool[] rooms = new bool[ShipRooms.Count];
    readonly Texture2D[] pictures = new Texture2D[ShipPlan.Masts.Length];
    readonly Renderer[] marked = new Renderer[ShipPlan.Masts.Length];
    readonly float[] shares = new float[ShipPlan.Masts.Length];
    readonly Transform[] pennants = new Transform[ShipPlan.Masts.Length];
    List<Shown> shown = new(), making = new();
    Transform root, axle;
    Transform[] standing, yards;
    Task<Work> worked;
    Work laying;
    int part, skin;
    bool wanted = true, light;

    public int Triangles { get; private set; }
    public int Draws { get; private set; }

    public ShipMadeShown(Boat boat, ShipLook look, ShipStory story)
    {
        this.boat = boat;
        this.look = look;
        this.story = story;
        lamps = new ShipLampsShown(boat);
        story.Changed += Again;
        FrameShare.Now.Join("ShipMadeShown.Make");
    }

    public void Again() => wanted = true;

    public void LetGo()
    {
        story.Changed -= Again;
        foreach (var p in pictures) if (p != null) Object.Destroy(p);
    }

    public void Under(Transform root, Transform axle, Transform[] standing, Transform[] yards)
    {
        this.root = root;
        this.axle = axle;
        this.standing = standing;
        this.yards = yards;
        foreach (var m in ShipPlan.Masts)
        {
            var flies = new GameObject($"Pennant {m.index}").transform;
            flies.SetParent(standing[m.index], false);
            flies.localPosition = ShipMadeRig.PennantFrom(m);
            pennants[m.index] = flies;
        }
        lamps.Under(root);
        DarkPlaces.Take(this);
        shown.Clear();
        making.Clear();
        worked = null;
        laying = null;
        wanted = true;
    }

    static Work Worked(ShipDress d)
    {
        var laid = ShipLaid.Of(d);
        foreach (var p in laid.parts) KitPaintings.Ahead(p.skins.ConvertAll(k => k.look).FindAll(look => !PaintingKept.Has(look)));
        return new() { laid = laid, sails = System.Array.ConvertAll(ShipPlan.Masts, m => ShipSailPaint.Picture(d, m)) };
    }

    void Make()
    {
        bool awaited = shown.Count == 0 && !boat.Stowed && Near(), dark = Castaway.HasBegun && Castaway.Instance.Hold.Covers, atOnce = awaited && !dark;
        if (dark) Castaway.Instance.Hold.StillComes = awaited;
        if (wanted && worked == null && laying == null)
        {
            wanted = false;
            var dress = story.Dress();
            worked = LowWork.First(() => Worked(dress));
            byte[] lit = DarkPlaces.On && ShipMadeDark.SameInEveryGame(dress) && Resources.Load<TextAsset>(ShipMadeDark.Folder + "/" + ShipMadeDark.File) is { } file ? file.bytes : null;
            DarkPlaces.Give(this, () => ShipMadeDark.Box(dress, lit), p => root != null ? root.InverseTransformPoint(p) : p);
        }
        if (worked != null && (worked.IsCompleted || atOnce))
        {
            var done = worked;
            worked = null;
            try { laying = done.Result; }
            catch (System.AggregateException e) { Debug.LogException(e); }
            part = skin = 0;
        }
        if (laying == null || !atOnce && !FrameShare.Now.Begin("ShipMadeShown.Make", GameClock.Frame, GameClock.WorkerSeconds)) return;
        for (int n = 0; part < laying.laid.parts.Count && (atOnce || n < SkinsAFrame && FrameShare.Now.Left(GameClock.WorkerSeconds)); n++) Skin();
        if (part >= laying.laid.parts.Count) Swap();
        FrameShare.Now.End(GameClock.WorkerSeconds);
    }

    bool Near() => Camera.main is not { } cam || (cam.transform.position - boat.transform.position).sqrMagnitude < AwaitedWithin * AwaitedWithin;

    void Skin()
    {
        var p = laying.laid.parts[part];
        if (skin == 0) making.Add(new Shown { part = p, root = KitDrawn.Root(Parent(p), "Made " + p.name + (p.far ? ", from afar" : "")).gameObject });
        var into = making[^1];
        if (skin == 0 && p.flies) into.root.transform.SetLocalPositionAndRotation(Quaternion.Inverse(PennantLies) * -ShipMadeRig.PennantFrom(ShipPlan.Masts[p.mast]), Quaternion.Inverse(PennantLies));
        if (p.far && p.name != ShipMade.HullPiece)
        {
            var plain = new KitMesh();
            plain.skins.AddRange(p.skins);
            if (KitDrawn.Paletted(into.root.transform, p.name, plain, asSeen: true) is { } one)
            {
                one.forceRenderingOff = true;
                into.drawn.Add(one);
            }
            skin = p.skins.Count;
        }
        if (skin < p.skins.Count)
        {
            var r = KitDrawn.Skin(into.root.transform, p.name, p.skins[skin], false, homely: false);
            if (r != null)
            {
                r.forceRenderingOff = true;
                if (p.room >= 0 && !p.shut) r.renderingLayerMask = InARoom;
                into.drawn.Add(r);
            }
            skin++;
        }
        if (skin < p.skins.Count) return;
        part++;
        skin = 0;
    }

    static readonly Quaternion PennantLies = Quaternion.LookRotation(ShipMadeRig.PennantWay, Vector3.up);

    Transform Parent(ShipLaid.Part p) => p.wheel ? axle : p.flies ? pennants[p.mast] : p.turns ? yards[p.mast] : p.mast >= 0 ? standing[p.mast] : root;

    void Swap()
    {
        foreach (var s in shown) if (s.root != null) KitDrawn.Gone(s.root.transform);
        (shown, making) = (making, shown);
        making.Clear();
        look.Furled(Sails());
        Triangles = laying.laid.Triangles(p => !p.far && !p.shut);
        Draws = laying.laid.Draws(p => !p.far && !p.shut);
        lamps.Hang(laying.laid.lamps);
        for (int m = 0; m < pictures.Length; m++)
        {
            if (pictures[m] == null) pictures[m] = new Texture2D(ShipSailPaint.Texels, ShipSailPaint.Texels, TextureFormat.RGBA32, true, false) { name = $"The {ShipPlan.Masts[m].name}'s sails, painted", wrapMode = TextureWrapMode.Clamp, anisoLevel = 4, hideFlags = HideFlags.DontSave };
            pictures[m].SetPixels32(laying.sails[m]);
            pictures[m].Apply(true);
            marked[m] = null;
        }
        foreach (var p in laying.laid.parts) p.LetGo();
        laying = null;
        boat.HideWhileStowed();
        Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture, "SHIP MADE {0}, {1}: {2} triangles whole in {3} draws, keepsakes: {4}", story.Name, story.Age, Triangles, Draws, string.Join(", ", story.Gifts)));
    }

    IEnumerable<(int mast, Renderer drawn)> Sails()
    {
        foreach (var s in shown)
            if (s.part.sail) foreach (var r in s.drawn) yield return (s.part.mast, r);
    }

    public void Step(bool night)
    {
        using var cost = Cost.Of("ShipMadeShown.Step");
        Make();
        if (boat.Stowed)
        {
            lamps.Out();
            return;
        }
        var cam = Camera.main;
        var eye = cam != null ? boat.transform.InverseTransformPoint(cam.transform.position) : Vector3.up * 5f;
        light = ShipRooms.Light(eye, light);
        for (int r = 0; r < rooms.Length; r++) rooms[r] = ShipRooms.Drawn(r, eye);
        foreach (var s in shown)
        {
            bool off = Off(s.part);
            if (off == s.off) continue;
            s.off = off;
            foreach (var r in s.drawn) if (r != null) r.forceRenderingOff = off;
        }
        foreach (var p in pennants) if (p != null) p.localRotation = boat.Rig.PennantTurn;
        Sewn();
        lamps.Step(eye, night, rooms, fallen ??= look.MastFallen);
    }

    bool Off(ShipLaid.Part p)
    {
        if (p.room >= 0) return p.shut == rooms[p.room];
        if (p.far != light) return true;
        foreach (int m in p.heldBy) if (look.MastFallen(m)) return true;
        return false;
    }

    void Sewn()
    {
        for (int m = 0; m < pictures.Length && m < boat.MastCount; m++)
        {
            if (pictures[m] == null) continue;
            var cloth = boat.Rig.ClothOf(m);
            var sail = boat.SailOf(m);
            if (cloth == null || sail == null) continue;
            float share = ShipSailPaint.Share(sail.set, sail.Boom);
            if (cloth == marked[m] && Mathf.Abs(share - shares[m]) < ShareStep) continue;
            marked[m] = cloth;
            shares[m] = share;
            var block = new MaterialPropertyBlock();
            cloth.GetPropertyBlock(block);
            block.SetTexture(MarkId, pictures[m]);
            block.SetFloat(MarkedId, share);
            block.SetFloat(StainedId, 1f);
            cloth.SetPropertyBlock(block);
        }
    }
}

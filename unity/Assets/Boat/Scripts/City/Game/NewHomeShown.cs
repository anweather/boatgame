using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

// The new village drawn and stood on where the Evening Door is raised (#1631, NewHomeMade): every LooksEvery it asks on a worker what stands now, and what has changed since is made within the frame's one budget (FrameShare) and put in the old one's place in one frame, never with a gap. A thing is drawn whole in its own paints within NearTo of the eye and beyond it in one draw. Its solids come with it, its lamps are hung (HomeVillageLamps), each lit at its own hour of the evening (NewHomeEvening), the ship's bell rung once with the last of them, and its fire burns as the home village's does, by the camp until everybody has a roof and then in the middle of the homes.
public sealed class NewHomeShown : MonoBehaviour
{
    public const float LooksEvery = 2f, NearTo = 55f, LetsGoPast = 62f, FireSize = 1.1f, BellLevel = 0.5f, BellPitch = 0.86f, BellNear = 6f, BellFar = 260f;

    sealed class Drawn
    {
        public NewHomeMade.Piece piece;
        public GameObject root, near, plain;
        public bool whole;
    }

    NewHomeInPlay play;
    NewHomeMade made;
    Task<NewHomeMade> making;
    readonly Dictionary<string, Drawn> drawn = new();
    readonly Queue<NewHomeMade.Piece> toMake = new();
    readonly List<Drawn> ready = new();
    float nextLook, heard = float.NaN;
    bool swaps;
    Transform all;
    HomeVillageLamps lamps;
    Light fireLight;
    ParticleSystem flames, licks;
    Vector3 fireAt = Vector3.positiveInfinity;
    NewHomePeople people;

    public int Pieces => drawn.Count;

    public void Begin(NewHomeInPlay of, VillagePeople bodies)
    {
        play = of;
        FrameShare.Now.Join("NewHomeShown.Make");
        all = new GameObject("What stands").transform;
        all.SetParent(transform, false);
        if (bodies == null) return;
        var go = new GameObject("The village's people at their new home");
        go.SetActive(false);
        go.transform.SetParent(transform, false);
        people = go.AddComponent<NewHomePeople>();
        people.Like(bodies);
        people.play = of;
        go.SetActive(true);
    }

    public void ShowAll(bool show)
    {
        if (all != null && all.gameObject.activeSelf != show) all.gameObject.SetActive(show);
    }

    void Update()
    {
        using var cost = Cost.Of("NewHomeShown.Update");
        if (play == null || play.Rising == null) return;
        if (making is { IsCompleted: true })
        {
            if (making.IsFaulted)
            {
                Debug.LogException(making.Exception);
                enabled = false;
                return;
            }
            Take(making.Result);
            making = null;
        }
        if (making == null && !swaps && GameClock.Reached(nextLook))
        {
            nextLook = GameClock.Next(LooksEvery);
            var plan = play.Laid.Plan;
            var rising = play.Rising;
            var before = made;
            making = LowWork.Run(() => new NewHomeMade(plan, rising, before));
        }
        if (swaps) Make();
        Near();
        Fire();
        Bell();
    }

    float Hour
    {
        get
        {
            var sky = SkyInScene.Handed;
            return sky.Here ? sky.HourAt(GameClock.World, EveningDoorPlace.Centre) : TalkSettings.Default.HourAt(GameClock.World, World.Of(EveningDoorPlace.Centre));
        }
    }

    void Bell()
    {
        float hour = Hour, was = heard;
        heard = hour;
        if (float.IsNaN(was) || was >= NewHomeEvening.Last || hour < NewHomeEvening.Last || hour - was > 1f || !drawn.TryGetValue("life " + LifeKind.Bell, out var bell) || !bell.piece.stood.solid) return;
        if (bell.piece.stood.key.EndsWith("begun")) return;
        Sounds.Once("Bell: rung", bell.root.transform.position + Vector3.up * 1.9f, BellLevel, BellPitch, BellNear, BellFar);
    }

    void Take(NewHomeMade now)
    {
        if (now.made > 0 && made == null) Debug.Log($"NEW HOME stands: {now.pieces.Count} things, {now.NearTriangles} triangles near by, {now.PlainTriangles} farther off");
        made = now;
        toMake.Clear();
        ready.Clear();
        foreach (var p in now.pieces)
            if (!drawn.TryGetValue(p.slot, out var old) || old.piece != p) toMake.Enqueue(p);
        swaps = toMake.Count > 0 || now.pieces.Count != drawn.Count;
    }

    void Make()
    {
        if (toMake.Count > 0)
        {
            if (!FrameShare.Now.Begin("NewHomeShown.Make", GameClock.Frame, GameClock.WorkerSeconds)) return;
            while (toMake.Count > 0 && FrameShare.Now.Left(GameClock.WorkerSeconds)) ready.Add(MakeOne(toMake.Dequeue()));
            FrameShare.Now.End(GameClock.WorkerSeconds);
            if (toMake.Count > 0) return;
        }
        var stands = new HashSet<string>();
        foreach (var p in made.pieces) stands.Add(p.slot);
        foreach (var slot in new List<string>(drawn.Keys))
            if (!stands.Contains(slot)) LetGo(slot);
        foreach (var d in ready)
        {
            LetGo(d.piece.slot);
            drawn[d.piece.slot] = d;
            d.root.SetActive(true);
        }
        bool lit = ready.Count > 0;
        ready.Clear();
        swaps = false;
        if (!lit) return;
        if (lamps != null) Destroy(lamps.gameObject);
        var at = new List<(Vector3, float)>();
        var whose = new List<Stood>();
        foreach (var p in made.pieces)
            foreach (var (lamp, wide) in p.lamps)
            {
                at.Add((lamp + transform.position, wide));
                whose.Add(p.stood);
            }
        lamps = at.Count > 0 ? HomeVillageLamps.Hang(all, at, k => NewHomeEvening.Lit(whose[k], Hour)) : null;
    }

    Drawn MakeOne(NewHomeMade.Piece p)
    {
        var root = KitDrawn.Root(all, p.stood.name);
        root.gameObject.SetActive(false);
        root.SetLocalPositionAndRotation(p.stood.corner, p.stood.Turn);
        var d = new Drawn { piece = p, root = root.gameObject };
        d.near = KitDrawn.Draw(root, "near", p.near, false).gameObject;
        var plain = KitDrawn.Root(root, "farther off");
        KitDrawn.Paletted(plain, p.stood.name, p.plain);
        d.plain = plain.gameObject;
        d.near.SetActive(false);
        foreach (var b in p.solids)
        {
            var go = new GameObject(b.what);
            go.transform.SetParent(root, false);
            go.transform.SetPositionAndRotation(transform.position + b.middle, b.turn);
            go.AddComponent<BoxCollider>().size = b.size;
        }
        return d;
    }

    void LetGo(string slot)
    {
        if (!drawn.TryGetValue(slot, out var d)) return;
        drawn.Remove(slot);
        Free(d.root);
        Destroy(d.root);
    }

    static void Free(GameObject root)
    {
        foreach (var f in root.GetComponentsInChildren<MeshFilter>(true))
            if (f.sharedMesh != null) Destroy(f.sharedMesh);
    }

    void Near()
    {
        var cam = Camera.main;
        if (cam == null) return;
        var eye = cam.transform.position - transform.position;
        foreach (var d in drawn.Values)
        {
            float off = (d.piece.stood.corner - eye).magnitude - d.piece.stood.reach;
            d.whole = off < (d.whole ? LetsGoPast : NearTo);
            if (d.near.activeSelf != d.whole) d.near.SetActive(d.whole);
            if (d.plain.activeSelf == d.whole) d.plain.SetActive(!d.whole);
        }
    }

    void Fire()
    {
        var home = Village.Instance;
        var plan = play.Laid.Plan;
        bool burns = play.Rising.FireLit;
        if (home == null || home.FlameMaterial == null || !burns) return;
        var fire = play.Rising.SmokeOverTheCamp ? plan.camp.fire : plan.village.site.middle;
        var at = transform.position + new Vector3(fire.x, plan.village.Ground(fire) + 0.25f, fire.y);
        if (fireLight == null || (at - fireAt).sqrMagnitude > 1f)
        {
            Out();
            (fireLight, flames, licks) = home.GatheringFire(transform, at, FireSize);
            fireAt = at;
        }
        var wakes = play.Rising.Fire;
        bool lit = home.Lit || play.Rising.SmokeOverTheCamp;
        fireLight.enabled = lit;
        if (wakes.step != FireStep.Whole || grew < 1f) Grows(wakes);
        lit &= wakes.flame > 0f;
        foreach (var ps in new[] { flames, licks })
        {
            if (ps == null || lit == ps.isEmitting) continue;
            if (lit) ps.Play();
            else ps.Stop(true, ParticleSystemStopBehavior.StopEmitting);
        }
        bool seen = all.gameObject.activeSelf, held = FireHeld.By(this, seen, Camera.main is { } eye ? (eye.transform.position - fireLight.transform.position).magnitude : 0f);
        if (!fireLight.enabled || !seen)
        {
            if (held) FireLights.Drop(FireLights.VillageFire);
            return;
        }
        var how = BonfireLight.WholeGathering;
        fireLight.intensity = FireSize * how.bright * wakes.Light * VillageLights.Flicker((float)(GameClock.Now % 1000.0), 7);
        if (!held) return;
        FireLights.Hold(FireLights.VillageFire, fireLight.transform.position, how.reach * Mathf.Sqrt(FireSize * Mathf.Max(0.05f, wakes.burns)), fireLight.color, FireSize * how.bright * wakes.Light, how.wide);
        FireLights.ShadowFrom(FireLights.VillageFire, fireLight);
    }

    float grew = 1f;

    void Grows(FireTold fire)
    {
        grew = fire.step == FireStep.Whole ? 1f : Mathf.Max(0.05f, fire.flame / FirstFire.High);
        foreach (var ps in new[] { flames, licks })
        {
            if (ps == null) continue;
            var main = ps.main;
            main.scalingMode = ParticleSystemScalingMode.Hierarchy;
            ps.transform.localScale = Vector3.one * grew;
        }
    }

    void Out()
    {
        if (fireLight != null) Destroy(fireLight.gameObject);
        if (flames != null) Destroy(flames.gameObject);
        if (licks != null) Destroy(licks.gameObject);
        fireLight = null;
        flames = licks = null;
    }

    void OnDestroy()
    {
        FireHeld.By(this, false);
        foreach (var d in drawn.Values) Free(d.root);
        foreach (var d in ready) Free(d.root);
    }
}

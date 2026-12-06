using UnityEngine;

// A charm's gather seen (X28; the user, 2026-12-06: "Should have using a charm be more obvious"): a halo of the charm's own glow in the casting hand, the one the player sees reach out, growing from twice the stone's size to six times it over the gather (CharmCasting), with a light in the charm's colour growing beside it, a swell heard at the start and a chime at half and a higher one at full, where halo and light then beat until it is cast (from the gatherer's own eyes kept small, X29: the ball scaled so that at full it covers CharmCasting.EyesShare of her view, its light CharmCasting.EyesLight as bright, so the sea and the aim ring stay clear; seen by the others, never nearer their eyes than NearEyes); cast, it flashes and goes; cancelled, it fizzles and shrinks away. On the gatherer's copy it sits in her casting hand; on every other peer (Heard) it sits at the gatherer's hand, kept beside her eyes as she turns, so the others see the gather and the cast (one heard begun and never ended goes after SeenAtMost).
public class CharmGlow : MonoBehaviour
{
    public const string Swell = "Charm: swell", Chime = "Charm: chime", Fizz = "Charm: fizz";
    public const float HaloLeast = 2f, HaloMost = 6f, LightMost = 6f, BeatsPerSecond = 2f, GoesOver = 0.35f, NearEyes = 0.15f, SeenAtMost = 30f;

    public CharmCasting.Stage Stage { get; private set; }
    public float Share { get; private set; }
    public bool Gathering => from >= 0f;
    public int Shown { get; private set; }
    public IShared Follows { get; private set; }

    Transform halo;
    Light glow;
    Color shown;
    float from = -1f, endedAt = -1f, stone;
    bool castEnd;
    Vector3 beside;

    public static CharmGlow On(Transform holder, string kind)
    {
        var made = new GameObject("Gather").AddComponent<CharmGlow>();
        made.transform.SetParent(holder, false);
        made.shown = MeteorLooks.CharmColour(kind);
        made.stone = CharmShelfPlan.StoneSize;
        var h = CharmHands.Stone(kind, "Halo");
        h.GetComponent<MeshRenderer>().sharedMaterial = MeteorLooks.GlowMaterial(kind);
        made.halo = h.transform;
        made.halo.SetParent(made.transform, false);
        made.glow = new GameObject("Light").AddComponent<Light>();
        made.glow.transform.SetParent(made.transform, false);
        made.glow.type = LightType.Point;
        made.glow.color = made.shown;
        made.glow.shadows = LightShadows.None;
        made.Hide();
        Sounds.Ready(Swell);
        Sounds.Ready(Chime);
        Sounds.Ready(Fizz);
        return made;
    }

    public static CharmGlow Seen(IShared who, string kind, Vector3 hand)
    {
        var made = On(null, kind);
        made.Follows = who;
        made.beside = Quaternion.Euler(0f, -who.LookYaw, 0f) * (hand - who.Eyes);
        made.transform.position = hand;
        made.Begin();
        return made;
    }

    public void Begin()
    {
        from = GameClock.Time;
        endedAt = -1f;
        Stage = CharmCasting.Stage.Begun;
        Shown++;
        halo.gameObject.SetActive(true);
        glow.enabled = true;
        Sounds.Once(Swell, transform.position, 0.5f, 1f, 2f, 40f);
        Draw(0f, 0f);
    }

    public void End(bool cast)
    {
        if (from < 0f) return;
        from = -1f;
        endedAt = GameClock.Time;
        castEnd = cast;
        Stage = CharmCasting.Stage.None;
        if (!cast) Sounds.Once(Fizz, transform.position, 0.45f, 1f, 2f, 30f);
    }

    void Hide()
    {
        halo.gameObject.SetActive(false);
        glow.enabled = false;
    }

    void LateUpdate()
    {
        using var cost = Cost.Of("CharmGlow.LateUpdate");
        if (Follows != null)
        {
            if (!Crews.Alive(Follows)) { Destroy(gameObject); return; }
            transform.position = Follows.Eyes + Quaternion.Euler(0f, Follows.LookYaw, 0f) * beside;
        }
        float now = GameClock.Time;
        if (Follows != null && from >= 0f && now - from > SeenAtMost) End(false);
        if (from >= 0f)
        {
            float t = now - from;
            var was = Stage;
            Stage = CharmCasting.StageOf(t);
            Share = CharmCasting.Share(t);
            if (Stage != was && Stage >= CharmCasting.Stage.Half) Sounds.Once(Chime, transform.position, 0.6f, Stage == CharmCasting.Stage.Full ? 1.5f : 1f, 2f, 40f);
            float beat = Stage == CharmCasting.Stage.Full ? 1f + 0.15f * Mathf.Sin(now * Mathf.PI * 2f * BeatsPerSecond) : 1f;
            Draw(Share, beat);
            return;
        }
        if (endedAt < 0f) return;
        float gone = (now - endedAt) / GoesOver;
        if (gone >= 1f)
        {
            endedAt = -1f;
            Hide();
            if (Follows != null) Destroy(gameObject);
            return;
        }
        if (castEnd) Lit(stone * HaloMost * (1f + gone * 0.6f), LightMost * 2f * (1f - gone), 6f);
        else Lit(Size(Share) * (1f - gone), Intensity(Share) * (1f - gone), Range(Share));
    }

    void Draw(float share, float beat) => Lit(Size(share) * beat, Intensity(share) * beat, Range(share));

    float Size(float share) => stone * Mathf.Lerp(HaloLeast, HaloMost, share);

    static float Intensity(float share) => Mathf.Lerp(0.4f, LightMost, share);

    static float Range(float share) => Mathf.Lerp(1.5f, 6f, share);

    void Lit(float size, float intensity, float range)
    {
        var eyes = Camera.main;
        if (eyes != null)
        {
            float off = Vector3.Distance(transform.position, eyes.transform.position);
            if (Follows == null)
            {
                size *= Mathf.Min(1f, CharmCasting.EyesSizeMost(off, eyes.fieldOfView, eyes.aspect) / (stone * HaloMost));
                intensity *= CharmCasting.EyesLight;
            }
            else size = Mathf.Min(size, Mathf.Max(stone, (off - NearEyes) * 2f));
        }
        halo.localScale = new Vector3(size, size, size);
        glow.intensity = Mathf.Max(intensity, 0f);
        glow.range = range;
    }
}

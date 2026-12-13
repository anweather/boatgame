using UnityEngine;

// The wind, seen (no words, no arrow): thin pale lines in the air round the view that ride the wind
// as it is at each place (Sea.WindAt, gusts and all). The harder it blows, the more of them, the
// faster and the longer; in a calm there are none. Faint and thin (the user, 2026-11-15: the first
// were "too bold and stylized"): seen when looked for, not drawn over the picture. Rarely one curls over in a loop, as a
// leaf does. They move with the true wind over the sea, so from a boat under way they show the
// wind you feel; and a gust is seen coming, as on the water.
//
// For the eye only. Where each starts is a fixed scatter (no dice, D2).
public class WindLines : MonoBehaviour
{
    [System.NonSerialized] public ISea theSea = SeaInScene.Handed;

    public Shader shader;
    [Tooltip("How many lines at most (in a gale), and how far round the view they are.")]
    public int most = 30;
    public float reach = 45f;
    [Tooltip("The wind (m/s) at which the first lines show, and at which there are all of them.")]
    public float from = 1.5f, full = 16f;
    [Tooltip("How fast a line goes, as a share of the wind (the real speed is too fast to follow in a gale).")]
    public float pace = 0.7f;
    [Tooltip("How long a line is, in seconds of its own flight, and how wide (m).")]
    public float tail = 0.45f, width = 0.035f;
    [Range(0f, 1f)] public float alpha = 0.32f;

    const int Points = 18;

    class Line
    {
        public LineRenderer drawn;
        public Vector3 head;      // without its loop
        public float age, life, above, loopAt, loopSize, side;
        public bool alive;
        public readonly Vector3[] trail = new Vector3[Points];
        public int laid;
        public float sinceLaid;
    }

    Line[] lines;
    Vector3[] places, flows;
    float[] heights;
    Material material;
    uint scatter = 2891336453u;
    float owed;
    bool laid;
    double laidNow;
    Vector3 laidEye;

    void OnEnable()
    {
        if (shader == null) { enabled = false; return; }
        material = new Material(shader) { hideFlags = HideFlags.DontSave };
        lines = new Line[most];
        for (int i = 0; i < most; i++)
        {
            var go = new GameObject("Wind line") { hideFlags = HideFlags.DontSave };
            go.transform.SetParent(transform, false);
            var lr = go.AddComponent<LineRenderer>();
            lr.sharedMaterial = material;
            lr.useWorldSpace = true;
            lr.positionCount = 0;
            lr.numCapVertices = 2;
            lr.alignment = LineAlignment.View;
            lr.textureMode = LineTextureMode.Stretch;
            lr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            lr.receiveShadows = false;
            // Thin at both ends, and faint there.
            lr.widthCurve = new AnimationCurve(new Keyframe(0f, 0f), new Keyframe(0.25f, 1f), new Keyframe(0.7f, 0.8f), new Keyframe(1f, 0f));
            lr.widthMultiplier = width;
            lines[i] = new Line { drawn = lr };
        }
    }

    void OnDisable()
    {
        if (lines != null)
            foreach (var l in lines)
                if (l != null && l.drawn != null) Destroy(l.drawn.gameObject);
        lines = null;
        if (material != null) Destroy(material);
    }

    float Next()
    {
        scatter ^= scatter << 13;
        scatter ^= scatter >> 17;
        scatter ^= scatter << 5;
        return (scatter >> 8) / 16777216f;
    }

    void Update()
    {
        using var cost = Cost.Of("WindLines.Update");
        var sea = theSea.InScene;
        var cam = Camera.main;
        if (sea == null || cam == null || lines == null) return;
        var eye = cam.transform.position;
        if (SprayClouds.Still)
        {
            if (!laid || System.Math.Abs(laidNow - GameClock.Now) > SprayClouds.StillMoves || (laidEye - eye).sqrMagnitude > SprayClouds.StillMoves * SprayClouds.StillMoves) LayStill(sea, eye);
            return;
        }
        laid = false;
        float dt = GameClock.StepAtMost(0.05f);
        if (dt <= 0f) return;
        Step(sea, eye, dt);
    }

    public int Living
    {
        get
        {
            int n = 0;
            foreach (var l in lines) if (l.alive) n++;
            return n;
        }
    }

    public void LayStill(Sea sea, Vector3 eye)
    {
        laid = true;
        laidNow = GameClock.Now;
        laidEye = eye;
        foreach (var l in lines)
        {
            l.alive = false;
            l.drawn.positionCount = 0;
        }
        owed = 0f;
        scatter = SprayClouds.StillScatter(System.Math.Round(laidNow), Vector3Int.RoundToInt(eye));
        for (int i = 0; i < SprayClouds.StillSteps; i++) Step(sea, eye, SprayClouds.StillStep);
        Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture, "WIND LINES laid still at {0:0.000} s from ({1:0.00}, {2:0.00}, {3:0.00}): {4}", laidNow, eye.x, eye.y, eye.z, Living));
    }

    void Step(Sea sea, Vector3 eye, float dt)
    {
        var here = sea.WindAt(eye);
        float speed = here.magnitude;
        float share = Mathf.Clamp01((speed - from) / (full - from));
        int wanted = speed < from ? 0 : Mathf.Max(3, Mathf.RoundToInt(most * Mathf.Sqrt(share)));

        // New lines: upwind of the view mostly, so they come past it.
        int living = 0;
        foreach (var l in lines) if (l.alive) living++;
        owed += dt * wanted / 2.5f;
        while (owed >= 1f)
        {
            owed -= 1f;
            if (living >= wanted) continue;
            foreach (var l in lines)
            {
                if (l.alive) continue;
                Launch(l, eye, here, speed);
                living++;
                break;
            }
        }

        // The light there is: the lines are as bright as the sky makes things, and gone in the dark.
        var lit = RenderSettings.ambientLight.maxColorComponent > 0.001f ? RenderSettings.ambientLight : Color.white;
        float bright = Mathf.Clamp(lit.maxColorComponent * 2.2f, 0.08f, 1f);

        // The sea's height under every line at once (SeaSampler), as it was a frame ago: near enough.
        if (places == null || places.Length != lines.Length)
        {
            places = new Vector3[lines.Length];
            heights = new float[lines.Length];
            flows = new Vector3[lines.Length];
        }
        for (int i = 0; i < lines.Length; i++) places[i] = lines[i].alive ? lines[i].head : eye;
        sea.SampleMany(places, lines.Length, heights, flows);

        for (int index = 0; index < lines.Length; index++)
        {
            var l = lines[index];
            if (!l.alive) continue;
            l.age += dt;
            if (l.age >= l.life || (l.head - eye).sqrMagnitude > reach * reach * 2.2f)
            {
                l.alive = false;
                l.drawn.positionCount = 0;
                continue;
            }
            // The head rides the wind where it is, a set height over the sea under it.
            var wind = sea.WindAt(l.head);
            wind.y = 0f;
            l.head += wind * (pace * dt);
            l.head.y = heights[index] + l.above + 0.25f * Mathf.Sin(l.age * 2.3f + l.side * 5f);
            var at = l.head;
            // The loop: once round, up and over, a little to one side.
            float through = (l.age - l.loopAt) / 0.7f;
            if (through > 0f && through < 1f && wind.sqrMagnitude > 0.01f)
            {
                float turn = through * 2f * Mathf.PI;
                var along = wind.normalized;
                var across = Vector3.Cross(Vector3.up, along);
                at += (-along * Mathf.Sin(turn) + Vector3.up * (1f - Mathf.Cos(turn))) * l.loopSize + across * (l.side * l.loopSize * 0.6f * Mathf.Sin(turn * 0.5f));
            }

            // The trail: a point laid every so often, the newest always at the head.
            l.sinceLaid += dt;
            float every = tail * HurryStretch.Of(GameClock.Multiplier) / (Points - 1);
            if (l.laid == 0 || l.sinceLaid >= every)
            {
                l.sinceLaid = 0f;
                for (int i = Mathf.Min(l.laid, Points - 1); i > 0; i--) l.trail[i] = l.trail[i - 1];
                l.laid = Mathf.Min(l.laid + 1, Points);
            }
            l.trail[0] = at;
            l.drawn.positionCount = l.laid;
            l.drawn.SetPositions(l.trail);

            // Fading in and out over its life, and fainter far off.
            float fade = Mathf.Clamp01(l.age / 0.4f) * Mathf.Clamp01((l.life - l.age) / 0.6f) * Mathf.Clamp01(1.6f - (l.head - eye).magnitude / reach)
                * Mathf.Clamp01(((l.head - eye).magnitude - 2.5f) / 4f); // (not across the eye itself)
            var c = new Color(bright, bright, bright, alpha * fade * (0.7f + 0.3f * share));
            l.drawn.colorGradient = Faded(c);
        }
    }

    readonly Gradient gradient = new();
    readonly GradientColorKey[] colours = new GradientColorKey[2];
    readonly GradientAlphaKey[] alphas = new GradientAlphaKey[4];

    Gradient Faded(Color c)
    {
        colours[0] = new GradientColorKey(c, 0f);
        colours[1] = new GradientColorKey(c, 1f);
        alphas[0] = new GradientAlphaKey(0f, 0f);
        alphas[1] = new GradientAlphaKey(c.a, 0.2f);
        alphas[2] = new GradientAlphaKey(c.a * 0.7f, 0.6f);
        alphas[3] = new GradientAlphaKey(0f, 1f);
        gradient.SetKeys(colours, alphas);
        return gradient;
    }

    void Launch(Line l, Vector3 eye, Vector3 wind, float speed)
    {
        var along = speed > 0.01f ? new Vector3(wind.x, 0f, wind.z).normalized : Vector3.forward;
        var across = Vector3.Cross(Vector3.up, along);
        // Upwind of the view and to both sides; nearer ones lower.
        float back = (0.15f + 0.85f * Next()) * reach * 0.8f, off = (Next() - 0.5f) * 2f * reach * 0.7f;
        l.head = eye - along * back + across * off + along * (Next() * reach * 0.5f);
        l.above = 0.6f + 6f * Next() * Next();
        l.head.y = 0f;
        l.age = 0f;
        l.life = 2.2f + 2.4f * Next();
        l.loopAt = Next() < 0.12f ? 0.5f + Next() * 1.5f : 100f;
        l.loopSize = 0.2f + 0.25f * Next();
        l.side = Next() < 0.5f ? -1f : 1f;
        l.laid = 0;
        l.sinceLaid = 0f;
        l.alive = true;
    }
}

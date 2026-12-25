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

    readonly WindLinesFlight flight = new();
    LineRenderer[] lines;
    Material material;
    bool laid;
    double laidNow;
    Vector3 laidEye;

    void OnEnable()
    {
        if (shader == null) { enabled = false; return; }
        material = new Material(shader) { hideFlags = HideFlags.DontSave };
        flight.NewLines(most);
        lines = new LineRenderer[most];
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
            lr.widthCurve = new AnimationCurve(new Keyframe(0f, 0f), new Keyframe(0.25f, 1f), new Keyframe(0.7f, 0.8f), new Keyframe(1f, 0f));
            lines[i] = lr;
        }
    }

    void OnDisable()
    {
        if (lines != null)
            foreach (var l in lines)
                if (l != null) Destroy(l.gameObject);
        lines = null;
        if (material != null) Destroy(material);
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

    public int Living => flight.Living;

    public void LayStill(Sea sea, Vector3 eye)
    {
        laid = true;
        laidNow = GameClock.Now;
        laidEye = eye;
        foreach (var l in lines) l.positionCount = 0;
        flight.LayFrom(SprayClouds.StillScatter(System.Math.Round(laidNow), Vector3Int.RoundToInt(eye)));
        for (int i = 0; i < SprayClouds.StillSteps; i++) Step(sea, eye, SprayClouds.StillStep);
        Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture, "WIND LINES laid still at {0:0.000} s from ({1:0.00}, {2:0.00}, {3:0.00}): {4}", laidNow, eye.x, eye.y, eye.z, Living));
    }

    void Step(Sea sea, Vector3 eye, float dt)
    {
        var here = sea.WindAt(eye);
        float share = flight.Launches(eye, here, dt, most, from, full, reach);

        var lit = RenderSettings.ambientLight.maxColorComponent > 0.001f ? RenderSettings.ambientLight : Color.white;
        float bright = Mathf.Clamp(lit.maxColorComponent * 2.2f, 0.08f, 1f);

        flight.Places(eye);
        sea.SampleMany(flight.places, lines.Length, flight.heights, flight.flows);

        for (int index = 0; index < lines.Length; index++)
        {
            var l = flight.lines[index];
            if (!l.alive) continue;
            if (WindLinesFlight.Dies(l, eye, dt, reach))
            {
                lines[index].positionCount = 0;
                continue;
            }
            float fade = WindLinesFlight.Fly(l, sea.WindAt(l.head), flight.heights[index], dt, eye, pace, tail * HurryStretch.Of(GameClock.Multiplier), reach);
            var drawn = lines[index];
            drawn.positionCount = l.laid;
            drawn.SetPositions(l.trail);
            drawn.widthMultiplier = width / PictureDrawn.Share;
            var c = new Color(bright, bright, bright, alpha * fade * (0.7f + 0.3f * share) * PictureDrawn.Share);
            drawn.colorGradient = Faded(c);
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
}

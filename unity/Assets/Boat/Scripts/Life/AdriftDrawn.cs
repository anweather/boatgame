using System.Collections.Generic;
using System.Text;
using UnityEngine;

// The things adrift drawn (#1127, #1324), only with -land-litter or -slack-weed: without them it is never made. Each frame it asks the rules (LitterRound, SlackWeedField) for the pieces within reach of the view, sets each on the sea as drawn at its middle, tipped to the sea's slope there, and draws each kind in one instanced draw. The litter's islands and paths are looked for on a worker, in the frame under the scripted clock. Its material is a copy of the birds' (Bird.shader, its wings held still), coloured a kind at a time as they are, whose instanced variant a build keeps. Every five seconds it logs how many of each kind it drew and what the rule took.
public class AdriftDrawn : MonoBehaviour
{
    public const string Asking = "AdriftDrawn.Rule", Riding = "AdriftDrawn.Ride";
    static readonly int TopId = Shader.PropertyToID("_Top"), UnderId = Shader.PropertyToID("_Under");
    const float LeastApart = 0.5f, SayEvery = 5f;

    [System.NonSerialized] public ISea theSea = SeaInScene.Handed;

    readonly LitterRound litter = new();
    SlackWeedField weed;
    bool littered, weedy;
    System.Threading.Tasks.Task looking;
    readonly List<AdriftPiece> pieces = new();
    readonly Mesh[] meshes = new Mesh[AdriftKind.All.Length];
    readonly Material[] materials = new Material[AdriftKind.All.Length];
    readonly Matrix4x4[][] placed = new Matrix4x4[AdriftKind.All.Length][];
    readonly int[] counts = new int[AdriftKind.All.Length];
    Vector3[] places = new Vector3[0], flow = new Vector3[0];
    float[] heights = new float[0];
    float nextSay;
    long ruleTicks;
    int ruleFrames;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Begin()
    {
        bool withLitter = CommandLine.Has(LandLitter.Flag), withWeed = CommandLine.Has(SlackWeedField.Flag);
        if (!withLitter && !withWeed || !SeaInScene.Handed.Here) return;
        var drawn = new GameObject("Things adrift").AddComponent<AdriftDrawn>();
        drawn.littered = withLitter;
        drawn.weedy = withWeed;
    }

    void OnDestroy()
    {
        foreach (var mesh in meshes) if (mesh != null) Destroy(mesh);
        foreach (var material in materials) if (material != null) Destroy(material);
    }

    void LateUpdate()
    {
        using var cost = Cost.Of("AdriftDrawn.LateUpdate");
        var cam = Camera.main;
        var sea = theSea.InScene;
        if (cam == null || sea == null || !Ready()) return;
        var at = World.Of(cam.transform.position);
        var eye = new Vector2(at.x, at.z);
        int seed = Islands.Instance.seed;
        double clock = GameClock.World;
        pieces.Clear();
        if (littered) LookAfresh(seed, eye, clock);
        long began = GameClock.Ticks;
        using (Cost.Of(Asking))
        {
            if (littered) litter.Near(eye, clock, pieces);
            if (weedy) Weed(seed).Near(eye, pieces);
        }
        ruleTicks += GameClock.Ticks - began;
        ruleFrames++;
        using (Cost.Of(Riding)) Ride(sea, eye);
        Draw();
        if (GameClock.Reached(nextSay)) Say();
    }

    bool Ready()
    {
        if (materials[0] != null) return Islands.Instance != null;
        var birds = Birds.Instance != null ? Birds.Instance.material : null;
        if (birds == null || Islands.Instance == null) return false;
        foreach (var kind in AdriftKind.All)
        {
            var shape = AdriftShapes.Of(kind);
            var mesh = new Mesh { name = "Adrift " + kind.name, hideFlags = HideFlags.DontSave };
            mesh.SetVertices(shape.points);
            mesh.SetNormals(shape.normals);
            mesh.SetColors(System.Array.ConvertAll(shape.points.ToArray(), _ => Color.black));
            mesh.SetTriangles(shape.triangles, 0);
            mesh.RecalculateBounds();
            meshes[kind.id] = mesh;
            var material = new Material(birds) { name = "Adrift " + kind.name, hideFlags = HideFlags.DontSave, enableInstancing = true };
            material.SetColor(TopId, kind.colour);
            material.SetColor(UnderId, kind.colour);
            materials[kind.id] = material;
            placed[kind.id] = new Matrix4x4[64];
        }
        return true;
    }

    SlackWeedField Weed(int seed)
    {
        var belts = WindBelts.For(seed, Pace.Settings);
        if (weed == null || weed.seed != seed || weed.belts != belts) weed = new SlackWeedField(seed, belts);
        return weed;
    }

    void LookAfresh(int seed, Vector2 eye, double clock)
    {
        if (looking != null)
        {
            if (!looking.IsCompleted) return;
            if (looking.IsFaulted) Debug.LogException(looking.Exception);
            looking = null;
        }
        var pace = Pace.Settings;
        if (litter.Holds(seed, pace, eye, clock)) return;
        if (GameClock.Scripted) litter.Look(seed, pace, eye, clock);
        else looking = System.Threading.Tasks.Task.Run(() => litter.Look(seed, pace, eye, clock));
    }

    static float Apart(in AdriftPiece piece) => Mathf.Max(LeastApart, piece.length * 0.4f);

    void Ride(Sea sea, Vector2 eye)
    {
        System.Array.Clear(counts, 0, counts.Length);
        int n = pieces.Count;
        if (n == 0) return;
        if (places.Length < 3 * n)
        {
            int room = Mathf.NextPowerOfTwo(3 * n);
            places = new Vector3[room];
            heights = new float[room];
            flow = new Vector3[room];
        }
        for (int i = 0; i < n; i++)
        {
            var middle = World.InScene(new Vector3(pieces[i].at.x, sea.level, pieces[i].at.y));
            float apart = Apart(pieces[i]);
            places[3 * i] = middle;
            places[3 * i + 1] = middle + Vector3.right * apart;
            places[3 * i + 2] = middle + Vector3.forward * apart;
        }
        theSea.SampleMany(places, 3 * n, heights, flow);
        for (int i = 0; i < n; i++)
        {
            var piece = pieces[i];
            int id = piece.kind.id;
            var up = AdriftPiece.Up(heights[3 * i], heights[3 * i + 1], heights[3 * i + 2], Apart(piece));
            var foot = places[3 * i];
            foot.y = heights[3 * i] - sea.UndrawnHeight(foot) + AdriftPiece.Lift((piece.at - eye).magnitude);
            var turn = Quaternion.FromToRotation(Vector3.up, up) * Quaternion.Euler(0f, piece.turn, 0f);
            if (counts[id] == placed[id].Length) System.Array.Resize(ref placed[id], 2 * placed[id].Length);
            placed[id][counts[id]++] = Matrix4x4.TRS(foot, turn, new Vector3(piece.width, piece.kind.top, piece.length));
        }
    }

    void Draw()
    {
        const int most = 1023;
        foreach (var kind in AdriftKind.All)
        {
            int n = counts[kind.id];
            if (n == 0) continue;
            var how = new RenderParams(materials[kind.id]) { shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off, receiveShadows = false, layer = gameObject.layer };
            for (int from = 0; from < n; from += most) Graphics.RenderMeshInstanced(how, meshes[kind.id], 0, placed[kind.id], Mathf.Min(most, n - from), from);
        }
    }

    void Say()
    {
        nextSay = GameClock.Next(SayEvery);
        var said = new StringBuilder("ADRIFT ");
        foreach (var kind in AdriftKind.All) said.Append(counts[kind.id]).Append(' ').Append(kind.name).Append(", ");
        double ms = ruleTicks * 1000.0 / GameClock.TicksASecond / Mathf.Max(1, ruleFrames);
        said.Append(string.Format(System.Globalization.CultureInfo.InvariantCulture, "drawn; the rule {0:0.000} ms a frame", ms));
        Debug.Log(said.ToString());
        ruleTicks = 0;
        ruleFrames = 0;
    }
}

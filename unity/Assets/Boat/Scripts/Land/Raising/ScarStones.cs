using System.Collections.Generic;
using UnityEngine;

// The fresh scars of the islands raised now, and the stones that come down from them drawn (#1661): each a cliff stone's own shape in the rock's own material, pale as the scar it left, placed in the island's own metres; nothing is made until the first one falls. A block that has come to rest is solid, to stand on and to run a hull against, until the next one falls there.
public static class ScarStones
{
    public readonly struct Raised
    {
        public readonly Vector3 middle;
        public readonly IBrokenRock rock;
        internal readonly Material look;

        internal Raised(Vector3 middle, IBrokenRock rock, Material look) => (this.middle, this.rock, this.look) = (middle, rock, look);
    }

    static Mesh[] shapes;
    static readonly Dictionary<Material, Material> looks = new();
    static readonly int PlaceId = Shader.PropertyToID("_RockPlace");

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void Forget()
    {
        looks.Clear();
        lying.Clear();
    }

    static readonly Dictionary<(Vector3 island, int scar), MeshCollider> lying = new();
    static readonly List<(Vector3 island, int scar)> gone = new();

    public static void KeepOnly(List<Raised> raised)
    {
        gone.Clear();
        foreach (var known in lying)
        {
            bool stands = false;
            foreach (var r in raised) stands |= r.middle == known.Key.island;
            if (!stands) gone.Add(known.Key);
        }
        foreach (var key in gone)
        {
            if (lying[key] != null) Object.Destroy(lying[key].gameObject);
            lying.Remove(key);
        }
    }

    static void Harden(in Raised on, in ScarFall fall, bool lies, in Matrix4x4 place)
    {
        var key = (on.middle, fall.scar.key);
        if (!lying.TryGetValue(key, out var solid) || solid == null)
        {
            if (!lies) return;
            lying[key] = solid = new GameObject("Fallen block, solid") { hideFlags = HideFlags.DontSave }.AddComponent<MeshCollider>();
            solid.convex = true;
            solid.enabled = false;
        }
        if (solid.enabled == lies) return;
        if (lies)
        {
            solid.sharedMesh = BrokenCliffsStep.StoneShape(fall.shape);
            solid.transform.SetPositionAndRotation(place.GetPosition(), place.rotation);
            solid.transform.localScale = place.lossyScale;
        }
        solid.enabled = lies;
    }

    public static void Now(List<Raised> into)
    {
        into.Clear();
        var islands = Islands.Instance;
        if (islands == null) return;
        foreach (var island in islands.Raised)
        {
            if (island.root == null || !island.solid) continue;
            var g = island.Of<BrokenCliffsStep.Made>();
            if (g.rock == null || g.rockLook == null || g.rock.Scars.Count == 0) continue;
            into.Add(new Raised(island.root.transform.position, g.rock, g.rockLook));
        }
    }

    static Mesh Shape(int k)
    {
        shapes ??= new Mesh[CliffSolid.Shapes];
        if (shapes[k] != null) return shapes[k];
        return shapes[k] = BrokenCliffsStep.StoneDrawn(CliffPiece.StoneAlone(k, true));
    }

    public static void Draw(in Raised on, in ScarFall fall, float since, Vector3 at)
    {
        if (!looks.TryGetValue(on.look, out var look) || look == null)
        {
            looks[on.look] = look = new Material(on.look) { hideFlags = HideFlags.DontSave };
            look.SetVector(PlaceId, new Vector4(on.middle.x, on.middle.y, on.middle.z, 1f));
        }
        float turned = Mathf.Min(since, fall.Lasts) * (fall.block ? 130f : 420f);
        var turn = Quaternion.AngleAxis(turned, new Vector3(0.7f, 0.2f, 0.6f).normalized);
        var parameters = new RenderParams(look) { shadowCastingMode = fall.block ? UnityEngine.Rendering.ShadowCastingMode.On : UnityEngine.Rendering.ShadowCastingMode.Off, receiveShadows = true };
        var place = Matrix4x4.TRS(on.middle + at, turn, Vector3.one * fall.size);
        Graphics.RenderMesh(parameters, Shape(fall.shape), 0, place);
        if (fall.block) Harden(on, fall, since >= fall.Lasts, place);
    }
}

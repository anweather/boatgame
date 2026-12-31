using System.Collections.Generic;
using UnityEngine;

// The lone things seen from far off beside the islands (a boat's block, BoatStandIns): each a mesh at its own place, drawn with the far islands' material from its own distance on, as far as the curve of the world and the air let it be seen. FarShapes holds the one of these there is.
public sealed class FarThings
{
    sealed class FarThing
    {
        public Transform at;
        public Mesh shape;
        public float from;
    }

    readonly List<FarThing> things = new();

    public int Drawn { get; private set; }

    public void Put(Transform at, Mesh shape, float from)
    {
        foreach (var t in things)
            if (t.at == at)
            {
                t.shape = shape;
                t.from = from;
                return;
            }
        things.Add(new FarThing { at = at, shape = shape, from = from });
    }

    public void LetGo(Transform at) => things.RemoveAll(t => t.at == at);

    public void Begin() => Drawn = 0;

    public void Draw(Material material, Vector3 eye, Air air)
    {
        things.RemoveAll(t => t.at == null);
        foreach (var t in things)
        {
            if (t.shape == null || !t.at.gameObject.activeInHierarchy) continue;
            var shape = t.shape.bounds;
            var middle = t.at.TransformPoint(shape.center);
            float away = (middle - eye).magnitude;
            if (away < t.from) continue;
            float half = shape.extents.magnitude, top = middle.y + shape.extents.y, bottom = middle.y - shape.extents.y;
            if (away - half > Mathf.Min(Reach.OverHorizon(eye.y, top), Reach.AirSeenTo(LowHaze.Toward(air, eye.y, top)))) continue;
            var rp = new RenderParams(material) { worldBounds = FarShapes.Bounds(eye, new Vector3(middle.x, bottom, middle.z), half, top - bottom), shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off, receiveShadows = false };
            DrawsTold.Tell("far things", rp, t.shape, 0, 1);
            Graphics.RenderMesh(rp, t.shape, 0, t.at.localToWorldMatrix);
            Drawn++;
        }
    }
}

using System.Collections.Generic;
using UnityEngine;

// The people of a kept town, solid to the player an arm's length off (SolidFolk, D50): those who stand and sit as they were laid, those who walk where they are now; told each frame for the few near the player, in the world's own places. A walker slows and waits before somebody in their way by FolkManners.
public sealed class FolkSolid
{
    public const float FaceUp = 0.92f;

    readonly object whose;
    readonly List<(Vector3 at, float tall, float size)> still = new();
    readonly List<Vector3> bodies = new();
    readonly List<FaceNear> faces = new();

    public FolkSolid(object whose) => this.whose = whose;

    public void NobodyStands() => still.Clear();

    public void Stands(Vector3 at, float tall, bool child) => still.Add((at, tall, child ? 0.86f : 1f));

    public void Begin(Transform town, Vector3? near)
    {
        bodies.Clear();
        faces.Clear();
        if (near is not { } by) return;
        foreach (var (at, tall, size) in still)
            if ((at - by).sqrMagnitude < SolidFolk.Near * SolidFolk.Near) Add(town.TransformPoint(at), tall, size);
    }

    public void Walks(Transform one, Vector3? near, float tall, bool child)
    {
        if (near is { } by && (one.localPosition - by).sqrMagnitude < SolidFolk.Near * SolidFolk.Near) Add(one.position, tall, child ? 0.86f : 1f);
    }

    public void Body(Vector3 at, Vector3? near, float tall, bool child)
    {
        if (near is { } by && (at - by).sqrMagnitude < SolidFolk.Near * SolidFolk.Near) Add(at, tall, child ? 0.86f : 1f);
    }

    void Add(Vector3 at, float tall, float size)
    {
        bodies.Add(at);
        faces.Add(new FaceNear { at = at + Vector3.up * (tall * FaceUp), size = size });
    }

    public void End() => SolidFolk.Stand(whose, bodies, faces);

    public void Gone() => SolidFolk.Stand(whose, null);
}

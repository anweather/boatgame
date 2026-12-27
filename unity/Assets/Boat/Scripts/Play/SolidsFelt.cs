using UnityEngine;

// The world's solids as a body on foot feels them (GroundUnder): the game's colliders that no body moves, looked down on, up at from below, and through to what lies under one.
public sealed class SolidsFelt : GroundUnder.Solids
{
    const float Far = 80f;
    readonly RaycastHit[] down = new RaycastHit[32], up = new RaycastHit[16];
    readonly Collider[] on = new Collider[32];
    readonly float[] tops = new float[32];

    public Collider this[int i] => on[i];

    public override int Down(Vector3 from)
    {
        int n = Physics.RaycastNonAlloc(from, Vector3.down, down, Far, ~0, QueryTriggerInteraction.Ignore), kept = 0;
        for (int i = 0; i < n; i++)
        {
            if (down[i].rigidbody != null) continue;
            on[kept] = down[i].collider;
            tops[kept++] = down[i].point.y;
        }
        return kept;
    }

    public override float Top(int i) => tops[i];

    public override float Below(int i, Vector3 from) => on[i].Raycast(new Ray(from, Vector3.down), out var met, Far) ? met.point.y : GroundUnder.Nothing;

    public override float Overhead(Vector3 from, float far)
    {
        float least = GroundUnder.Open;
        int n = Physics.RaycastNonAlloc(from, Vector3.up, up, far, ~0, QueryTriggerInteraction.Ignore);
        for (int i = 0; i < n; i++)
            if (up[i].rigidbody == null && up[i].normal.y < 0f) least = Mathf.Min(least, up[i].point.y);
        return least;
    }

    public override bool Skips(int i, float top, float feet) => HighFloors.Overhead(on[i], top, feet);
}

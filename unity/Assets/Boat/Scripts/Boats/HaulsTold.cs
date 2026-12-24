using UnityEngine;

// How hard the wind pulls each of a boat's sails, told by the machine that runs her to the others (#1579), as the host wears her sheets by it: at most once every TellsEvery seconds, and only when a pull has moved by more than Moves newtons. Plain C#, built in the core.
public sealed class HaulsTold
{
    public const float TellsEvery = 0.5f, Moves = 5f;

    float toldAt = float.NegativeInfinity;

    public bool Due(Vector3 told, Vector3 now, float time)
    {
        if (time - toldAt < TellsEvery || Mathf.Max(Mathf.Abs(now.x - told.x), Mathf.Max(Mathf.Abs(now.y - told.y), Mathf.Abs(now.z - told.z))) <= Moves) return false;
        toldAt = time;
        return true;
    }
}

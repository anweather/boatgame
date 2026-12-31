using UnityEngine;

// The faces of the nearest few of a great city's people (#566), in the three shapes their heads carry on the card (Shapes: the lids, the mouth open and the mouth round), by the same life as a village's near people (PersonLife: blinks, eyes that jump, a mouth that goes by how loud a voice is): they blink, and whoever speaks moves the mouth in time with no one else. One is kept for each person drawn near and forgotten after.
public sealed class FolkFace
{
    public static readonly string[] Shapes = { "Blink", "SayAh", "SayOo" };
    const float MostStep = 0.1f, OhOpens = 0.7f, OhRounds = 0.5f, EeOpens = 0.45f;

    readonly PersonLife life;
    readonly int seed;
    double last = double.NaN;

    public FolkFace(int who)
    {
        seed = who * 31 + 566;
        life = new PersonLife(seed);
    }

    public Vector3 Step(double world, bool speaks, bool sleeps = false)
    {
        float dt = double.IsNaN(last) ? 1f / 60f : Mathf.Clamp((float)(world - last), 0f, MostStep);
        last = world;
        life.Step(dt, Vector2.zero, speaks ? LiveBody.Loud(seed, (float)(world % 3600.0)) : 0f);
        var said = life.Mouth;
        return new Vector3(sleeps ? 1f : life.Shut, Mathf.Clamp01(said[FaceShape.SayAh] + OhOpens * said[FaceShape.SayOh] + EeOpens * said[FaceShape.SayEe]), Mathf.Clamp01(said[FaceShape.SayOo] + OhRounds * said[FaceShape.SayOh]));
    }
}

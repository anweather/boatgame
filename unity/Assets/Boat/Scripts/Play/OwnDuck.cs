using UnityEngine;

// One's own body ducks by itself under what hangs low (the houses at home are built as such houses were, their eaves, awnings and lamps between a stoop and a head's height): it looks along the next moments of its way and goes down no faster than it must to have the top of the head clear by the time it is there, stays down a moment behind it, so that eaves and lamps in a row are one stoop and not a bob under each, and comes up slowly.
public sealed class OwnDuck
{
    public const float Crown = 0.12f, Clear = 0.08f, EyesLeast = 1.05f, Swift = 5f;
    public const float Ahead = 0.8f, AheadMost = 2.4f, Every = 0.15f, Early = 0.12f, Slowest = 0.7f, StaysFor = 0.45f, Rises = 0.8f;

    float down, clearFor;

    public static float By(float eyesUp, Vector3 feet, System.Func<Vector3, float> over) => Mathf.Clamp(feet.y + eyesUp + Crown + Clear - over(feet), 0f, eyesUp - EyesLeast);

    public void Up() => (down, clearFor) = (0f, 0f);

    public float Step(float eyesUp, Vector3 feet, Vector3 going, System.Func<Vector3, float> over, float dt)
    {
        going.y = 0f;
        float pace = going.magnitude, far = Mathf.Min(pace * Ahead, AheadMost), most = By(eyesUp, feet, over);
        float falls = most > down ? (most - down) / Mathf.Max(dt, 1e-4f) : 0f;
        int looks = Mathf.CeilToInt(far / Every);
        for (int k = 1; k <= looks; k++)
        {
            float metres = far * k / looks, needs = By(eyesUp, feet + going * (metres / pace), over);
            most = Mathf.Max(most, needs);
            if (needs > down) falls = Mathf.Max(falls, (needs - down) / Mathf.Max(metres / pace - Early, 0.03f));
        }
        if (most >= down)
        {
            clearFor = 0f;
            down = Mathf.Min(most, down + Mathf.Max(falls, Slowest) * dt);
            return down;
        }
        clearFor += dt;
        if (clearFor > StaysFor) down = Mathf.Max(most, down - Rises * dt);
        return down;
    }
}

using UnityEngine;

// Where a stream's signs lie on the water round an eye (#784, behind -find-the-way), as plain sums of the streams the boats are carried by (SeaCurrents): the stream's middle as a bent line near the eye, which way it runs, and how far its water has carried what floats on it by the world's clock, so that everybody sees the same weed at the same place. Shaders/SeaStream.hlsl draws them: a line of foam where the stream is half as strong as in its middle, bluer water within, and foam and weed lying along it, each patch thick where the water comes from and thin where it goes.
public static class StreamSigns
{
    public const string Flag = "-find-the-way";

    public const float Line = SeaCurrents.StreamHalf + SeaCurrents.StreamFade * 0.5f, LineSpeed = SeaCurrents.StreamSpeed * 0.5f, SeenTo = Line + 1700f, FadesOver = 500f, Period = 8000f;
    const float Step = 400f;

    public struct Laid
    {
        public Vector4 middle, run;
    }

    public static bool At(SeaCurrents currents, Vector2 eye, Vector2 sceneBy, double seconds, out Laid laid)
    {
        laid = default;
        var belts = currents.belts;
        float across = belts.Across(eye), strength = 1f - Mathf.SmoothStep(0f, 1f, (Mathf.Abs(across - Mathf.Floor(across) - 0.5f) * belts.width - (SeenTo - FadesOver)) / FadesOver);
        if (strength <= 0f) return false;
        float middle = (Mathf.Floor(across) + 0.5f) * belts.width + belts.offset, here = belts.Edge(eye.x), before = belts.Edge(eye.x - Step), after = belts.Edge(eye.x + Step);
        float way = currents.StreamWay(eye).x < 0f ? -1f : 1f;
        laid.middle = new Vector4(eye.x - sceneBy.x, middle + here - sceneBy.y, (after - before) / (2f * Step), (after + before - 2f * here) / (2f * Step * Step));
        laid.run = new Vector4(Carried(eye.x * way, SeaCurrents.StreamSpeed, seconds), Carried(eye.x * way, LineSpeed, seconds), way, strength);
        return true;
    }

    static float Carried(double along, double speed, double seconds)
    {
        double at = along - speed * seconds;
        return (float)(at - Period * System.Math.Floor(at / Period));
    }

    public static float Off(Laid laid, Vector2 scene)
    {
        float dx = scene.x - laid.middle.x;
        return scene.y - laid.middle.y - dx * (laid.middle.z + dx * laid.middle.w);
    }
}

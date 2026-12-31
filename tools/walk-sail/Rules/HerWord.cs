using UnityEngine;

// What one page tells the others of the raft, as a row of whole numbers: the clock of her sea, where she is and how she is turned, how fast she goes and swings, oar and sheet and what the hands push, whether she is tied, and which way the wind blows. Millimetres, thousandths and tenths of a degree, so that the row is short and the same on every machine.
public static class HerWord
{
    public const int Long = 26;
    public const int Clock = 0, At = 1, Turn = 4, Goes = 7, Swings = 10, Set = 13, Oar = 14, Sheet = 15, Boom = 16, Steer = 17, Haul = 18, Is = 19, Leg = 20, Turns = 21, Post = 22, Slack = 24, Over = 25;
    public const int Sheeted = 1, Tied = 2, ByTheStern = 4, NoMast = 8, Furled = 16;
    public const int Furthest = 20000000;

    static int Whole(float v, float grain) => Mathf.RoundToInt(v * grain);

    public static int[] Of(Afloat she)
    {
        var w = new int[Long];
        var body = she.boat.body;
        var step = she.boat.step;
        var q = body.rotation;
        float sign = q.w < 0f ? -10000f : 10000f;
        w[Clock] = (int)System.Math.Round(she.boat.time * 1000.0);
        Three(w, At, body.position, 1000f);
        Three(w, Turn, new Vector3(q.x, q.y, q.z), sign);
        Three(w, Goes, body.velocity, 1000f);
        Three(w, Swings, body.angularVelocity, 1000f);
        w[Set] = Whole(step.Rudder.set, 10f);
        w[Oar] = Whole(step.Rudder.angle, 10f);
        w[Sheet] = Whole(step.Sail.sheet, 10f);
        w[Boom] = Whole(step.Sail.Boom, 10f);
        w[Is] = (step.Sail.SheetParted ? 0 : Sheeted) + (step.tied ? Tied : 0) + (step.tied && step.painterCleat.z < 0f ? ByTheStern : 0) + (step.MastBroken ? NoMast : 0) + (she.furled ? Furled : 0);
        w[Leg] = she.leg;
        w[Turns] = she.turnsFrom < 0.0 ? -1 : (int)System.Math.Round(she.turnsFrom * 1000.0);
        w[Post] = Whole(step.post.x, 1000f);
        w[Post + 1] = Whole(step.post.z, 1000f);
        w[Slack] = Whole(step.tieLength, 1000f);
        w[Over] = Whole(body.position.y - she.SeaAt(body.position.x, body.position.z), 1000f);
        return w;
    }

    static void Three(int[] w, int at, Vector3 v, float grain)
    {
        w[at] = Whole(v.x, grain);
        w[at + 1] = Whole(v.y, grain);
        w[at + 2] = Whole(v.z, grain);
    }

    public static bool Sound(int[] w)
    {
        if (w == null || w.Length != Long || w[Clock] < 0) return false;
        for (int i = 0; i < 3; i++)
        {
            if (Mathf.Abs(w[At + i]) > (i == 1 ? 60000 : Furthest)) return false;
            if (Mathf.Abs(w[Turn + i]) > 10000 || Mathf.Abs(w[Goes + i]) > 20000 || Mathf.Abs(w[Swings + i]) > 20000) return false;
        }
        if (Mathf.Abs(w[Set]) > 350 || Mathf.Abs(w[Oar]) > 350 || w[Sheet] < 0 || w[Sheet] > 900 || Mathf.Abs(w[Boom]) > 900) return false;
        if (Mathf.Abs(w[Steer]) > 100 || Mathf.Abs(w[Haul]) > 100 || w[Is] < 0 || w[Is] > 31 || w[Leg] < 0 || w[Leg] >= Afloat.HomeFromFurther + Afloat.MostFurther || w[Turns] < -1) return false;
        return Mathf.Abs(w[Post]) <= Furthest && Mathf.Abs(w[Post + 1]) <= Furthest && w[Slack] >= 0 && w[Slack] <= 20000 && Mathf.Abs(w[Over]) <= 20000;
    }

    public static Vector3 Place(int[] w) => new Vector3(w[At], w[At + 1], w[At + 2]) * 0.001f;
    public static Vector3 Speed(int[] w) => new Vector3(w[Goes], w[Goes + 1], w[Goes + 2]) * 0.001f;
    public static Vector3 Spin(int[] w) => new Vector3(w[Swings], w[Swings + 1], w[Swings + 2]) * 0.001f;

    public static Quaternion Turned(int[] w)
    {
        float x = w[Turn] * 0.0001f, y = w[Turn + 1] * 0.0001f, z = w[Turn + 2] * 0.0001f;
        return new Quaternion(x, y, z, Mathf.Sqrt(Mathf.Max(0f, 1f - x * x - y * y - z * z)));
    }
}

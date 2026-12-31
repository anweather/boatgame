using System.Collections.Generic;
using UnityEngine;

// How a page that only follows keeps the raft the same as the page that sails her: it runs the same sums on the same sea, a little behind, and holds each word it hears against where it had her itself at that moment of the sea's clock. What is wrong is put right in the sums at once and in the picture slowly, so that nobody sees it done. Late words count for the moment they speak of, lost ones for nothing.
public sealed class Alike
{
    public const int Kept = 320;
    public const float Leak = 0.004f, Hurries = 0.8f, MostHurry = 0.12f, MostAshore = 0.5f, FarBehind = 0.4f, MostFarBehind = 1f, FarAhead = 0.9f, MostFarAhead = 0.7f, Slow = 0.4f, SlowFor = 1.6f, Eases = 2.6f, TooFar = 8f, Pushes = 0.16f, Bobs = 0.07f, Yaws = 0.8f;
    public const double Leaps = 6.0;

    struct Was
    {
        public double time;
        public Vector3 at, goes, swings;
        public Quaternion turn;
    }

    readonly Was[] was = new Was[Kept];
    int last = -1, many;
    readonly List<int[]> waits = new List<int[]>();
    double settled = -1.0;
    double ahead, slowSince = -1.0, slowBest;
    bool knows;
    public Vector3 off;
    public Quaternion turnedOff = Quaternion.identity;
    public float wrong, wrongTurn;
    public int heard, leapt;

    public static float Between(Quaternion a, Quaternion b) => 2f * Mathf.Acos(Mathf.Clamp01(Mathf.Abs(a.x * b.x + a.y * b.y + a.z * b.z + a.w * b.w))) * Mathf.Rad2Deg;

    static Quaternion Whole(Quaternion q)
    {
        float l = Mathf.Sqrt(q.x * q.x + q.y * q.y + q.z * q.z + q.w * q.w);
        return new Quaternion(q.x / l, q.y / l, q.z / l, q.w / l);
    }

    public void Forgets()
    {
        knows = false;
        waits.Clear();
        settled = -1.0;
        slowSince = -1.0;
    }

    public void Keeps(CoreBoat boat)
    {
        last = (last + 1) % Kept;
        many = Mathf.Min(many + 1, Kept);
        var b = boat.body;
        was[last].time = boat.time;
        was[last].at = b.position;
        was[last].goes = b.velocity;
        was[last].swings = b.angularVelocity;
        was[last].turn = b.rotation;
    }

    public void Hears(Afloat she, int[] word, double now)
    {
        double time = word[HerWord.Clock] * 0.001, best = time - now;
        ahead = knows ? System.Math.Max(ahead, best) : best;
        knows = true;
        FallsBehind(best, now);
        heard++;
        if (System.Math.Abs(now + ahead - she.boat.time) > Leaps)
        {
            Takes(she, word);
            return;
        }
        waits.Add(word);
        Settles(she);
    }

    void FallsBehind(double best, double now)
    {
        if (best > ahead - Slow)
        {
            slowSince = -1.0;
            return;
        }
        slowBest = slowSince < 0.0 ? best : System.Math.Max(slowBest, best);
        if (slowSince < 0.0) slowSince = now;
        if (now - slowSince < SlowFor) return;
        ahead = slowBest;
        slowSince = -1.0;
    }

    public double Hurry(double sea, double now, double seconds, bool ashore)
    {
        if (!knows) return seconds;
        ahead -= Leak * seconds;
        double behind = now + ahead - sea, most = behind < -FarAhead ? MostFarAhead : ashore ? MostAshore : MostHurry, hurries = behind > FarBehind ? MostFarBehind : most;
        return seconds * (1.0 + System.Math.Max(-most, System.Math.Min(hurries, behind * Hurries)));
    }

    public void Takes(Afloat she, int[] word)
    {
        var b = she.boat.body;
        Vector3 at = b.position + off;
        var turn = turnedOff * b.rotation;
        she.boat.time = word[HerWord.Clock] * 0.001;
        she.Told(word, true);
        b.position = HerWord.Place(word);
        b.rotation = HerWord.Turned(word);
        b.velocity = HerWord.Speed(word);
        b.angularVelocity = HerWord.Spin(word);
        off = at - b.position;
        turnedOff = turn * Quaternion.Inverse(b.rotation);
        if (off.magnitude > TooFar)
        {
            off = Vector3.zero;
            turnedOff = Quaternion.identity;
        }
        many = 0;
        waits.Clear();
        settled = she.boat.time;
        leapt++;
        Keeps(she.boat);
    }

    public void Settles(Afloat she)
    {
        int[] word = null;
        for (int k = 0; k < waits.Count; k++)
        {
            double at = waits[k][HerWord.Clock] * 0.001;
            if (at > she.boat.time) continue;
            if (at > settled)
            {
                word = waits[k];
                settled = at;
            }
            waits.RemoveAt(k--);
        }
        if (word != null) Settles(she, word, settled);
    }

    static float Ways(Quaternion q)
    {
        var f = q * Vector3.forward;
        return Mathf.Atan2(f.x, f.z) * Mathf.Rad2Deg;
    }

    void Settles(Afloat she, int[] word, double s)
    {
        she.Told(word, false);
        if (many < 2) return;
        int back = 0;
        while (back < many - 1 && was[(last - back + Kept) % Kept].time > s) back++;
        int i = (last - back + Kept) % Kept;
        if (was[i].time > s) return;
        int j = back > 0 ? (i + 1) % Kept : i;
        float u = back > 0 ? (float)((s - was[i].time) / (was[j].time - was[i].time)) : 0f;
        var gap = HerWord.Place(word) - Vector3.LerpUnclamped(was[i].at, was[j].at, u);
        var goes = HerWord.Speed(word) - Vector3.LerpUnclamped(was[i].goes, was[j].goes, u);
        var swings = HerWord.Spin(word) - Vector3.LerpUnclamped(was[i].swings, was[j].swings, u);
        var had = Quaternion.Slerp(was[i].turn, was[j].turn, u);
        var turn = HerWord.Turned(word) * Quaternion.Inverse(had);
        wrong = gap.magnitude;
        wrongTurn = Between(turn, Quaternion.identity);
        if (wrong > TooFar)
        {
            Takes(she, word);
            return;
        }
        var b = she.boat.body;
        var seen = b.position + off;
        var faced = turnedOff * b.rotation;
        var since = (float)(she.boat.time - s);
        float bobs = Mathf.Exp(-(since / Bobs) * (since / Bobs)), yaws = Mathf.Exp(-since / Yaws);
        float yaw = Mathf.DeltaAngle(Ways(had), Ways(HerWord.Turned(word)));
        turn = Quaternion.Slerp(Quaternion.AngleAxis(yaw, Vector3.up), turn, bobs);
        gap.y *= bobs;
        goes.y *= bobs;
        swings = new Vector3(swings.x * bobs, swings.y * yaws, swings.z * bobs);
        b.position += gap + goes * since;
        b.velocity += goes;
        b.angularVelocity += swings;
        b.rotation = Whole(turn * b.rotation);
        for (int k = 0; k < many; k++)
        {
            int n = (last - k + Kept) % Kept;
            was[n].at += gap + goes * Mathf.Max(0f, (float)(was[n].time - s));
            was[n].goes += goes;
            was[n].swings += swings;
            was[n].turn = Whole(turn * was[n].turn);
        }
        off = seen - b.position;
        turnedOff = Whole(faced * Quaternion.Inverse(b.rotation));
    }

    public bool Fresh(double sea) => sea - settled < Pushes;

    public void Fades(float dt)
    {
        float left = Mathf.Exp(-Eases * dt);
        off *= left;
        turnedOff = Quaternion.Slerp(Quaternion.identity, turnedOff, left);
    }
}

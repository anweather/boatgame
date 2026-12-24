using System.Collections.Generic;
using UnityEngine;

// The iceberg charm's plain rules in play (X25, Icebergs plays them): when its legs are blown and the wind rounded for them, the ends of a boat a berg must stand clear of, how hard a hull closes on a berg and how it bounces off, the line kept of a strike, and the deck watched for the sudden stop that throws a player down.
public static class IcebergsPlan
{
    public const int Risen = 0, Refused = 1, Leg = 2;
    public const float LegEvery = 60f, ThrownWithin = 0.5f, ThrownNear = 30f, ThrownFor = 4f, StruckAgainAfter = 1f, GroanPitch = 0.35f;
    public const float CopySpeedOver = 0.2f;

    public readonly struct StruckLine
    {
        public readonly string Boat;
        public readonly float Closing, Litres, After;
        public readonly int Broken;
        public readonly Vector3 At;

        public StruckLine(string boat, float closing, float litres, int broken, Vector3 at, float after)
        {
            Boat = boat;
            Closing = closing;
            Litres = litres;
            Broken = broken;
            At = at;
            After = after;
        }
    }

    public static double Rounded(float wind) => System.Math.Round(wind * 1000.0) / 1000.0;

    public static Vector3[] Ends(Vector3 at, Vector3 forward, float length)
    {
        var along = forward;
        along.y = 0f;
        along = along.sqrMagnitude > 1e-6f ? along.normalized * length * 0.5f : Vector3.zero;
        return new[] { at - along, at, at + along };
    }

    public static float Closing(Vector3 going, Vector3 toward)
    {
        going.y = 0f;
        toward.y = 0f;
        return toward.sqrMagnitude > 0.01f ? Mathf.Abs(Vector3.Dot(going, toward.normalized)) : going.magnitude;
    }

    public static Vector3 Bounce(Vector3 normal, Vector3 going, Vector3 off, Vector3 velocity, float closing, double bounce)
    {
        normal.y = 0f;
        going.y = 0f;
        off.y = 0f;
        var away = normal.sqrMagnitude > 0.01f ? normal.normalized : going.normalized;
        if (Vector3.Dot(away, off) < 0f) away = -away;
        float along = velocity.x * away.x + velocity.z * away.z;
        return away * ((float)bounce * closing - along);
    }

    public static long PieceFallsAt(Iceberg plan, int p) => plan.CalvesAt + p * 2 * plan.TicksPerSecond;

    public static (double x, double z) PieceOff(Iceberg plan, int p, int pieces) => plan.Local(plan.Length * (p - (pieces - 1) * 0.5) / pieces, 0.0);

    public sealed class DeckWatch
    {
        readonly Queue<(float time, float speed)> deck = new();
        readonly Queue<(float time, Vector3 at)> deckWas = new();

        public void Clear()
        {
            deck.Clear();
            deckWas.Clear();
        }

        public bool CopiedSpeed(float now, Vector3 at, out float speed)
        {
            speed = 0f;
            deckWas.Enqueue((now, at));
            while (deckWas.Count > 1 && now - deckWas.Peek().time > CopySpeedOver) deckWas.Dequeue();
            var (then, was) = deckWas.Peek();
            if (now - then < CopySpeedOver * 0.5f) return false;
            speed = new Vector2(at.x - was.x, at.z - was.z).magnitude / (now - then);
            return true;
        }

        public float Lost(float now, float speed)
        {
            deck.Enqueue((now, speed));
            while (deck.Count > 0 && now - deck.Peek().time > ThrownWithin) deck.Dequeue();
            float most = 0f;
            foreach (var (_, s) in deck) most = Mathf.Max(most, s);
            return most;
        }
    }
}

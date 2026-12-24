using System;
using UnityEngine;

// The beach one wakes on, as the page asks for it: where the logs and the mast lie, what two hands do with one, and the frame that takes them. What a hand finds, how a part is carried, what the frame takes and from where are the game's own files (PartInHands, CastawayPlaces, RaftBuilding, HandTaught); only a part that falls is this file's, because in the game Unity's physics lets it fall.
public sealed class Beach
{
    public const float ArmsReach = 2f, Fall = 9.81f, FloatsUpTo = 0.35f;
    public const int Told = 9;

    public sealed class Thing
    {
        public LooseKind kind;
        public Vector3 at;
        public Quaternion turn;
        public float round, half, speed;
        public bool held, laid, falls;

        public Vector3 Way => turn * Vector3.forward;
    }

    public readonly Thing[] things;
    public readonly RaftBuilding raft;
    public readonly HandTaught hand = new HandTaught();
    public readonly float[] said;
    public Func<float, float, float> groundAt;
    public int looked = -1, held = -1, tooEarly;
    public bool lays, mended;
    readonly int atFirst;
    public Vector3 on;
    readonly Vector3 site;
    readonly float thick, length, mastForward;
    float level;

    public Beach(int laid, float siteX, float siteZ, float thick, float length, float mastForward, float[] lie)
    {
        raft = new RaftBuilding(laid);
        atFirst = laid;
        site = new Vector3(siteX, 0f, siteZ);
        this.thick = thick;
        this.length = length;
        this.mastForward = mastForward;
        things = new Thing[lie.Length / 8];
        said = new float[things.Length * Told];
        for (int i = 0; i < things.Length; i++)
        {
            int k = i * 8;
            bool mast = lie[k] > 1.5f;
            things[i] = new Thing
            {
                kind = mast ? LooseKind.Mast : LooseKind.Log,
                at = new Vector3(lie[k + 1], lie[k + 2], lie[k + 3]),
                turn = new Quaternion(lie[k + 4], lie[k + 5], lie[k + 6], lie[k + 7]),
                round = mast ? 0.13f : thick * 0.5f,
                half = mast ? 2f : length * 0.5f,
            };
        }
    }

    public bool Whole => raft.Whole;

    public Vector3 PlaceOf(int log, float along) => new Vector3(site.x + RaftBuilding.Across(log, thick), level, site.z + along * length);

    public Vector3 Foot => Place(LooseKind.Mast);

    Vector3 Place(LooseKind kind) => kind == LooseKind.Log ? PlaceOf(raft.LogsPlaced, 0f) : new Vector3(site.x, level, site.z) + RaftBuilding.SocketAt(thick, mastForward);

    public bool ShowsGaps(float x, float z) => raft.ShowsWhatIsMissing(held >= 0, mended, atFirst) && CastawayPlaces.Within(new Vector3(x, 0f, z), site, 25f);

    public void Step(float eyeX, float eyeY, float eyeZ, float sightX, float sightY, float sightZ, float yaw, bool closes, bool holds, bool free, float sea, float dt)
    {
        level = sea;
        var eye = new Vector3(eyeX, eyeY, eyeZ);
        var sight = new Vector3(sightX, sightY, sightZ);
        looked = -1;
        lays = false;
        if (held < 0 && free) Finds(eye, sight, closes);
        else if (held >= 0) Carries(eye, sight, yaw, holds && free);
        hand.Step(held >= 0, eye);
        for (int i = 0; i < things.Length; i++)
            if (things[i].falls) Falls(things[i], dt);
        Say();
    }

    void Finds(Vector3 eye, Vector3 sight, bool closes)
    {
        float nearest = float.MaxValue;
        for (int i = 0; i < things.Length; i++)
        {
            var x = things[i];
            if (x.laid) continue;
            var half = x.Way * x.half;
            if (!PartInHands.Toward(eye, sight, x.at - half, x.at + half, ArmsReach + PartInHands.TakenPastReach, out var point, out float off)) continue;
            float far = (point - eye).magnitude;
            if (off > PartInHands.TakenWithin + x.round || far >= nearest) continue;
            nearest = far;
            looked = i;
            on = point;
        }
        if (looked < 0 || !closes) return;
        held = looked;
        things[held].held = true;
        things[held].falls = false;
    }

    void Carries(Vector3 eye, Vector3 sight, float yaw, bool holds)
    {
        var x = things[held];
        x.at = mended ? PartInHands.InSightAt(eye, Quaternion.LookRotation(sight, Vector3.up)) : PartInHands.At(eye, yaw);
        x.turn = PartInHands.Across(yaw);
        bool log = x.kind == LooseKind.Log;
        if (raft.Takes(x.kind))
        {
            on = Place(x.kind);
            lays = CastawayPlaces.Lays(log, new Vector3(eye.x, 0f, eye.z), site, on, eye, sight, ArmsReach, mended);
        }
        if (holds) return;
        x.held = false;
        held = -1;
        if (lays && raft.Lay(x.kind))
        {
            x.laid = true;
            return;
        }
        if (!log && CastawayPlaces.Within(eye, site, CastawayPlaces.LogsLaidWithin)) tooEarly++;
        x.falls = true;
        x.speed = 0f;
    }

    void Falls(Thing x, float dt)
    {
        var way = x.Way;
        way.y = 0f;
        way = way.normalized;
        float Under(Vector3 p) => Mathf.Max(groundAt(p.x, p.z) + x.round * 0.84f, level + x.round * FloatsUpTo - 0.1f);
        float a = Under(x.at - way * x.half * 0.8f), b = Under(x.at + way * x.half * 0.8f), rest = Mathf.Max((a + b) * 0.5f, Under(x.at));
        x.speed += Fall * dt;
        x.at = new Vector3(x.at.x, x.at.y - x.speed * dt, x.at.z);
        var lies = Quaternion.LookRotation(new Vector3(way.x * x.half * 1.6f, b - a, way.z * x.half * 1.6f), Vector3.up);
        x.turn = Quaternion.Slerp(x.turn, lies, 1f - Mathf.Exp(-dt * 9f));
        if (x.at.y > rest) return;
        x.at = new Vector3(x.at.x, rest, x.at.z);
        x.turn = lies;
        x.speed = 0f;
        x.falls = false;
    }

    void Say()
    {
        for (int i = 0; i < things.Length; i++)
        {
            var x = things[i];
            int k = i * Told;
            said[k] = x.at.x;
            said[k + 1] = x.at.y;
            said[k + 2] = x.at.z;
            said[k + 3] = x.turn.x;
            said[k + 4] = x.turn.y;
            said[k + 5] = x.turn.z;
            said[k + 6] = x.turn.w;
            said[k + 7] = x.laid ? 2f : x.held ? 1f : 0f;
            said[k + 8] = x.kind == LooseKind.Mast ? 2f : 1f;
        }
    }
}

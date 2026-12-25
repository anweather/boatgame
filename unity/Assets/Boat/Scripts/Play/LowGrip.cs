using UnityEngine;

// How a person gets down to a low grip (#149): the raft's tiller and sheet are at shin height, and a body that only bends to them stoops double. Here it goes down on one knee, the hips on the heel, the back nearly straight and the head up; a rower on a raft sits on both heels and swings from the hips. Eased by how high the grip is: none of it for a grip at the waist, all of it below the knee. All in the body's own frame: feet at nothing, facing ahead, metres; the eyes are where the game put them.
public static class LowGrip
{
    public const float AllBelow = 0.55f, NoneAbove = 0.9f, Takes = 0.45f;
    public const float OverTheHeel = 0.17f, KneeHigh = 0.065f, KneesApart = 0.11f, FootAhead = 0.36f, FootAside = 0.14f, LeastLean = 4f, MostLean = 38f, TuckedToes = 70f, LaidFeet = 100f;
    public const float ArmUsed = 0.93f, MostLower = 0.2f, HeadKeepsUp = 0.9f, Toes = 0.17f, FootDrawnIn = 0.1f;

    public readonly struct Build
    {
        public readonly float hip, thigh, shin, ankle, eyes, eyesAhead;

        public Build(float hip, float thigh, float shin, float ankle, float eyes, float eyesAhead) => (this.hip, this.thigh, this.shin, this.ankle, this.eyes, this.eyesAhead) = (hip, thigh, shin, ankle, eyes, eyesAhead);

        public float Back => eyes - hip;

        public float OnTheHeel => ankle + OverTheHeel;
    }

    public struct Stance
    {
        public Vector3 hips, leftAnkle, rightAnkle, leftKnee, rightKnee;
        public float leftFoot, rightFoot, lean, headUp;

        public Vector3 Ankle(int side) => side == 0 ? leftAnkle : rightAnkle;

        public Vector3 Knee(int side) => side == 0 ? leftKnee : rightKnee;

        public float Foot(int side) => side == 0 ? leftFoot : rightFoot;

        void Put(int side, Vector3 ankle, Vector3 knee, float foot)
        {
            if (side == 0) (leftAnkle, leftKnee, leftFoot) = (ankle, knee, foot);
            else (rightAnkle, rightKnee, rightFoot) = (ankle, knee, foot);
        }

        public void KneelsOn(int side, in Build b, float toes)
        {
            float s = side == 0 ? -1f : 1f, drop = Mathf.Min(hips.y - KneeHigh, b.thigh * 0.999f), rise = b.ankle - KneeHigh;
            float ahead = Mathf.Sqrt(b.thigh * b.thigh - drop * drop), back = Mathf.Sqrt(Mathf.Max(0f, b.shin * b.shin - rise * rise));
            Put(side, new Vector3(s * KneesApart, b.ankle, hips.z + ahead - back), Vector3.forward, toes);
        }

        public void StepsOut(int side, in Build b)
        {
            float s = side == 0 ? -1f : 1f;
            Put(side, new Vector3(s * FootAside, b.ankle, hips.z + FootAhead * (b.shin / 0.42f)), new Vector3(s * 0.3f, 1f, 0.35f), 0f);
        }
    }

    public static float Share(float gripHigh) => Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(NoneAbove, AllBelow, gripHigh));

    public static float Eased(float share, float wanted, float dt) => Mathf.MoveTowards(share, wanted, dt / Takes);

    public static float Lower(float shoulderHigh, float handHigh, float arm) => Mathf.Clamp(shoulderHigh - handHigh - arm * ArmUsed, 0f, MostLower);

    static Stance Sat(in Build b, float eyesHigh, float swayed)
    {
        float least = Mathf.Cos(LeastLean * Mathf.Deg2Rad), low = b.OnTheHeel;
        float hips = Mathf.Clamp(eyesHigh - b.Back * least, low, KneeHigh + b.thigh);
        float lean = Mathf.Acos(Mathf.Clamp((eyesHigh - hips) / b.Back, Mathf.Cos(MostLean * Mathf.Deg2Rad), least)) * Mathf.Rad2Deg;
        lean = Mathf.Clamp(lean + Mathf.Atan2(swayed, b.Back) * Mathf.Rad2Deg, -12f, MostLean);
        return new Stance { hips = new Vector3(0f, hips, swayed - b.eyesAhead - b.Back * Mathf.Sin(lean * Mathf.Deg2Rad)), lean = lean, headUp = Mathf.Max(0f, lean) * HeadKeepsUp };
    }

    public static Stance OneKnee(in Build b, float eyesHigh, int down)
    {
        var s = Sat(b, eyesHigh, 0f);
        s.KneelsOn(down, b, TuckedToes);
        s.StepsOut(1 - down, b);
        return s;
    }

    public static Stance OnDeck(in Build b, float eyesHigh, int down, float deckAhead)
    {
        var one = OneKnee(b, eyesHigh, down);
        float past = one.Ankle(1 - down).z + Toes - deckAhead;
        return past <= 0f ? one : Between(one, Rower(b, eyesHigh, 0f), Mathf.SmoothStep(0f, 1f, past / FootDrawnIn));
    }

    public static Stance Rower(in Build b, float eyesHigh, float swayed)
    {
        var s = Sat(b, eyesHigh, swayed);
        s.KneelsOn(0, b, LaidFeet);
        s.KneelsOn(1, b, LaidFeet);
        return s;
    }

    public static Stance Between(in Stance a, in Stance b, float share) => new()
    {
        hips = Vector3.Lerp(a.hips, b.hips, share),
        leftAnkle = Lifted(a.leftAnkle, b.leftAnkle, share),
        rightAnkle = Lifted(a.rightAnkle, b.rightAnkle, share),
        leftKnee = Vector3.Lerp(a.leftKnee.normalized, b.leftKnee.normalized, share),
        rightKnee = Vector3.Lerp(a.rightKnee.normalized, b.rightKnee.normalized, share),
        leftFoot = Mathf.Lerp(a.leftFoot, b.leftFoot, share),
        rightFoot = Mathf.Lerp(a.rightFoot, b.rightFoot, share),
        lean = Mathf.Lerp(a.lean, b.lean, share),
        headUp = Mathf.Lerp(a.headUp, b.headUp, share),
    };

    public static float RoomFromABeam(in Build b, float eyesHigh, float stands, float share, float faces) => Mathf.Lerp(stands, Mathf.Clamp(OneKnee(b, eyesHigh, 0).rightAnkle.z + Toes, 0f, stands), share * Mathf.Clamp01(faces));

    static Vector3 Lifted(Vector3 a, Vector3 b, float share)
    {
        var at = Vector3.Lerp(a, b, share);
        at.y += Mathf.Min(0.08f, (a - b).magnitude * 0.3f) * Mathf.Sin(Mathf.PI * share);
        return at;
    }
}

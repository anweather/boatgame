using UnityEngine;

// What a raptor's body does (K44): it goes like a bird on the ground, its head held still in the air while the body passes under it, stops dead, looks with one eye and then the other, all in quick turns with stillness between, and only the tail tip and the breath move while it is still. Stalking it sinks and its neck goes level; rushing it is long and low with its wings half open for balance; lying up it folds down like a hen and shuts its eyes. A plain sum of the clock and its own number.
public sealed class RaptorActs
{
    public readonly RaptorPose pose = new();

    public struct Now
    {
        public Vector2 at, heading;
        public float gone, speed, lying, low, rush, sinceClick, wings;
        public Trail trail;
        public bool walking;
        public Vector3? looksAt;
    }

    static float S(float from, float to, float x) => BeastPaint.S(from, to, x);

    static float Quick(int own, double world, float every, float over, int salt)
    {
        double turned = world / every + own * 0.37;
        long k = (long)System.Math.Floor(turned);
        float into = (float)(turned - k) * every;
        float To(long n) => Seeded.Unit(own, unchecked((int)n), salt) * 2f - 1f;
        return Mathf.Lerp(To(k - 1), To(k), S(0f, over, into));
    }

    public void Act(in Now a, double world, int own, Gait gait, float turnOver, float size, LongNeckActs.GroundUnderfoot ground)
    {
        var p = pose;
        float turn = Mathf.Atan2(a.heading.x, a.heading.y), here = ground(a.at);
        var ahead = new Vector3(a.heading.x, 0f, a.heading.y);
        p.size = size;
        p.stands = new BeastBones.Bone { at = new Vector3(a.at.x, here, a.at.y), x = new Vector3(ahead.z, 0f, -ahead.x), y = Vector3.up, z = ahead };
        p.folded = a.lying;
        var across = new Vector2(a.heading.y, -a.heading.x);
        float strideIn = 0f, taken = 0f;
        for (int f = 0; f < 2; f++)
        {
            Vector2 at, way;
            float up = 0f;
            p.heel[f] = 0f;
            if (a.walking)
            {
                var foot = gait.At(f, a.gone, a.trail, turnOver);
                at = foot.at;
                way = foot.heading;
                up = foot.down ? 0f : foot.up;
                float share = foot.sinceDown / gait.stride, down = gait.down;
                p.heel[f] = foot.down ? 0.8f * S(down * 0.5f, down, share) : 1f - S(down + (1f - down) * 0.35f, 0.97f, share);
                if (f == 0) strideIn = share;
                taken += foot.down ? Mathf.Sin(Mathf.Clamp01(share / down) * Mathf.PI) : 0f;
            }
            else
            {
                at = a.at + across * (RaptorBody.ToesOf(f).x * size) + a.heading * ((f == 0 ? 0.04f : 0.1f) * size);
                way = a.heading;
            }
            var off = new Vector3(at.x - a.at.x, ground(at) + up - here, at.y - a.at.y);
            p.foot[f] = Vector3.Lerp(new Vector3(Vector3.Dot(off, p.stands.x), off.y, Vector3.Dot(off, p.stands.z)) / size, new Vector3(RaptorBody.Side(f) * 0.19f, 0f, 0.16f), a.lying);
            p.footTurn[f] = Mathf.DeltaAngle(turn * Mathf.Rad2Deg, Mathf.Atan2(way.x, way.y) * Mathf.Rad2Deg) * Mathf.Deg2Rad;
        }
        float walks = a.walking ? 1f : 0f, slope = (ground(a.at + a.heading * 0.5f) - ground(a.at - a.heading * 0.5f)) / 1f;
        p.sunk = 0.045f + a.low * 0.16f + a.rush * 0.07f + a.lying * RaptorBody.LiesDown + walks * (0.028f * taken - (gait.down < 0.4f ? 0.05f * (1f - taken) : 0f));
        p.pitch = -0.06f * a.low + 0.05f * a.rush + Mathf.Clamp(slope, -0.5f, 0.5f) * 0.5f + walks * 0.02f * Mathf.Sin(strideIn * Mathf.PI * 4f);
        p.roll = walks * 0.05f * Mathf.Sin(strideIn * Mathf.PI * 2f);
        p.aside = walks * 0.022f * Mathf.Sin(strideIn * Mathf.PI * 2f + 0.5f) * (1f - a.rush);
        p.stretched = Mathf.Max(a.low * 0.72f, a.rush * 0.86f) * (1f - a.lying);
        p.bob = walks * (1f - a.rush) * (1f - a.low * 0.7f) * 0.2f * Mathf.Sin(strideIn * Mathf.PI * 4f + 0.6f);
        float still = 1f - Mathf.Max(a.rush, a.lying), every = a.walking ? 1.9f : 1.35f;
        float yaw = Quick(own, world, every, 0.13f, 3), cock = Quick(own + 7, world, every, 0.12f, 4), nods = Quick(own + 11, world, every * 1.7f, 0.12f, 5);
        float look = yaw * (a.walking ? 0.55f : 1.15f) * still;
        p.headPitch = (-0.1f + 0.16f * nods) * still - 0.05f;
        p.headRoll = cock * 0.4f * still;
        if (a.looksAt.HasValue)
        {
            var to = a.looksAt.Value - (p.stands.at + Vector3.up * (1.6f - p.sunk));
            float toward = Mathf.DeltaAngle(turn * Mathf.Rad2Deg, Mathf.Atan2(to.x, to.z) * Mathf.Rad2Deg) * Mathf.Deg2Rad, eye = a.rush > 0.5f ? 0f : 0.62f * (yaw > 0f ? 1f : -1f);
            look = Mathf.Clamp(toward + eye * (1f - S(0.5f, 1f, a.low) * 0.6f), -2.2f, 2.2f);
            p.headPitch = Mathf.Clamp(Mathf.Atan2(to.y, new Vector2(to.x, to.z).magnitude), -0.7f, 0.7f) * 0.8f;
            p.headRoll = cock * 0.25f * still;
        }
        p.neckYaw = Mathf.Lerp(look * 0.55f, 1.9f, a.lying);
        p.headYaw = Mathf.Lerp(look * 0.45f, 0.7f, a.lying);
        p.breath = Mathf.Sin((float)(world * (a.rush > 0f ? 9.0 : 1.9) % (Mathf.PI * 2f)) + own);
        float blinks = (float)((world / 3.1 + own * 0.29) % 1.0) * 3.1f, clicking = a.sinceClick < 0.35f ? 1f - a.sinceClick / 0.35f : 0f;
        p.lids = Mathf.Max(blinks < 0.16f ? 1f : 0f, S(0.7f, 1f, a.lying) * (Seeded.Unit(own, (int)(world / 21.0), 8) < 0.8f ? 1f : 0.15f));
        p.jaw = Mathf.Max(clicking * Mathf.Abs(Mathf.Sin(a.sinceClick * 40f)), a.rush * 0.75f);
        p.bob += clicking * 0.12f;
        p.wings = Mathf.Max(a.wings, a.rush * (0.45f + 0.12f * Mathf.Sin(strideIn * Mathf.PI * 2f)));
        float tip = Quick(own + 17, world, 2.3f, 0.3f, 9);
        for (int k = 0; k < RaptorBody.TailBones; k++)
        {
            float t = k / (RaptorBody.TailBones - 1f);
            p.tailYaw[k] = walks * -0.05f * Mathf.Sin(strideIn * Mathf.PI * 2f - t * 1.2f) + tip * 0.06f * t * still + (a.trail != null && a.walking ? Bend(a, turnOver) * 0.14f : 0f) + a.lying * 0.1f;
            p.tailPitch[k] = (k == 0 ? 0.06f * a.low - 0.02f - p.pitch * 0.6f : 0.008f) + clicking * 0.03f * t - a.lying * 0.03f;
        }
        p.Pose();
    }

    static float Bend(in Now a, float turnOver)
    {
        Vector2 was = a.trail.Heading(Mathf.Max(0f, a.gone - 1.2f), turnOver), on = a.heading;
        return Mathf.Clamp(was.x * on.y - was.y * on.x, -1f, 1f);
    }
}

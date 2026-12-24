using UnityEngine;

// What a long-neck's body does with where it is and what it is about (K44): the weight of a step goes into the hip that takes it and comes out along the neck half a second later and along the tail after that; it breathes, slowly, and blinks; standing it steps round with one foot at a time; browsing it reaches, takes a bough in its mouth, pulls, lets go and chews; drinking it sets its forefeet apart; it kneels in front first and then lets its hips down. All of it is a plain sum of the world's clock and the animal's own number, so every machine sees the same bite.
public sealed class LongNeckActs
{
    public const float AnswerAfter = 0.5f, BiteEvery = 27f, ReachFor = 5f, PullFor = 3.4f, StepEvery = 3.4f, StepTakes = 1.1f, SplayAside = 1.75f, SplayDrop = 1.75f, Settled = 64f, Reaches = 1.9f;

    public readonly LongNeckPose pose;
    public readonly bool calf;
    public float grip, boughPull, boughTurn, sinceLet;

    public LongNeckActs(bool calf)
    {
        this.calf = calf;
        pose = new LongNeckPose(calf);
    }

    public delegate float GroundUnderfoot(Vector2 at);

    static float S(float from, float to, float x) => BeastPaint.S(from, to, x);

    static float Wave(double world, float every, float own) => Mathf.Sin((float)((world / every + own) % 1.0) * Mathf.PI * 2f);

    static float Answer(float since, float every, float dies) => since <= 0f ? 0f : Mathf.Exp(-since / dies) * Mathf.Sin(since * Mathf.PI * 2f / every);

    float Fallen(in LongNeckAt a, Gait gait, float pace, int foot, float later, float every, float dies)
    {
        if (a.doing != LongNeckDoing.Walking) return 0f;
        float sum = 0f, u = a.gone / gait.stride - gait.phase[foot], since = (u - Mathf.Floor(u)) * gait.stride;
        for (int k = 0; k < 3; k++, since += gait.stride)
            if (since <= a.gone) sum += Answer(since / pace - later, every, dies);
        return sum;
    }

    public void Act(in LongNeckAt a, double world, float pace, Gait gait, float turnOver, float own, float size, GroundUnderfoot ground, System.Func<double, Vector2> heading, Vector3? alarm = null)
    {
        var p = pose;
        p.size = size;
        float turn = Mathf.Atan2(a.heading.x, a.heading.y);
        var ahead = new Vector3(a.heading.x, 0f, a.heading.y);
        var right = new Vector3(ahead.z, 0f, -ahead.x);
        Vector2 aheadFlat = a.heading, rightFlat = new(aheadFlat.y, -aheadFlat.x);
        float fore = ground(a.at + aheadFlat * (4.4f * size)), hind = ground(a.at - aheadFlat * (4f * size)), here = (fore + hind) * 0.5f;
        p.stands = new BeastBones.Bone { at = new Vector3(a.at.x, here, a.at.y), x = right, y = Vector3.up, z = ahead };
        p.folded = a.lying;
        float walking = a.doing == LongNeckDoing.Walking ? S(0f, 3f, Mathf.Min(a.gone, a.trail.length - a.gone)) : 0f, drinks = S(LongNecks.NeckWalking, LongNecks.NeckDrinking, a.neck);
        Feet(a, world, pace, gait, turnOver, size, turn, here, ground, heading, drinks);
        float takesLeft = Took(0), takesRight = Took(1), foreLeft = Took(2), foreRight = Took(3);
        float shift = Wave(world, 11f, own) * (1f - walking) * (1f - a.lying);
        p.hipRoll = (takesLeft - takesRight) * 0.045f * walking + 0.02f * shift;
        p.chestRoll = (foreLeft - foreRight) * 0.038f * walking + 0.014f * shift;
        p.hipAside = (takesRight - takesLeft) * 0.13f * walking + 0.2f * shift;
        p.chestAside = (foreRight - foreLeft) * 0.12f * walking + 0.13f * shift;
        float kneel = S(0f, 0.6f, a.lying), sit = S(0.3f, 1f, a.lying), breathEvery = a.lying > 0.5f ? 9f : walking > 0.5f ? 5.5f : 7f;
        p.hipDrop = -(hind - here) / size + 0.12f + (takesLeft + takesRight) * 0.1f * walking + sit * LongNeckBody.LiesDown;
        p.chestDrop = -(fore - here) / size + 0.1f + (foreLeft + foreRight) * 0.085f * walking + kneel * (LongNeckBody.LiesDown + 0.55f) + drinks * SplayDrop;
        p.breath = Wave(world, breathEvery, own * 3.7f);
        double blinks = world / 6.7 + own * 13.0;
        float into = (float)(blinks - System.Math.Floor(blinks)) * 6.7f;
        p.lids = Mathf.Max(into < 0.5f ? Mathf.Sin(into / 0.5f * Mathf.PI) : 0f, 0.92f * S(0.7f, 1f, a.lying));
        Reach(a, world, pace, gait, own, walking, drinks, turn, heading, alarm);
        p.Pose();
        if (drinks > 0.6f && a.lying <= 0f) ToTheWater(Mathf.Clamp(ground(a.at + heading(world - a.since + DayRounds.TurnSeconds + 0.1) * (HerdWays.DrinkReach * size)), here - 3f * size, here + 2f * size), S(0.6f, 1f, drinks));
    }

    void ToTheWater(float water, float share)
    {
        for (int pass = 0; pass < 3; pass++)
        {
            var mouth = pose.Mouth;
            float over = mouth.y - water - 0.3f * pose.size, bend = Mathf.Clamp(-over * share / (LongNeckBody.NeckBone(calf) * LongNeckBody.NeckBones * 0.95f * pose.size), -0.35f, 0.35f);
            for (int k = 0; k < LongNeckBody.NeckBones; k++) pose.neckPitch[k] += bend * 1.1f;
            pose.Pose();
        }
    }

    float Took(int foot) => pose.load[foot];

    void Feet(in LongNeckAt a, double world, float pace, Gait gait, float turnOver, float size, float turn, float here, GroundUnderfoot ground, System.Func<double, Vector2> heading, float drinks)
    {
        var p = pose;
        for (int f = 0; f < 4; f++)
        {
            float side = f % 2 == 0 ? -1f : 1f, up = 0f;
            Vector2 at, way;
            p.heel[f] = 0f;
            if (a.doing == LongNeckDoing.Walking)
            {
                var foot = gait.At(f, a.gone, a.trail, turnOver);
                at = foot.at;
                way = foot.heading;
                float share = foot.sinceDown / gait.stride, down = gait.down;
                up = foot.up;
                p.load[f] = foot.down ? S(0f, 0.16f, share) * (1f - S(down * 0.78f, down, share)) : 0f;
                float ends = Mathf.Min(a.gone, a.trail.length - a.gone) / gait.stride;
                p.heel[f] = Mathf.Clamp01(ends) * (foot.down ? 0.6f * S(down * 0.66f, down, share) : 0.6f * (1f - S(down, down + (1f - down) * 0.6f, share)));
                if (foot.down) up = 0f;
            }
            else
            {
                way = Stepped(a, world, f, heading, out float lifted);
                var across = new Vector2(way.y, -way.x);
                at = a.at + across * (gait.hip[f].x) + way * gait.hip[f].y;
                up = lifted * 0.45f * size;
                p.load[f] = lifted > 0.02f ? 0f : 0.35f;
                if (f >= 2 && drinks > 0f)
                {
                    float out_ = S(f == 2 ? 0.05f : 0.4f, f == 2 ? 0.45f : 0.8f, drinks);
                    at += across * (side * SplayAside * size * out_) + way * (0.9f * size * out_);
                    up += Mathf.Sin(out_ * Mathf.PI) * 0.4f * size;
                }
                if (a.lying > 0f)
                {
                    float tucked = f < 2 ? S(0.25f, 0.95f, a.lying) : S(0f, 0.55f, a.lying);
                    at += across * (side * (f < 2 ? 1.05f : 0.55f) * size * tucked) + way * ((f < 2 ? 0.7f : -0.5f) * size * tucked);
                    p.heel[f] = 0.25f * tucked;
                }
            }
            float rest = Mathf.Clamp(ground(at), here - Reaches * size, here + Reaches * size);
            var world3 = new Vector3(at.x - a.at.x, rest + up - here, at.y - a.at.y);
            p.foot[f] = new Vector3(Vector3.Dot(world3, p.stands.x), world3.y - 0.05f * p.load[f] * size, Vector3.Dot(world3, p.stands.z)) / size;
            p.footTurn[f] = Mathf.DeltaAngle(turn * Mathf.Rad2Deg, Mathf.Atan2(way.x, way.y) * Mathf.Rad2Deg) * Mathf.Deg2Rad;
        }
    }

    Vector2 Stepped(in LongNeckAt a, double world, int foot, System.Func<double, Vector2> heading, out float lifted)
    {
        lifted = 0f;
        float after = a.since < Settled ? a.since : Mathf.Ceil((Mathf.Min(a.until, Settled) + Settled) / StepEvery) * StepEvery - Mathf.Min(a.until, Settled), left = Mathf.Min(a.until, 1e6f), early = foot * 0.31f % 1f * StepEvery;
        double from = world - after, till = world + left;
        float slot = (after - early) / StepEvery;
        int k = Mathf.FloorToInt(slot);
        Vector2 At(int step) => step < 0 ? heading(from) : heading(System.Math.Min(from + early + (step + 1) * StepEvery, till));
        var to = At(k);
        float into = (slot - k) * StepEvery;
        if (into >= StepTakes) return to;
        var was = At(k - 1);
        float t = Mathf.SmoothStep(0f, 1f, into / StepTakes);
        lifted = Mathf.Sin(into / StepTakes * Mathf.PI) * Mathf.Clamp01((to - was).magnitude * 6f);
        var way = Vector2.Lerp(was, to, t);
        return way.sqrMagnitude > 1e-6f ? way.normalized : to;
    }

    void Reach(in LongNeckAt a, double world, float pace, Gait gait, float own, float walking, float drinks, float turn, System.Func<double, Vector2> heading, Vector3? alarm)
    {
        var p = pose;
        grip = boughPull = 0f;
        float neck = a.neck, head = -0.12f, look = 0f, roll = 0f, jaw = 0f, jerk = 0f, browses = S(0.62f, 0.8f, a.neck) * (1f - walking);
        double bites = world / BiteEvery + own * 5.0;
        long bite = (long)System.Math.Floor(bites);
        float into = (float)(bites - bite) * BiteEvery;
        if (browses > 0f)
        {
            float To(long k) => (Seeded.Unit((int)(own * 9973f), unchecked((int)k), 3) - 0.5f) * 0.8f;
            float High(long k) => (Seeded.Unit((int)(own * 9973f), unchecked((int)k), 4) - 0.5f) * 0.12f;
            float reach = S(0f, ReachFor, into), pulls = into - ReachFor, let = ReachFor + PullFor, rests = S(let, let + 4f, into), low = rests * (1f - S(BiteEvery - 5f, BiteEvery - 0.1f, into));
            look = Mathf.Lerp(To(bite - 1) * 0.35f, To(bite), reach) - To(bite) * 0.65f * rests;
            neck += (High(bite) + 0.05f) * (reach - rests) - 0.1f * low;
            boughTurn = To(bite);
            if (pulls > -0.8f && pulls < PullFor)
            {
                grip = S(-0.8f, 0f, pulls);
                float hard = Mathf.Abs(Mathf.Sin(pulls * Mathf.PI / 1.13f));
                boughPull = S(0f, PullFor, pulls) * 0.75f + 0.25f * hard * S(0f, 0.6f, pulls);
                jerk = -0.05f * boughPull;
                head += 0.16f * grip - 0.22f * boughPull;
                roll = 0.14f * Mathf.Sin(pulls * 2.6f) * boughPull;
                jaw = pulls < 0f ? grip : 0.32f * (1f - S(0f, 0.4f, pulls)) + 0.18f;
            }
            else if (pulls < 0f) jaw = S(-1.6f, -0.6f, pulls);
            sinceLet = into - let < 0f ? into - let + BiteEvery : into - let;
            float chews = S(let + 0.4f, let + 1.6f, into) * (1f - S(BiteEvery - 5f, BiteEvery - 3.5f, into));
            jaw = Mathf.Max(jaw, chews * (0.22f + 0.22f * Mathf.Sin(into * 5.2f)));
            roll += chews * 0.03f * Mathf.Sin(into * 5.2f + 1.2f);
            head -= 0.1f * low;
            neck = Mathf.Lerp(a.neck, neck, browses);
            head = Mathf.Lerp(-0.12f, head, browses);
            look *= browses;
            roll *= browses;
            jaw *= browses;
            jerk *= browses;
            grip *= browses;
        }
        if (drinks > 0.6f)
        {
            float sip = (float)((world / 9.0 + own) % 1.0);
            head = Mathf.Lerp(head, -0.95f, S(0.6f, 0.95f, drinks));
            neck += 0.12f * S(0.72f, 0.84f, sip) * (1f - S(0.92f, 1f, sip)) * S(0.9f, 1f, drinks);
            jaw = 0.14f + 0.1f * Mathf.Sin((float)(world * 4.0 % (Mathf.PI * 2f)));
        }
        if (a.lying > 0f)
        {
            head = Mathf.Lerp(head, -0.05f, a.lying);
            neck = Mathf.Lerp(neck, own > 0.45f ? -0.34f : 0.18f, S(0.6f, 1f, a.lying));
        }
        float alert = 0f, toNoise = 0f;
        if (alarm.HasValue)
        {
            var to = alarm.Value - p.stands.at;
            alert = alarm.Value.y;
            toNoise = Mathf.Clamp(Mathf.DeltaAngle(turn * Mathf.Rad2Deg, Mathf.Atan2(to.x, to.z) * Mathf.Rad2Deg) * Mathf.Deg2Rad, -1.5f, 1.5f);
            look = Mathf.Lerp(look, toNoise * 0.75f, alert);
            neck = Mathf.Lerp(neck, 0.62f, alert);
            head = Mathf.Lerp(head, -0.3f, alert);
            jaw *= 1f - alert;
        }
        p.neck = neck;
        float bends = walking > 0f ? walking * Bend(world, 2.6, turn, heading) : 0f, trails = Bend(world, -2.4, turn, heading), foreEvery = walking * 0.019f, idle = 1f - 0.6f * a.lying;
        for (int k = 0; k < LongNeckBody.NeckBones; k++)
        {
            float t = k / (LongNeckBody.NeckBones - 1f), later = AnswerAfter + 0.55f * t;
            float nod = Fallen(a, gait, pace, 2, later, 1.7f, 0.8f) + Fallen(a, gait, pace, 3, later, 1.7f, 0.8f);
            float sways = Fallen(a, gait, pace, 2, later, 2.6f, 1.1f) - Fallen(a, gait, pace, 3, later, 2.6f, 1.1f);
            p.neckPitch[k] = -foreEvery * nod * (0.4f + t) * 2.2f + 0.012f * Wave(world - t * 1.6f, 9.3f, own) * idle + jerk * (1f - t) * 1.2f;
            p.neckYaw[k] = look / LongNeckBody.NeckBones * (0.5f + t) + bends * 0.07f * (1f - 0.5f * t) + walking * 0.006f * sways + 0.0045f * Wave(world - t * 2.3f, 13.7f, own * 2.3f) * idle;
        }
        float settles = Fallen(a, gait, pace, 2, AnswerAfter + 0.9f, 1.6f, 0.7f) + Fallen(a, gait, pace, 3, AnswerAfter + 0.9f, 1.6f, 0.7f);
        p.headPitch = head + 0.035f * walking * settles + 0.02f * Wave(world, 5.1f, own * 4f);
        p.headYaw = look * 0.25f;
        p.headRoll = roll;
        p.jaw = Mathf.Clamp01(jaw);
        for (int k = 0; k < LongNeckBody.TailBones; k++)
        {
            float t = k / (LongNeckBody.TailBones - 1f), later = 0.25f + 0.9f * t;
            float swing = Fallen(a, gait, pace, 0, later, 2.8f, 1.6f) - Fallen(a, gait, pace, 1, later, 2.8f, 1.6f), drops = Fallen(a, gait, pace, 0, later, 1.4f, 0.6f) + Fallen(a, gait, pace, 1, later, 1.4f, 0.6f);
            p.tailYaw[k] = walking * 0.028f * swing * (0.5f + t) + trails * 0.09f * (0.6f + 0.4f * t) + idle * (0.016f + 0.04f * t) * (Wave(world - t * 1.9f, 7.9f, own * 1.7f) + 0.5f * Wave(world - t * 1.1f, 4.3f, own * 3.1f));
            p.tailPitch[k] = -0.02f * walking * drops * (0.4f + t) + idle * 0.012f * Wave(world - t * 1.4f, 10.3f, own * 5f);
        }
        if (alert > 0f && calf) p.jaw = Mathf.Max(p.jaw, alert * 0.5f);
    }

    static float Bend(double world, double other, float turn, System.Func<double, Vector2> heading)
    {
        var way = heading(world + other);
        return Mathf.Clamp(Mathf.DeltaAngle(turn * Mathf.Rad2Deg, Mathf.Atan2(way.x, way.y) * Mathf.Rad2Deg) * Mathf.Deg2Rad, -1f, 1f);
    }
}

using UnityEngine;

// One pitch of the lift as a true machine (brief 312): a basket and a barrel on the two ends of one rope over a wheel at the head, both running on fixed ropes up the wall, a second rope from one's floor to the other's so that the rope's own weight is always even. Water let into the barrel at the head makes it the heavier end: it goes down and the basket comes up; emptied at the foot it is the lighter, and the basket goes down. Whoever rides holds the brake shut with both hands and lets it run by easing them; a wooden fan on the wheel keeps a pitch nobody brakes from running away. Metres, kilos, seconds; no chance anywhere.
public sealed class CloudPeakLift
{
    public const float Gravity = 9.81f;

    public float length = 780f, lean = 71f;
    public float basket = 150f, barrel = 70f, barrelHolds = 530f, rider = 78f;
    public float ropeKilosPerMetre = 0.75f, wheel = 260f, rollers = 0.012f, axle = 0.018f;
    public float brakeOneHand = 1500f, brakeTwoHands = 4200f, fanDrag = 26f, ropeBreaksAt = 62000f;
    public int seats = 4;
    public float easyPace = 2.4f, bumpsFrom = 2.6f, stovesFrom = 4.5f;

    public float climbed, pace, water;
    public int riders;

    public enum End
    {
        Running,
        Stands,
        Lands,
        Bumps,
        StovesTheBarrel,
    }

    public float Steep => Mathf.Sin(lean * Mathf.Deg2Rad);

    float Rope => 2f * length * ropeKilosPerMetre;

    public float BasketSide => basket + riders * rider;

    public float BarrelSide => barrel + water;

    public float Moved => BasketSide + BarrelSide + Rope + wheel;

    public float Pull => (BarrelSide - BasketSide) * Gravity * Steep;

    public float Rubs
    {
        get
        {
            float pressed = (BasketSide + BarrelSide + Rope) * Gravity * Mathf.Cos(lean * Mathf.Deg2Rad), hung = (BasketSide + BarrelSide + Rope) * Gravity * Steep;
            return pressed * rollers + hung * axle;
        }
    }

    public float WaterFor(int people, float spare = 1.35f)
    {
        float kept = water;
        int were = riders;
        riders = people;
        water = 0f;
        for (int k = 0; k < 6; k++) water = Mathf.Max(0f, BasketSide - barrel + Rubs * spare / (Gravity * Steep));
        float asked = water;
        water = kept;
        riders = were;
        return asked;
    }

    public int MostUp
    {
        get
        {
            int most = seats;
            while (most > 0 && WaterFor(most) > barrelHolds) most--;
            return most;
        }
    }

    public float RopeTension => (Mathf.Max(BasketSide, BarrelSide) + length * ropeKilosPerMetre) * Gravity * Steep;

    public float RopeSafety => ropeBreaksAt / RopeTension;

    public float RunsAwayAt(float pull) => Mathf.Sqrt(Mathf.Max(0f, Mathf.Abs(pull) - Rubs) / fanDrag);

    public float FreePace => RunsAwayAt(Pull);

    public float BrakeOf(int hands) => hands >= 2 ? brakeTwoHands : hands == 1 ? brakeOneHand : 0f;

    public bool HeldBy(int hands) => Mathf.Abs(Pull) <= BrakeOf(hands) + Rubs;

    public End Step(float gripped, int hands, float seconds)
    {
        float hold = Mathf.Clamp01(gripped) * BrakeOf(hands) + Rubs, before = pace;
        if (Mathf.Abs(pace) < 1e-3f && Mathf.Abs(Pull) <= hold)
        {
            pace = 0f;
            return End.Stands;
        }
        float way = Mathf.Abs(pace) > 1e-3f ? Mathf.Sign(pace) : Mathf.Sign(Pull);
        pace += (Pull - way * hold - fanDrag * pace * Mathf.Abs(pace)) / Moved * seconds;
        if (before != 0f && Mathf.Sign(pace) != Mathf.Sign(before)) pace = 0f;
        climbed += pace * seconds;
        if (climbed > 0f && climbed < length) return End.Running;
        climbed = Mathf.Clamp(climbed, 0f, length);
        float struck = Mathf.Abs(pace);
        pace = 0f;
        return struck >= stovesFrom ? End.StovesTheBarrel : struck >= bumpsFrom ? End.Bumps : End.Lands;
    }

    public float GripFor(float wanted, float stopWithin)
    {
        float left = Pull > 0f ? length - climbed : climbed, asked = Mathf.Min(wanted, Mathf.Sqrt(2f * stopWithin * Mathf.Max(left, 0.05f)) + 0.2f);
        float over = Mathf.Abs(pace) - asked, even = (Mathf.Abs(Pull) - Rubs - fanDrag * pace * pace) / brakeTwoHands;
        return Mathf.Clamp01(even + over * 0.8f);
    }

    public (float seconds, float fastest, End end) Ride(bool up, int people, bool braked, float loosenedAt = float.MaxValue, float step = 0.05f)
    {
        riders = people;
        water = up ? Mathf.Min(WaterFor(people), barrelHolds) : 0f;
        climbed = up ? 0f : length;
        pace = 0f;
        float fastest = 0f;
        for (float t = 0f; t < 3600f; t += step)
        {
            bool held = braked && t < loosenedAt;
            var end = Step(held ? GripFor(easyPace, 0.25f) : 0f, held ? 2 : 0, step);
            fastest = Mathf.Max(fastest, Mathf.Abs(pace));
            if (end == End.Stands && !held) return (t, fastest, end);
            if (end != End.Running && end != End.Stands) return (t, fastest, end);
        }
        return (3600f, fastest, End.Stands);
    }
}

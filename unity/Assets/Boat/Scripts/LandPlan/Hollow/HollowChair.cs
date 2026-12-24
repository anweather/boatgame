// The chair in the hollow's Light: an old one who gets up slowly and takes the arm one gives, a chair carried in two hands and set down where the sun's spot will be, how long the Light stays on them and what they make of it, the last seat at the wall where the Light goes out and which they give away, how a crowd makes way for a chair, and two who carry it with the old one in it and must go in step. Numbers in, numbers out: no clock, no ground, no luck.
using UnityEngine;

public enum ChairOld { Sits, Rises, Stands, Goes, Lowers, Shows }

public enum ChairHand { Nothing, Arm, Chair, Down, Seat }

public enum ChairMood { Dark, Coming, Basks, Gone, Laughs, Still, Rests }

public sealed class HollowChair
{
    public const float Before = 120f, Lasts = 190f, After = 120f, From = -20f, To = 20f, EarlyFrom = -45f, LateTo = 45f;
    public const float RiseTakes = 2.4f, LowerTakes = 1.7f, OldPace = 1.05f, CarryPace = 1.05f, Sleeve = 2.1f, SideOff = 0.84f, SideOn = 0.62f, Again = 1.5f, Comes = 9f, Tether = 2.6f, Tires = 14f, ArmLong = 2.5f, Cone = 0.72f;
    public const float HoldsAhead = 0.55f, SetsAhead = 0.95f, Shuffle = 1.25f, Enough = 1.05f, ShuffleTakes = 1.2f, HeadHigh = 1.12f, Warms = 0.9f, Cools = 0.55f, Laughing = 5f, Notices = 1.6f;
    public const float SeatX = 26f, SeatZ = 22.1f, SeatFaces = 3.665f, SeatNear = 3.4f, GivesNear = 6.4f, WallBehind = 0.62f, WallHigh = 4.6f, GivesFrom = 12.4f, WantsFrom = 11.2f, Anywhere = 16.2f, Impatient = 2.6f, GoesAhead = 2.3f;
    public const float ClosesFrom = 15.6f, ClosesTo = 17.8f, ClimbsFrom = 17.2f, ClimbsTo = 19.95f, SlitHalf = 0.62f, NearHead = 1.1f;
    public const float Floor = 3f, NoonX = 8f;

    public float x, z, yaw, oldX, oldZ, oldYaw, since, warm, basked, dark, idle, turned;
    public ChairOld old;
    public ChairMood mood;
    public bool carried, borne, holds, moved, seated, atWall, given, first, over;
    public int times, late;
    bool wasWarm, counted, judged;

    public HollowChair(float x, float z, float yaw)
    {
        this.x = oldX = x;
        this.z = oldZ = z;
        this.yaw = oldYaw = yaw;
        old = ChairOld.Sits;
        mood = ChairMood.Dark;
        first = true;
        since = LowerTakes + 9f;
        turned = ShuffleTakes;
    }

    public static float Minutes(float seconds)
    {
        if (seconds < Before) return EarlyFrom + (From - EarlyFrom) * Mathf.Max(0f, seconds) / Before;
        if (seconds < Before + Lasts) return From + (To - From) * (seconds - Before) / Lasts;
        return Mathf.Min(LateTo, To + (LateTo - To) * (seconds - Before - Lasts) / After);
    }

    public static float Closed(float minutes) => Soft((minutes - ClosesFrom) / (ClosesTo - ClosesFrom));

    public static float Climbed(float minutes) => Mathf.Lerp(-2.2f, WallHigh + 0.5f, Mathf.Clamp01((minutes - ClimbsFrom) / (ClimbsTo - ClimbsFrom)));

    public static Vector4 Slit(float minutes)
    {
        if (minutes <= ClosesFrom) return new Vector4(0f, 20f, -20f, 20f);
        float wallX = SeatX - Mathf.Sin(SeatFaces) * WallBehind, wallZ = SeatZ - Mathf.Cos(SeatFaces) * WallBehind, shut = Closed(minutes);
        Vector2 foot = Off(wallX, Floor, wallZ, minutes), head = Off(wallX, Floor + 1f, wallZ, minutes);
        float up = head.y - foot.y, low = foot.y + up * Climbed(minutes), high = foot.y + up * (WallHigh + 0.4f);
        return new Vector4(foot.x, Mathf.Lerp(12f, SlitHalf, shut), minutes < ClimbsFrom ? Mathf.Lerp(-8f, low, shut) : low, Mathf.Lerp(8f, high, shut));
    }

    static Vector2 Off(float px, float py, float pz, float minutes)
    {
        var s = HollowSun.Toward(minutes);
        float along = (HollowSun.MouthHigh - py) / s.y;
        return new Vector2(px + s.x * along - HollowSun.Mouth.x, pz + s.z * along - HollowSun.Mouth.z);
    }

    public static float Open(float minutes) => minutes < 0f ? HollowSun.Open(minutes) : minutes < ClimbsTo ? 1f : 0f;

    public static float Lit(float px, float py, float pz, float minutes)
    {
        float open = Open(minutes);
        if (open <= 0f) return 0f;
        var q = Off(px, py, pz, minutes);
        var slit = Slit(minutes);
        bool passes = Mathf.Abs(q.x - slit.x) < slit.y && q.y > slit.z && q.y < slit.w;
        return passes ? open * Mathf.Clamp01((HollowSun.MouthRadius + 0.25f - q.magnitude) / 0.5f) : 0f;
    }

    public static bool WillBeLit(float px, float py, float pz, float minutes)
    {
        for (float m = Mathf.Max(From + 1f, minutes); m < To; m += 0.5f)
            if (Lit(px, py, pz, m) > 0.5f) return true;
        return false;
    }

    public static float Soft(float u)
    {
        u = Mathf.Clamp01(u);
        return u * u * (3f - 2f * u);
    }

    public static float Turn(float from, float to)
    {
        float d = to - from;
        while (d > Mathf.PI) d -= 2f * Mathf.PI;
        while (d < -Mathf.PI) d += 2f * Mathf.PI;
        return d;
    }

    static float Apart(float ax, float az, float bx, float bz) => Mathf.Sqrt((ax - bx) * (ax - bx) + (az - bz) * (az - bz));

    public static float SunYaw(float minutes)
    {
        var s = HollowSun.Toward(minutes);
        return Mathf.Atan2(s.x, s.z);
    }

    public float Facing(float minutes) => Mathf.Clamp01((2.1f - Mathf.Abs(Turn(yaw, SunYaw(minutes)))) / 0.6f);

    public float Light(float minutes) => old == ChairOld.Sits && !carried ? Lit(oldX, Floor + HeadHigh, oldZ, minutes) : 0f;

    public ChairHand Would(float youX, float youZ, float lookYaw)
    {
        if (seated) return ChairHand.Nothing;
        if (carried) return ChairHand.Down;
        float arm = old == ChairOld.Shows ? ArmLong * 1.4f : ArmLong;
        bool toChair = Within(youX, youZ, lookYaw, x, z, arm), toOld = Within(youX, youZ, lookYaw, oldX, oldZ, arm);
        if (old == ChairOld.Shows && over) return toOld ? ChairHand.Arm : ChairHand.Nothing;
        if (old == ChairOld.Shows) return toChair || toOld ? ChairHand.Seat : ChairHand.Nothing;
        if (old == ChairOld.Sits) return toOld ? ChairHand.Arm : ChairHand.Nothing;
        if (old == ChairOld.Rises || old == ChairOld.Lowers) return ChairHand.Nothing;
        if (toChair) return ChairHand.Chair;
        return toOld && !holds ? ChairHand.Arm : ChairHand.Nothing;
    }

    static bool Within(float youX, float youZ, float lookYaw, float px, float pz, float arm)
    {
        float far = Apart(youX, youZ, px, pz);
        return far < arm && (far < 0.5f || (Mathf.Sin(lookYaw) * (px - youX) + Mathf.Cos(lookYaw) * (pz - youZ)) / far > Cone);
    }

    public ChairHand Takes(float youX, float youZ, float lookYaw)
    {
        var hand = Would(youX, youZ, lookYaw);
        if (hand == ChairHand.Arm)
        {
            idle = 0f;
            if (old == ChairOld.Sits) Does(ChairOld.Rises);
            else if (old == ChairOld.Shows) Does(ChairOld.Stands);
            if (old == ChairOld.Stands) holds = true;
            moved = false;
        }
        else if (hand == ChairHand.Chair)
        {
            carried = true;
            atWall = false;
            if (old == ChairOld.Goes) Does(ChairOld.Stands);
        }
        else if (hand == ChairHand.Down) Down(youX + Mathf.Sin(lookYaw) * SetsAhead, youZ + Mathf.Cos(lookYaw) * SetsAhead, lookYaw + Mathf.PI);
        else if (hand == ChairHand.Seat) seated = given = true;
        return hand;
    }

    public void Down(float toX, float toZ, float faces)
    {
        carried = false;
        moved = true;
        holds = false;
        idle = 0f;
        atWall = Apart(toX, toZ, SeatX, SeatZ) < SeatNear;
        x = atWall ? SeatX : toX;
        z = atWall ? SeatZ : toZ;
        yaw = atWall ? SeatFaces : faces;
    }

    public void Borne(float toX, float toZ, float faces)
    {
        borne = true;
        atWall = first = judged = counted = wasWarm = false;
        basked = dark = 0f;
        x = oldX = toX;
        z = oldZ = toZ;
        yaw = oldYaw = faces;
    }

    public void LetDown()
    {
        borne = false;
        Down(x, z, yaw);
        moved = false;
        turned = since = 0f;
        mood = ChairMood.Coming;
    }

    public bool Wants(float minutes) => minutes > WantsFrom && minutes < ClosesTo && !atWall && !Gives(minutes);

    public bool Gives(float minutes) => minutes > GivesFrom && minutes < To && (atWall || (minutes > Anywhere && Apart(x, z, SeatX, SeatZ) < GivesNear));

    public void StandsUp() => seated = false;

    void Does(ChairOld next)
    {
        old = next;
        since = 0f;
    }

    bool Walks(float dt, float toX, float toZ, float near)
    {
        float far = Apart(oldX, oldZ, toX, toZ);
        if (far <= near) return true;
        float go = Mathf.Min(far - near, OldPace * dt);
        oldX += (toX - oldX) / far * go;
        oldZ += (toZ - oldZ) / far * go;
        oldYaw += Turn(oldYaw, Mathf.Atan2(toX - oldX, toZ - oldZ)) * Mathf.Min(1f, dt * 5f);
        return far - go <= near + 1e-3f;
    }

    public void Step(float dt, float youX, float youZ, float youYaw, float minutes)
    {
        since += dt;
        over = minutes >= To;
        if (carried)
        {
            x = youX + Mathf.Sin(youYaw) * HoldsAhead;
            z = youZ + Mathf.Cos(youYaw) * HoldsAhead;
            yaw = youYaw + Mathf.PI;
        }
        if (old == ChairOld.Sits) Sits(dt, minutes);
        else if (old == ChairOld.Rises) Rises(youX, youZ, minutes);
        else if (old == ChairOld.Stands) Stands(dt, youX, youZ, youYaw, minutes);
        else if (old == ChairOld.Goes) Goes(dt, minutes);
        else if (old == ChairOld.Lowers) Lowers();
        else Shows(dt, youX, youZ);
        if (old != ChairOld.Sits) warm = Mathf.Max(0f, warm - dt * Cools);
    }

    void Rises(float youX, float youZ, float minutes)
    {
        float u = Soft(since / RiseTakes);
        oldX = x + Mathf.Sin(yaw) * 0.5f * u;
        oldZ = z + Mathf.Cos(yaw) * 0.5f * u;
        oldYaw = yaw;
        if (since < RiseTakes) return;
        holds = !Wants(minutes) && Apart(youX, youZ, oldX, oldZ) < Sleeve;
        Does(ChairOld.Stands);
    }

    void Stands(float dt, float youX, float youZ, float youYaw, float minutes)
    {
        float far = Apart(youX, youZ, oldX, oldZ);
        if (!carried && (moved || Gives(minutes)) && Apart(x, z, oldX, oldZ) < Comes)
        {
            Does(ChairOld.Goes);
            return;
        }
        if (holds && far > Sleeve) holds = false;
        else if (!holds && far < Again && (carried || !Wants(minutes))) holds = true;
        bool tied = !carried && Apart(youX, youZ, x, z) > Tether;
        idle = holds && !tied ? 0f : idle + dt;
        if (holds && !tied)
        {
            float sideX = youX + Mathf.Cos(youYaw) * SideOff + Mathf.Sin(youYaw) * SideOn, sideZ = youZ - Mathf.Sin(youYaw) * SideOff + Mathf.Cos(youYaw) * SideOn;
            if (Walks(dt, sideX, sideZ, 0.22f)) oldYaw += Turn(oldYaw, youYaw) * Mathf.Min(1f, dt * 4f);
        }
        else if (!holds && !carried && Wants(minutes))
        {
            float off = Mathf.Max(0.5f, Apart(x, z, SeatX, SeatZ)), ahead = off < GivesNear ? off - 1f : GoesAhead;
            idle = 0f;
            if (Walks(dt, x + (SeatX - x) / off * ahead, z + (SeatZ - z) / off * ahead, 0.1f)) oldYaw += Turn(oldYaw, Mathf.Atan2(youX - oldX, youZ - oldZ)) * Mathf.Min(1f, dt * 4f);
        }
        else oldYaw += Turn(oldYaw, Mathf.Atan2((tied ? x : youX) - oldX, (tied ? z : youZ) - oldZ)) * Mathf.Min(1f, dt * 3f);
        if (!carried && idle > Tires) moved = true;
    }

    void Goes(float dt, float minutes)
    {
        if (carried)
        {
            Does(ChairOld.Stands);
            return;
        }
        if (Gives(minutes))
        {
            if (Walks(dt, x - Mathf.Cos(yaw) * 1.2f + Mathf.Sin(yaw) * 0.15f, z + Mathf.Sin(yaw) * 1.2f + Mathf.Cos(yaw) * 0.15f, 0.05f)) Does(ChairOld.Shows);
            return;
        }
        float s = Mathf.Sin(yaw), c = Mathf.Cos(yaw), dx = oldX - x, dz = oldZ - z, ahead = dx * s + dz * c, aside = dx * c - dz * s;
        if (ahead < 0.3f && Mathf.Abs(aside) < 0.6f) Walks(dt, x + c * 0.8f * (aside < 0f ? -1f : 1f) + s * Mathf.Min(0f, ahead), z - s * 0.8f * (aside < 0f ? -1f : 1f) + c * Mathf.Min(0f, ahead), 0.02f);
        else if (ahead < 0.3f) Walks(dt, x + c * 0.7f * (aside < 0f ? -1f : 1f) + s * 0.55f, z - s * 0.7f * (aside < 0f ? -1f : 1f) + c * 0.55f, 0.05f);
        else if (Walks(dt, x + s * 0.5f, z + c * 0.5f, 0.1f)) Does(ChairOld.Lowers);
    }

    void Lowers()
    {
        float u = Soft(since / LowerTakes);
        oldYaw += Turn(oldYaw, yaw) * Mathf.Min(1f, u + 0.08f);
        oldX = x + Mathf.Sin(yaw) * 0.5f * (1f - u);
        oldZ = z + Mathf.Cos(yaw) * 0.5f * (1f - u);
        if (since < LowerTakes) return;
        Does(ChairOld.Sits);
        first = moved = wasWarm = counted = judged = false;
        turned = basked = dark = 0f;
        mood = ChairMood.Coming;
    }

    void Shows(float dt, float youX, float youZ)
    {
        float toYou = Mathf.Atan2(youX - oldX, youZ - oldZ);
        oldYaw += Turn(oldYaw, seated ? yaw + Turn(yaw, toYou) * 0.55f : toYou) * Mathf.Min(1f, dt * 3f);
    }

    void Sits(float dt, float minutes)
    {
        oldX = x;
        oldZ = z;
        oldYaw = yaw;
        if (borne)
        {
            mood = ChairMood.Coming;
            warm = Mathf.Clamp01(warm + (Light(minutes) > 0.5f ? dt * Warms : -dt * Cools));
            return;
        }
        if (Gives(minutes - 0.5f))
        {
            Does(ChairOld.Goes);
            return;
        }
        if (turned < ShuffleTakes)
        {
            float off = Turn(yaw, SunYaw(minutes)), most = Shuffle * dt / ShuffleTakes;
            if (since > 0.4f)
            {
                turned += dt;
                if (Mathf.Abs(off) > Enough && WillBeLit(x, Floor + HeadHigh, z, minutes)) yaw += Mathf.Clamp(off, -most, most);
            }
        }
        bool wants = Wants(minutes);
        float light = Light(minutes), feels = wants ? 0f : light * Facing(minutes);
        warm = Mathf.Clamp01(warm + (feels > 0.5f ? dt * Warms : -dt * Cools));
        if (feels > 0.5f)
        {
            basked += dt;
            dark = 0f;
            wasWarm = true;
            mood = ChairMood.Basks;
            if (!counted && basked > 3f)
            {
                counted = true;
                times++;
            }
            return;
        }
        dark += dt;
        if (wants && !first && dark > Impatient)
        {
            moved = false;
            idle = 0f;
            Does(ChairOld.Rises);
            return;
        }
        if (first) mood = ChairMood.Dark;
        else if (wants) mood = dark < 0.4f ? mood : ChairMood.Gone;
        else if (wasWarm) mood = dark < Notices ? ChairMood.Basks : ChairMood.Gone;
        else if (turned < ShuffleTakes || (WillBeLit(x, Floor + HeadHigh, z, minutes) && Facing(minutes) > 0.5f)) mood = ChairMood.Coming;
        else if (minutes < To)
        {
            if (!judged) mood = late++ == 0 ? ChairMood.Laughs : ChairMood.Still;
            judged = true;
            if (mood == ChairMood.Laughs && dark > Laughing) mood = ChairMood.Gone;
        }
        else mood = ChairMood.Rests;
    }

    public static Vector2 Aside(float px, float pz, float chairX, float chairZ, float wayX, float wayZ, float ahead, float beside)
    {
        float dx = px - chairX, dz = pz - chairZ, on = dx * wayX + dz * wayZ, off = dx * wayZ - dz * wayX;
        if (on < -0.7f || on > ahead || Mathf.Abs(off) >= beside) return Vector2.zero;
        float by = (off < 0f ? -1f : 1f) * (beside - Mathf.Abs(off)) * Mathf.Clamp01((ahead - on) / 0.8f);
        return new Vector2(wayZ * by, -wayX * by);
    }
}

public sealed class ChairForTwo
{
    public const float Pace = 1.35f, Steps = 1.8f, Pulls = 1.1f, OutOfStep = 1.1f, Calms = 0.55f, Rests = 0.22f, Late = 0.4f, Mends = 7f;

    public float sway, mine, theirs, goX, goZ;
    float still, stillToo;

    public float Off()
    {
        float d = mine - theirs;
        d -= Mathf.Floor(d);
        return Mathf.Min(d, 1f - d) * 2f;
    }

    public void AllowsForTheLine(float dt)
    {
        float gap = mine - theirs;
        if (mine > 0f && theirs > 0f && Mathf.Abs(gap) < Late * Steps) theirs += gap * Mathf.Min(1f, dt * Mends);
    }

    public bool Step(float dt, float ax, float az, float bx, float bz)
    {
        float a = Mathf.Min(1f, Mathf.Sqrt(ax * ax + az * az)), b = Mathf.Min(1f, Mathf.Sqrt(bx * bx + bz * bz)), pull = Mathf.Sqrt((ax - bx) * (ax - bx) + (az - bz) * (az - bz));
        still = a > 0.1f ? 0f : still + dt;
        stillToo = b > 0.1f ? 0f : stillToo + dt;
        mine = still > Rests ? 0f : mine + a * Steps * dt;
        theirs = stillToo > Rests ? 0f : theirs + b * Steps * dt;
        goX = (ax + bx) * 0.5f * Pace;
        goZ = (az + bz) * 0.5f * Pace;
        sway = Mathf.Clamp01(sway + dt * (pull * Pulls + (a > 0.1f && b > 0.1f ? Off() * OutOfStep : 0f) - Calms));
        return sway >= 1f;
    }
}

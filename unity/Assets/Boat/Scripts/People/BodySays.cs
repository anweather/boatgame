using UnityEngine;

// What a body says by itself of what happens to it, with no button (D7): a row for each thing the game already knows of a sailor, with the look it brings, the look that follows, the move, where the eyes go, how strong, how long, and what gives way to what. The strongest wins; the next shows at half, on the face alone. Every wait and length is picked from the person's own seed, so each machine sees the same and two people never start as one; nothing is sent.
public enum BodyTell
{
    GreatWave, CloseScrape, FishOn, Hauling, Gust, MateInWater, LandInSight, Cheering, Cold, OutOfBreath, Proud, Given, Asleep, PointedAt, SomeoneSpeaks, SunInEyes, ByFire, Late,
}

public enum HandsNeeded { None, One, Both }

public readonly struct BodyRow
{
    public readonly BodyTell tell;
    public readonly int rank;
    public readonly FaceShape look, then;
    public readonly float strong, thenAfter, moveShare, least, most, moveFor;
    public readonly string move;
    public readonly HandsNeeded hands;
    public readonly bool seated;

    public BodyRow(BodyTell tell, int rank, FaceShape look, float strong, float least, float most, string move = null, float moveShare = 1f, float moveFor = float.PositiveInfinity, HandsNeeded hands = HandsNeeded.None, bool seated = false, FaceShape then = FaceShape.Smile, float thenAfter = float.PositiveInfinity)
    {
        this.tell = tell;
        this.rank = rank;
        this.look = look;
        this.strong = strong;
        this.least = least;
        this.most = most;
        this.move = move;
        this.moveShare = moveShare;
        this.moveFor = moveFor;
        this.hands = hands;
        this.seated = seated;
        this.then = then;
        this.thenAfter = thenAfter;
    }
}

public sealed class BodyKnown
{
    readonly float[] strong = new float[BodySays.Tells];
    readonly Vector3?[] at = new Vector3?[BodySays.Tells];

    public bool leftFree = true, rightFree = true, seated;

    public void Is(BodyTell tell, float how, Vector3? where = null)
    {
        strong[(int)tell] = Mathf.Clamp01(how);
        at[(int)tell] = where;
    }

    public float this[BodyTell tell] => strong[(int)tell];

    public Vector3? Where(BodyTell tell) => at[(int)tell];

    public void Clear()
    {
        System.Array.Clear(strong, 0, strong.Length);
        System.Array.Clear(at, 0, at.Length);
        leftFree = rightFree = true;
        seated = false;
    }

    public static float Wave(float secondsAway) => secondsAway > 3f || secondsAway < -1.5f ? 0f : 1f;

    public static float Tilted(float degrees) => Mathf.InverseLerp(12f, 25f, degrees);

    public static float Chill(float airDegrees, float wet) => Mathf.Clamp01(Mathf.InverseLerp(9f, -2f, airDegrees) + 0.6f * wet * Mathf.InverseLerp(20f, 8f, airDegrees));

    public static float Spent(float spent, float pace, bool swims, float dt) => Mathf.Clamp01(spent + dt * (swims ? 1f / 60f : pace > 3.5f ? 1f / 25f : -1f / 12f));

    public static float Winded(float spent, float pace) => pace > 0.5f ? 0.6f * Mathf.InverseLerp(0.5f, 1f, spent) : Mathf.InverseLerp(0.35f, 0.8f, spent);

    public static float Heard(float metres, float loud) => loud > 0.05f ? Mathf.InverseLerp(14f, 10f, metres) : 0f;
}

public sealed class BodySays
{
    public const int Tells = 18;
    public const float HalfShare = 0.5f, Reacts = 0.35f, Shows = 0.05f, TremblesAt = 47f, Trembles = 0.02f;

    public static readonly BodyRow[] Table =
    {
        new(BodyTell.GreatWave, 100, FaceShape.Afraid, 0.8f, 0.6f, 1.2f, "Brace", then: FaceShape.Effort, thenAfter: 2.2f),
        new(BodyTell.CloseScrape, 95, FaceShape.Afraid, 0.7f, 2.5f, 3.5f, then: FaceShape.Laugh, thenAfter: 1.2f),
        new(BodyTell.FishOn, 90, FaceShape.Surprise, 0.8f, 0.6f, 1f, "FishOn", then: FaceShape.Effort, thenAfter: 0.9f),
        new(BodyTell.Hauling, 85, FaceShape.Effort, 1f, 0f, 0.1f, "Haul", 0.6f),
        new(BodyTell.Gust, 80, FaceShape.Surprise, 0.7f, 0.4f, 0.9f, "Brace", 0.33f, then: FaceShape.Effort, thenAfter: 0.7f),
        new(BodyTell.MateInWater, 75, FaceShape.Worry, 0.8f, 1.5f, 2.5f),
        new(BodyTell.LandInSight, 70, FaceShape.Surprise, 0.8f, 5f, 7f, then: FaceShape.Smile, thenAfter: 1.4f),
        new(BodyTell.Cheering, 65, FaceShape.Laugh, 1f, 0.8f, 1.6f),
        new(BodyTell.Cold, 60, FaceShape.Cold, 0.9f, 2f, 4f, "Shiver", hands: HandsNeeded.Both),
        new(BodyTell.OutOfBreath, 55, FaceShape.Tired, 0.8f, 1f, 2f, "Winded", moveFor: 4.8f, hands: HandsNeeded.Both),
        new(BodyTell.Proud, 50, FaceShape.Proud, 0.9f, 4f, 6f),
        new(BodyTell.Given, 45, FaceShape.Smile, 0.8f, 1.5f, 2.5f),
        new(BodyTell.Asleep, 40, FaceShape.Tired, 1f, 0.5f, 1.5f, "Doze", hands: HandsNeeded.Both, seated: true),
        new(BodyTell.PointedAt, 35, FaceShape.BrowUp, 0.7f, 1.5f, 3f),
        new(BodyTell.SomeoneSpeaks, 30, FaceShape.Listening, 0.33f, 2f, 4f),
        new(BodyTell.SunInEyes, 20, FaceShape.Squint, 0.8f, 0.5f, 1f, "ShieldEyes", hands: HandsNeeded.One),
        new(BodyTell.ByFire, 15, FaceShape.Smile, 0.2f, 2f, 4f, "SitByFire", hands: HandsNeeded.Both, seated: true),
        new(BodyTell.Late, 10, FaceShape.Tired, 0.6f, 3f, 6f),
    };

    readonly PersonPicks picks;
    readonly float[] waited = new float[Tells], wait = new float[Tells], lasts = new float[Tells], since = new float[Tells], level = new float[Tells];
    readonly Vector3?[] kept = new Vector3?[Tells];
    float trembled;

    public BodyTell? First { get; private set; }
    public BodyTell? Second { get; private set; }
    public string Move { get; private set; }
    public float MoveShare { get; private set; }
    public Vector3? Gaze { get; private set; }
    public float Tremble { get; private set; }

    public BodySays(int seed)
    {
        picks = new PersonPicks(seed, 11);
        for (int i = 0; i < Tells; i++) Again(i);
    }

    void Again(int i)
    {
        wait[i] = picks.Unit() * Reacts;
        lasts[i] = picks.Between(Table[i].least, Table[i].most);
        since[i] = 0f;
        waited[i] = 0f;
    }

    static bool Allowed(in BodyRow row, BodyKnown known) => row.seated == known.seated && row.hands switch
    {
        HandsNeeded.Both => known.leftFree && known.rightFree,
        HandsNeeded.One => known.rightFree,
        _ => true,
    };

    public void Step(BodyKnown known, float dt, PersonFeelings face)
    {
        First = Second = null;
        Move = null;
        MoveShare = 0f;
        Gaze = null;
        for (int i = 0; i < Tells; i++)
        {
            float now = known[(BodyTell)i];
            if (now > Shows)
            {
                waited[i] += dt;
                kept[i] = known.Where((BodyTell)i) ?? kept[i];
                if (waited[i] >= wait[i]) level[i] = now;
            }
            else if (level[i] <= 0f) waited[i] = 0f;
            else if ((lasts[i] -= dt) <= 0f)
            {
                level[i] = 0f;
                kept[i] = null;
                Again(i);
            }
            if (level[i] <= Shows) continue;
            since[i] += dt;
            if (First == null) First = (BodyTell)i;
            else if (Second == null) Second = (BodyTell)i;
            Gaze ??= kept[i];
            var row = Table[i];
            if (Move == null && row.move != null && since[i] < row.moveFor && Allowed(row, known)) (Move, MoveShare) = (row.move, row.moveShare * level[i]);
        }
        if (First is { } first) Show(first, 1f, face);
        if (Second is { } second) Show(second, HalfShare, face);
        trembled += dt;
        Tremble = level[(int)BodyTell.Cold] * Trembles * Mathf.Sin(TremblesAt * trembled);
    }

    void Show(BodyTell tell, float share, PersonFeelings face)
    {
        var row = Table[(int)tell];
        float how = row.strong * level[(int)tell] * share, over = Mathf.Clamp01((since[(int)tell] - row.thenAfter) / 0.6f);
        face.Feel(row.look, how * (1f - over));
        if (over > 0f) face.Feel(row.then, how * over);
    }
}

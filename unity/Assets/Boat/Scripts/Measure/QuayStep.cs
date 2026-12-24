using System.Collections;
using System.Globalization;
using System.Text;
using UnityEngine;

// The player walked and jumped from a boat laid alongside a great city's quay onto its deck (CitySailIn), made fast first when the stay is asked (CityStay), and how it went.
public sealed class QuayStep
{
    const float Within = 25f, Settles = 1.5f, JumpsEach = 0.7f, LooksInlandFor = 2f;
    const int SaidJumps = 6;

    readonly CityScene c;
    readonly Boat boat;
    readonly SailInFilm film;
    readonly Sailor s = Sailor.Mine;
    readonly StringBuilder from = new();
    int jumps;

    public QuayStep(CityScene c, Boat boat, SailInFilm film)
    {
        this.c = c;
        this.boat = boat;
        this.film = film;
    }

    public bool Ashore { get; private set; }

    public string JumpsSaid => jumps + " jumps, from " + from;

    public IEnumerator Step()
    {
        if (s == null) yield break;
        CityBoats.LayAtQuay(c, boat);
        for (var settle = Filmed(Settles); settle.MoveNext();) yield return settle.Current;
        float sea = SeaInScene.Handed.Level;
        s.Board(boat, boat.transform.position + Vector3.up * 0.3f);
        if (CityStay.Asked) yield return CityStay.Moor(boat);
        var aim = MiddleOfTheQuay(sea);
        s.TestLook(() => aim);
        s.TestMove(Vector2.up);
        float until = GameClock.Time + Within, jump = 0f;
        while (GameClock.Time < until && !OnQuay(sea))
        {
            film.Step();
            if (!s.InAir && GameClock.Reached(jump))
            {
                if (jumps < SaidJumps) from.Append(jumps == 0 ? "" : ", ").Append(Under());
                s.TestJump();
                jumps++;
                jump = GameClock.Time + JumpsEach;
            }
            yield return null;
        }
        Ashore = OnQuay(sea);
        s.TestMove(Vector2.zero);
        var inland = c.World(new Vector3(c.Plan.centre.x, c.GroundLocal(c.Plan.centre) + 1.7f, c.Plan.centre.y));
        s.TestLook(() => inland);
        for (var look = Filmed(LooksInlandFor); look.MoveNext();) yield return look.Current;
        s.TestLook(() => null);
    }

    IEnumerator Filmed(float seconds)
    {
        float until = GameClock.Time + seconds;
        while (GameClock.Time < until)
        {
            film.Step();
            yield return null;
        }
    }

    Vector3 MiddleOfTheQuay(float sea)
    {
        var (from, to) = CityPaving.QuayLine(c.Plan);
        var along = (to - from).normalized;
        var at = c.Berth(0f, out _) - c.World(Vector3.zero);
        var middle = new Vector2(at.x, at.z) - new Vector2(along.y, -along.x) * (CityPaving.QuayWide * 0.5f);
        return c.World(new Vector3(middle.x, CityPaving.QuayDeck(sea) + 1.6f, middle.y));
    }

    bool OnQuay(float sea)
    {
        var f = s.transform.position;
        var feet = new Vector2(f.x - c.Centre.x, f.z - c.Centre.y);
        var (from, to) = CityPaving.QuayLine(c.Plan);
        var dir = (to - from).normalized;
        float along = Vector2.Dot(feet - from, dir), across = Mathf.Abs(Vector2.Dot(feet - from, new Vector2(dir.y, -dir.x)));
        return !s.Aboard && !s.Swimming && along >= 0f && along <= (to - from).magnitude && across <= CityPaving.QuayWide * 0.5f && f.y > CityPaving.QuayDeck(sea) - 0.3f;
    }

    string Under()
    {
        string state = s.Aboard ? "aboard" : s.Swimming ? "swimming" : "on its feet";
        var over = s.transform.position + Vector3.up * 0.5f;
        return Physics.Raycast(over, Vector3.down, out var hit, 3f, ~0, QueryTriggerInteraction.Ignore)
            ? string.Format(CultureInfo.InvariantCulture, "{0} on {1} at {2:0.00}", state, hit.collider.name, hit.point.y)
            : state + " over nothing";
    }
}

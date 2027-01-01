using UnityEngine;

// The raft as the page's worker works her: it says who stands where and what the hands push, asks for time to pass, and gets one row of numbers to draw by. A page either sails her, and tells the others in whole numbers, or follows the one that does and is drawn to its words. Nothing here is a rule of the sea's or hers; those are Afloat's.
public sealed class Aboard
{
    public const int Told = 32, MostBehind = 24, Most = Places.Carries;
    public readonly Afloat she;
    public readonly SailSeen sail;
    public readonly Alike alike = new Alike();
    public readonly Afloat.Sailor[] sailors = new Afloat.Sailor[Most];
    public readonly float[] said;
    public float steer, haul, sheetWanted = -1f, oarPort, oarStarboard, rowsTo, rowsHard;
    public FirstSquall squall;
    public int late, rowsToo = -1;
    public bool follows, ashore = true, ownSheet, tended;
    double owed;

    public Aboard(float[] told)
    {
        she = Afloat.Told(told);
        sail = new SailSeen(she.boat.design);
        said = new float[Told + SailShape.Points * 3];
    }

    public void Stands(int who, bool on, float x, float z, bool atTheOar)
    {
        var s = sailors[who];
        if (on && s == null) s = sailors[who] = she.Aboard(new Vector3(x, 0f, z));
        else if (!on && s != null)
        {
            she.Ashore(s);
            sailors[who] = null;
            return;
        }
        if (s == null) return;
        s.Place = new Vector3(x, 0f, z);
        s.HasTiller = atTheOar;
    }

    public void Rows(float ahead, float turn)
    {
        oarPort = SailorSums.Oar(ahead, turn);
        oarStarboard = SailorSums.Oar(ahead, -turn);
        rowsHard = 0f;
    }

    public void RowsTo(float yaw, float hard)
    {
        rowsTo = yaw;
        rowsHard = hard;
        if (hard > 0f) return;
        oarPort = oarStarboard = 0f;
    }

    void RowsRound()
    {
        if (rowsHard <= 0f) return;
        var oars = OarsInHand.Toward(rowsTo - she.boat.Yaw, she.boat.body.angularVelocity.y * Mathf.Rad2Deg, rowsHard);
        oarPort = oars.x;
        oarStarboard = oars.y;
    }

    public void Squalls(float dockX, float dockZ) => squall = new FirstSquall(she, dockX, dockZ);

    public void Holds(bool sheet) => she.boat.step.Sail.SheetParted = !sheet;

    public void Follows(bool other)
    {
        if (follows == other) return;
        follows = other;
        alike.Forgets();
    }

    public bool Hears(int[] word, double now)
    {
        if (!follows || !HerWord.Sound(word)) return false;
        alike.Hears(she, word, now);
        return true;
    }

    public int[] Word()
    {
        var w = HerWord.Of(she);
        w[HerWord.Steer] = Mathf.RoundToInt(Mathf.Clamp(steer, -1f, 1f) * 100f);
        w[HerWord.Haul] = Mathf.RoundToInt(Mathf.Clamp(haul, -1f, 1f) * 100f);
        return w;
    }

    public int Pass(double seconds, double now)
    {
        owed += follows ? alike.Hurry(she.boat.time, now, seconds, ashore) : seconds;
        int n = 0;
        she.ownSheet = follows && ownSheet;
        she.tended = tended;
        she.rowedByTwo = rowsToo > 0 && sailors[rowsToo] != null && Mathf.Max(rowsHard, Mathf.Abs(oarPort + oarStarboard) * 0.5f) > 0.1f;
        while (owed >= Afloat.Step && n < MostBehind)
        {
            float still = alike.Fresh(she.boat.time) ? 1f : 0f, push = follows ? she.steerHeard * still : steer, hauls = follows && !ownSheet ? she.haulHeard * still : haul;
            RowsRound();
            foreach (var s in sailors)
            {
                if (s == null) continue;
                s.Steer = s.HasTiller ? push : 0f;
                bool rows = s == sailors[0] || rowsToo > 0 && s == sailors[rowsToo];
                s.OarPort = rows ? oarPort : 0f;
                s.OarStarboard = rows ? oarStarboard : 0f;
            }
            squall?.Step(she, follows);
            if (!follows && sheetWanted >= 0f) she.SheetTo(sheetWanted, Afloat.Step);
            else she.Sheeted(hauls, Afloat.Step);
            if (!follows) she.Lingers(Afloat.Step);
            she.Tick();
            alike.Keeps(she.boat);
            if (follows) alike.Settles(she);
            owed -= Afloat.Step;
            n++;
        }
        if (n == MostBehind && owed > Afloat.Step)
        {
            late += (int)(owed / Afloat.Step);
            owed = 0.0;
        }
        alike.Fades((float)seconds);
        return n;
    }

    public void Say(float dt)
    {
        var body = she.boat.body;
        var step = she.boat.step;
        she.waves.Advance(she.boat.time);
        sail.Shape(she.boat, she.beats, dt);
        float left = (float)owed;
        var spun = body.angularVelocity * (left * 0.5f);
        var turn = alike.turnedOff * (new Quaternion(spun.x, spun.y, spun.z, 1f) * body.rotation);
        float l = Mathf.Sqrt(turn.x * turn.x + turn.y * turn.y + turn.z * turn.z + turn.w * turn.w);
        turn = new Quaternion(turn.x / l, turn.y / l, turn.z / l, turn.w / l);
        Put(0, body.position + body.velocity * left + alike.off);
        said[3] = turn.x;
        said[4] = turn.y;
        said[5] = turn.z;
        said[6] = turn.w;
        Put(7, body.velocity);
        Put(10, she.Wind(body.position));
        Put(13, step.Sail.ApparentWind);
        said[16] = step.Rudder.angle;
        said[17] = step.Sail.sheet;
        said[18] = sail.turn;
        said[19] = sail.Ahead;
        said[20] = sail.fill;
        said[21] = sail.shiver;
        said[22] = step.Sail.set;
        said[23] = step.MastStrain;
        said[24] = she.aground ? 1f : 0f;
        said[25] = she.touching ? 1f : 0f;
        said[26] = she.gust;
        said[27] = she.boat.water.Slam / (body.Mass * 9.81f);
        said[28] = body.angularVelocity.y;
        said[29] = step.Sail.BestSheet();
        said[30] = (float)owed;
        said[31] = she.share;
        for (int i = 0; i < sail.points.Length; i++) Put(Told + i * 3, sail.points[i]);
    }

    void Put(int at, Vector3 v)
    {
        said[at] = v.x;
        said[at + 1] = v.y;
        said[at + 2] = v.z;
    }
}

using System.Collections.Generic;
using UnityEngine;

// Two pages and one raft, run together with a line between them that is late, loses words and stops: one steers for the smoke, the other has the sheet, a second time the oar goes from hand to hand, the line stops, and at last the one who sails her is gone. Gives, sixty times a second, how each has her and how far the two are apart at the same moment of the sea's clock.
public static class TwoTrial
{
    public const int Row = 16;
    public const float Every = 0.08f;

    sealed class Said
    {
        public double comes;
        public int[] word;
        public int term, id;
        public bool works, aboard;
        public float x, z, sheet;
    }

    sealed class Page
    {
        public Aboard her;
        public readonly Crew crew = new Crew();
        public int id;
        public bool works = true, gone;
        public double own, told = -1.0, lastHeard;
        public Said other;
        public Vector2 place;
        public readonly List<Said> comes = new List<Said>();
        public Vector3 shown;
        public Quaternion faced;
        public readonly List<Vector3> past = new List<Vector3>();
        public readonly List<Quaternion> pastTurn = new List<Quaternion>();
        public readonly List<double> pastTime = new List<double>();

        public double Clock => her.she.boat.time + her.said[30];

        public void Marks()
        {
            past.Add(shown);
            pastTurn.Add(faced);
            pastTime.Add(Clock);
        }

        public void At(double s, out Vector3 at, out Quaternion turn)
        {
            int i = past.Count - 1;
            while (i > 0 && pastTime[i] > s) i--;
            int j = Mathf.Min(i + 1, past.Count - 1);
            float u = pastTime[j] > pastTime[i] ? Mathf.Clamp01((float)((s - pastTime[i]) / (pastTime[j] - pastTime[i]))) : 0f;
            at = Vector3.LerpUnclamped(past[i], past[j], u);
            turn = Quaternion.Slerp(pastTurn[i], pastTurn[j], u);
        }
    }

    static bool Lost(int n, float share) => Mathf.Repeat(Mathf.Sin(n * 12.9898f) * 43758.547f, 1f) < share;

    static Page Made(float[] told, int id, double own, float x)
    {
        var p = new Page { her = new Aboard(told), id = id, own = own, place = new Vector2(x, -1.42f) };
        p.crew.me = id;
        p.her.she.boat.time += own;
        p.her.she.boat.LayOnSea();
        p.her.ashore = false;
        return p;
    }

    public static List<float> Run(float[] told, float seconds, float late, float lost, float stopsAt, float swapsAt, float goneAt)
    {
        var a = Made(told, 11, 0.0, 0.6f);
        var b = Made(told, 22, 0.7, -0.62f);
        b.works = false;
        var pages = new[] { a, b };
        var all = new List<float>();
        const float dt = 1f / 60f;
        int sent = 0;
        int frames = Mathf.RoundToInt(seconds / dt);
        for (int f = 0; f < frames; f++)
        {
            double now = f * (double)dt;
            if (now >= 2.0) b.works = true;
            a.works = !(now >= swapsAt && now < swapsAt + 1.5f);
            a.gone = goneAt > 0f && now >= goneAt;
            foreach (var p in pages)
            {
                if (p.gone) continue;
                Hears(p, now);
                Decides(p, now);
                Sails(p, dt, now);
            }
            for (int i = 0; i < 2; i++)
            {
                var p = pages[i];
                if (p.gone || now - p.told < Every - 1e-6) continue;
                p.told = now;
                bool stopped = stopsAt > 0f && now >= stopsAt && now < stopsAt + 2f;
                if (stopped || Lost(++sent, lost)) continue;
                pages[1 - i].comes.Add(Says(p, now + late * (0.85f + 0.5f * Mathf.Repeat(sent * 0.37f, 1f))));
            }
            foreach (var p in pages) p.Marks();
            Rows(all, pages, now);
        }
        return all;
    }

    static Said Says(Page p, double comes) => new Said
    {
        comes = comes, id = p.id, term = p.crew.term, works = p.works, aboard = true, x = p.place.x, z = p.place.y,
        sheet = p.crew.sheet == p.id ? p.her.she.boat.step.Sail.sheet : -1f, word = p.crew.captain == p.id ? p.her.Word() : null,
    };

    static void Hears(Page p, double now)
    {
        for (int i = 0; i < p.comes.Count; i++)
        {
            var s = p.comes[i];
            if (s.comes > now) continue;
            p.comes.RemoveAt(i--);
            p.other = s;
            p.lastHeard = now;
            if (s.word != null && p.crew.captain == s.id) p.her.Hears(s.word, now + p.own);
        }
    }

    static void Decides(Page p, double now)
    {
        var o = p.other;
        p.crew.Counts();
        p.crew.Person(p.id, true, p.works, p.crew.captain == p.id, p.crew.term, 0f);
        if (o != null) p.crew.Person(o.id, true, o.works, o.word != null, o.term, (float)(now - p.lastHeard));
        if (o != null || p.id == 11) p.crew.Decides();
        p.her.Follows(p.crew.captain != p.id);
        p.her.ownSheet = p.crew.sheet == p.id;
        p.her.Stands(0, true, p.place.x, p.place.y, p.crew.oar == p.id);
        bool there = o != null && now - p.lastHeard < Crew.Quiet;
        p.her.Stands(1, there, o != null ? o.x : 0f, o != null ? o.z : 0f, there && p.crew.oar == o.id);
        if (p.crew.captain == p.id)
        {
            p.her.Holds(p.crew.sheet != 0);
            p.her.sheetWanted = there && p.crew.sheet == o.id ? o.sheet : -1f;
        }
    }

    static void Sails(Page p, float dt, double now)
    {
        var she = p.her.she;
        p.her.steer = p.her.haul = 0f;
        if (p.crew.oar == p.id)
        {
            float mark = Mathf.Atan2(she.weather.windToward.x, she.weather.windToward.y) * Mathf.Rad2Deg + 40f * Mathf.Sin((float)now * 0.09f);
            float wants = Mathf.Clamp(Mathf.DeltaAngle(she.boat.Yaw, mark) * 0.9f - she.boat.body.angularVelocity.y * 40f, -30f, 30f);
            p.her.steer = Mathf.Clamp((wants - she.boat.step.Rudder.set) / 6f, -1f, 1f);
        }
        if (p.crew.sheet == p.id) p.her.haul = Mathf.Clamp((60f + 25f * Mathf.Sin((float)now * 0.21f) - she.boat.step.Sail.sheet) / 5f, -1f, 1f);
        p.her.Pass(dt, now + p.own);
        p.her.Say(dt);
        p.shown = new Vector3(p.her.said[0], p.her.said[1], p.her.said[2]);
        p.faced = new Quaternion(p.her.said[3], p.her.said[4], p.her.said[5], p.her.said[6]);
    }

    static void Rows(List<float> all, Page[] pages, double now)
    {
        var a = pages[0];
        var b = pages[1];
        double s = System.Math.Min(a.Clock, b.Clock);
        a.At(s, out var hers, out var herTurn);
        b.At(s, out var his, out var hisTurn);
        var gap = his - hers;
        all.Add((float)now);
        all.Add(new Vector2(gap.x, gap.z).magnitude);
        all.Add(gap.y);
        all.Add(Alike.Between(hisTurn, herTurn));
        all.Add((float)(a.Clock - b.Clock));
        foreach (var p in pages)
        {
            all.Add(p.shown.x);
            all.Add(p.shown.y);
            all.Add(p.shown.z);
        }
        all.Add(b.shown.y - b.her.she.SeaAt(b.shown.x, b.shown.z));
        all.Add(a.crew.captain);
        all.Add(b.crew.captain);
        all.Add(b.crew.sheet);
        all.Add(b.her.alike.wrong);
    }
}

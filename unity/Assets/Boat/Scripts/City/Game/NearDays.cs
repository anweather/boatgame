using System.Collections.Generic;
using UnityEngine;

// Where each of the near village's twelve is through a day and what they may be seen doing (#1571), a row a stay: who, from and to which hour, the place in the village's own frame (u across, v to the sea), the way they face (from the sea, degrees), how the body rests, the circle they talk in and the acts, as the home village's places are said (HomePost). Between two rows they walk the village's ways; before the first and after the last they are at home. The low sun, early and late, is the reef's: the two gleaners pole their raft out to it and back (Crossings). Ruma's hours at the rope walk are walked, not stood (RopeFrom to RopeTo).
public static class NearDays
{
    public sealed class Row
    {
        public float from, to;
        public HomePost post;
    }

    public readonly struct Crossing
    {
        public readonly float leaves;
        public readonly Vector2 a, b;
        public readonly bool sina, fetu;

        public Crossing(float leaves, Vector2 a, Vector2 b, bool sina, bool fetu)
        {
            this.leaves = leaves;
            this.a = a;
            this.b = b;
            this.sina = sina;
            this.fetu = fetu;
        }
    }

    public const float Log = 0.4f, ReefOut = 142.4f, Poled = 1.7f;
    public static readonly Vector2 Beached = new(13.4f, 47.4f), SinasReef = new(25.6f, 140.4f), FetusReef = new(-26.4f, 140.2f);
    public static readonly (float from, float to)[] RopeHours = { (7.1f, 12.2f), (13.6f, 16.8f) };

    public static readonly Crossing[] Crossings =
    {
        new(5.6f, Beached, SinasReef, true, true), new(6.9f, SinasReef, FetusReef, false, true), new(8.9f, FetusReef, SinasReef, false, true), new(9.7f, SinasReef, Beached, true, true),
        new(15f, Beached, SinasReef, true, true), new(16.3f, SinasReef, FetusReef, false, true), new(17.9f, FetusReef, SinasReef, false, true), new(18.7f, SinasReef, Beached, true, true),
    };

    static readonly List<Row> all = new();

    public static IReadOnlyList<Row> All => all;

    public static HomePost Meets { get; } = new() { who = NearVillageFolk.Maru, place = "landing", circle = "landing", u = 0.9f, v = 38.6f, turn = 0f, posture = Posture.Stand, steady = 0.2f, acts = new[] { "beckoning", "shading the eyes", "hands on the hips", "greeting" }, seat = PersonActing.SeatHigh };

    static HomePost Add(int who, float from, float to, string place, string circle, float u, float v, float turn, Posture posture, float steady, params string[] acts)
    {
        var p = new HomePost { who = who, place = place, circle = circle, u = u, v = v, turn = turn, posture = posture, steady = steady, acts = acts, seat = PersonActing.SeatHigh };
        all.Add(new Row { from = from, to = to, post = p });
        return p;
    }

    static NearDays()
    {
        const Posture St = Posture.Stand, Se = Posture.Seat, Fl = Posture.Floor, Kn = Posture.KneesUp, Sq = Posture.Squat;
        const int Vaea = NearVillageFolk.Vaea, Tovi = NearVillageFolk.Tovi, Lise = NearVillageFolk.Lise, Pono = NearVillageFolk.Pono, Hano = NearVillageFolk.Hano, Meri = NearVillageFolk.Meri, Keo = NearVillageFolk.Keo, Ruma = NearVillageFolk.Ruma, Isako = NearVillageFolk.Isako, Sina = NearVillageFolk.Sina, Fetu = NearVillageFolk.Fetu, Maru = NearVillageFolk.Maru;

        Add(Vaea, 6.2f, 8.8f, "white pans", "white pans", -36.45f, -7.3f, 110f, St, 0.8f, "sweeping", "hands on the hips", "shading the eyes");
        Add(Vaea, 9f, 11.4f, "white pans", "white pans", -36.45f, -2.8f, 250f, St, 0.8f, "sweeping", "hands on the hips", "listening");
        Add(Vaea, 12f, 13.8f, "salters' yard", "salters", -18.6f, 6.6f, 60f, Fl, 0.3f, "eating", "drinking", "leaning back");
        Add(Vaea, 14.4f, 17f, "white pans", "white pans", -36.45f, 1.7f, 110f, St, 0.8f, "sweeping", "hands on the hips", "shading the eyes");
        Add(Vaea, 17.8f, 21f, "fire", "fire", -1.55f, -2.12f, 45f, Se, 0f, "hands in the lap", "nodding", "drinking", "clapping").On(Log);
        Add(Tovi, 6f, 11.2f, "dip", null, -36.45f, 20.2f, 305f, St, 0.75f, "hauling", "hands on the hips", "shading the eyes");
        Add(Tovi, 12f, 13.6f, "salters' yard", "salters", -18.1f, 8f, 120f, Fl, 0.2f, "drinking", "eating", "hands on the knees");
        Add(Tovi, 14f, 17f, "dip", null, -36.45f, 20.2f, 305f, St, 0.75f, "hauling", "hands on the hips", "shading the eyes");
        Add(Tovi, 17.6f, 21.2f, "fire", "fire", 0.9f, -1.9f, 340f, Sq, 0.6f, "turning fish", "hands on the knees", "rubbing the hands");
        Add(Lise, 6.8f, 9.6f, "white pans", "white pans", -36.45f, -12.2f, 60f, St, 0.4f, "clapping", "hopping", "cheering", "shading the eyes");
        Add(Lise, 10.4f, 11.8f, "landing beach", "children", 3.3f, 39.4f, 350f, St, 0.4f, "skipping a stone", "hailing", "hopping", "shading the eyes");
        Add(Lise, 12.4f, 13.8f, "salters' yard", "salters", -19.6f, 7.8f, 40f, Kn, 0.2f, "arms round the knees", "leaning back");
        Add(Lise, 14.6f, 17f, "green", "green", -15.4f, -18.6f, 230f, St, 0.3f, "hopping", "clapping", "cheering");
        Add(Lise, 17.8f, 20.2f, "fire", "fire", -2.7f, 1.1f, 110f, Fl, 0f, "eating", "leaning back", "chin in hand", "clapping");
        Add(Pono, 7f, 9.6f, "salters' yard", "salters", -19.4f, 5.9f, 130f, Sq, 0.75f, "playing with a canoe", "hands on the knees");
        Add(Pono, 10.4f, 11.8f, "landing beach", "children", 1.6f, 38.2f, 10f, Sq, 0.6f, "playing with a canoe", "hands on the knees");
        Add(Pono, 12.4f, 13.8f, "salters' yard", "salters", -19.9f, 6.6f, 70f, Fl, 0.3f, "eating", "leaning back");
        Add(Pono, 14.6f, 17f, "green", "green", -16.9f, -17.2f, 160f, Sq, 0.6f, "playing with a canoe", "hands on the knees");
        Add(Pono, 17.8f, 19.8f, "fire", "fire", -2.9f, 0.1f, 95f, Kn, 0.4f, "arms round the knees", "leaning back").Quiet();
        Add(Hano, 5.8f, 9f, "far flax", null, 41.6f, -14.6f, 90f, Sq, 0.8f, "digging", "rubbing the hands", "hands on the knees");
        Add(Hano, 9.6f, 11.6f, "flax racks", "flax", 23.6f, -8.2f, 90f, St, 0.6f, "hanging mats", "hands on the hips", "listening");
        Add(Hano, 12.2f, 13.8f, "flax yard", "growers", 15.6f, -5f, 20f, Fl, 0.2f, "eating", "drinking", "hands on the knees");
        Add(Hano, 14.4f, 17f, "far flax", null, 41.6f, -20.4f, 90f, Sq, 0.8f, "digging", "rubbing the hands", "hands on the knees");
        Add(Hano, 17.8f, 21.4f, "fire", "fire", 2.05f, 1.6f, 225f, Se, 0f, "elbows on the knees", "eating", "whittling", "nodding").On(Log);
        Add(Meri, 6.2f, 6.9f, "well", null, 9.4f, 1.2f, 180f, Sq, 0.8f, "filling a gourd", "rubbing the hands");
        Add(Meri, 7.4f, 11.6f, "flax racks", "flax", 23.6f, -5.2f, 90f, St, 0.75f, "hanging mats", "hands on the hips", "listening");
        Add(Meri, 12.2f, 13.8f, "flax yard", "growers", 14.4f, -5.2f, 340f, Fl, 0.3f, "plaiting a basket", "eating", "hands in the lap");
        Add(Meri, 14.4f, 16.8f, "flax yard", "growers", 14.4f, -5.2f, 340f, Fl, 0.8f, "twisting cord", "hands in the lap", "drinking");
        Add(Meri, 17.6f, 21.2f, "fire", "fire", 1.6f, 2.07f, 215f, Se, 0f, "drinking", "hands in the lap", "clapping", "chin in hand").On(Log);
        Add(Keo, 7f, 9.2f, "flax racks", "flax", 22.6f, -3.6f, 120f, Sq, 0.4f, "playing with a canoe", "hands on the knees");
        Add(Keo, 10f, 12f, "landing beach", "children", -2.4f, 39.2f, 15f, St, 0.3f, "shading the eyes", "hailing", "skipping a stone", "hopping");
        Add(Keo, 12.6f, 13.8f, "flax yard", "growers", 16.8f, -5.2f, 320f, Kn, 0.2f, "arms round the knees", "leaning back");
        Add(Keo, 14.6f, 17f, "green", "green", -17.8f, -16.2f, 150f, St, 0.3f, "cheering", "hopping", "clapping");
        Add(Keo, 17.8f, 20.4f, "fire", "fire", 0.4f, 2.9f, 185f, Fl, 0f, "chin in hand", "eating", "leaning back", "pointing up");
        Add(Ruma, 6.1f, 6.7f, "wheel", "wheel", 16.4f, -27.9f, 100f, St, 0.4f, "hands on the hips", "listening", "nodding");
        Add(Ruma, 12.4f, 13.1f, "rope yard", "ropers", -11f, -6f, 30f, Fl, 0.2f, "eating", "drinking", "leaning back");
        Add(Ruma, 17.6f, 21.2f, "fire", "fire", 2.1f, -1.55f, 315f, Se, 0.6f, "twisting cord", "elbows on the knees", "drinking", "nodding").On(Log);
        Add(Isako, 6.6f, 11.8f, "wheel", "wheel", 20.6f, -30.4f, 270f, Se, 0.8f, "twisting cord", "hands on the knees", "nodding").On(Log);
        Add(Isako, 12.6f, 13.1f, "rope yard", "ropers", -12f, -5.4f, 50f, Fl, 0.3f, "eating", "dozing", "hands in the lap");
        Add(Isako, 13.7f, 16.6f, "wheel", "wheel", 20.6f, -30.4f, 270f, Se, 0.8f, "twisting cord", "hands on the knees", "dozing").On(Log);
        Add(Isako, 17.4f, 20.8f, "fire", "fire", -1.6f, 2.1f, 135f, Se, 0f, "hands on the knees", "nodding", "whittling", "drinking").On(Log).Tells();
        Add(Sina, 6.9f, 9.5f, "reef east", null, 27.6f, ReefOut, 20f, Sq, 0.6f, "digging", "hands on the knees", "rubbing the hands");
        Add(Sina, 12f, 13.5f, "gleaners' yard", "gleaners", 16.6f, 12.4f, 200f, Fl, 0.5f, "mending a net", "eating", "hands in the lap");
        Add(Sina, 16.3f, 18.5f, "reef east", null, 27.6f, ReefOut, 20f, St, 0.4f, "shading the eyes", "hailing", "hands on the hips");
        Add(Sina, 20.9f, 21.7f, "fire", "fire", -2.12f, -1.56f, 50f, Se, 0f, "eating", "drinking", "clapping", "nodding").On(Log);
        Add(Fetu, 7.7f, 8.75f, "reef west", null, -28.4f, ReefOut, 200f, Sq, 0.8f, "digging", "rubbing the hands", "hands on the knees");
        Add(Fetu, 12f, 13.5f, "gleaners' yard", "gleaners", 18.4f, 12.2f, 170f, Fl, 0.4f, "whittling", "drinking", "leaning back");
        Add(Fetu, 17.1f, 17.75f, "reef west", null, -28.4f, ReefOut, 200f, Sq, 0.8f, "digging", "rubbing the hands", "hands on the knees");
        Add(Fetu, 20.2f, 20.6f, "fish", null, 1.1f, 35.2f, 350f, St, 0.9f, "picking fruit", "hands on the hips");
        Add(Fetu, 21.2f, 21.8f, "fire", "fire", 3f, -0.6f, 285f, Fl, 0f, "drinking", "eating", "hands on the knees");
        Add(Maru, 6.4f, 11.8f, "stall", "stall", 3.9f, 12.6f, 270f, St, 0.3f, "hands on the hips", "shading the eyes", "listening");
        Add(Maru, 12.2f, 13.4f, "fire", "fire", 1.5f, 2.2f, 200f, Se, 0.2f, "eating", "drinking", "whittling").On(Log);
        Add(Maru, 13.8f, 17.4f, "stall", "stall", 3.9f, 12.6f, 270f, St, 0.3f, "hands on the hips", "beckoning", "listening");
        Add(Maru, 17.9f, 21.6f, "hammocks", null, 7f, 17.8f, 60f, St, 0.4f, "hands on the hips", "pointing the way", "listening");
    }
}

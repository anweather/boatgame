using System.Collections.Generic;

// What the village's people are seen doing as they are carried over the sea (#1631), rows beside PersonActs' own and kept out of its list, so that a village at home bakes none of them: what each carries aboard, an arm given to the old, the fire's pot held and handed on, the bowl at noon, a hand on the rail, holding on as she heels, asleep in a heap, down her side, along the line and wading ashore with somebody on the back; and what those do who sail along on the raft (-somebody-comes): swimming, holding her side, hauled in by two hands and hauling, two who hold each other by the arms, a child swung round, a stalk pulled out of the ground, a bundle given from hand to hand, a hand trailed in the water, asleep leaning back.
public static class ActsAboard
{
    public static readonly (PersonThing thing, string name)[] OnTheHead = { (PersonThing.Bundle, "a bundle on the head"), (PersonThing.FullBasket, "a basket on the head"), (PersonThing.NetRoll, "a net on the head"), (PersonThing.BirdBasket, "a bird on the head"), (PersonThing.Gourd, "a gourd on the head"), (PersonThing.CookPot, "a pot on the head"), (PersonThing.SailRoll, "a sail on the head"), (PersonThing.Chest, "a chest on the head") };

    public static List<PersonAct> Rows()
    {
        const Posture St = Posture.Stand, Se = Posture.Seat, Fl = Posture.Floor, Up = Posture.KneesUp, Go = Posture.Go;
        var rows = new List<PersonAct>();
        void Going(string name, HandJob hands, PersonThing thing = PersonThing.None, float seconds = 1.12f, FaceShape look = FaceShape.Listening, float much = 0.15f) =>
            rows.Add(new PersonAct { name = name + ", " + PersonActs.Word(Go), posture = Go, move = "Walk", hands = hands, thing = thing, seconds = seconds, look = look, much = much });
        void Loaded(string name, string move, PersonThing thing) =>
            rows.Add(new PersonAct { name = name + ", " + PersonActs.Word(Go), posture = Go, move = move, thing = thing, seconds = 1.2f, look = FaceShape.Listening, much = 0.15f });
        void Rest(string name, HandJob hands, PersonThing thing, float seconds, FaceShape look, float much, bool work, params Posture[] on)
        {
            foreach (var p in on) rows.Add(new PersonAct { name = name + ", " + PersonActs.Word(p), posture = p, hands = hands, thing = thing, seconds = seconds, look = look, much = much, atWork = work });
        }
        Loaded("carrying the fire", "CarryInHands", PersonThing.FirePot);
        Loaded("carrying a bundle", "CarryInHands", PersonThing.Bundle);
        Loaded("carrying a bird", "CarryInHands", PersonThing.BirdBasket);
        Loaded("carrying a net", "CarryOnShoulder", PersonThing.NetRoll);
        Loaded("carrying a sail", "CarryOnShoulder", PersonThing.SailRoll);
        Loaded("carrying a chest", "CarryInHands", PersonThing.Chest);
        Going("the fire held high", HandJob.PotHigh, PersonThing.FirePot);
        foreach (var (thing, name) in OnTheHead) Going(name, HandJob.Load, thing, 1.8f, FaceShape.Effort);
        Going("a pot home on the head", HandJob.Jar, PersonThing.CookPot);
        Going("the pot between two, right hand", HandJob.HangRight, PersonThing.CookPot);
        Going("the pot between two, left hand", HandJob.HangLeft);
        Going("a comb held close", HandJob.Hug, PersonThing.Comb);
        Going("a toy held close", HandJob.Hug, PersonThing.Toy, look: FaceShape.Smile, much: 0.5f);
        Going("a gourd held close", HandJob.Hug, PersonThing.Gourd);
        Going("giving an arm", HandJob.GivesArm);
        Going("on an arm", HandJob.TakesArm);
        Going("bearing somebody", HandJob.Bears, look: FaceShape.Effort);
        Going("wading", HandJob.Wade, seconds: 1.5f);
        Going("along a line", HandJob.Line, seconds: 2.2f, look: FaceShape.Effort);
        Going("down the side", HandJob.Rungs, seconds: 1.8f, look: FaceShape.Effort, much: 0.1f);
        rows.Add(new PersonAct { name = "on somebody's back", posture = Posture.Back, hands = HandJob.Neck, seconds = PersonActs.Rests, look = FaceShape.Listening, much = 0.3f });
        Rest("holding the fire", HandJob.Pot, PersonThing.FirePot, PersonActs.Rests, FaceShape.Listening, 0.2f, true, St, Fl, Up);
        Rest("breathing on the fire", HandJob.PotClose, PersonThing.FirePot, PersonActs.Rests, FaceShape.SayOh, 0.5f, true, St, Fl, Up);
        Rest("breathing on the embers", HandJob.BlowsLow, PersonThing.None, 3f, FaceShape.SayOh, 0.5f, true, Posture.Squat);
        Rest("handing on the fire to the left", HandJob.PassLeft, PersonThing.FirePot, 3f, FaceShape.Listening, 0.3f, true, Fl, Up);
        Rest("handing on the fire to the right", HandJob.PassRight, PersonThing.FirePot, 3f, FaceShape.Listening, 0.3f, true, Fl, Up);
        Rest("reaching to the left", HandJob.PassLeft, PersonThing.None, 3f, FaceShape.Listening, 0.3f, true, Fl, Up);
        Rest("reaching to the right", HandJob.PassRight, PersonThing.None, 3f, FaceShape.Listening, 0.3f, true, Fl, Up);
        Rest("drinking from the bowl", HandJob.BowlUp, PersonThing.Bowl, 8f, FaceShape.SayMm, 0.2f, true, Fl);
        Rest("handing on the bowl", HandJob.PassLeft, PersonThing.Bowl, 3f, FaceShape.Smile, 0.4f, true, Fl);
        Rest("holding on", HandJob.Steady, PersonThing.None, PersonActs.Rests, FaceShape.Worry, 0.35f, true, Se, Fl, Up);
        Rest("at the rail", HandJob.Rail, PersonThing.None, 7f, FaceShape.Listening, 0.2f, false, St);
        Rest("holding on", HandJob.RailHard, PersonThing.None, PersonActs.Rests, FaceShape.Worry, 0.35f, true, St);
        Rest("pointing out to sea", HandJob.Point, PersonThing.None, 5f, FaceShape.Surprise, 0.4f, false, St, Se, Fl);
        Rest("a bundle held", HandJob.Hug, PersonThing.Bundle, PersonActs.Rests, FaceShape.Smile, 0.3f, true, St);
        Rest("handing over", HandJob.Gives, PersonThing.Bundle, PersonActs.Rests, FaceShape.Smile, 0.35f, true, St);
        Rest("hands given", HandJob.Gives, PersonThing.None, PersonActs.Rests, FaceShape.Smile, 0.35f, true, St);
        Rest("swimming", HandJob.Swims, PersonThing.None, 1.5f, FaceShape.Effort, 0.35f, true, St);
        Rest("holding her side", HandJob.HangsOn, PersonThing.None, 3f, FaceShape.Laugh, 0.4f, true, St);
        Rest("hauled in", HandJob.Hauled, PersonThing.None, PersonActs.Rests, FaceShape.Laugh, 0.6f, true, St);
        Rest("hauling somebody in", HandJob.HaulsIn, PersonThing.None, HandsAboard.HaulsFor, FaceShape.Effort, 0.5f, true, Posture.Kneel);
        Rest("holding each other by the arms", HandJob.ByTheArms, PersonThing.None, PersonActs.Rests, FaceShape.Smile, 0.35f, true, St);
        Rest("swinging a child round", HandJob.Swings, PersonThing.None, 0.9f, FaceShape.Laugh, 0.9f, true, St);
        Rest("swung round", HandJob.Swung, PersonThing.None, 1.1f, FaceShape.Laugh, 1f, true, St);
        Rest("pulling a stalk", HandJob.Pulls, PersonThing.Stick, 3f, FaceShape.Listening, 0.3f, true, Posture.Squat);
        Rest("a hand on the rudder", HandJob.OnTheRudder, PersonThing.None, 4f, FaceShape.Smile, 0.5f, true, Se);
        Rest("asleep", HandJob.Curl, PersonThing.None, 5f, FaceShape.Blink, 1f, true, Posture.Curled);
        Rest("asleep on the knees", HandJob.Asleep, PersonThing.None, 5f, FaceShape.Blink, 1f, true, Up);
        Rest("asleep leaning back", HandJob.LeansAsleep, PersonThing.None, 5f, FaceShape.Blink, 1f, true, Fl);
        Rest("a hand in the water", HandJob.Trails, PersonThing.None, 7f, FaceShape.Smile, 0.4f, true, Fl);
        Rest("nodding off", HandJob.Nods, PersonThing.None, 5f, FaceShape.Blink, 1f, true, Se);
        void Gait(string name, float stride, float stoops, float leans)
        {
            var a = rows.Find(r => r.name == name + ", " + PersonActs.Word(Go));
            (a.stride, a.stoops, a.leans) = (stride, stoops, leans);
        }
        Gait("carrying the fire", 0.8f, 0.01f, -0.03f);
        Gait("carrying a bundle", 0.86f, 0.02f, -0.08f);
        Gait("carrying a bird", 0.95f, 0f, -0.03f);
        Gait("carrying a net", 0.84f, 0.03f, 0.09f);
        Gait("carrying a sail", 0.74f, 0.05f, 0.13f);
        Gait("carrying a chest", 0.7f, 0.05f, -0.1f);
        Gait("the fire held high", 0.6f, 0.03f, 0f);
        foreach (var (_, name) in OnTheHead) Gait(name, 0.7f, 0.03f, 0.02f);
        Gait("the pot between two, right hand", 0.84f, 0.03f, 0.05f);
        Gait("the pot between two, left hand", 0.84f, 0.03f, 0.05f);
        Gait("giving an arm", 0.68f, 0f, 0.02f);
        Gait("on an arm", 0.6f, 0.04f, 0.17f);
        Gait("bearing somebody", 0.68f, 0.06f, 0.24f);
        Gait("wading", 0.72f, 0.04f, 0.06f);
        Gait("along a line", 0.58f, 0.05f, 0.16f);
        return rows;
    }
}

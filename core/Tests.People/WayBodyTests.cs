// What making way does to a body (#149, WayBody): a walker who follows the clock is laid as if nobody made way, one who waits comes to rest on both feet, short steps move the feet of somebody who stood and leave the hands at what they do, a sitter's feet come back under the seat, a lifted lamp is over the eyes, and a hand on a child's head is on the head.
using NUnit.Framework;
using UnityEngine;

public class WayBodyTests
{
    static PersonFrame Frame => PeopleFiles.Frames["woman"];

    static PersonActing acting;

    static PersonActing Acting => acting ??= new PersonActing(PeopleFiles.Moves);

    static PersonPose Laid(string act, WayAside aside, float t = 1.3f, bool walks = false, Vector3? child = null)
    {
        var a = PersonActs.Of(act);
        var n = new LiveNow { seen = true, act = a, actTime = t, walks = walks, seat = PersonActing.SeatHigh, share = 1f };
        var p = Acting.Lay(new PersonPose(Frame), a, t);
        new WayBody(Frame, Acting).Lay(p, n, aside, Frame, child);
        return p;
    }

    static float Apart(PersonPose a, PersonPose b, int bone) => (a.at[bone] - b.at[bone]).magnitude;

    [Test]
    public void OneBackOnTheWayWalksAsIfNobodyHadMadeWay()
    {
        PersonPose plain = Laid("walking", default, 0.4f, true), back = Laid("walking", new WayAside { on = true, stride = 1f, steps = 3.2f, behind = 0.4f }, 0.4f, true);
        for (int b = 0; b < PersonBones.Count; b++) Assert.Less(Apart(plain, back, b), 1e-4f);
    }

    [Test]
    public void OneWhoWaitsStandsOnBothFeet()
    {
        var p = Laid("walking", new WayAside { on = true, stride = 0f, waits = true, behind = 1f }, 0.28f, true);
        Vector3 left = p.at[PersonBones.Foot(0)], right = p.at[PersonBones.Foot(1)];
        Assert.Less(Mathf.Abs(left.z - right.z), 0.14f);
        Assert.Less(Mathf.Abs(left.y - right.y), 0.03f);
    }

    [Test]
    public void ShortStepsMoveTheFeetAndLeaveTheHands()
    {
        PersonPose stood = Laid("drinking, standing", default), steps = Laid("drinking, standing", new WayAside { on = true, stride = 1f, steps = 0.25f });
        Assert.Greater(Mathf.Max(Apart(stood, steps, PersonBones.Foot(0)), Apart(stood, steps, PersonBones.Foot(1))), 0.08f);
        Assert.Less((stood.PalmAt(1) - stood.at[PersonBones.Chest] - steps.PalmAt(1) + steps.at[PersonBones.Chest]).magnitude, 0.03f);
    }

    [Test]
    public void ASittersFeetComeBackUnderTheSeat()
    {
        PersonPose out_ = Laid("hands on the knees, on a seat", default), in_ = Laid("hands on the knees, on a seat", new WayAside { on = true, feetIn = 1f });
        for (int s = 0; s < 2; s++)
        {
            Assert.Less(in_.at[PersonBones.Foot(s)].z, out_.at[PersonBones.Foot(s)].z - 0.12f);
            Assert.AreEqual(out_.at[PersonBones.Foot(s)].y, in_.at[PersonBones.Foot(s)].y, 0.02f);
        }
    }

    [Test]
    public void ALampIsLiftedOverTheEyesAndAHandLiesOnTheChildsHead()
    {
        var lifted = Laid("listening, standing", new WayAside { on = true, sign = WaySign.Lamp, signSince = 1.2f, signFor = 2.4f });
        Assert.Greater(lifted.PalmAt(1).y, lifted.EyesAt.y - 0.02f);
        Assert.Greater(lifted.PalmAt(1).z, 0.2f);
        var crown = new Vector3(0.38f, 1.12f, 0.12f);
        var laid = Laid("listening, standing", new WayAside { on = true, sign = WaySign.ChildHand, signSince = 1.2f, signFor = 2.6f }, child: crown);
        Assert.Less((laid.PalmAt(1) - crown).magnitude, 0.09f);
    }

    [Test]
    public void ANodBowsTheHeadAndAGreetingRaisesAHand()
    {
        float Dips(WaySign sign, float t) => (Laid("listening, standing", new WayAside { on = true, sign = sign, signSince = t, signFor = 1.6f }).whole[PersonBones.Head] * Vector3.forward).y;
        Assert.Less(Dips(WaySign.Nod, 0.55f), Dips(WaySign.Nod, 0.1f) - 0.2f);
        PersonPose stood = Laid("listening, standing", default), greets = Laid("listening, standing", new WayAside { on = true, sign = WaySign.Greet, signSince = 1f, signFor = 2.4f });
        Assert.Greater(Mathf.Max(greets.PalmAt(0).y - stood.PalmAt(0).y, greets.PalmAt(1).y - stood.PalmAt(1).y), 0.3f);
    }
}

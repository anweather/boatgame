using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

// The home village handed to the ear (-ears; LivingVillage, LivingTalk, LivingHeard): who works is heard at that work from where they stand, one voice at a time in a ring, small talk in the village's own sayings and never one twice running, the yard's last mallet before the fire is lit, and nobody talking in the dead of night.
public class LivingVillageTests
{
    static HomeVillageAlive alive;
    static LivingVillage place;

    static string Kept(string file)
    {
        var d = new DirectoryInfo(TestContext.CurrentContext.TestDirectory);
        while (!Directory.Exists(Path.Combine(d.FullName, "unity", "Assets"))) d = d.Parent;
        return File.ReadAllText(Path.Combine(d.FullName, "unity", "Assets", "Boat", "People", file));
    }

    [OneTimeSetUp]
    public void Lived()
    {
        alive = HomeVillageAlive.Of(IslandPlan.Home(1), new PeopleRows(Kept("people.txt"), Kept("parts.txt")), PersonFrame.Read(Kept("bodies.txt")), 3);
        place = LivingVillage.Home(alive);
    }

    static List<LivingSoul> At(float hour)
    {
        float t = alive.SecondsAt(hour);
        place.Stands(alive.life.people.ConvertAll(p => alive.life.Now(p, t)), t);
        var souls = new List<LivingSoul>();
        place.Near(place.Middle, 200f, souls);
        return souls;
    }

    [Test]
    public void EverybodyAtWorkHasASoundWhereTheyStand()
    {
        for (float hour = 8f; hour < 11f; hour += 0.25f)
            foreach (var s in At(hour).Where(s => s.crafts))
            {
                Assert.IsNotEmpty(LivingDeeds.RowsOf("home", s.does, false), s.does + " is silent");
                Assert.AreEqual(0f, (s.at - alive.life.Now(alive.life.people[s.id], place.Seconds).at).magnitude, 1.2f);
            }
    }

    [Test]
    public void OneInARingHasTheWordAndTheNightIsStill()
    {
        for (float hour = 18.5f; hour < 20f; hour += 0.1f)
        {
            At(hour);
            var speaking = place.Now.Where(n => n.speaks).GroupBy(n => n.stay.post.circle);
            foreach (var ring in speaking) Assert.AreEqual(1, ring.Count(), ring.Key);
        }
        Assert.IsEmpty(At(2f).Where(s => s.voice > 0f));
    }

    [Test]
    public void TheYardsLastMalletFallsBeforeTheFireIsRound()
    {
        var heard = new LivingHeard();
        var some = new List<LivedStroke>();
        int Mallets(float from, float to)
        {
            int n = 0;
            for (float h = from; h < to; h += 0.02f)
            {
                At(h);
                heard.Between(place, place.Middle, place.Seconds - 1.0, place.Seconds, some);
                n += some.Count(s => s.clip == "mallet");
            }
            return n;
        }
        Assert.Greater(Mallets(16f, 17.4f), 10);
        Assert.AreEqual(0, Mallets(17.6f, 19f));
    }

    [Test]
    public void SmallTalkIsTheirOwnAndNeverTheSameLineTwiceRunning()
    {
        var lines = place.Murmurs(20);
        Assert.AreEqual(20, lines.Count);
        Assert.Greater(lines.Select(l => l.mouth.seed).Distinct().Count(), 8);
        foreach (var l in lines) Assert.That(l.Seconds, Is.InRange(0.4f, 14f));
        string last = null;
        for (int k = 0; k < 200; k++)
        {
            string not = last;
            LivingTalk.Line(new LivingTalk.Speaker { id = 1, person = place.Persons[1], mouth = lines[0].mouth, beat = k }, not, out last);
            Assert.AreNotEqual(not, last);
        }
    }
}

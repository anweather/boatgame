// What the host tells of somebody talking, in one number and back (#1567, TalkPacked): every part as it was, at the ends of what each may be.
using NUnit.Framework;

public class TalkPackedTests
{
    [Test]
    public void EveryPartComesBackAsItWas()
    {
        foreach (int person in new[] { 0, 23, TalkPacked.MostPeople - 1 })
            foreach (int to in new[] { 0, 7, TalkPacked.MostPlayers - 1 })
                foreach (int kind in new[] { 0, 16, 102 })
                    foreach (int about in new[] { -1, 0, 40, TalkPacked.MostAbout - 2 })
                        foreach (bool read in new[] { false, true })
                            Assert.AreEqual((person, to, kind, about, read), TalkPacked.Open(TalkPacked.Pack(person, to, kind, about, read)));
    }
}

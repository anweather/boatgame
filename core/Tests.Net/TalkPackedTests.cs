// What the host tells of somebody talking, in one number and back (#1567, TalkPacked): every part as it was, at the ends of what each may be, the village among them; and it stays one number, whichever village it is of (#1724).
using NUnit.Framework;

public class TalkPackedTests
{
    [Test]
    public void EveryPartComesBackAsItWas()
    {
        foreach (int village in new[] { 0, 1, TalkPacked.MostVillages - 1 })
            foreach (int person in new[] { 0, 23, TalkPacked.MostPeople - 1 })
            foreach (int to in new[] { 0, 7, TalkPacked.MostPlayers - 1 })
                foreach (int kind in new[] { 0, 16, 102 })
                    foreach (int about in new[] { -1, 0, 40, TalkPacked.MostAbout - 2 })
                        foreach (bool read in new[] { false, true })
                            Assert.AreEqual((village, person, to, kind, about, read), TalkPacked.Open(TalkPacked.Pack(village, person, to, kind, about, read)));
    }

    [Test]
    public void OneLineOfATalkIsSixteenBytesWhicheverVillageItIsOf()
    {
        Assert.AreEqual(16, System.Runtime.InteropServices.Marshal.SizeOf(TalkPacked.Pack(1, 11, 3, 17, 40, true)) + sizeof(double));
        Assert.AreEqual(TalkPacked.Pack(0, 11, 3, 17, 40, true), TalkPacked.Pack(1, 11, 3, 17, 40, true) & ~(15ul << 44), "home's is the number it always was");
    }
}

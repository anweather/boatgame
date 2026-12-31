// The picture of the sand one lands on (LandingSand), kept on the disk after it was drawn once (brief 655): the same in every world, and six seconds of one core's work at every start. Its largest size is kept, and the smaller ones are halved from it as before.
using System.IO;

public static class LandingSandKept
{
    const string What = "the sand one lands on";

    public static byte[][] Levels()
    {
        if (!WorkKept.On) return LandingSand.Levels();
        string print = WorkKept.Print(What, null).Said();
        byte[] whole = null;
        if (WorkKept.Read(print, r => whole = Whole(r))) return LandingSand.Levels(whole);
        whole = LandingSand.Pixels();
        RockKept.Write(print, w => w.PutNearBytes(whole, LandingSand.Side, LandingSand.Channels));
        return LandingSand.Levels(whole);
    }

    static byte[] Whole(BinaryReader r)
    {
        var read = r.TakeNearBytes(LandingSand.Channels);
        return read.Length == LandingSand.Pictures * LandingSand.Side * LandingSand.Side * LandingSand.Channels ? read : throw new InvalidDataException("another picture of sand");
    }
}

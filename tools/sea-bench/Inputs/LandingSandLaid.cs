// The picture of the sand one lands on (LandingSand) as the benches' host takes it: every size of it as the card reads it once it is packed (or `whole`, as it was before 660), in 32-bit floats, the six pictures of a size after one another. `<bench's dll> landing-sand <file> [whole]` writes it; ../landing-sand.mjs keeps it.
using System;
using System.IO;
using System.Runtime.InteropServices;

public static class LandingSandLaid
{
    public static int Write(string file, bool whole = false)
    {
        using var to = File.Create(file);
        foreach (var level in whole ? LandingSand.Levels() : LandingSandPacked.Seen(LandingSandPacked.Of(LandingSand.Levels()))) to.Write(MemoryMarshal.AsBytes<float>(Array.ConvertAll(level, b => b / 255f)));
        using var kept = File.Create(file + ".whole");
        foreach (var level in LandingSand.Levels()) kept.Write(MemoryMarshal.AsBytes<float>(Array.ConvertAll(level.AsSpan(level.Length / LandingSand.Pictures * LandingSand.Shingle).ToArray(), b => b / 255f)));
        return 0;
    }
}

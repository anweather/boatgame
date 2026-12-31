// The picture of the sand one lands on (LandingSand) as the benches' host takes it: every size of it as the game hands them over, in 32-bit floats, the six pictures of a size after one another. `<bench's dll> landing-sand <file>` writes it; ../landing-sand.mjs keeps it.
using System;
using System.IO;
using System.Runtime.InteropServices;

public static class LandingSandLaid
{
    public static int Write(string file)
    {
        using var to = File.Create(file);
        foreach (var level in LandingSand.Levels()) to.Write(MemoryMarshal.AsBytes<float>(Array.ConvertAll(level, b => b / 255f)));
        return 0;
    }
}

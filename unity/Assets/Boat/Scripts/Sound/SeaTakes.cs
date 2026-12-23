// What each sound of the sea by ear plays (-ears): the banks cut from free recordings (their pieces' lengths in SeaPieces.cs, their makers in Assets/Resources/SoundParts/Sea/CREDITS.md), how loud, from how near and how far; a loop is mixed from its bank by the plain mixer (PartsMixer), a take is one piece of its bank picked by how often that sound has been heard, never the one before.
public static partial class SeaTakes
{
    public const string Folder = "SoundParts/Sea/";

    public readonly struct Takes
    {
        public readonly string bank;
        public readonly int[] lengths;
        public readonly float level, near, far;

        public Takes(string bank, int[] lengths, float level, float near, float far)
        {
            this.bank = bank;
            this.lengths = lengths;
            this.level = level;
            this.near = near;
            this.far = far;
        }

        public int Start(int take)
        {
            int at = 0;
            for (int i = 0; i < take; i++) at += lengths[i];
            return at;
        }
    }

    public static Takes Of(EarSound sound) => sound switch
    {
        EarSound.Lap => new("lap", LapPieces, 0.5f, 2.5f, 40f),
        EarSound.Slap => new("slap", SlapPieces, 0.85f, 3f, 60f),
        EarSound.Blow => new("blow", BlowPieces, 1f, 5f, 90f),
        EarSound.Suck => new("suck", SuckPieces, 0.5f, 2f, 30f),
        EarSound.Drip => new("drip", DripPieces, 0.6f, 1.5f, 20f),
        EarSound.Groan => new("groan", GroanPieces, 0.6f, 2f, 40f),
        EarSound.Knock => new("knock", KnockPieces, 0.7f, 2f, 45f),
        EarSound.Mast => new("mast", MastPieces, 0.8f, 2.5f, 50f),
        EarSound.Yard => new("groan", GroanPieces, 0.5f, 2f, 40f),
        EarSound.Block => new("block", BlockPieces, 0.45f, 1.5f, 30f),
        EarSound.Oar => new("mast", MastPieces, 0.45f, 1.5f, 25f),
        EarSound.Frame => new("frame", FramePieces, 0.8f, 3f, 30f),
        EarSound.Crack => new("crack", CrackPieces, 0.8f, 4f, 90f),
        EarSound.Fill => new("fill", FillPieces, 0.9f, 4f, 90f),
        _ => new("crest", CrestPieces, 0.9f, 9f, 120f),
    };

    public static int TakeOf(EarSound sound, int count)
    {
        int n = Of(sound).lengths.Length;
        if (n < 3) return count % n;
        int step = 1 + (int)(Seeded.Unit(2226, (int)sound) * (n - 1));
        while (Shares(step, n)) step = step % (n - 1) + 1;
        int first = (int)(Seeded.Unit(2225, (int)sound) * n) + count / n * step;
        return (first + count % n * step) % n;
    }

    static bool Shares(int a, int b)
    {
        while (b != 0) (a, b) = (b, a % b);
        return a > 1;
    }

    public const float Fade = 1.2f;

    public static PartsPlan Of(EarLoop loop) => loop switch
    {
        EarLoop.Breeze => new("breeze", BreezePieces, 31f, 1, Fade, 6f, 11f, 2221, 0.12f),
        EarLoop.Fresh => new("fresh", FreshPieces, 29f, 1, Fade, 6f, 11f, 2222, 0.12f),
        EarLoop.Gale or EarLoop.Coming => new("gale", GalePieces, 31f, 2, Fade, 6f, 11f, 2223, 0.12f),
        EarLoop.Storm => new("storm", StormPieces, 33f, 2, Fade, 6f, 11f, 2224, 0.12f),
        EarLoop.Ears => new("ears", EarsPieces, 37f, 1, Fade, 6f, 11f, 2225, 0.12f),
        EarLoop.Rigging => new("rigging", RiggingPieces, 29f, 1, Fade, 5f, 10f, 2226, 0.1f),
        EarLoop.Tops => new("tops", TopsPieces, 27f, 1, Fade, 6f, 11f, 2227, 0.1f),
        EarLoop.Chuckle => new("chuckle", ChucklePieces, 23f, 1, 0.7f, 4f, 9f, 2228, 0.12f),
        EarLoop.Wash => new("wash", WashPieces, 25f, 1, 0.8f, 5f, 10f, 2229, 0.12f),
        EarLoop.Hiss => new("hiss", HissPieces, 23f, 1, Fade, 5f, 10f, 2230, 0.12f),
        EarLoop.Below => new("below", BelowPieces, 31f, 1, Fade, 6f, 11f, 2231, 0.12f),
        _ => new("flutter", FlutterPieces, 21f, 1, 0.4f, 3f, 7f, 2232, 0.12f),
    };

    public static bool Wide(EarLoop loop) => loop <= EarLoop.Storm;

    public const float NearOfALoop = 8f, FarOfALoop = 120f, Broad = 0.75f;
}

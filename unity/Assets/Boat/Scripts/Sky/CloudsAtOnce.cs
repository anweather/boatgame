// Clouds whole at once (brief 579; off, -clouds-at-once turns it on): what comes into sight as one turns the head, or as land lets go of it, was a wide blur that took the same small share of each new frame as a cloud long looked at, so it stayed soft for a third of a second at 60 frames and over half a second at 120, and a slow turn kept every cloud soft. On, each dot keeps how often it was worked out and takes the mean of those times until there are enough, and until then no dot stands alone, lighter or darker than all eight round it; what a dot may keep is bounded smoothly from one traced dot to the next, not by whole blocks, which stood as square steps where thin cloud ends; the picture kept is carried along sharp as the view moves; and a dot beside those left out behind land is left out too, for it was mixed with nothing and stood as a dark line. A compiled form of the clouds' gathering (Shaders/CloudPass.shader Resolve), with one number more kept beside the rays. docs/research/looks/clouds-in-motion/README.md.
public static class CloudsAtOnce
{
    public const string Flag = "-clouds-at-once", Keyword = "SKY_AT_ONCE";

    public static readonly bool On = CommandLine.Has(Flag);
}

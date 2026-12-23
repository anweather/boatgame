// How loud each kind of sound is against the way its recipe gives it, one plain number a kind (-ears, brief 221): the bench's sliders write these (tools/sound/hear.mjs, Keep); without the switch every one is 1 and nothing is changed.
public static class EarLevels
{
    public const float Wind = 1f;
    public const float Sea = 1f;
    public const float Hull = 1f;
    public const float Rain = 1f;
    public const float Creak = 1f;
    public const float Whirlpool = 1f;
    public const float Motor = 1f;
    public const float Landing = 1f;
    public const float Surf = 1f;
    public const float Falls = 1f;
    public const float Stream = 1f;
    public const float Fire = 1f;
    public const float Wood = 1f;
    public const float Birds = 1f;
    public const float Steps = 1f;
    public const float Oars = 1f;
    public const float Sail = 1f;
    public const float Water = 1f;
    public const float Anchor = 1f;
    public const float Logs = 1f;
    public const float Under = 1f;
    public const float Thunder = 1f;
    public const float Town = 1f;
    public const float Knocks = 1f;

    public static float Of(string group) => NewSounds.Ears ? Kept(group) : 1f;

    static float Kept(string group) => group switch
    {
        "Wind" => Wind,
        "Sea" => Sea,
        "Hull" => Hull,
        "Rain" => Rain,
        "Creak" => Creak,
        "Whirlpool" => Whirlpool,
        "Motor" => Motor,
        "Landing" => Landing,
        "Surf" => Surf,
        "Falls" => Falls,
        "Stream" => Stream,
        "Fire" => Fire,
        "Wood" => Wood,
        "Birds" => Birds,
        "Steps" => Steps,
        "Oars" => Oars,
        "Sail" => Sail,
        "Water" => Water,
        "Anchor" => Anchor,
        "Logs" => Logs,
        "Under" => Under,
        "Thunder" => Thunder,
        "Town" => Town,
        "Door" or "Peg" or "Pole" => Knocks,
        _ => 1f,
    };
}

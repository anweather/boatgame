using UnityEngine;

// Where the moon stands in its month when a new game begins (GLOSSARY: moon; D15, #1632): days into the month of eight that the world's first midnight has, one number among the weather's settings, so a new game takes NewGame, a save keeps its own, the host's is everyone's, and a save from before this has nought, the moon it always had. NewGame puts a moon near full over the first evening, so the first crossing by night is moonlit, and one that rises later over each night after; the first night with no moon is the fifth (docs/design/studies/nights-one-can-play/). The sky asks Month and nothing else does.
public static class MoonStart
{
    public const float NewGame = 6.5f, MonthDays = 8f;

    public static readonly WeatherSetting Days = new("moonStart", NewGame, 0f, MonthDays, "days into the moon's month of eight at the world's first midnight (0 a full moon, 4 none)", "moon {0:0.#}", 0.5f);

    public static float Month(double days, float monthDays, PaceSettings pace) => (float)((days + pace[Days]) / monthDays % 1.0);

    public sealed class Dial : WeatherKind
    {
        public override string Name => "moon";

        public override int Order => 96;

        public override WeatherSetting[] Settings => new[] { Days };

        public override bool Given(PaceSettings pace) => true;

        public override float Here(int seed, Vector2 place, double world, PaceSettings pace, float hourShift, WeatherCells.Systems s) => 0f;
    }
}

using System.Collections.Generic;

// What the old man in the last boat calls over the dark water, without a word (-last-boat; LastBoatSigns.Calls): long and rising when he sees nothing, two and a question with one lamp, one short while the two draw together, three quick and climbing when he has the line, two hard and falling where it breaks, low and easy once he is inside, and a long one down as he steps out. The same mouth as by the fire, only thrown farther (Carries).
public static class LastBoatVoice
{
    public const float Carries = 14f;

    static readonly HumNote[] none = { };
    static readonly HumNote[] where = { new(0f, 0.5f, 0.95f, 0.8f, true, false, 'h', 'o'), new(0.55f, 1.1f, 1.25f, 1f, true, true, 'h', 'o') };
    static readonly HumNote[] again = { new(0f, 0.35f, 1f, 0.9f, true, false, 'h', 'e'), new(0.5f, 0.6f, 1.3f, 0.9f, false, true, 'y', 'a') };
    static readonly HumNote[] nearly = { new(0f, 0.45f, 1.1f, 0.8f, true, true, 'm', 'a') };
    static readonly HumNote[] yes = { new(0f, 0.2f, 1.05f, 0.9f, true, false, 'h', 'a'), new(0.28f, 0.2f, 1.2f, 0.9f, true, false, 'h', 'a'), new(0.56f, 0.55f, 1.4f, 1f, true, true, 'y', 'e') };
    static readonly HumNote[] no = { new(0f, 0.3f, 1.2f, 1f, true, false, 'n', 'o'), new(0.42f, 0.6f, 0.8f, 1f, true, true, 'n', 'o') };
    static readonly HumNote[] home = { new(0f, 0.3f, 1f, 0.6f, true, false, 'm', 'o'), new(0.36f, 0.25f, 0.92f, 0.5f, false, false, 'l', 'a'), new(0.7f, 0.5f, 0.86f, 0.6f, true, true, 'm', 'a') };
    static readonly HumNote[] there = { new(0f, 0.9f, 1.15f, 0.7f, true, false, 'a', 'a'), new(1f, 0.8f, 0.8f, 0.6f, true, true, 'h', 'a') };

    public static IReadOnlyList<HumNote> Notes(BoatCall call) => call switch
    {
        BoatCall.Where => where,
        BoatCall.Again => again,
        BoatCall.Nearly => nearly,
        BoatCall.Yes => yes,
        BoatCall.No => no,
        BoatCall.Home => home,
        BoatCall.There => there,
        _ => none,
    };
}

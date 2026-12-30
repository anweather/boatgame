using UnityEngine;

// The Valley Island's ground in the colours of what grows on it (#1770, ValleyLife), near and from afar: tall grass gone yellow, close green turf where the deer graze, brown under the wood, rushes in the wet, rubble where scree ends.
public sealed partial class ValleyLife
{
    static readonly Color Trefoil = new(0.50f, 0.56f, 0.23f), Tall = new(0.60f, 0.58f, 0.31f), Close = new(0.40f, 0.57f, 0.26f), Lush = new(0.33f, 0.50f, 0.22f), Mould = new(0.35f, 0.35f, 0.21f), Rush = new(0.45f, 0.47f, 0.24f), Thorny = new(0.38f, 0.46f, 0.25f), Rubble = new(0.46f, 0.44f, 0.37f);

    public Color Covered(MadeLook look, Color colour, Vector2 p)
    {
        if (look is not (MadeLook.Low or MadeLook.Mid or MadeLook.High or MadeLook.Field)) return colour;
        var said = grown.At(p);
        if (!said.any) return colour;
        float wide = PlantFields.At(Seed, 1, p, PlantFields.Wide), bed = PlantFields.At(Seed, 3, p, PlantFields.Bed), arm = Arm(p), damp = Mathf.Max(PlantFields.Step(0.42f, 0.7f, wet[p]), arm);
        colour = said.grows switch
        {
            Grows.Meadow => Color.Lerp(Color.Lerp(Color.Lerp(colour, Close, 0.7f * said.grazed), Trefoil, 0.6f * PlantFields.Step(0.52f, 0.68f, PlantFields.At(Seed, 2, p, PlantFields.Glade)) * PlantFields.Step(0.3f, 0.6f, bed)), Tall, (1f - said.grazed) * 0.75f * PlantFields.Step(0.36f, 0.6f, wide) * PlantFields.Step(0.25f, 0.55f, bed)),
            Grows.Wood => Color.Lerp(colour, Mould, 0.5f + 0.3f * PlantFields.Step(0.35f, 0.6f, bed)),
            Grows.Scrub => Color.Lerp(colour, Thorny, 0.7f),
            Grows.Reed => Color.Lerp(colour, Rush, 0.8f),
            _ => colour,
        };
        colour = Color.Lerp(colour, Rush, 0.55f * arm * PlantFields.Step(0.3f, 0.6f, bed));
        colour = Color.Lerp(colour, Lush, 0.6f * damp * (said.grows == Grows.Reed ? 0.3f : 1f));
        return Color.Lerp(colour, Rubble, 0.75f * scree[p] * PlantFields.Step(0.34f, 0.6f, bed));
    }
}

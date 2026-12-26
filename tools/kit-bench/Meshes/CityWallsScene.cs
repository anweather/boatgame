// A city's wall in each substance beside the substance's own swatch (city-walls): over, a board of the look laid by the kit as a city lays it; under, the same board in the plain colour the material library gives the look; two rows of them in one light, so a wall that is drawn darker than its swatch shows at once.
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public sealed class CityWallsScene : IScene
{
    public const string Key = "city-walls";
    const float Wide = 1f, Gap = 0.12f, High = 1f, Thick = 0.1f, Rows = 2.35f;
    const int Across = 10;

    public static readonly string[] Looks =
    {
        CityLooks.WornPlank, CityLooks.FreshPlank, CityLooks.Tarred, CityLooks.Log, CityLooks.Rope, CityLooks.Thatch, CityLooks.Mat, CityLooks.Cloth, CityLooks.SailLook, "stilt.nipa",
        "bone.kelp", "bone.rye", "bone.baleen", "bone.vertebra", "chalk.straw", "chalk.oak", "chalk.ash", "chalk.wool", "chalk.flint", "chalk.sarsen",
    };

    readonly Dictionary<string, Scene.Plain> swatches = new();
    public readonly KitMesh whole = new();
    public readonly Vector3 eye = new(Across * (Wide + Gap) * 0.5f, 2.3f, -10f), at = new(Across * (Wide + Gap) * 0.5f, 2.3f, 0f);

    public IEnumerable<Scene.Plain> Plains => swatches.Values;

    public CityWallsScene()
    {
        var r = new KitRecipe("walls", "boards", BuildingRole.Furniture, true, Across * (Wide + Gap), Thick, 0) { Bones = BoneForm.Plain };
        for (int i = 0; i < Looks.Length; i++)
        {
            float x = i % Across * (Wide + Gap), y = (1 - i / Across) * Rows + High;
            r.Box(Looks[i], new Vector3(x, y, 0f), new Vector3(x + Wide, y + High, Thick));
            var k = swatches[Looks[i]] = new Scene.Plain { look = "swatch " + Looks[i], paint = KitMesh.PaintOf(Looks[i]), even = true, colour = KitMesh.ColourOf(Looks[i]) };
            Vector3 a = new(x, y - High, 0f), b = new(x, y, 0f), c = new(x + Wide, y, 0f), d = new(x + Wide, y - High, 0f), n = Vector3.back;
            k.Face(a, b, c, n, n, n);
            k.Face(a, c, d, n, n, n);
        }
        whole.Add(r, Vector3.zero, Quaternion.identity);
    }
}

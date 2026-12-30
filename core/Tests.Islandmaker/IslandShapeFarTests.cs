using NUnit.Framework;
using UnityEngine;

// What an island's shape answers without working out its shore (#1770) is what it answers when it does: the bed far out at sea, and the noise once its grains are kept.
public sealed class IslandShapeFarTests
{
    static IslandShape Made(Landform form, int seed, bool worn)
    {
        var recipe = IslandRecipe.Of(Biomes.Find("moor"), seed, IslandScale.Large);
        recipe.form = form;
        if (!worn) return new IslandShape(recipe);
        recipe.Aged();
        YoungLand.Know(recipe);
        return new IslandShape(recipe);
    }

    [Test]
    public void TheBedFarOutIsTheOneTheShoreWouldGive([Values(Landform.Dome, Landform.Twins, Landform.Crescent, Landform.Ridge)] Landform form, [Values(1, 2, 3)] int seed, [Values] bool worn)
    {
        var shape = Made(form, seed, worn);
        float reach = shape.recipe.radius * shape.recipe.stretch * 2.2f + 700f;
        for (float z = -reach; z <= reach; z += reach / 40f)
            for (float x = -reach; x <= reach; x += reach / 40f)
            {
                var p = new Vector2(x, z);
                Assert.That(shape.Natural(p, out _, out _, false), Is.EqualTo(shape.Natural(p, out _, out _)), $"{p}");
            }
    }

    [Test]
    public void TheNoiseIsTheSameOnceItsGrainsAreKept()
    {
        var often = Made(Landform.Dome, 5, true);
        for (int k = 0; k < 30000; k++) often.Noise(new Vector2(k % 173 * 0.31f, k / 173 * 0.27f));
        var fresh = Made(Landform.Dome, 5, true);
        for (int k = 0; k < 3000; k++)
        {
            var p = new Vector2(k % 53 * 7.9f - 60f, k / 53 * 5.3f - 60f);
            Assert.That(often.Noise(p), Is.EqualTo(fresh.Noise(p)), $"{p}");
        }
    }
}

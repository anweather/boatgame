// What a city of lashed ships lets go of once it is drawn (brief 660): no shape of a ship is held by anybody, her recipes keep nothing of what was grown for her hull, and how far one is from her is answered as before.
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class ShipsLetGoTests
{
    [Test]
    public void OnceDrawnAShipKeepsNoneOfItsShapes()
    {
        var recipe = HulkRecipe.Kept("hulks");
        var made = HulkBodies.Of(new HulkCity(FreshIsland.Shape(recipe.land, recipe.seed), GroundLayers.WeatherFrom(recipe.seed), recipe.seed, recipe), null);
        var one = made.bodies.First(b => b.kind == ShipBodyKind.Ship);
        made.bodies.RemoveAll(b => b != one);
        var laid = new ShipsLaid(made, false);
        var drawn = laid.bodies[0];
        var shapes = drawn.whole.skins.Concat(drawn.plain.skins).Concat(drawn.rooms.skins).Select(s => new System.WeakReference(s)).ToList();
        float off = laid.Off(new Vector2(drawn.Middle.x + 60f, drawn.Middle.z));
        Assert.Greater(shapes.Count, 10);
        foreach (var m in new[] { drawn.whole, drawn.plain, drawn.rooms }) m.LetGo();
        laid.LetMakingGo();
        for (int k = 0; k < 2; k++)
        {
            System.GC.Collect();
            System.GC.WaitForPendingFinalizers();
        }
        Assert.LessOrEqual(shapes.Count(s => s.IsAlive), 1, "what nobody draws any more is still held");
        Assert.IsEmpty(one.parts.SelectMany(p => p.recipe.grown));
        Assert.AreEqual(off, laid.Off(new Vector2(drawn.Middle.x + 60f, drawn.Middle.z)));
    }
}

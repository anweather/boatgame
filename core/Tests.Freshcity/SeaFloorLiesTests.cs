using System.Linq;
using NUnit.Framework;
using UnityEngine;

// What the sea is told of its floor (SeaFloorLies, #1819), on the chalk city's own island: gravel and mud where the sum laid them under the sea, nothing on high ground, no hard edge from one point to the next, the mark beside it wherever anything lies, and no picture at all for an island without.
public sealed class SeaFloorLiesTests
{
    sealed class Ground : ILeftByWater
    {
        public bool InWater(Vector2 local) => false;

        public Vector2 Open(Vector2 local) => Vector2.zero;

        public System.Collections.Generic.IReadOnlyList<Vector3> Channels => System.Array.Empty<Vector3>();

        public void OpenLooks(out Color gravel, out Color mud, out Color water) => gravel = mud = water = default;

        public WaterLeft left;

        public bool Left => left != null;
        public Color LeftOver(Vector2 local, MadeLook look, Color drawn, ref float sand, out Vector2 lies)
        {
            lies = Vector2.zero;
            return drawn;
        }
        public System.Collections.Generic.IReadOnlyList<Vector3> StonesLeft => left.stones;
        public DirtAt Lies(Vector2 local) => left.At(local);
        public float OpenMud(Vector2 local) => left.Mud(local);
        public float KeptBare(Vector2 local) => left.Bare(local);
    }

    [Test]
    public void TheSeaIsToldWhatLiesOnItsFloorAndNothingElse()
    {
        var recipe = CityRecipes.Kept("chalk");
        recipe.land.DirtStays = true;
        var land = new FreshLand(FreshIsland.Shape(recipe.land, recipe.seed), new Vector2(0.6f, 0.8f), recipe);
        int n = land.worn.wide;
        float cell = land.worn.cell, half = (n - 1) * cell * 0.5f;
        var lies = SeaFloorLies.Of(new Ground { left = land.left }, land.worn.v, n, cell, half);
        Assert.That(SeaFloorLies.Of(new Ground(), land.worn.v, n, cell, half), Is.Null);
        Assert.That(SeaFloorLies.Of(null, land.worn.v, n, cell, half), Is.Null);
        int gravel = 0, mud = 0, bare = 0, steps = 0;
        for (int k = 0; k < n * n; k++)
        {
            float h = land.worn.v[k];
            int both = lies[k * 2] + lies[k * 2 + 1];
            if (h > SeaFloorLies.Highest + 8f) Assert.That(both, Is.LessThan(200));
            if (h > 0f) continue;
            if (lies[k * 2] > 128) gravel++;
            if (lies[k * 2 + 1] > 128) mud++;
            if (both == 0) bare++;
            if (both > 5) Assert.That(SeaFloorLies.Near(lies, n, k));
            if (k % n < n - 1 && Mathf.Abs(lies[k * 2] - lies[k * 2 + 2]) > 140) steps++;
        }
        Assert.That(new[] { gravel, mud, bare }, Is.All.GreaterThan(500));
        Assert.That(steps, Is.LessThan(n / 10), "hard edges");
    }
}

// The rocks at sea (start file 8), asked whether they hold a player (brief 601): a sample of every form a rock has, a few seeds of each, stood in rows on deep water by the very triangles the game collides with (SeaRockDrawn's middle fineness); one swims to them, hauls out, climbs about and gets off again.
using System;
using UnityEngine;

public static class HeldSea
{
    const int Seeds = 10;
    const float Apart = 56f, Floor = -30f, Round = 28f;

    public static HeldPlaces.Asked Rocks(int world, float cell)
    {
        var forms = (SeaRockForm[])Enum.GetValues(typeof(SeaRockForm));
        var a = new HeldPlaces.Asked { name = $"world {world}, {Seeds} rocks at sea of each of {forms.Length} forms", cell = cell, lo = Vector2.one * -Round, hi = new Vector2(Seeds * Apart, forms.Length * Apart) - Vector2.one * Round, ground = (_, _) => Floor };
        var solids = new HeldPlaces.Solid[forms.Length * Seeds];
        System.Threading.Tasks.Parallel.For(0, solids.Length, k =>
        {
            int f = k / Seeds, own = world * 7 + k * 31;
            var part = new SeaRockMade(forms[f], (SeaStone)(k % SeaStones.Count), own).levels[1];
            solids[k] = new HeldPlaces.Solid($"{forms[f]} {own}");
            solids[k].Mesh(Array.ConvertAll(part.corners, c => c.at), part.tris, new Vector3(k % Seeds * Apart, 0f, f * Apart));
        });
        a.solids.AddRange(solids);
        return a;
    }
}

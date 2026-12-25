using System.Collections.Generic;
using UnityEngine;

// The plant kit (F60; docs/design/studies/island-flora/, after the furniture kit's ThingKit): one plain recipe for each flora kind (the home island's eight and the study's first 27 new ones), and the variations a plant of it is made in: young (small, no flowers, more new leaves), old (full height, wider, more dead leaves, more lean), flowering (for a kind with flowers or fruit) and wind-combed (short, top sloped up away from the wind, small leaves, its undersides flashing). Lean is in degrees, positive away from the wind (inland), negative toward the sea.
public static class PlantKit
{
    static readonly PlantRecipe[] Recipes = Make();

    public static PlantRecipe Of(FloraKind k) => Recipes[(int)k];

    public static IEnumerable<PlantRecipe> All() => Recipes;

    public static PlantVariation[] Variations(FloraKind k) => Of(k).Blooms
        ? new[] { PlantVariation.Young, PlantVariation.Old, PlantVariation.Flowering, PlantVariation.WindCombed }
        : new[] { PlantVariation.Young, PlantVariation.Old, PlantVariation.WindCombed };

    public static IEnumerable<PlantShape> Every()
    {
        foreach (var r in Recipes)
            foreach (var v in Variations(r.kind)) yield return Make(r.kind, v);
    }

    public static PlantShape Make(FloraKind k, PlantVariation v)
    {
        var r = Of(k);
        var s = new PlantShape
        {
            recipe = r,
            variation = v,
            height = r.Middle,
            crownDeep = r.crownDeep,
            lean = r.lean,
            leafScale = 1f,
            flowerShare = r.flowerShare,
            fruitShare = r.fruitShare,
            deadShare = r.deadShare,
            newShare = r.newShare,
            undersideShare = r.undersideShare,
            stems = Mathf.RoundToInt((r.stemsFrom + r.stemsTo) * 0.5f),
            branches = r.branches,
        };
        float wide = 1f;
        switch (v)
        {
            case PlantVariation.Young:
                s.height = r.heightFrom;
                wide = 0.8f;
                s.flowerShare = 0f;
                s.fruitShare = 0f;
                s.deadShare = r.deadShare * 0.3f;
                s.newShare = Mathf.Min(0.6f, r.newShare * 2f + 0.1f);
                s.stems = r.stemsFrom;
                s.branches = Mathf.Max(r.branches > 0 ? 1 : 0, r.branches - 1);
                s.leafScale = 0.85f;
                s.lean = r.lean * 0.5f;
                break;
            case PlantVariation.Old:
                s.height = r.heightTo;
                wide = 1.15f;
                s.deadShare = Mathf.Min(0.5f, r.deadShare * 1.8f + 0.05f);
                s.newShare = r.newShare * 0.5f;
                s.stems = r.stemsTo;
                s.branches = r.branches > 0 ? r.branches + 1 : 0;
                s.lean = r.lean * 1.5f;
                break;
            case PlantVariation.Flowering:
                s.height = Mathf.Lerp(r.heightFrom, r.heightTo, 0.65f);
                if (FloraPalette.Of(k).Flowers) s.flowerShare = Mathf.Max(r.flowerShare, 0.3f);
                if (FloraPalette.Of(k).Fruits) s.fruitShare = Mathf.Max(r.fruitShare, 0.15f);
                break;
            case PlantVariation.WindCombed:
                s.height = Mathf.Lerp(r.heightFrom, r.heightTo, 0.35f) * 0.75f;
                wide = 1.3f;
                s.comb = 0.7f;
                s.lean = r.lean + 12f;
                s.leafScale = 0.75f;
                s.undersideShare = Mathf.Min(0.5f, r.undersideShare * 2f);
                s.deadShare = Mathf.Min(0.5f, r.deadShare + 0.05f);
                break;
        }
        s.crownWide = s.height * r.crownShare * wide;
        return s;
    }

    static PlantRecipe R(FloraKind kind, PlantCrown crown, PlantTrunk trunk, LeafShape leaf, float leafLong, float leafWide, FloraHabit habit,
        float heightFrom, float heightTo, float crownShare, float crownDeep, FloraZone zone, float bandFrom, float bandTo, string where) => new()
    {
        kind = kind,
        crown = crown,
        trunk = trunk,
        leaf = leaf,
        leafLong = leafLong,
        leafWide = leafWide,
        habit = habit,
        heightFrom = heightFrom,
        heightTo = heightTo,
        crownShare = crownShare,
        crownDeep = crownDeep,
        zone = zone,
        bandFrom = bandFrom,
        bandTo = bandTo,
        where = where,
    };

    static PlantRecipe[] Make()
    {
        var all = new PlantRecipe[FloraKinds.All.Length];
        void Add(PlantRecipe r) => all[(int)r.kind] = r;

        var palm = R(FloraKind.CoconutPalm, PlantCrown.Feather, PlantTrunk.Leaning, LeafShape.Feather, 4.5f, 0.9f, FloraHabit.Grove,
            2.2f, 13f, 0.55f, 0.3f, FloraZone.Lowland, 0f, 1f, "groves through the lowland, old in the middle and young round the edge; lone palms lean over the sand at the strand's top");
        palm.also = new[] { FloraZone.SaltScrub, FloraZone.VillageGardens };
        palm.lean = -8f;
        palm.deadShare = 0.12f;
        palm.newShare = 0.08f;
        palm.fruitShare = 0.1f;
        palm.undersideShare = 0.2f;
        Add(palm);

        var vine = R(FloraKind.BeachVine, PlantCrown.Mat, PlantTrunk.Runners, LeafShape.Oval, 0.07f, 0.05f, FloraHabit.Mat,
            0.08f, 0.18f, 10f, 1f, FloraZone.Strand, 0.5f, 1f, "where the grass begins over the sand, runners turned downhill onto it");
        vine.deadShare = 0.08f;
        Add(vine);

        var tuft = R(FloraKind.SeaGrassTuft, PlantCrown.Tussock, PlantTrunk.None, LeafShape.Blade, 0.4f, 0.01f, FloraHabit.Scatter,
            0.3f, 0.7f, 1.2f, 1f, FloraZone.Strand, 0.2f, 0.7f, "dry upper beach, 0.4 m above the wrack");
        tuft.deadShare = 0.3f;
        Add(tuft);

        var bush = R(FloraKind.Bush, PlantCrown.Mound, PlantTrunk.Canes, LeafShape.Oval, 0.12f, 0.055f, FloraHabit.Clump,
            0.6f, 1.4f, 1.6f, 0.85f, FloraZone.SaltScrub, 0.3f, 1f, "behind the beach, within 3 m of high water, where green enough");
        bush.stemsFrom = 4;
        bush.stemsTo = 7;
        bush.deadShare = 0.06f;
        bush.newShare = 0.08f;
        bush.fruitShare = 0.04f;
        Add(bush);

        var flowering = R(FloraKind.FloweringBush, PlantCrown.Mound, PlantTrunk.Canes, LeafShape.Oval, 0.12f, 0.055f, FloraHabit.Clump,
            0.6f, 1.4f, 1.6f, 0.85f, FloraZone.SaltScrub, 0.4f, 1f, "as the bush, in a patch of the scrub");
        flowering.stemsFrom = 4;
        flowering.stemsTo = 7;
        flowering.flowerShare = 0.15f;
        flowering.deadShare = 0.05f;
        flowering.newShare = 0.08f;
        Add(flowering);

        var screw = R(FloraKind.Screwpine, PlantCrown.Tuft, PlantTrunk.Stilted, LeafShape.Strap, 1.2f, 0.06f, FloraHabit.Clump,
            3f, 6f, 0.8f, 0.4f, FloraZone.SaltScrub, 0.6f, 1f, "the second wall behind the naupaka, mixed with coconuts; on dry slopes too");
        screw.also = new[] { FloraZone.Lowland };
        screw.branches = 2;
        screw.deadShare = 0.2f;
        screw.fruitShare = 0.1f;
        screw.flowerShare = 0.05f;
        Add(screw);

        var fern = R(FloraKind.Fern, PlantCrown.Fronds, PlantTrunk.None, LeafShape.Pinnate, 0.8f, 0.25f, FloraHabit.Clump,
            0.5f, 1.1f, 1.5f, 1f, FloraZone.Lowland, 0.3f, 1f, "lush hollows and under the palms' crowns");
        fern.also = new[] { FloraZone.StreamBank };
        fern.deadShare = 0.15f;
        fern.newShare = 0.05f;
        Add(fern);

        var thicket = R(FloraKind.Thicket, PlantCrown.Mound, PlantTrunk.Canes, LeafShape.Oval, 0.1f, 0.05f, FloraHabit.Clump,
            1.2f, 2.5f, 1.7f, 0.9f, FloraZone.StreamBank, 0.3f, 1f, "the lushest, least dry hollows");
        thicket.stemsFrom = 6;
        thicket.stemsTo = 10;
        thicket.deadShare = 0.08f;
        Add(thicket);

        var naupaka = R(FloraKind.Naupaka, PlantCrown.Mound, PlantTrunk.Canes, LeafShape.Spoon, 0.15f, 0.06f, FloraHabit.Hedge,
            1f, 3f, 1.8f, 0.9f, FloraZone.SaltScrub, 0f, 0.6f, "an unbroken hedge at the top of every beach, the first wall of green behind the sand, a ramp rising inland");
        naupaka.stemsFrom = 5;
        naupaka.stemsTo = 9;
        naupaka.flowerShare = 0.08f;
        naupaka.fruitShare = 0.04f;
        naupaka.deadShare = 0.04f;
        naupaka.newShare = 0.1f;
        Add(naupaka);

        var glory = R(FloraKind.MorningGlory, PlantCrown.Mat, PlantTrunk.Runners, LeafShape.Hoof, 0.08f, 0.07f, FloraHabit.Mat,
            0.1f, 0.3f, 8f, 1f, FloraZone.Strand, 0.3f, 1f, "mats from the hedge's foot, long single runners fanning down the sand toward the sea");
        glory.flowerShare = 0.12f;
        glory.deadShare = 0.06f;
        Add(glory);

        var helio = R(FloraKind.TreeHeliotrope, PlantCrown.Umbrella, PlantTrunk.Gnarled, LeafShape.Spoon, 0.15f, 0.06f, FloraHabit.Lone,
            3f, 6f, 1.5f, 0.5f, FloraZone.SaltScrub, 0.1f, 0.5f, "lone or in twos standing inside the naupaka, right in the spray, and on rocky points");
        helio.branches = 4;
        helio.flowerShare = 0.08f;
        helio.deadShare = 0.05f;
        helio.lean = 6f;
        Add(helio);

        var almond = R(FloraKind.TropicalAlmond, PlantCrown.Tiers, PlantTrunk.Single, LeafShape.Spoon, 0.2f, 0.11f, FloraHabit.Lone,
            10f, 20f, 1.1f, 0.6f, FloraZone.SaltScrub, 0.7f, 1f, "lone at the top of the sand behind the scrub, and in the village; a red carpet under it");
        almond.also = new[] { FloraZone.VillageGardens };
        almond.branches = 4;
        almond.deadShare = 0.15f;
        almond.fruitShare = 0.04f;
        almond.flowerShare = 0.03f;
        Add(almond);

        var mahogany = R(FloraKind.BeachMahogany, PlantCrown.Dome, PlantTrunk.Leaning, LeafShape.Oval, 0.15f, 0.08f, FloraHabit.Row,
            8f, 16f, 1.2f, 0.55f, FloraZone.SaltScrub, 0.3f, 0.7f, "lone and in rows along the shore, leaning low over the beach on the sea side");
        mahogany.branches = 4;
        mahogany.lean = -18f;
        mahogany.flowerShare = 0.06f;
        mahogany.fruitShare = 0.05f;
        mahogany.deadShare = 0.04f;
        Add(mahogany);

        var bread = R(FloraKind.Breadfruit, PlantCrown.Dome, PlantTrunk.Single, LeafShape.Lobed, 0.45f, 0.35f, FloraHabit.Lone,
            12f, 18f, 0.9f, 0.65f, FloraZone.VillageGardens, 0f, 1f, "one beside most huts, a few in the lowland");
        bread.also = new[] { FloraZone.Lowland };
        bread.branches = 4;
        bread.fruitShare = 0.06f;
        bread.deadShare = 0.05f;
        Add(bread);

        var ti = R(FloraKind.Ti, PlantCrown.Tuft, PlantTrunk.Canes, LeafShape.Strap, 0.45f, 0.1f, FloraHabit.Row,
            2f, 4f, 0.35f, 0.25f, FloraZone.VillageGardens, 0f, 1f, "rows along the village's ways, round the huts and at the shrine; red, maroon and green");
        ti.stemsFrom = 1;
        ti.stemsTo = 4;
        ti.flowerShare = 0.04f;
        ti.deadShare = 0.08f;
        Add(ti);

        var croton = R(FloraKind.Croton, PlantCrown.Mound, PlantTrunk.Canes, LeafShape.Oval, 0.2f, 0.06f, FloraHabit.Row,
            1f, 3f, 0.9f, 0.8f, FloraZone.VillageGardens, 0.2f, 0.8f, "hedges and border rows by some huts and the graves");
        croton.stemsFrom = 2;
        croton.stemsTo = 5;
        croton.deadShare = 0.04f;
        Add(croton);

        var hibiscus = R(FloraKind.RedHibiscus, PlantCrown.Mound, PlantTrunk.Canes, LeafShape.Oval, 0.1f, 0.07f, FloraHabit.Lone,
            2f, 5f, 0.9f, 0.85f, FloraZone.VillageGardens, 0.1f, 0.9f, "at hut corners and along fences");
        hibiscus.stemsFrom = 3;
        hibiscus.stemsTo = 6;
        hibiscus.flowerShare = 0.1f;
        hibiscus.deadShare = 0.04f;
        Add(hibiscus);

        var frangipani = R(FloraKind.Frangipani, PlantCrown.Candelabra, PlantTrunk.Forked, LeafShape.Oval, 0.3f, 0.09f, FloraHabit.Lone,
            3f, 8f, 1.1f, 0.5f, FloraZone.VillageGardens, 0.4f, 0.6f, "by the meeting place and the graves, flowers fallen under it");
        frangipani.branches = 5;
        frangipani.flowerShare = 0.25f;
        frangipani.deadShare = 0.04f;
        Add(frangipani);

        var banana = R(FloraKind.Banana, PlantCrown.Paddles, PlantTrunk.FalseStem, LeafShape.Paddle, 2.4f, 0.5f, FloraHabit.Clump,
            3f, 6f, 0.9f, 0.5f, FloraZone.VillageGardens, 0.6f, 1f, "clumps of stems in damp ground behind the huts");
        banana.also = new[] { FloraZone.StreamBank };
        banana.stemsFrom = 2;
        banana.stemsTo = 5;
        banana.deadShare = 0.25f;
        banana.flowerShare = 0.05f;
        banana.fruitShare = 0.05f;
        Add(banana);

        var hau = R(FloraKind.BeachHibiscus, PlantCrown.Umbrella, PlantTrunk.Gnarled, LeafShape.Heart, 0.13f, 0.12f, FloraHabit.Clump,
            4f, 8f, 1.6f, 0.75f, FloraZone.StreamBank, 0f, 0.5f, "tangles in the wettest hollows nearest the shore, branches arching down and rooting");
        hau.branches = 5;
        hau.flowerShare = 0.08f;
        hau.deadShare = 0.05f;
        hau.undersideShare = 0.25f;
        Add(hau);

        var kukui = R(FloraKind.Kukui, PlantCrown.Dome, PlantTrunk.Single, LeafShape.Lobed, 0.15f, 0.12f, FloraHabit.Grove,
            10f, 18f, 1f, 0.6f, FloraZone.StreamBank, 0.4f, 1f, "groves filling the gully sides, a pale frosty streak from the sea");
        kukui.branches = 4;
        kukui.flowerShare = 0.04f;
        kukui.fruitShare = 0.03f;
        kukui.undersideShare = 0.25f;
        Add(kukui);

        var ginger = R(FloraKind.Ginger, PlantCrown.Paddles, PlantTrunk.Canes, LeafShape.Oval, 0.5f, 0.1f, FloraHabit.Clump,
            1.5f, 3f, 0.7f, 0.75f, FloraZone.StreamBank, 0.2f, 0.8f, "clumps of 5 to 15 canes in damp ground and by house sites");
        ginger.stemsFrom = 5;
        ginger.stemsTo = 15;
        ginger.flowerShare = 0.1f;
        ginger.deadShare = 0.06f;
        Add(ginger);

        var heliconia = R(FloraKind.Heliconia, PlantCrown.Paddles, PlantTrunk.Canes, LeafShape.Paddle, 1.2f, 0.3f, FloraHabit.Clump,
            1.5f, 4f, 0.8f, 0.6f, FloraZone.StreamBank, 0.1f, 0.6f, "thick clumps in gaps and at the hollow's edge, red among the ferns");
        heliconia.also = new[] { FloraZone.VillageGardens };
        heliconia.stemsFrom = 3;
        heliconia.stemsTo = 8;
        heliconia.flowerShare = 0.08f;
        heliconia.deadShare = 0.1f;
        Add(heliconia);

        var nest = R(FloraKind.BirdsNestFern, PlantCrown.Vase, PlantTrunk.None, LeafShape.Strap, 1f, 0.18f, FloraHabit.Perched,
            0.5f, 1.5f, 1.4f, 1f, FloraZone.StreamBank, 0f, 1f, "rosettes on the shady floor and perched in the forks of breadfruit and almond");
        nest.also = new[] { FloraZone.Lowland };
        nest.deadShare = 0.08f;
        nest.newShare = 0.05f;
        Add(nest);

        var pili = R(FloraKind.PiliGrass, PlantCrown.Tussock, PlantTrunk.None, LeafShape.Blade, 0.5f, 0.01f, FloraHabit.Meadow,
            0.3f, 1f, 0.9f, 1f, FloraZone.DrySlope, 0f, 1f, "tussock grassland over the dry upper slope, gold and rust");
        pili.flowerShare = 0.2f;
        pili.deadShare = 0.3f;
        Add(pili);

        var aalii = R(FloraKind.Aalii, PlantCrown.Column, PlantTrunk.Canes, LeafShape.Oval, 0.08f, 0.02f, FloraHabit.Scatter,
            1f, 4f, 0.6f, 0.8f, FloraZone.DrySlope, 0.3f, 1f, "scattered shrubs in the dry grass, red seed capsules all over");
        aalii.also = new[] { FloraZone.Hilltop };
        aalii.stemsFrom = 2;
        aalii.stemsTo = 5;
        aalii.fruitShare = 0.2f;
        aalii.flowerShare = 0.04f;
        aalii.deadShare = 0.05f;
        Add(aalii);

        var uluhe = R(FloraKind.Uluhe, PlantCrown.Mat, PlantTrunk.None, LeafShape.Pinnate, 0.3f, 0.1f, FloraHabit.Mat,
            0.5f, 2f, 3f, 1f, FloraZone.DrySlope, 0.4f, 1f, "a springy yellow-green mattress over the open slope, rust beneath");
        uluhe.deadShare = 0.25f;
        uluhe.newShare = 0.05f;
        Add(uluhe);

        var ohia = R(FloraKind.DwarfOhia, PlantCrown.Umbrella, PlantTrunk.Gnarled, LeafShape.Oval, 0.05f, 0.035f, FloraHabit.Lone,
            0.8f, 3f, 1.3f, 0.55f, FloraZone.Hilltop, 0f, 1f, "low wind-shorn trees, kept sparse so the view stays open, red pom-poms");
        ohia.branches = 3;
        ohia.flowerShare = 0.12f;
        ohia.newShare = 0.12f;
        ohia.undersideShare = 0.2f;
        ohia.lean = 8f;
        Add(ohia);

        var ohelo = R(FloraKind.Ohelo, PlantCrown.Mound, PlantTrunk.Canes, LeafShape.Oval, 0.03f, 0.015f, FloraHabit.Scatter,
            0.3f, 1f, 1.4f, 0.85f, FloraZone.Hilltop, 0f, 1f, "low shrubs among the rocks, red new leaves and red berries");
        ohelo.stemsFrom = 4;
        ohelo.stemsTo = 8;
        ohelo.flowerShare = 0.05f;
        ohelo.fruitShare = 0.12f;
        ohelo.newShare = 0.2f;
        Add(ohelo);

        var amau = R(FloraKind.Amau, PlantCrown.Fronds, PlantTrunk.None, LeafShape.Pinnate, 1f, 0.3f, FloraHabit.Scatter,
            0.6f, 2f, 1.4f, 1f, FloraZone.Hilltop, 0f, 0.7f, "on bare rock and thin soil at the crest, red new fronds");
        amau.also = new[] { FloraZone.DrySlope };
        amau.newShare = 0.3f;
        amau.deadShare = 0.15f;
        Add(amau);

        var lichen = R(FloraKind.Lichen, PlantCrown.Crust, PlantTrunk.None, LeafShape.Scale, 0.04f, 0.04f, FloraHabit.Scatter,
            0.02f, 0.06f, 15f, 1f, FloraZone.Hilltop, 0f, 1f, "grey crusts on the hilltop's rocks, a few orange");
        lichen.deadShare = 0.1f;
        Add(lichen);

        var ironwood = R(FloraKind.Ironwood, PlantCrown.Haze, PlantTrunk.Single, LeafShape.Needle, 0.2f, 0.004f, FloraHabit.Row,
            10f, 25f, 0.45f, 0.75f, FloraZone.SaltScrub, 0.2f, 0.8f, "rocky points and the weather shore, bare brown needles under it");
        ironwood.branches = 6;
        ironwood.fruitShare = 0.03f;
        ironwood.deadShare = 0.1f;
        Add(ironwood);

        var purslane = R(FloraKind.SeaPurslane, PlantCrown.Mat, PlantTrunk.Runners, LeafShape.Fleshy, 0.04f, 0.01f, FloraHabit.Mat,
            0.1f, 0.3f, 6f, 1f, FloraZone.Beach, 0.6f, 1f, "red and green mats on the splash rock and the top of the wrack line");
        purslane.flowerShare = 0.06f;
        purslane.deadShare = 0.12f;
        Add(purslane);

        var meadow = R(FloraKind.SeaGrassMeadow, PlantCrown.Ribbons, PlantTrunk.None, LeafShape.Blade, 0.3f, 0.008f, FloraHabit.Meadow,
            0.1f, 0.4f, 20f, 1f, FloraZone.ReefFlat, 0.1f, 0.9f, "dark patches on the pale lagoon floor, 0.5 to 5 m deep");
        meadow.deadShare = 0.05f;
        Add(meadow);

        var mangrove = R(FloraKind.RedMangrove, PlantCrown.Dome, PlantTrunk.Stilted, LeafShape.Oval, 0.12f, 0.05f, FloraHabit.Hedge,
            3f, 10f, 1.1f, 0.6f, FloraZone.ReefFlat, 0.85f, 1f, "an even wall in the water at the seaward edge of muddy bays and river mouths");
        mangrove.onHome = false;
        mangrove.branches = 6;
        mangrove.flowerShare = 0.04f;
        mangrove.fruitShare = 0.06f;
        mangrove.deadShare = 0.04f;
        Add(mangrove);

        return all;
    }
}

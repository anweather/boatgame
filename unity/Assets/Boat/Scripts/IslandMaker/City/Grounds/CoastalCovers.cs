using UnityEngine;

// What the coastal test ground is covered with (CoastalLook), read from its shape.
public static class CoastalCovers
{
    public static CoastalLook Look(float x, float z, CoastalPoint p, float slope, float hollow)
    {
        float h = p.height;
        float water = p.water > float.NegativeInfinity ? CoastalGround.Ease(Mathf.Clamp01((p.water - h) / 0.04f)) : 0f;
        float rest = 1f - water;
        float grass = 0f, dune = 0f, earth = 0f, rock = 0f, scree = 0f, sand = 0f, shingle = 0f, mud = 0f, wet = 0f, weed = 0f;
        float steep = CoastalGround.Ease(Mathf.Clamp01((slope - 0.75f) / 0.3f));
        float bare = Mathf.Clamp01(0.5f + 1.5f * TestGround.Noise(x / 7f, z / 7f, 681) + 0.5f * TestGround.Noise(x / 2f, z / 2f, 682));
        float gully = Mathf.Clamp01((-CoastalGround.Gullied(x, z) - 0.5f) / 1f);
        float worn = Worn01(x, z);
        float byStream = p.fromStream - p.streamHalf;
        switch (p.part)
        {
            case CoastalPart.Sea:
                sand = p.shore > -40f ? 1f : 0f;
                rock = 1f - sand;
                wet = 1f;
                break;
            case CoastalPart.Platform:
            case CoastalPart.Stack:
            {
                float talus = Mathf.Clamp01(CoastalGround.Talus(x, z, Mathf.Max(0f, p.edge), p.part == CoastalPart.Stack ? 700 : CoastalGround.Salt(x)) / 0.6f) * CoastalGround.Ease(Mathf.Clamp01(1f - p.edge / 10f));
                scree = talus * 0.9f;
                rock = 1f - scree;
                float low = 1f - CoastalGround.Ease(Mathf.Clamp01((h - CoastalGround.Water - 0.1f) / 0.45f));
                weed = Mathf.Clamp01(low * (0.6f + 0.6f * TestGround.Noise(x / 3f, z / 3f, 683)));
                wet = Mathf.Max(low, 0.4f * (1f - CoastalGround.Ease(Mathf.Clamp01((h - 0.6f) / 0.8f))));
                if (p.shore > -2f && p.shore < CoastalGround.Foreshore + 4f && p.edge > 5f && h < 0.5f)
                {
                    float filled = Mathf.Clamp01(0.5f + 1.5f * TestGround.Noise(x / 5f, z / 5f, 684));
                    sand = filled * (1f - scree);
                    rock -= sand;
                }
                break;
            }
            case CoastalPart.Face:
            {
                float cliff = CoastalGround.Ease(Mathf.Clamp01((slope - 1f) / 0.6f));
                float exposed = Mathf.Max(cliff * p.exposure, CoastalGround.Ease(Mathf.Clamp01((slope - 1.6f) / 0.6f)));
                rock = exposed;
                scree = (1f - exposed) * steep * (1f - bare) * 0.8f;
                earth = (1f - exposed) * steep * bare * 0.5f;
                grass = Mathf.Max(0f, 1f - rock - scree - earth);
                break;
            }
            case CoastalPart.Beach:
            {
                float sh = CoastalGround.Shingle01(x, p.along) * CoastalGround.Ease(Mathf.Clamp01((30f - p.shore) / 6f));
                shingle = sh;
                sand = 1f - sh;
                wet = 1f - CoastalGround.Ease(Mathf.Clamp01((h - 0.25f) / 0.9f));
                break;
            }
            case CoastalPart.Dune:
            {
                float fixedSand = CoastalGround.Ease(Mathf.Clamp01((p.shore - 56f) / 12f));
                float open = CoastalGround.Ease(Mathf.Clamp01((TestGround.Noise(x / 9f, z / 9f, 685) + 0.1f * TestGround.Noise(x / 2.5f, z / 2.5f, 686) - 0.25f) / 0.2f));
                float blown = Mathf.Clamp01(steep * 1.2f + open * (1f - fixedSand * 0.6f));
                float fore = 0.45f * CoastalGround.Ease(Mathf.Clamp01((p.shore - 38f) / 5f)) * (1f - steep);
                dune = Mathf.Max(fixedSand * (1f - blown), fore);
                float greener = CoastalGround.Ease(Mathf.Clamp01((CoastalGround.Back(x, z, p.shore) - 78f) / 24f));
                grass = dune * greener;
                dune -= grass;
                sand = 1f - dune - grass;
                if (worn > 0f)
                {
                    sand = Mathf.Max(sand, worn);
                    dune *= 1f - worn;
                    grass *= 1f - worn;
                }
                break;
            }
            case CoastalPart.Stream:
            {
                float onBeach = 1f - CoastalGround.Ease(Mathf.Clamp01((p.shore - 30f) / 10f));
                shingle = Mathf.Lerp(0.55f, 0.8f, onBeach);
                sand = onBeach * 0.2f;
                mud = 1f - shingle - sand;
                wet = 1f;
                break;
            }
            default:
            {
                float onTop = p.part == CoastalPart.Top ? 1f : 0f;
                float thin = onTop * CoastalGround.Ease(Mathf.Clamp01((6f - (-p.edge)) / 8f)) * Mathf.Clamp01(TestGround.Noise(x / 5f, z / 5f, 687) * 2.5f + 0.2f);
                rock = Mathf.Max(thin, steep * 0.6f * (1f - bare));
                earth = Mathf.Max(Mathf.Max(steep * bare * 0.7f, worn), gully * 0.8f * bare);
                float banks = p.streamHalf > 0f ? 1f - CoastalGround.Ease(Mathf.Clamp01((byStream - 0.3f) / 1.3f)) : 0f;
                mud = banks * Mathf.Clamp01(0.5f + 1.5f * TestGround.Noise(x / 3f, z / 3f, 688)) * (p.shore > 60f ? 0.8f : 0f);
                float total = rock + earth + mud;
                if (total > 1f)
                {
                    rock /= total;
                    earth /= total;
                    mud /= total;
                }
                grass = Mathf.Max(0f, 1f - rock - earth - mud);
                wet = banks * 0.5f;
                break;
            }
        }
        float lush = 0.4f + 0.6f * Mathf.Clamp01(hollow * 1.5f) + 0.35f * (byStream < 12f ? 1f - byStream / 12f : 0f) - 0.25f * Mathf.Max(0f, p.exposure - 0.3f)
            + 0.15f * TestGround.Noise(x / 11f, z / 11f, 689) - 0.004f * Mathf.Max(0f, h - CoastalGround.Backland);
        if (p.part == CoastalPart.Top) lush -= 0.15f * CoastalGround.Ease(Mathf.Clamp01((12f + p.edge) / 12f));
        return new CoastalLook(grass * rest, dune * rest, earth * rest, rock * rest, scree * rest, sand * rest, shingle * rest, mud * rest, water, wet, weed, Mathf.Clamp01(lush));
    }

    public static float Worn01(float x, float z)
    {
        var (d, _, _) = CoastalGround.path.Near(x, z);
        if (d > 3f) return 0f;
        float wide = 0.7f + 0.3f * TestGround.Noise(x / 6f, z / 6f, 621);
        float broken = CoastalGround.Ease(Mathf.Clamp01(0.8f + 0.8f * TestGround.Noise(x / 8f, z / 8f, 691)));
        return (1f - CoastalGround.Ease(Mathf.Clamp01((d - wide) / 0.7f))) * 0.9f * broken;
    }
}

// A mock-up of a view (D36): what a crew would see from a sight's vantage, drawn by marching rays over the island's ground (the forest's canopy on wooded ground, the sea beyond, the sky at the sight's hour), with the sight itself sketched on top: a falls, a plume of steam, rock stacks, a tree, an arch, a cave mouth, a glow. A guide to the intent for the game's drawing, not the game's picture.
using System;
using System.Collections.Generic;
using UnityEngine;

public static class Spectacle
{
    const int Grid = 420;
    const float HorizontalFov = 75f, Farthest = 5000f, Haze = 2600f;

    sealed class Land
    {
        public float reach, step;
        public float[] h;
        public Color[] colour;
        public int n;

        public float H(float x, float z)
        {
            float fx = (x + reach) / step, fz = (z + reach) / step;
            if (fx < 0f || fz < 0f || fx >= n - 1 || fz >= n - 1) return -30f;
            int i = (int)fx, j = (int)fz;
            float u = fx - i, v = fz - j;
            return Mathf.Lerp(Mathf.Lerp(h[j * n + i], h[j * n + i + 1], u), Mathf.Lerp(h[(j + 1) * n + i], h[(j + 1) * n + i + 1], u), v);
        }

        public Color C(float x, float z)
        {
            int i = Mathf.Clamp(Mathf.RoundToInt((x + reach) / step), 0, n - 1), j = Mathf.Clamp(Mathf.RoundToInt((z + reach) / step), 0, n - 1);
            return colour[j * n + i];
        }
    }

    static Land Read(IslandShape shape)
    {
        var biome = shape.recipe.biome;
        var land = new Land { n = Grid, reach = shape.recipe.Reach };
        land.step = 2f * land.reach / (Grid - 1);
        land.h = new float[Grid * Grid];
        land.colour = new Color[Grid * Grid];
        var ground = new IslandGround[Grid * Grid];
        for (int j = 0; j < Grid; j++)
            for (int i = 0; i < Grid; i++)
            {
                var p = new Vector2(-land.reach + i * land.step, -land.reach + j * land.step);
                land.h[j * Grid + i] = shape.Height(p);
                ground[j * Grid + i] = shape.GroundAt(p, Mathf.Max(1f, land.step * 0.5f));
            }
        for (int j = 0; j < Grid; j++)
            for (int i = 0; i < Grid; i++)
            {
                int c = j * Grid + i;
                var g = ground[c];
                var col = biome.Look(g).colour;
                var p = new Vector2(-land.reach + i * land.step, -land.reach + j * land.step);
                if (g == IslandGround.Field && shape.FieldAt(p, out int crop, out bool hedge)) col = hedge ? (biome.hedge ?? Biomes.Hedgerow).colour : biome.Crops[crop % biome.Crops.Length].colour;
                if (i > 0 && j > 0 && i < Grid - 1 && j < Grid - 1)
                {
                    float dx = (land.h[c + 1] - land.h[c - 1]) / (2f * land.step), dz = (land.h[c + Grid] - land.h[c - Grid]) / (2f * land.step);
                    bool wooded = (g == IslandGround.Low || g == IslandGround.Mid) && Mathf.Sqrt(dx * dx + dz * dz) < 1f && biome.canopy > 0f;
                    if (wooded)
                    {
                        float bump = 0.8f + 0.2f * Seeded.Unit(shape.recipe.seed, i / 3, j / 3);
                        land.h[c] += biome.canopy * bump;
                        col = Color.Lerp(col, new Color(col.r * 0.6f, col.g * 0.8f, col.b * 0.55f), 0.6f) * Mathf.Lerp(0.8f, 1.1f, bump);
                    }
                }
                land.colour[c] = col;
            }
        return land;
    }

    struct Sky
    {
        public Color top, low, fog, sun;
        public float light;
        public bool stars;
    }

    static Sky SkyOf(SightShows shows) => shows switch
    {
        SightShows.Dawn => new Sky { top = new Color(0.35f, 0.42f, 0.66f), low = new Color(0.98f, 0.72f, 0.62f), fog = new Color(0.92f, 0.78f, 0.74f), sun = new Color(1f, 0.85f, 0.6f), light = 0.85f },
        SightShows.Dusk => new Sky { top = new Color(0.22f, 0.2f, 0.42f), low = new Color(1f, 0.55f, 0.3f), fog = new Color(0.8f, 0.5f, 0.42f), sun = new Color(1f, 0.6f, 0.3f), light = 0.7f },
        SightShows.Night => new Sky { top = new Color(0.02f, 0.03f, 0.08f), low = new Color(0.07f, 0.1f, 0.2f), fog = new Color(0.06f, 0.08f, 0.15f), sun = new Color(0.6f, 0.7f, 1f), light = 0.32f, stars = true },
        SightShows.Storm => new Sky { top = new Color(0.2f, 0.22f, 0.26f), low = new Color(0.42f, 0.44f, 0.46f), fog = new Color(0.4f, 0.42f, 0.44f), sun = new Color(0.8f, 0.8f, 0.85f), light = 0.55f },
        _ => new Sky { top = new Color(0.3f, 0.52f, 0.86f), low = new Color(0.78f, 0.87f, 0.95f), fog = new Color(0.75f, 0.83f, 0.9f), sun = new Color(1f, 0.97f, 0.9f), light = 1f },
    };

    public static void Draw(IslandShape shape, Sight sight, string path, int width = 640, int height = 360)
    {
        var land = Read(shape);
        var sky = SkyOf(sight.type.shows);
        var eye = sight.vantage.eye;
        var target = sight.top;
        if (sight.type.place == SightPlace.GorgeFalls && shape.gorge != null)
        {
            var pool = Gorge.Pool(shape.gorge);
            target = (sight.top + pool) * 0.5f;
        }
        if (sight.type.id == "plume") target.y += 40f - sight.type.size * 0.25f;
        if (sight.type.id == "craterrim") target.y -= 20f;
        var flat = new Vector2(target.x - eye.x, target.z - eye.z);
        float yaw = Mathf.Atan2(flat.x, flat.y);
        float dist = Mathf.Max(flat.magnitude, 1f);
        float pitch = Mathf.Clamp(Mathf.Atan2(target.y - eye.y, dist), -35f * Mathf.Deg2Rad, 25f * Mathf.Deg2Rad);
        if (sight.type.place == SightPlace.Sky) pitch = sight.type.id == "cloudsea" ? -6f * Mathf.Deg2Rad : 2f * Mathf.Deg2Rad;
        float focal = width * 0.5f / Mathf.Tan(HorizontalFov * 0.5f * Mathf.Deg2Rad);
        float horizonY = height * 0.5f + Mathf.Tan(pitch) * focal;
        var buf = new Color[width * height];
        for (int y = 0; y < height; y++)
        {
            float t = Mathf.Clamp01((y - (horizonY - height * 0.6f)) / (height * 0.6f));
            var c = Color.Lerp(sky.top, sky.low, t * t);
            for (int x = 0; x < width; x++) buf[y * width + x] = c;
        }
        if (sky.stars)
            for (int k = 0; k < 220; k++)
            {
                int x = (int)(Seeded.Unit(91, k) * width), y = (int)(Seeded.Unit(92, k) * Mathf.Max(1f, horizonY));
                if (y >= 0 && y < height) buf[y * width + x] = Color.Lerp(buf[y * width + x], Color.white, 0.4f + 0.6f * Seeded.Unit(93, k));
            }
        SkyExtras(buf, width, height, horizonY, focal, sight, yaw);
        var light = new Vector3(-0.5f, 0.75f, 0.45f).normalized;
        bool cloudSea = sight.type.id == "cloudsea";
        float cloudTop = eye.y * 0.62f;
        for (int x = 0; x < width; x++)
        {
            float a = yaw + Mathf.Atan2(x - width * 0.5f, focal);
            float sx = Mathf.Sin(a), sz = Mathf.Cos(a);
            float stretch = 1f / Mathf.Cos(a - yaw);
            int lowest = height;
            float t = 0.5f;
            while (t < Farthest && lowest > 0)
            {
                float px = eye.x + sx * t, pz = eye.z + sz * t;
                float h = land.H(px, pz);
                bool water = h < 0f;
                float top = water ? 0f : h;
                if (cloudSea && top < cloudTop) top = cloudTop;
                float depth = t / stretch;
                int y = Mathf.Clamp((int)(horizonY - (top - eye.y) / depth * focal), -1, height);
                if (y < lowest)
                {
                    Color c;
                    if (cloudSea && top == cloudTop) c = Color.Lerp(new Color(1f, 0.96f, 0.94f), sky.low, 0.15f + 0.12f * (2f + Mathf.Sin(px * 0.011f) + Mathf.Sin(pz * 0.013f + px * 0.004f)));
                    else if (water)
                    {
                        var deep = Color.Lerp(new Color(0.35f, 0.75f, 0.78f), new Color(0.05f, 0.18f, 0.34f), Mathf.Clamp01(-h / 12f));
                        c = Color.Lerp(deep, sky.low, 0.25f + 0.5f * Mathf.Clamp01(t / 3000f));
                        if (h > -1.2f && h < -0.2f) c = Color.Lerp(c, Color.white, 0.25f);
                    }
                    else
                    {
                        float hx = land.H(px + 2f, pz) - h, hz = land.H(px, pz + 2f) - h;
                        var normal = new Vector3(-hx, 2f, -hz).normalized;
                        float shade = Mathf.Clamp(Vector3.Dot(normal, light) * 1.1f + 0.15f, 0.35f, 1.2f);
                        c = land.C(px, pz) * shade;
                    }
                    c = new Color(c.r * sky.light, c.g * sky.light, c.b * sky.light);
                    c = Color.Lerp(c, sky.fog, Mathf.Clamp01(t / Haze) * 0.8f);
                    for (int yy = Mathf.Max(y, 0); yy < lowest; yy++) buf[yy * width + x] = c;
                    lowest = Mathf.Max(y, 0);
                }
                t += Mathf.Max(0.25f, t * 0.008f);
            }
        }
        Overlay(buf, width, height, horizonY, focal, eye, yaw, shape, sight, sky);
        if (sight.vantage.kind == VantageKind.Bridge) Ropes(buf, width, height);
        var pic = new Picture(width, height);
        for (int y = 0; y < height; y++)
            for (int x = 0; x < width; x++)
            {
                var c = buf[y * width + x];
                pic.Set(x, y, c.r, c.g, c.b);
            }
        pic.Save(path);
    }

    static bool Project(Vector3 eye, float yaw, float horizonY, float focal, int width, Vector3 p, out float x, out float y, out float scale)
    {
        var d = new Vector2(p.x - eye.x, p.z - eye.z);
        float a = Mathf.Atan2(d.x, d.y) - yaw;
        while (a > Mathf.PI) a -= 2f * Mathf.PI;
        while (a < -Mathf.PI) a += 2f * Mathf.PI;
        float depth = d.magnitude * Mathf.Cos(a);
        x = width * 0.5f + Mathf.Tan(a) * focal;
        y = horizonY - (p.y - eye.y) / Mathf.Max(depth, 0.5f) * focal;
        scale = focal / Mathf.Max(depth, 0.5f);
        return depth > 1f && Mathf.Abs(a) < 1.2f;
    }

    static void Blend(Color[] buf, int width, int height, int x, int y, Color c, float a)
    {
        if (x < 0 || y < 0 || x >= width || y >= height || a <= 0f) return;
        buf[y * width + x] = Color.Lerp(buf[y * width + x], c, Mathf.Clamp01(a));
    }

    static void Ellipse(Color[] buf, int width, int height, float cx, float cy, float rx, float ry, Color c, float a, bool soft = false)
    {
        rx = Mathf.Max(rx, 1f);
        ry = Mathf.Max(ry, 1f);
        for (int y = (int)(cy - ry); y <= (int)(cy + ry); y++)
            for (int x = (int)(cx - rx); x <= (int)(cx + rx); x++)
            {
                float u = (x - cx) / rx, v = (y - cy) / ry, r = u * u + v * v;
                if (r <= 1f) Blend(buf, width, height, x, y, c, soft ? a * (1f - r) : a);
            }
    }

    static void Rect(Color[] buf, int width, int height, float x0, float y0, float x1, float y1, Color c, float a)
    {
        for (int y = (int)Mathf.Min(y0, y1); y <= (int)Mathf.Max(y0, y1); y++)
            for (int x = (int)Mathf.Min(x0, x1); x <= (int)Mathf.Max(x0, x1); x++) Blend(buf, width, height, x, y, c, a);
    }

    static void Line(Color[] buf, int width, int height, float x0, float y0, float x1, float y1, Color c, float thick, float a = 1f)
    {
        int steps = (int)Mathf.Max(Mathf.Abs(x1 - x0), Mathf.Abs(y1 - y0)) + 1;
        for (int k = 0; k <= steps; k++)
        {
            float t = k / (float)steps;
            Ellipse(buf, width, height, Mathf.Lerp(x0, x1, t), Mathf.Lerp(y0, y1, t), thick, thick, c, a);
        }
    }

    static readonly HashSet<string> FallsKinds = new() { "falls", "fallsstair", "columnfalls", "upfalls" };
    static readonly HashSet<string> SteamKinds = new() { "plume", "craterrim", "clockgeyser", "terracepools", "steamvalley", "breathvents", "lavatube" };
    static readonly HashSet<string> RockKinds = new() { "seastack", "spirestack", "puffinstack", "pillars", "saltpillars", "crystalspires", "lightningspires", "needlering", "stairnowhere", "rockingstone", "floatingstone", "stonehand", "strandedberg", "firetower", "columnstair" };
    static readonly HashSet<string> TreeKinds = new() { "lonetree", "figtemple", "herontree", "hollowstem", "capring", "chordgrove" };
    static readonly HashSet<string> ArchKinds = new() { "seaarch", "stonewindow", "ribavenue", "throughhole" };
    static readonly HashSet<string> CaveKinds = new() { "cliffcave", "gorgecave", "glowcave", "icecave", "boomcave", "skulleye", "geodeinside", "sinkhole" };

    static readonly Dictionary<string, Color> Patches = new()
    {
        ["pinklake"] = new Color(0.93f, 0.5f, 0.62f),
        ["bluehole"] = new Color(0.03f, 0.12f, 0.38f),
        ["craterlake"] = new Color(0.55f, 0.85f, 0.8f),
        ["tarnmirror"] = new Color(0.55f, 0.7f, 0.9f),
        ["mirrorflat"] = new Color(0.7f, 0.82f, 0.95f),
        ["mirrorvalley"] = new Color(0.65f, 0.8f, 0.95f),
        ["spring"] = new Color(0.25f, 0.6f, 0.25f),
        ["hiddenlagoon"] = new Color(0.3f, 0.75f, 0.7f),
        ["glowriver"] = new Color(0.4f, 1f, 0.85f),
        ["moonpond"] = new Color(0.75f, 0.8f, 0.95f),
        ["clamamph"] = new Color(0.9f, 0.86f, 0.78f),
        ["flowerbands"] = new Color(0.95f, 0.45f, 0.3f),
        ["redcanyon"] = new Color(0.55f, 0.18f, 0.1f),
        ["giantshand"] = new Color(0.4f, 0.42f, 0.42f),
        ["clearwreck"] = new Color(0.3f, 0.22f, 0.14f),
    };

    static void Overlay(Color[] buf, int width, int height, float horizonY, float focal, Vector3 eye, float yaw, IslandShape shape, Sight sight, Sky sky)
    {
        string id = sight.type.id;
        if (sight.type.place == SightPlace.Sky) return;
        if (!Project(eye, yaw, horizonY, focal, width, sight.top, out float x, out float y, out float s)) return;
        float size = Mathf.Max(sight.type.size, 4f);
        if (id == "ringfort" || id == "capring" || id == "lagoonrings")
        {
            float r = size * 0.5f * s, squash = Mathf.Clamp(Mathf.Abs(eye.y - sight.top.y) * s / Mathf.Max(r, 1f) * 0.9f, 0.15f, 1f);
            var bank = id == "lagoonrings" ? new Color(0.4f, 0.9f, 0.85f) : id == "capring" ? new Color(0.7f, 0.3f, 0.25f) : new Color(0.32f, 0.45f, 0.18f);
            for (int ring = 0; ring < 3; ring++)
                for (float a = 0f; a < Mathf.PI * 2f; a += 0.01f)
                {
                    float rr = r * (1f - ring * 0.22f);
                    Ellipse(buf, width, height, x + Mathf.Cos(a) * rr, y + Mathf.Sin(a) * rr * squash, Mathf.Max(1f, r * 0.05f), Mathf.Max(1f, r * 0.05f * squash), bank * sky.light, 0.8f);
                }
            return;
        }
        if (Patches.TryGetValue(id, out var patch))
        {
            float r = size * 0.5f * s, squash = Mathf.Clamp(Mathf.Abs(eye.y - sight.top.y) * s / Mathf.Max(r, 1f) * 0.9f, 0.12f, 1f);
            bool lit = sight.type.shows == SightShows.Night;
            Ellipse(buf, width, height, x, y, r, r * squash, lit ? patch : patch * sky.light, 0.85f);
            Ellipse(buf, width, height, x, y, r * 1.15f, r * squash * 1.15f, lit ? patch : patch * sky.light, 0.3f, true);
            return;
        }
        if (FallsKinds.Contains(id))
        {
            float bottom = y + size * s;
            if (id == "falls" && shape.gorge != null && Project(eye, yaw, horizonY, focal, width, Gorge.Pool(shape.gorge), out _, out float py, out _)) bottom = py;
            float half = Mathf.Clamp(4f * s, 2f, width * 0.04f);
            for (float yy = y; yy < bottom; yy += 1f)
            {
                float wob = Mathf.Sin(yy * 0.06f) * half * 0.12f;
                Rect(buf, width, height, x - half + wob, yy, x + half + wob, yy, new Color(0.95f, 0.98f, 1f), 0.85f);
            }
            for (int k = 0; k < 7; k++) Ellipse(buf, width, height, x + (k - 3) * half * 0.9f, bottom - half * 0.3f * k * 0.3f, half * 2.4f, half * 1.4f, Color.white, 0.25f, true);
            return;
        }
        if (SteamKinds.Contains(id))
        {
            float tall = id == "plume" ? 180f : id == "craterrim" ? 90f : 30f;
            if (id == "plume") y += sight.type.size * 0.25f * s;
            for (int k = 0; k < 14; k++)
            {
                float f = k / 13f;
                float r = Mathf.Max(3f, (3f + f * tall * 0.35f) * s);
                Ellipse(buf, width, height, x + Mathf.Sin(f * 3f) * r * 0.6f, y - f * tall * s, r, r * 0.8f, new Color(0.96f, 0.96f, 0.95f), 0.45f, true);
            }
            if (sight.type.shows == SightShows.Night) Ellipse(buf, width, height, x, y + 4f, size * s * 0.6f, size * s * 0.2f, new Color(1f, 0.45f, 0.1f), 0.8f, true);
            return;
        }
        if (RockKinds.Contains(id))
        {
            var rock = id == "saltpillars" ? new Color(0.95f, 0.94f, 0.92f) : id == "crystalspires" ? new Color(0.8f, 0.7f, 0.95f) : id == "strandedberg" ? new Color(0.85f, 0.93f, 1f) : id == "lightningspires" ? new Color(0.35f, 0.18f, 0.12f) : new Color(0.3f, 0.29f, 0.28f);
            rock = new Color(rock.r * sky.light, rock.g * sky.light, rock.b * sky.light);
            int count = id == "pillars" || id == "saltpillars" || id == "needlering" || id == "crystalspires" || id == "lightningspires" || id == "columnstair" ? 5 : 1;
            float tall = size * s;
            for (int k = 0; k < count; k++)
            {
                float off = (k - (count - 1) * 0.5f) * tall * 0.35f, h = tall * (count > 1 ? 0.5f + 0.5f * Seeded.Unit(7, k) : 1f);
                float w = Mathf.Max(2f, tall * (count > 1 ? 0.1f : 0.28f));
                for (float yy = 0; yy < h; yy += 1f)
                {
                    float taper = 1f - yy / h * 0.45f;
                    Rect(buf, width, height, x + off - w * taper, y + tall * 0.5f - yy, x + off + w * taper, y + tall * 0.5f - yy, rock, 1f);
                }
                if (id == "lightningspires") Line(buf, width, height, x + off, y + tall * 0.5f - h, x + off + 6f, y + tall * 0.5f - h - 40f, new Color(0.85f, 0.9f, 1f), 1f);
            }
            if (sight.type.tell == TellKind.Birds)
                for (int k = 0; k < 18; k++) Ellipse(buf, width, height, x + (Seeded.Unit(11, k) - 0.5f) * tall * 1.5f, y - tall * (0.3f + Seeded.Unit(12, k)), 1.2f, 0.8f, Color.white, 0.9f);
            return;
        }
        if (TreeKinds.Contains(id))
        {
            float tall = size * s;
            var crown = id == "capring" || id == "hollowstem" ? new Color(0.62f, 0.3f, 0.26f) : new Color(0.16f, 0.36f, 0.14f);
            crown = new Color(crown.r * sky.light, crown.g * sky.light, crown.b * sky.light);
            Rect(buf, width, height, x - tall * 0.04f, y, x + tall * 0.04f, y + tall * 0.5f, new Color(0.3f * sky.light, 0.22f * sky.light, 0.14f * sky.light), 1f);
            Ellipse(buf, width, height, x, y - tall * 0.05f, tall * 0.35f, tall * 0.3f, crown, 1f);
            if (id == "herontree")
                for (int k = 0; k < 14; k++) Ellipse(buf, width, height, x + (Seeded.Unit(21, k) - 0.5f) * tall * 0.6f, y - tall * 0.2f + (Seeded.Unit(22, k) - 0.5f) * tall * 0.3f, 1.6f, 1.1f, Color.white, 1f);
            if (id == "figtemple") Rect(buf, width, height, x - tall * 0.25f, y + tall * 0.1f, x + tall * 0.25f, y + tall * 0.45f, new Color(0.55f, 0.52f, 0.45f), 0.85f);
            return;
        }
        if (ArchKinds.Contains(id))
        {
            float r = size * s * 0.5f;
            var stone = id == "ribavenue" ? new Color(0.92f, 0.9f, 0.82f) : new Color(0.38f, 0.36f, 0.34f);
            for (float a = 0f; a <= Mathf.PI; a += 0.02f)
                Ellipse(buf, width, height, x + Mathf.Cos(a) * r, y + r * 0.6f - Mathf.Sin(a) * r, Mathf.Max(1.5f, r * 0.22f), Mathf.Max(1.5f, r * 0.22f), stone, 1f);
            Rect(buf, width, height, x - r - r * 0.22f, y + r * 0.6f, x - r + r * 0.22f, y + r * 1.2f, stone, 1f);
            Rect(buf, width, height, x + r - r * 0.22f, y + r * 0.6f, x + r + r * 0.22f, y + r * 1.2f, stone, 1f);
            return;
        }
        if (CaveKinds.Contains(id))
        {
            float r = Mathf.Max(3f, size * s * 0.5f);
            var dark = id == "bluehole" ? new Color(0.02f, 0.1f, 0.3f) : new Color(0.03f, 0.03f, 0.04f);
            Ellipse(buf, width, height, x, y, r, id == "bluehole" || id == "sinkhole" ? r * 0.35f : r * 0.75f, dark, 0.92f);
            if (id == "glowcave") for (int k = 0; k < 30; k++) Ellipse(buf, width, height, x + (Seeded.Unit(31, k) - 0.5f) * r * 1.4f, y + (Seeded.Unit(32, k) - 0.7f) * r, 1f, 1f, new Color(0.5f, 1f, 0.9f), 1f);
            if (id == "sinkhole") Ellipse(buf, width, height, x + r * 0.2f, y + r * 0.05f, r * 0.3f, r * 0.1f, new Color(1f, 0.95f, 0.7f), 0.6f, true);
            return;
        }
        if (sight.type.tell == TellKind.Glow || sight.type.shows == SightShows.Night)
        {
            float r = size * s * 0.6f;
            var glow = id == "fireflies" ? new Color(1f, 0.95f, 0.4f) : new Color(0.45f, 1f, 0.85f);
            for (int k = 0; k < 80; k++) Ellipse(buf, width, height, x + (Seeded.Unit(41, k) - 0.5f) * r * 2f, y + (Seeded.Unit(42, k) - 0.5f) * r * 0.6f, 1.3f, 1.3f, glow, 0.9f);
            Ellipse(buf, width, height, x, y, r, r * 0.4f, glow, 0.25f, true);
            return;
        }
        Ellipse(buf, width, height, x, y, Mathf.Max(6f, size * s * 0.5f), Mathf.Max(4f, size * s * 0.25f), new Color(1f, 0.95f, 0.6f), 0.18f, true);
    }

    static void SkyExtras(Color[] buf, int width, int height, float horizonY, float focal, Sight sight, float yaw)
    {
        string id = sight.type.id;
        if (id == "aurora")
            for (int x = 0; x < width; x++)
            {
                float wave = Mathf.Sin(x * 0.02f) * 25f + Mathf.Sin(x * 0.051f) * 12f;
                for (int k = 0; k < 90; k++)
                {
                    int y = (int)(horizonY - 70f - wave - k);
                    Blend(buf, width, height, x, y, new Color(0.3f, 1f, 0.55f), 0.5f * (1f - k / 90f));
                }
            }
        if (id == "greenflash" || id == "stoneavenue" || id == "eveningreturn")
        {
            float sx = width * 0.5f;
            Ellipse(buf, width, height, sx, horizonY - 2f, 40f, 40f, new Color(1f, 0.6f, 0.3f), 0.35f, true);
            Ellipse(buf, width, height, sx, horizonY - 1f, 9f, 5f, new Color(1f, 0.85f, 0.5f), 1f);
            if (id == "greenflash") Ellipse(buf, width, height, sx, horizonY - 6f, 6f, 1.6f, new Color(0.35f, 1f, 0.45f), 1f);
            if (id == "eveningreturn")
                for (int k = 0; k < 260; k++) Line(buf, width, height, Seeded.Unit(51, k) * width, horizonY - 30f - Seeded.Unit(52, k) * 120f, Seeded.Unit(51, k) * width + 3f, horizonY - 31f - Seeded.Unit(52, k) * 120f, new Color(0.08f, 0.06f, 0.08f), 0.6f);
        }
        if (id == "icewall")
            for (int x = 0; x < width; x++)
                for (int k = 0; k < 14 + (int)(Mathf.Sin(x * 0.03f) * 3f); k++) Blend(buf, width, height, x, (int)horizonY - k, new Color(0.9f, 0.96f, 1f), 0.9f);
    }

    static void Ropes(Color[] buf, int width, int height)
    {
        var rope = new Color(0.36f, 0.24f, 0.12f);
        Line(buf, width, height, 0f, height * 0.62f, width * 0.36f, height * 0.5f, rope, 2f);
        Line(buf, width, height, width, height * 0.62f, width * 0.64f, height * 0.5f, rope, 2f);
        for (int k = 0; k < 9; k++)
        {
            float t = k / 9f, y = height - t * height * 0.32f;
            float w = Mathf.Lerp(width * 0.42f, width * 0.08f, t);
            Rect(buf, width, height, width * 0.5f - w, y - 2f, width * 0.5f + w, y + 2f - t * 2f, new Color(0.45f, 0.32f, 0.18f), 1f);
        }
        Line(buf, width, height, width * 0.06f, height, width * 0.42f, height * 0.68f, rope, 1.5f);
        Line(buf, width, height, width * 0.94f, height, width * 0.58f, height * 0.68f, rope, 1.5f);
    }
}

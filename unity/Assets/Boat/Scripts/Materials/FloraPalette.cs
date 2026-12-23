using UnityEngine;

// The island flora's palette (F60; docs/design/studies/island-flora/, "What a painter would use"): for each plant kind its three leaf greens (sunlit warm and light, mid, shade cool and deep), its leaf underside, new and dead leaf, flowers, fruit and bark, any other leaf forms it grows in (red ti, a turning almond), and the range a plant's own tint moves its colours in hue and brightness, how far the salt by the shore greys and pales it (1 fully, 0 a plant of the salt edge that keeps its own green; PlantGreen, #1123), as linear colours written as the sRGB hex a painter reads. Not drawn by the game yet: the PC swaps it in after the user approves the palette.
public readonly struct FloraTint
{
    public readonly float hueFrom, hueTo, brightFrom, brightTo, salt;

    public FloraTint(float hueFrom, float hueTo, float brightFrom, float brightTo, float salt = 1f)
    {
        this.hueFrom = hueFrom;
        this.hueTo = hueTo;
        this.brightFrom = brightFrom;
        this.brightTo = brightTo;
        this.salt = salt;
    }
}

public sealed class FloraColours
{
    public FloraKind kind;
    public Color sunlit, mid, shade, underside, newLeaf, deadLeaf, bark;
    public Color[] flowers = new Color[0], fruit = new Color[0], forms = new Color[0];
    public FloraTint tint;

    public bool Flowers => flowers.Length > 0;
    public bool Fruits => fruit.Length > 0;

    public Color Leaf(float light) => light < 0.5f ? Color.Lerp(shade, mid, light * 2f) : Color.Lerp(mid, sunlit, light * 2f - 1f);

    public Color Flower(float u) => flowers[Mathf.Min(flowers.Length - 1, (int)(Mathf.Clamp01(u) * flowers.Length))];

    public Color Fruit(float u) => fruit[Mathf.Min(fruit.Length - 1, (int)(Mathf.Clamp01(u) * fruit.Length))];

    public Color Form(float u) => forms[Mathf.Min(forms.Length - 1, (int)(Mathf.Clamp01(u) * forms.Length))];
}

public static class FloraPalette
{
    public const float HueMost = 15f, BrightLeast = 0.8f, BrightMost = 1.2f;

    static readonly FloraColours[] Kinds = Make();

    public static FloraColours Of(FloraKind k) => Kinds[(int)k];

    public static Vector4 ShaderTint(FloraKind? k)
    {
        if (k == null) return new Vector4(0f, 0f, BrightLeast, BrightMost);
        var t = Of(k.Value).tint;
        return new Vector4(t.hueFrom, t.hueTo, t.brightFrom, t.brightTo);
    }

    public static Color Tinted(Color c, FloraTint t, float u, float v)
    {
        Hsv(c, out float h, out float s, out float val);
        h = Mathf.Repeat(h + Mathf.Lerp(t.hueFrom, t.hueTo, u), 360f);
        var turned = FromHsv(h, s, val);
        float by = Mathf.Lerp(t.brightFrom, t.brightTo, v);
        return new Color(turned.r * by, turned.g * by, turned.b * by, c.a);
    }

    public static Color Hex(string hex)
    {
        int n = System.Convert.ToInt32(hex.TrimStart('#'), 16);
        return new Color(Linear(((n >> 16) & 255) / 255f), Linear(((n >> 8) & 255) / 255f), Linear((n & 255) / 255f), 1f);
    }

    public static string HexOf(Color linear) => "#" + Byte(linear.r).ToString("X2") + Byte(linear.g).ToString("X2") + Byte(linear.b).ToString("X2");

    static int Byte(float linear) => Mathf.Clamp(Mathf.RoundToInt(Srgb(linear) * 255f), 0, 255);

    public static float Linear(float s) => s <= 0.04045f ? s / 12.92f : Mathf.Pow((s + 0.055f) / 1.055f, 2.4f);

    public static float Srgb(float l) => l <= 0.0031308f ? l * 12.92f : 1.055f * Mathf.Pow(Mathf.Max(l, 0f), 1f / 2.4f) - 0.055f;

    public static float Luminance(Color c) => 0.2126f * c.r + 0.7152f * c.g + 0.0722f * c.b;

    public static void Hsv(Color c, out float h, out float s, out float v)
    {
        float max = Mathf.Max(c.r, Mathf.Max(c.g, c.b)), min = Mathf.Min(c.r, Mathf.Min(c.g, c.b)), d = max - min;
        v = max;
        s = max > 0f ? d / max : 0f;
        if (d <= 0f) h = 0f;
        else if (max == c.r) h = 60f * Mathf.Repeat((c.g - c.b) / d, 6f);
        else if (max == c.g) h = 60f * ((c.b - c.r) / d + 2f);
        else h = 60f * ((c.r - c.g) / d + 4f);
    }

    public static Color FromHsv(float h, float s, float v)
    {
        float c = v * s, x = c * (1f - Mathf.Abs(Mathf.Repeat(h / 60f, 2f) - 1f)), m = v - c;
        int k = (int)(Mathf.Repeat(h, 360f) / 60f);
        float r = k == 0 || k == 5 ? c : k == 1 || k == 4 ? x : 0f;
        float g = k == 1 || k == 2 ? c : k == 0 || k == 3 ? x : 0f;
        float b = k == 3 || k == 4 ? c : k == 2 || k == 5 ? x : 0f;
        return new Color(r + m, g + m, b + m, 1f);
    }

    static Color[] H(params string[] hex)
    {
        var c = new Color[hex.Length];
        for (int i = 0; i < hex.Length; i++) c[i] = Hex(hex[i]);
        return c;
    }

    static FloraColours K(FloraKind kind, string sunlit, string mid, string shade, string under, string fresh, string dead, string bark, FloraTint tint) => new()
    {
        kind = kind,
        sunlit = Hex(sunlit),
        mid = Hex(mid),
        shade = Hex(shade),
        underside = Hex(under),
        newLeaf = Hex(fresh),
        deadLeaf = Hex(dead),
        bark = Hex(bark),
        tint = tint,
    };

    static FloraTint T(float hue, float bright, float salt = 1f) => new(-hue, hue, 1f - bright, 1f + bright, salt);

    static FloraColours[] Make()
    {
        var all = new FloraColours[FloraKinds.All.Length];
        void Add(FloraColours c) => all[(int)c.kind] = c;

        var palm = K(FloraKind.CoconutPalm, "#C2C85A", "#7E9A38", "#3A5A28", "#9AA67A", "#D6D88A", "#B07838", "#8C8070", T(6f, 0.1f, 0f));
        palm.flowers = H("#E8D9A0");
        palm.fruit = H("#6E8E2A", "#D9902A", "#7A5530");
        Add(palm);

        Add(K(FloraKind.BeachVine, "#8FB040", "#4E7A2A", "#22482A", "#8A9E6E", "#A6B860", "#9A7A40", "#7A4E38", T(8f, 0.12f, 0f)));

        Add(K(FloraKind.SeaGrassTuft, "#C8C27A", "#9AA05A", "#5E6E3E", "#B4B48A", "#A8B864", "#D8C690", "#8A7A50", T(8f, 0.1f, 0f)));

        var bush = K(FloraKind.Bush, "#9CB848", "#557F2E", "#234A2C", "#8FA37C", "#B0683A", "#B89A40", "#5A4632", T(12f, 0.15f));
        bush.fruit = H("#3A2A4A");
        Add(bush);

        var flowering = K(FloraKind.FloweringBush, "#9CB848", "#557F2E", "#234A2C", "#8FA37C", "#B0683A", "#B89A40", "#5A4632", T(12f, 0.15f));
        flowering.flowers = H("#E27A9A", "#E27A9A", "#F2E6C8");
        Add(flowering);

        var screw = K(FloraKind.Screwpine, "#A8B852", "#627E34", "#2E4A2A", "#94A478", "#BCC878", "#C8A868", "#7A6650", T(8f, 0.1f, 0f));
        screw.flowers = H("#EDE0B0");
        screw.fruit = H("#7E9A3A", "#E08A2A", "#C8442A");
        screw.forms = H("#B8B048");
        Add(screw);

        Add(K(FloraKind.Fern, "#A6C24E", "#5C8E34", "#245234", "#88A070", "#B8B858", "#8E5A2E", "#3E3426", T(8f, 0.12f)));

        var thicket = K(FloraKind.Thicket, "#84A444", "#456E2C", "#1C3E28", "#7E9070", "#A06A3A", "#9A7E3C", "#4E3E2E", T(8f, 0.12f));
        Add(thicket);

        var naupaka = K(FloraKind.Naupaka, "#C4DC6A", "#8CB848", "#44783A", "#B4C890", "#D2E48A", "#C8B060", "#8A7A5E", T(6f, 0.1f, 0f));
        naupaka.flowers = H("#F4F0E8", "#E2D4EC");
        naupaka.fruit = H("#F2F2EA");
        Add(naupaka);

        var glory = K(FloraKind.MorningGlory, "#9CC250", "#5C9234", "#2C5A2C", "#9AB078", "#B4CC70", "#A88A48", "#8E4A3A", T(6f, 0.1f, 0f));
        glory.flowers = H("#D43C9A", "#D43C9A", "#C2368E");
        glory.fruit = H("#7A6040");
        Add(glory);

        var helio = K(FloraKind.TreeHeliotrope, "#D2D8C2", "#A8B4A0", "#6E7E72", "#E0E2D6", "#C8D2B0", "#B4A47A", "#8A8478", T(4f, 0.06f, 0f));
        helio.flowers = H("#F2F0E6");
        helio.fruit = H("#9AA884");
        Add(helio);

        var almond = K(FloraKind.TropicalAlmond, "#8EB044", "#4E7E2E", "#24502E", "#8EA27A", "#B4C46A", "#C8402A", "#7E7872", T(8f, 0.1f, 0f));
        almond.flowers = H("#F0F0E0");
        almond.fruit = H("#6E9238", "#8E3A4A");
        almond.forms = H("#D2442A", "#E88A2A", "#E2C03A");
        Add(almond);

        var mahogany = K(FloraKind.BeachMahogany, "#6E9E3E", "#2E6630", "#123E2A", "#7A9670", "#9AB458", "#B89040", "#6E665E", T(8f, 0.1f, 0f));
        mahogany.flowers = H("#F6F2E4", "#F6F2E4", "#F0C83A");
        mahogany.fruit = H("#7A9A3A");
        Add(mahogany);

        var bread = K(FloraKind.Breadfruit, "#7EA640", "#3C6E2E", "#163E2C", "#88A070", "#A8C060", "#C8A040", "#B0ACA2", T(8f, 0.1f));
        bread.fruit = H("#A8C850");
        Add(bread);

        var ti = K(FloraKind.Ti, "#8CB84A", "#4A8A34", "#1E5230", "#8AA07A", "#B4D070", "#A88A50", "#6E5E4E", T(10f, 0.12f));
        ti.flowers = H("#E8D8E8");
        ti.forms = H("#B0203A", "#5A1430", "#7A2A6A", "#E47AA2");
        Add(ti);

        var croton = K(FloraKind.Croton, "#A8B83C", "#5E7E2A", "#2C4628", "#9AA06A", "#E2C040", "#A86A30", "#6A5A44", T(12f, 0.12f));
        croton.forms = H("#E8C42E", "#E8762A", "#C8302A", "#8A1E32", "#E87A8A");
        Add(croton);

        var hibiscus = K(FloraKind.RedHibiscus, "#6EA03E", "#2E6A2C", "#123E28", "#78926C", "#8AB050", "#C0A040", "#6A5A48", T(6f, 0.1f));
        hibiscus.flowers = H("#D81E24", "#D81E24", "#F06A9A", "#F0862A", "#F2D03A");
        Add(hibiscus);

        var frangipani = K(FloraKind.Frangipani, "#94BC50", "#55883A", "#2A5630", "#9AB080", "#B4CC70", "#C8A050", "#A8A49A", T(6f, 0.1f));
        frangipani.flowers = H("#F8F4E6", "#F8F4E6", "#F2D04A", "#EE8AA8", "#D83A4A");
        Add(frangipani);

        var banana = K(FloraKind.Banana, "#B4D054", "#78A83A", "#3A6A30", "#A8C07A", "#D0E07C", "#8E6A3A", "#8A9A5A", T(6f, 0.1f));
        banana.flowers = H("#5A1A3A");
        banana.fruit = H("#9AB840", "#E0B030");
        Add(banana);

        var hau = K(FloraKind.BeachHibiscus, "#8AB048", "#4A7A30", "#20482C", "#C8CCBC", "#A0BC60", "#C0A048", "#7E786C", T(6f, 0.1f, 0f));
        hau.flowers = H("#F2D838", "#F2D838", "#E8782A", "#C8302A");
        Add(hau);

        var kukui = K(FloraKind.Kukui, "#D4E0A8", "#A4BA78", "#607E50", "#E2E6CC", "#E6ECCC", "#B8A060", "#8E8A80", T(4f, 0.06f));
        kukui.flowers = H("#F4F0E2");
        kukui.fruit = H("#9AAA60");
        Add(kukui);

        var ginger = K(FloraKind.Ginger, "#8EBA48", "#4A8A34", "#1E5432", "#88A078", "#ACCC68", "#A88848", "#6E8A44", T(6f, 0.1f));
        ginger.flowers = H("#D41E2E", "#D41E2E", "#F2E2E2", "#E89AA8");
        Add(ginger);

        var heliconia = K(FloraKind.Heliconia, "#96BC4C", "#568E36", "#245632", "#90A47C", "#B0CC6A", "#9E7A40", "#6A8240", T(6f, 0.1f));
        heliconia.flowers = H("#E0281E", "#E0281E", "#F2A02A", "#F2D23C");
        Add(heliconia);

        Add(K(FloraKind.BirdsNestFern, "#BCD860", "#82B03E", "#3E7032", "#A8BE80", "#CCE07A", "#8A6A3A", "#1E1A16", T(5f, 0.08f)));

        var pili = K(FloraKind.PiliGrass, "#E0BC62", "#B8783A", "#6A6232", "#CCB078", "#8EA84A", "#9A6A3A", "#3A2A20", T(8f, 0.1f));
        pili.flowers = H("#4A3020");
        Add(pili);

        var aalii = K(FloraKind.Aalii, "#B8C450", "#748E36", "#3C5A2C", "#9EA878", "#C4C860", "#A88040", "#5E4E3E", T(8f, 0.1f));
        aalii.flowers = H("#C8C478");
        aalii.fruit = H("#C8384A", "#E07A8A", "#B8405A", "#ECDCB8", "#B8946A");
        Add(aalii);

        Add(K(FloraKind.Uluhe, "#C2D454", "#86AE3A", "#486E30", "#B4C488", "#D0DC78", "#A2522A", "#6E4A30", T(6f, 0.1f)));

        var ohia = K(FloraKind.DwarfOhia, "#9AA864", "#5E7442", "#304634", "#BCC0A4", "#C25A3A", "#A87A40", "#5E5650", T(8f, 0.1f));
        ohia.flowers = H("#D41E2A", "#D41E2A", "#D41E2A", "#F0C030");
        Add(ohia);

        var ohelo = K(FloraKind.Ohelo, "#A4B05C", "#687C3C", "#3A4E30", "#A4AC84", "#C8503A", "#B06A3A", "#6E4E3A", T(8f, 0.1f));
        ohelo.flowers = H("#D86A5A");
        ohelo.fruit = H("#D8283A", "#D8283A", "#E8C040");
        Add(ohelo);

        Add(K(FloraKind.Amau, "#9EB050", "#5E7E36", "#2E4C2C", "#8E9C70", "#C83A2A", "#7A4A2A", "#2E2420", T(6f, 0.1f)));

        var lichen = K(FloraKind.Lichen, "#D0D4BE", "#A4AE98", "#6A766A", "#C8C8B8", "#C8D0A8", "#A09A84", "#3E3A38", T(6f, 0.08f));
        lichen.forms = H("#E0A040");
        Add(lichen);

        var ironwood = K(FloraKind.Ironwood, "#A8B494", "#74846A", "#3E5048", "#9CA890", "#B4C094", "#9A6E44", "#4E423A", T(4f, 0.06f, 0f));
        ironwood.fruit = H("#7A5A3A");
        Add(ironwood);

        var purslane = K(FloraKind.SeaPurslane, "#A8C050", "#6E9A3C", "#3E6430", "#90A46C", "#C8B040", "#B4482E", "#B0403A", T(12f, 0.12f, 0f));
        purslane.flowers = H("#E890B8");
        purslane.forms = H("#C84A3A", "#D8B03A");
        Add(purslane);

        Add(K(FloraKind.SeaGrassMeadow, "#8EA84A", "#5A7A34", "#2E4A2C", "#7E9060", "#A6BC5A", "#8A7A48", "#6A5A40", T(8f, 0.1f, 0f)));

        var mangrove = K(FloraKind.RedMangrove, "#7AA03E", "#3A6A2C", "#183E28", "#B4B860", "#96B450", "#D0B040", "#7A4A34", T(6f, 0.1f, 0f));
        mangrove.flowers = H("#EAE0A8");
        mangrove.fruit = H("#6A8A34");
        Add(mangrove);

        return all;
    }
}

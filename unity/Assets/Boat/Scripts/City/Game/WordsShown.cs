using System.Collections.Generic;
using UnityEngine;

// The words said to this machine's player, and to nobody else (D50, #1567): each people's own letters (Resources/Lettering, open fonts), placed by WordsRoom where they cover no face, over the finished picture (OverPicture), so that nothing stands before them, with a soft glow as dark as what is behind them asks; a special moment's on its people's cloth (SpecialMoments, WordsCloth). Behind a wall nobody's words are seen. A line keeps one mesh, made anew while it is shown; the player's settings give the size, the glow and the words under the picture (WordsUnder).
public sealed class WordsShown
{
    const int Size = 96, GlowPass = 0, LettersPass = 1, ClothPass = 2, BrightestPass = 3, Across = 28, Down = 6;
    const float Pad = 0.62f, GlowLeast = 0.12f, AsksWall = 0.15f, WallShare = 0.35f, Shuts = 0.12f, Upright = 0.33f;
    const string Characters = " '-.,?!:;0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz\u2019\u2013\u2014\u2026";

    sealed class Lettering
    {
        public Font font;
        public Material look;
        public float high = 0.7f;

        public float Advance(char c) => font.GetCharacterInfo(c, out var i, Size) ? i.advance / (float)Size : 0.5f;
    }

    sealed class Drawn
    {
        public readonly Mesh mesh = new() { name = "Words in the air" };
        public readonly WordsRoom room = new();
        public readonly MaterialPropertyBlock look = new();
        public Mesh cloth;
        public Material weave;
        public Texture2D woven;
        public string people;
        public int seen;
        public bool special, walled;
        public float asked, shows = 1f;
    }

    static readonly Dictionary<string, Lettering> letterings = new();
    static readonly int BaseColor = Shader.PropertyToID("_BaseColor"), BaseMap = Shader.PropertyToID("_BaseMap"), Glow = Shader.PropertyToID("_Glow"), Cloth = Shader.PropertyToID("_Cloth");
    static readonly Color pale = new(1f, 0.965f, 0.878f);
    static readonly List<WordsBox> laidNow = new();
    static int laidFrame = -1;

    public static Material Letters { get; private set; }

    readonly Dictionary<TalkShown.Spoken, Drawn> drawn = new();
    readonly List<TalkShown.Spoken> gone = new();
    readonly List<WordsBox> taken = new();
    readonly List<Vector3> at = new();
    readonly List<Vector4> uv = new();
    readonly List<Color> colours = new();
    readonly List<int> glows = new(), faces = new();
    int turn;

    public WordsShown(Material letters) => Letters = letters;

    static Lettering Of(string people)
    {
        if (letterings.TryGetValue(people ?? "home", out var l) && l.look != null) return l;
        var font = Resources.Load<Font>("Lettering/" + (people ?? "home"));
        if (font == null) return people is null or "home" ? new Lettering { font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf"), look = Made(Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf")) } : Of("home");
        l = new Lettering { font = font, look = Made(font) };
        if (font.GetCharacterInfo('H', out var h, Size)) l.high = Mathf.Max(0.5f, h.maxY / (float)Size);
        letterings[people ?? "home"] = l;
        return l;
    }

    static Material Made(Font font)
    {
        font.RequestCharactersInTexture(Characters, Size);
        var look = new Material(Letters) { name = "Words, " + font.name, hideFlags = HideFlags.DontSave };
        look.SetTexture(BaseMap, font.material.mainTexture);
        return look;
    }

    public void Dispose()
    {
        foreach (var d in drawn.Values) Drop(d);
        drawn.Clear();
    }

    static void Drop(Drawn d)
    {
        if (d.special) SpecialMoments.Ends();
        Object.Destroy(d.mesh);
        if (d.cloth != null) Object.Destroy(d.cloth);
        if (d.weave != null) Object.Destroy(d.weave);
        if (d.woven != null) Object.Destroy(d.woven);
    }

    static bool Seen(Vector3 eyes, Vector3 to)
    {
        var way = to - eyes;
        float far = way.magnitude;
        return !Physics.Raycast(eyes, way / Mathf.Max(far, 1e-3f), Mathf.Max(0f, far - WallShare), Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
    }

    static bool Walled(in WordsView view, Vector3 head) => !Seen(view.eye, head) && !Seen(view.eye, head + view.right * 0.16f) && !Seen(view.eye, head - view.right * 0.16f) && !Seen(view.eye, head + Vector3.up * 0.18f) && !Seen(view.eye, head - Vector3.up * 0.35f);

    void Taken(in WordsView view, Vector3 head, out FaceNear speaker)
    {
        taken.Clear();
        speaker = new FaceNear { at = head, size = 1f };
        float nearest = 0.3f;
        foreach (var some in FacesNear.All)
            foreach (var f in some)
                if ((f.at - head).magnitude is var off && off < nearest) (nearest, speaker) = (off, f);
        foreach (var some in FacesNear.All)
            foreach (var f in some)
                if ((f.at - speaker.at).sqrMagnitude > 1e-6f) Take(view, f);
        foreach (var c in Crews.Shared)
            if (Crews.Alive(c) && c.IsSpawned && !c.IsOwner) Take(view, new FaceNear { at = c.Eyes, size = 1f });
        taken.AddRange(laidNow);
    }

    void Take(in WordsView view, in FaceNear f)
    {
        if ((f.at - view.eye).sqrMagnitude > FacesNear.Within * FacesNear.Within) return;
        var b = view.Box(f.at, WordsRoom.Face, f.size * WordsRoom.FaceMore);
        if (b.ahead > 0.1f && b.In(view.aspect)) taken.Add(b);
    }

    public void Draw(IEnumerable<(TalkShown.Spoken said, float shown)> all, float t, System.Func<int, Vector3?> mouth, Vector3 eyes, Vector3 looks)
    {
        turn++;
        var cam = Camera.main;
        if (laidFrame != GameClock.Frame) laidNow.Clear();
        laidFrame = GameClock.Frame;
        foreach (var (said, shown) in all)
        {
            if (cam == null || Letters == null || mouth(said.person) is not { } head) continue;
            var view = new WordsView(cam.transform.position, cam.transform.rotation, cam.fieldOfView, cam.aspect);
            if (!drawn.TryGetValue(said, out var d))
            {
                drawn[said] = d = new Drawn { people = CityVoice.Of(said.line.who?.town?.voice ?? "home")?.id ?? "home", special = SpecialMoments.Begins(said.moment, GameClock.World) };
                if (d.special) d.room.hem = WordsCloth.Hem;
            }
            d.seen = turn;
            if (GameClock.Reached(d.asked))
            {
                d.asked = GameClock.Next(AsksWall);
                d.walled = Walled(view, head);
            }
            d.shows = Mathf.MoveTowards(d.shows, d.walled ? 0f : 1f, GameClock.Step / Shuts);
            if (Settings.WordsUnder) WordsUnder.Says(said.line.who?.name, said.line.words, shown);
            (viewNow, headNow) = (view, head);
            Taken(view, head, out var speaker);
            var letters = Of(d.people);
            if (d.room.Place(said.line.words, letters.Advance, letters.high, view, speaker, taken, Settings.WordsSize, GameClock.Step, busy ??= BusyNow) is not { } box) continue;
            laidNow.Add(box);
            if (d.shows * shown <= 0.003f) continue;
            float since = t - said.from;
            if (d.special) LayCloth(d, said, box, view, letters, since, shown);
            else Lay(d, said, box, view, letters, since, shown * d.shows);
        }
        gone.Clear();
        foreach (var kv in drawn)
            if (kv.Value.seen != turn) gone.Add(kv.Key);
        foreach (var s in gone)
        {
            Drop(drawn[s]);
            drawn.Remove(s);
        }
    }

    public int Standing => drawn.Count;

    WordsView viewNow;
    Vector3 headNow;
    System.Func<WordsBox, float> busy;

    float BusyNow(WordsBox b) => Busy(viewNow, b, headNow);

    static float Busy(in WordsView view, WordsBox b, Vector3 head)
    {
        float far = Mathf.Max(0.6f, Vector3.Dot(head - view.eye, view.ahead)), n = 0f;
        for (int k = 0; k < 5; k++)
        {
            float x = (b.x + (k == 1 ? -0.9f : k == 2 ? 0.9f : 0f) * b.w) * 2f * view.tall, y = (b.y + (k == 3 ? 0.9f : k == 4 ? -0.9f : 0f) * b.h) * 2f * view.tall;
            if (!Seen(view.eye, view.eye + (view.ahead + view.right * x + view.up * y) * far)) n += 0.09f;
        }
        return n;
    }

    void Begin()
    {
        at.Clear();
        uv.Clear();
        colours.Clear();
        glows.Clear();
        faces.Clear();
    }

    void Quad(List<int> into, float x0, float y0, float x1, float y1, float scale, Vector4 a, Vector4 b, Vector4 c, Vector4 d, Color colour, Vector2 off = default)
    {
        int n = at.Count;
        at.Add(new Vector3((x0 + off.x) * scale, (y0 + off.y) * scale, 1f));
        at.Add(new Vector3((x0 + off.x) * scale, (y1 + off.y) * scale, 1f));
        at.Add(new Vector3((x1 + off.x) * scale, (y1 + off.y) * scale, 1f));
        at.Add(new Vector3((x1 + off.x) * scale, (y0 + off.y) * scale, 1f));
        uv.Add(a);
        uv.Add(b);
        uv.Add(c);
        uv.Add(d);
        for (int k = 0; k < 4; k++) colours.Add(colour);
        into.Add(n);
        into.Add(n + 1);
        into.Add(n + 2);
        into.Add(n);
        into.Add(n + 2);
        into.Add(n + 3);
    }

    void Letter(Lettering letters, WordsLaid.Letter l, float x, float y, float em, float middle, float grown, float scale, Color colour, Vector2 off, float along)
    {
        if (!letters.font.GetCharacterInfo(l.c, out var i, Size)) return;
        const float unit = 1f / Size;
        float X(float v) => middle + (x + v * unit * em - middle) * grown;
        float Y(float v) => y + (Upright + (v * unit - Upright) * grown) * em;
        Vector4 To(Vector2 p) => new(p.x, p.y, along, 0f);
        Quad(faces, X(i.minX), Y(i.minY), X(i.maxX), Y(i.maxY), scale, To(i.uvBottomLeft), To(i.uvTopLeft), To(i.uvTopRight), To(i.uvBottomRight), colour, off);
    }

    void Lay(Drawn d, TalkShown.Spoken said, WordsBox box, in WordsView view, Lettering letters, float since, float much)
    {
        Begin();
        var block = d.room.block;
        float em = d.room.em, scale = 2f * view.tall, top = box.y + box.h;
        float LeftOf(int row) => d.room.side > 0 ? box.x - box.w : d.room.side < 0 ? box.x + box.w - block.rows[row] * em : box.x - block.rows[row] * em * 0.5f;
        float BaseOf(int row) => top - (row * WordsLaid.LineHigh + 0.93f) * em;
        foreach (var p in block.parts)
        {
            float come = WordsLaid.Come(said.beats, p.word, since);
            if (come <= 0f) continue;
            float x = LeftOf(p.row) + (p.from + p.to) * 0.5f * em, y = BaseOf(p.row) + 0.31f * em, w = (p.to - p.from) * 0.5f, h = 0.5f, a = w + Pad, b = h + Pad;
            Quad(glows, x - a * em, y - b * em, x + a * em, y + b * em, scale, new Vector4(-a, -b, w, h), new Vector4(-a, b, w, h), new Vector4(a, b, w, h), new Vector4(a, -b, w, h), new Color(0f, 0f, 0f, come * much));
        }
        foreach (var l in block.letters)
        {
            float come = WordsLaid.Come(said.beats, l.word, since);
            if (come <= 0f) continue;
            var p = block.parts[l.part];
            float now = WordsLaid.BeingSaid(said.beats, l.word, since), left = LeftOf(l.row);
            Letter(letters, l, left + l.x * em, BaseOf(l.row), em, left + (p.from + p.to) * 0.5f * em, 1f + WordsLaid.Larger * now, scale, new Color(now, 0f, 0f, come * much), default, 0f);
        }
        Fill(d.mesh);
        float light = WordsLaid.LightOf(pale * WordsLaid.Said);
        Colours(d.look, pale * WordsLaid.Said);
        d.look.SetVector(Glow, new Vector4(WordsLaid.Darkest(light, Settings.WordsGlow), Pad, GlowLeast));
        d.look.SetVector(Cloth, new Vector4(2f, 0f));
        OverPicture.Lay(d.mesh, letters.look, 0, GlowPass, d.look, BrightestPass);
        OverPicture.Lay(d.mesh, letters.look, 1, LettersPass, d.look, BrightestPass);
    }

    static void Colours(MaterialPropertyBlock look, Color colour)
    {
        var c = colour.linear;
        look.SetVector(BaseColor, new Vector4(c.r, c.g, c.b, 1f));
    }

    void Fill(Mesh mesh)
    {
        mesh.Clear();
        mesh.SetVertices(at);
        mesh.SetUVs(0, uv);
        mesh.SetColors(colours);
        mesh.subMeshCount = 2;
        mesh.SetTriangles(glows, 0, false);
        mesh.SetTriangles(faces, 1, false);
        mesh.bounds = new Bounds(Vector3.forward, Vector3.one * 8f);
    }

    void LayCloth(Drawn d, TalkShown.Spoken said, in WordsBox box, in WordsView view, Lettering letters, float since, float shown)
    {
        var weave = WordsCloth.Of(d.people);
        var block = d.room.block;
        float em = d.room.em, scale = 2f * view.tall, open = d.shows * WordsCloth.OpenAt(since, shown * WordsCloth.RollsUp);
        if (d.weave == null)
        {
            var dots = WordsCloth.Woven(d.people, block.wide + 2f * WordsCloth.Hem, block.High + 2f * WordsCloth.Hem, out int wide, out int high);
            d.woven = new Texture2D(wide, high, TextureFormat.RGBA32, true) { name = "A cloth of " + d.people, wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Trilinear, hideFlags = HideFlags.DontSave };
            d.woven.SetPixels32(dots);
            d.woven.Apply(true, true);
            d.weave = new Material(Letters) { name = "A cloth of " + d.people, hideFlags = HideFlags.DontSave };
            d.weave.SetTexture(BaseMap, d.woven);
            d.cloth = new Mesh { name = "A cloth" };
        }
        var middle = box;
        Vector2 At(float u, float v) => new Vector2(middle.x + (2f * u - 1f) * middle.w, middle.y + (2f * v - 1f) * middle.h) + WordsCloth.Sway(u, 1f - v, since, open);
        Begin();
        for (int j = 0; j <= Down; j++)
            for (int i = 0; i <= Across; i++)
            {
                float u = i / (float)Across, v = j / (float)Down;
                var p = At(u, v) * scale;
                at.Add(new Vector3(p.x, p.y, 1f));
                uv.Add(new Vector4(u, v, WordsCloth.Slope(u, since), 0f));
                colours.Add(Color.white);
                if (i == Across || j == Down) continue;
                int n = j * (Across + 1) + i, up = n + Across + 1;
                faces.Add(n);
                faces.Add(up);
                faces.Add(up + 1);
                faces.Add(n);
                faces.Add(up + 1);
                faces.Add(n + 1);
            }
        Fill(d.cloth);
        Begin();
        float top = box.y + box.h - WordsCloth.Hem * em;
        foreach (var l in block.letters)
        {
            float come = WordsLaid.Come(said.beats, l.word, since);
            if (come <= 0f) continue;
            var p = block.parts[l.part];
            float left = box.x - block.rows[l.row] * em * 0.5f, x = left + l.x * em, y = top - (l.row * WordsLaid.LineHigh + 0.93f) * em, now = WordsLaid.BeingSaid(said.beats, l.word, since);
            float u = (x - box.x) / (2f * box.w) + 0.5f, v = (y - box.y) / (2f * box.h) + 0.5f;
            Letter(letters, l, x, y, em, left + (p.from + p.to) * 0.5f * em, 1f + WordsLaid.Larger * now, scale, new Color(now, 0f, 0f, come), WordsCloth.Sway(u, 1f - v, since, open), u + 0.5f * em / (2f * box.w));
        }
        Fill(d.mesh);
        Colours(d.look, weave.letters);
        d.look.SetVector(Cloth, new Vector4(open, WordsCloth.Roll));
        OverPicture.Lay(d.cloth, d.weave, 1, ClothPass, d.look, BrightestPass);
        OverPicture.Lay(d.mesh, letters.look, 1, LettersPass, d.look, BrightestPass);
    }
}

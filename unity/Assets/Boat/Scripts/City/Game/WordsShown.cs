using System.Collections.Generic;
using UnityEngine;

// The words of a talk drawn in the air by the speaker's head (#1567, WordsLaid), for this machine's player and nobody else: the street signs' own letters, pale with a dark rim, each line one mesh made anew while its words come, standing in the world with everything else in front of it that is in front of it.
public sealed class WordsShown
{
    const int Size = 64, Rims = 8;

    sealed class Drawn
    {
        public readonly Mesh mesh = new() { name = "Words in the air" };
        public WordsLaid.Block block;
        public bool left;
        public int seen;
    }

    readonly Dictionary<TalkShown.Spoken, Drawn> drawn = new();
    readonly List<TalkShown.Spoken> gone = new();
    readonly Material pale, dark;
    readonly MaterialPropertyBlock look = new();
    readonly Font font;
    readonly List<Vector3> at = new();
    readonly List<Vector2> uv = new();
    readonly List<int> face = new(), rim = new();
    int turn;

    static readonly int BaseColor = Shader.PropertyToID("_BaseColor"), BaseMap = Shader.PropertyToID("_BaseMap");

    public WordsShown(Material letters)
    {
        font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        font.RequestCharactersInTexture(CityHouses.SignLetters + "?!:;", Size);
        pale = new Material(letters) { name = "Words, pale", renderQueue = 3101 };
        dark = new Material(letters) { name = "Words, dark", renderQueue = 3100 };
        Font.textureRebuilt += Rebuilt;
        Rebuilt(font);
    }

    void Rebuilt(Font f)
    {
        if (f != font) return;
        pale.SetTexture(BaseMap, font.material.mainTexture);
        dark.SetTexture(BaseMap, font.material.mainTexture);
    }

    public void Dispose()
    {
        Font.textureRebuilt -= Rebuilt;
        foreach (var d in drawn.Values) Object.Destroy(d.mesh);
        drawn.Clear();
        Object.Destroy(pale);
        Object.Destroy(dark);
    }

    float Advance(char c) => font.GetCharacterInfo(c, out var i, Size) ? i.advance / (float)Size : 0.5f;

    public void Draw(IEnumerable<(TalkShown.Spoken said, float shown)> all, float t, System.Func<int, Vector3?> mouth, Vector3 eyes, Vector3 looks, System.Func<float, float> grown = null)
    {
        turn++;
        foreach (var (said, shown) in all)
        {
            if (mouth(said.person) is not { } head) continue;
            if (!drawn.TryGetValue(said, out var d))
            {
                font.RequestCharactersInTexture(said.line.words, Size);
                bool left = WordsLaid.LeftOf(head, eyes, looks);
                drawn[said] = d = new Drawn { left = left, block = WordsLaid.Of(said.line.words, WordsLaid.WideAt((head - eyes).magnitude), Advance, left) };
            }
            d.seen = turn;
            float since = t - said.from;
            Made(d, said, since);
            var (stands, facing) = WordsLaid.Stand(head, eyes, d.left, since);
            var place = Matrix4x4.TRS(stands, facing, Vector3.one * (grown?.Invoke((head - eyes).magnitude) ?? 1f));
            Lay(d.mesh, place, dark, 0, WordsLaid.Dark, shown * 0.8f);
            Lay(d.mesh, place, pale, 1, WordsLaid.Pale, shown);
        }
        gone.Clear();
        foreach (var kv in drawn)
            if (kv.Value.seen != turn) gone.Add(kv.Key);
        foreach (var s in gone)
        {
            Object.Destroy(drawn[s].mesh);
            drawn.Remove(s);
        }
    }

    void Lay(Mesh mesh, Matrix4x4 place, Material m, int part, Color colour, float much)
    {
        colour.a = much;
        look.SetColor(BaseColor, colour);
        Graphics.DrawMesh(mesh, place, m, 0, null, part, look, UnityEngine.Rendering.ShadowCastingMode.Off, false);
    }

    void Made(Drawn d, TalkShown.Spoken said, float since)
    {
        at.Clear();
        uv.Clear();
        face.Clear();
        rim.Clear();
        const float unit = WordsLaid.Em / Size;
        foreach (var l in d.block.letters)
        {
            float come = WordsLaid.Come(said.beats, l.word, since);
            if (come <= 0f || !font.GetCharacterInfo(l.c, out var i, Size)) continue;
            float grown = Mathf.Lerp(0.6f, 1f, come);
            var foot = new Vector3(l.x, l.y - (1f - come) * WordsLaid.ComesFrom, 0f);
            for (int k = 0; k <= Rims; k++)
            {
                float a = k * Mathf.PI * 2f / Rims;
                var off = k == Rims ? Vector3.zero : new Vector3(Mathf.Cos(a), Mathf.Sin(a), 0f) * WordsLaid.Rim * WordsLaid.Em;
                Quad(k == Rims ? face : rim, i, foot + off, unit * grown);
            }
        }
        d.mesh.Clear();
        d.mesh.SetVertices(at);
        d.mesh.SetUVs(0, uv);
        d.mesh.subMeshCount = 2;
        d.mesh.SetTriangles(rim, 0);
        d.mesh.SetTriangles(face, 1);
        d.mesh.RecalculateBounds();
    }

    void Quad(List<int> into, CharacterInfo i, Vector3 foot, float unit)
    {
        int n = at.Count;
        at.Add(foot + new Vector3(i.minX, i.minY) * unit);
        at.Add(foot + new Vector3(i.minX, i.maxY) * unit);
        at.Add(foot + new Vector3(i.maxX, i.maxY) * unit);
        at.Add(foot + new Vector3(i.maxX, i.minY) * unit);
        uv.Add(i.uvBottomLeft);
        uv.Add(i.uvTopLeft);
        uv.Add(i.uvTopRight);
        uv.Add(i.uvBottomRight);
        into.Add(n);
        into.Add(n + 1);
        into.Add(n + 2);
        into.Add(n);
        into.Add(n + 2);
        into.Add(n + 3);
    }
}

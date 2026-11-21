// The scene file's object ids made from each object's place in the scene (its path of names and its component's place), so a rebuild of the same scene writes the same file and loads its objects in the same order (T19).
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

public static class SceneIds
{
    public const long KeptBelow = 100;
    public const long Step = 1000;
    const long Spread = 9_000_000_000_000_000 / Step;

    static readonly Regex Header = new(@"^--- !u!(\d+) &(-?\d+)(.*)$", RegexOptions.Multiline);
    static readonly Regex Local = new(@"\{fileID: (-?\d+)\}");
    static readonly Regex Field = new(@"^  (m_Name|m_GameObject|m_Father): ?(.*)$", RegexOptions.Multiline);
    static readonly Regex Owned = new(@"^  - component: \{fileID: (-?\d+)\}", RegexOptions.Multiline);
    static readonly Regex Child = new(@"^  - \{fileID: (-?\d+)\}", RegexOptions.Multiline);

    sealed class Block
    {
        public int type;
        public long id;
        public string text;
    }

    public static string Stable(string scene)
    {
        var blocks = new List<Block>();
        var heads = Header.Matches(scene);
        if (heads.Count == 0) return scene;
        string top = scene.Substring(0, heads[0].Index);
        for (int i = 0; i < heads.Count; i++)
        {
            int end = i + 1 < heads.Count ? heads[i + 1].Index : scene.Length;
            blocks.Add(new Block
            {
                type = int.Parse(heads[i].Groups[1].Value, CultureInfo.InvariantCulture),
                id = long.Parse(heads[i].Groups[2].Value, CultureInfo.InvariantCulture),
                text = scene.Substring(heads[i].Index, end - heads[i].Index),
            });
        }
        var byId = new Dictionary<long, Block>();
        foreach (var b in blocks) byId[b.id] = b;

        var names = new Dictionary<long, string>();
        var parts = new Dictionary<long, List<long>>();
        var holderOf = new Dictionary<long, long>();
        var fatherOf = new Dictionary<long, long>();
        var children = new Dictionary<long, List<long>>();
        foreach (var b in blocks)
        {
            if (b.type == 1)
            {
                names[b.id] = Value(b.text, "m_Name");
                var list = new List<long>();
                foreach (Match m in Owned.Matches(b.text)) list.Add(long.Parse(m.Groups[1].Value, CultureInfo.InvariantCulture));
                parts[b.id] = list;
                foreach (var c in list) holderOf[c] = b.id;
            }
        }
        foreach (var b in blocks)
        {
            if (!holderOf.ContainsKey(b.id) || b.type == 1) continue;
            var father = Value(b.text, "m_Father");
            if (father == null) continue;
            long f = Ref(father);
            fatherOf[b.id] = f;
            int at = b.text.IndexOf("\n  m_Children:", StringComparison.Ordinal);
            var kids = new List<long>();
            if (at >= 0)
            {
                int stop = b.text.IndexOf("\n  m_", at + 14, StringComparison.Ordinal);
                var slice = b.text.Substring(at, (stop < 0 ? b.text.Length : stop) - at);
                foreach (Match m in Child.Matches(slice)) kids.Add(long.Parse(m.Groups[1].Value, CultureInfo.InvariantCulture));
            }
            children[b.id] = kids;
        }

        var transformOf = new Dictionary<long, long>();
        foreach (var kv in fatherOf) transformOf[holderOf[kv.Key]] = kv.Key;
        var rootsOrder = new List<long>();
        foreach (var b in blocks)
            if (b.type == 1660057539)
                foreach (Match m in Local.Matches(b.text)) rootsOrder.Add(long.Parse(m.Groups[1].Value, CultureInfo.InvariantCulture));

        var paths = new Dictionary<long, string>();
        var taken = new HashSet<string>();
        void Name(long transform, string under)
        {
            if (!holderOf.TryGetValue(transform, out var go)) return;
            string path = under + "/" + (names.TryGetValue(go, out var n) ? n : "");
            string unique = path;
            for (int k = 1; taken.Contains(unique); k++) unique = path + "#" + k.ToString(CultureInfo.InvariantCulture);
            taken.Add(unique);
            paths[go] = unique;
            if (children.TryGetValue(transform, out var kids))
                foreach (var kid in kids) Name(kid, unique);
        }
        var roots = new List<long>(rootsOrder);
        foreach (var b in blocks)
            if (fatherOf.TryGetValue(b.id, out var f) && f == 0 && !roots.Contains(b.id)) roots.Add(b.id);
        foreach (var r in roots) Name(r, "");
        foreach (var b in blocks)
            if (b.type == 1 && !paths.ContainsKey(b.id))
            {
                string path = "/~" + (names.TryGetValue(b.id, out var n) ? n : "");
                string unique = path;
                for (int k = 1; taken.Contains(unique); k++) unique = path + "#" + k.ToString(CultureInfo.InvariantCulture);
                taken.Add(unique);
                paths[b.id] = unique;
            }

        var map = new Dictionary<long, long>();
        var used = new HashSet<long>();
        foreach (var b in blocks) if (b.id < KeptBelow && b.id >= 0) used.Add(b.id);
        foreach (var b in blocks)
        {
            if (b.type != 1) continue;
            long id = Step * (1 + (long)(Hash(paths[b.id]) % (ulong)Spread));
            while (used.Contains(id)) id += Step;
            used.Add(id);
            map[b.id] = id;
            var list = parts[b.id];
            for (int k = 0; k < list.Count; k++) map[list[k]] = id + 1 + k;
        }
        foreach (var b in blocks)
            if (b.id >= KeptBelow && b.id != long.MaxValue && !map.ContainsKey(b.id))
            {
                long id = Step * (1 + (long)(Hash("/!" + b.type.ToString(CultureInfo.InvariantCulture) + "/" + Local.Replace(b.text, "")) % (ulong)Spread)) + Step - 1;
                while (used.Contains(id)) id += Step;
                used.Add(id);
                map[b.id] = id;
            }

        foreach (var b in blocks)
        {
            var head = Header.Match(b.text);
            long now = map.TryGetValue(b.id, out var to) ? to : b.id;
            string body = b.text.Substring(head.Length);
            body = Local.Replace(body, m =>
            {
                long was = long.Parse(m.Groups[1].Value, CultureInfo.InvariantCulture);
                return map.TryGetValue(was, out var t) ? "{fileID: " + t.ToString(CultureInfo.InvariantCulture) + "}" : m.Value;
            });
            b.text = "--- !u!" + head.Groups[1].Value + " &" + now.ToString(CultureInfo.InvariantCulture) + head.Groups[3].Value + body;
            b.id = now;
        }
        var sorted = new List<Block>(blocks);
        var kept = new Dictionary<Block, int>();
        for (int i = 0; i < blocks.Count; i++) kept[blocks[i]] = i;
        sorted.Sort((a, c) =>
        {
            bool fa = a.id == long.MaxValue, fc = c.id == long.MaxValue;
            if (fa != fc) return fa ? 1 : -1;
            int by = a.id.CompareTo(c.id);
            return by != 0 ? by : kept[a].CompareTo(kept[c]);
        });
        var o = new StringBuilder(top);
        foreach (var b in sorted)
        {
            o.Append(b.text);
            if (!b.text.EndsWith("\n", StringComparison.Ordinal)) o.Append('\n');
        }
        string made = o.ToString();
        if (!scene.EndsWith("\n", StringComparison.Ordinal) && made.EndsWith("\n", StringComparison.Ordinal)) made = made.Substring(0, made.Length - 1);
        return made;
    }

    static string Value(string text, string name)
    {
        foreach (Match m in Field.Matches(text))
            if (m.Groups[1].Value == name) return m.Groups[2].Value.TrimEnd('\r');
        return null;
    }

    static long Ref(string value)
    {
        var m = Local.Match(value);
        return m.Success ? long.Parse(m.Groups[1].Value, CultureInfo.InvariantCulture) : 0;
    }

    public static ulong Hash(string text)
    {
        ulong h = 14695981039346656037UL;
        foreach (char c in text)
        {
            h ^= c;
            h *= 1099511628211UL;
        }
        return h;
    }
}

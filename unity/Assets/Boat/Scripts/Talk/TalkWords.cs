using System.Collections.Generic;
using System.Text;

// The plain words the talk is put together with (D50): numbers and coins said as words, a frame's {slots} filled, every sentence begun with a capital, and a line's sentences counted; nothing here knows a voice.
public static class TalkWords
{
    static readonly string[] Ones = { "no", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine", "ten", "eleven", "twelve", "thirteen", "fourteen", "fifteen", "sixteen", "seventeen", "eighteen", "nineteen" };
    static readonly string[] Tens = { "", "", "twenty", "thirty", "forty", "fifty", "sixty", "seventy", "eighty", "ninety" };

    public static bool IsNumberWord(string word)
    {
        string w = word.Trim('.', ',', '?', '!', ';', ':').ToLowerInvariant();
        foreach (var part in w.Split('-'))
            if (part.Length > 0 && (System.Array.IndexOf(Ones, part) > 0 || System.Array.IndexOf(Tens, part) > 1 || part == "hundred" || part == "thousand")) return true;
        return false;
    }

    public static string Number(int n)
    {
        if (n < 0) return "less than " + Number(-n);
        if (n < 20) return Ones[n];
        if (n < 100) return Tens[n / 10] + (n % 10 == 0 ? "" : "-" + Ones[n % 10]);
        if (n < 1000) return Ones[n / 100] + " hundred" + (n % 100 == 0 ? "" : " and " + Number(n % 100));
        return Number(n / 1000) + " thousand" + (n % 1000 == 0 ? "" : " " + Number(n % 1000));
    }

    public static string Coins(int sum)
    {
        if (sum <= 0) return "nothing";
        var parts = new List<string>();
        int g = sum / global::Coins.Gold, s = sum % global::Coins.Gold / global::Coins.Silver, b = sum % global::Coins.Silver;
        if (g > 0) parts.Add(Number(g) + " gold");
        if (s > 0) parts.Add(Number(s) + " silver");
        if (b > 0) parts.Add(Number(b) + " bronze");
        return List(parts);
    }

    public static string Reward(Reward r)
    {
        var parts = new List<string>();
        if (r.coins > 0) parts.Add(Coins(r.coins));
        foreach (var g in r.goods) parts.Add(Number(g.Value) + " " + g.Key);
        return parts.Count == 0 ? "my thanks" : List(parts);
    }

    public static string List(IList<string> parts)
    {
        if (parts.Count == 0) return "";
        if (parts.Count == 1) return parts[0];
        var first = new List<string>(parts);
        first.RemoveAt(first.Count - 1);
        return string.Join(", ", first) + " and " + parts[parts.Count - 1];
    }

    public static string Fill(string frame, IDictionary<string, string> slots, bool capital = true)
    {
        var sb = new StringBuilder();
        int k = 0;
        while (k < frame.Length)
        {
            int open = frame.IndexOf('{', k);
            if (open < 0)
            {
                sb.Append(frame, k, frame.Length - k);
                break;
            }
            int close = frame.IndexOf('}', open);
            sb.Append(frame, k, open - k);
            string key = frame.Substring(open + 1, close - open - 1);
            sb.Append(slots != null && slots.TryGetValue(key, out var v) ? v : "");
            k = close + 1;
        }
        return capital ? Capitalised(sb.ToString().Trim()) : sb.ToString().Trim();
    }

    public static string Capitalised(string text)
    {
        var c = text.ToCharArray();
        bool start = true;
        for (int k = 0; k < c.Length; k++)
        {
            if (start && char.IsLetter(c[k]))
            {
                c[k] = char.ToUpperInvariant(c[k]);
                start = false;
            }
            else if (start && !char.IsWhiteSpace(c[k]) && c[k] != '\'' && c[k] != '"') start = false;
            if (Ends(c[k]) && (k + 1 == c.Length || c[k + 1] == ' ')) start = true;
        }
        return new string(c);
    }

    static bool Ends(char ch) => ch == '.' || ch == '?' || ch == '!';

    public static int Sentences(string text)
    {
        if (string.IsNullOrWhiteSpace(text)) return 0;
        int n = 0;
        for (int k = 0; k < text.Length; k++)
            if (Ends(text[k]) && (k + 1 == text.Length || text[k + 1] == ' ') && (k == 0 || !Ends(text[k - 1]))) n++;
        return Ends(text.TrimEnd()[text.TrimEnd().Length - 1]) ? n : n + 1;
    }

    public static bool Gesture(string entry) => entry.StartsWith("a ") || entry.StartsWith("an ");

    public static bool HasWord(string text, string word)
    {
        string t = " " + Plain(text) + " ", w = " " + Plain(word) + " ";
        return t.Contains(w);
    }

    static string Plain(string s)
    {
        var sb = new StringBuilder();
        foreach (char ch in s.ToLowerInvariant()) sb.Append(char.IsLetter(ch) || ch == '\'' ? ch : ' ');
        return System.Text.RegularExpressions.Regex.Replace(sb.ToString(), " +", " ").Trim();
    }
}

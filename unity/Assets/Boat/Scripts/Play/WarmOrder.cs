using System;
using System.Collections.Generic;

// Which listed forms are made ready next, and when (WarmByName): the nearest place's first (told anew where one stands, Stand), each form once, those the build has not left out. A form that would hold a frame longer than HoldsAtMost, by what it took where it was recorded and by how much slower or faster this machine has been so far, is made only behind the dark; once one plays such a form is left to be met, for nothing here may stop the game by itself. The dark is kept for the nearest place's forms and for the dear ones of all places.
public sealed class WarmOrder
{
    public const double HoldsAtMost = 5.0, DarkFrameMs = 60.0, NewFrameMs = 600.0, NewFrom = 8.0;
    const int KnownAfter = 12;
    const double Unknown = 1.0, SlowerMost = 50.0, FasterMost = 0.02;

    sealed class Waiting
    {
        public ListedForm form;
        public int place;
    }

    readonly List<Waiting> waiting = new();
    readonly HashSet<string> settled = new();
    readonly List<FormList> lists;
    readonly Func<ShaderForm, bool> has;
    readonly string[] comeLater;
    double recorded, took;
    int timed;

    public int All { get; }
    public int Made { get; private set; }
    public int Gone { get; private set; }
    public double Factor => timed < KnownAfter || recorded <= 0.0 ? 1.0 : Math.Max(FasterMost, Math.Min(SlowerMost, took / recorded));

    public bool New => Factor >= NewFrom;

    public WarmOrder(List<FormList> lists, Func<FormList, double> metresOff, Func<ShaderForm, bool> has, params string[] comeLater)
    {
        this.lists = lists;
        this.has = has;
        this.comeLater = comeLater;
        Stand(metresOff);
        All = waiting.Count;
    }

    public void Stand(Func<FormList, double> metresOff)
    {
        var near = new List<(double off, int at)>();
        for (int i = 0; i < lists.Count; i++) near.Add((metresOff(lists[i]), i));
        near.Sort((a, b) => a.off != b.off ? a.off.CompareTo(b.off) : a.at.CompareTo(b.at));
        var known = new HashSet<string>(settled);
        waiting.Clear();
        for (int k = 0; k < near.Count; k++)
        {
            var forms = lists[near[k].at].forms;
            for (int i = 0; i < forms.Count; i++) Wait(forms[i], k, known);
            foreach (string word in comeLater) WaitToo(forms, word, k, known);
        }
    }

    void Wait(ListedForm form, int place, HashSet<string> known)
    {
        if (known.Add(form.form.name)) waiting.Add(new Waiting { form = form, place = place });
    }

    void WaitToo(List<ListedForm> forms, string word, int place, HashSet<string> known)
    {
        for (int i = 0; i < forms.Count; i++)
            if (With(forms[i], word) is { } later && !known.Contains(later.form.name) && has(later.form)) Wait(later, place, known);
    }

    static ListedForm With(ListedForm f, string word)
    {
        if (f.form.on.Contains(word)) return null;
        var on = new List<string>(f.form.on) { word };
        return new ListedForm(new ShaderForm(f.form.shader, f.form.pass, on), f.ms);
    }

    public static double Off(FormList list, int world, float x, float z)
    {
        if (!list.placed || list.world != world) return double.MaxValue;
        double dx = list.x - x, dz = list.z - z;
        return Math.Sqrt(dx * dx + dz * dz);
    }

    double Takes(ListedForm f) => (f.ms > 0.0 ? f.ms : Unknown) * Factor;

    bool Dear(ListedForm f) => Takes(f) > HoldsAtMost;

    public int Waits => waiting.Count;

    public int DearLeft => Count(w => Dear(w.form));

    public bool WantsTheDark => Count(w => w.place == 0 || Dear(w.form)) > 0;

    public bool Done(bool dark) => dark ? waiting.Count == 0 : Count(w => !Dear(w.form)) == 0;

    int Count(Func<Waiting, bool> which)
    {
        int n = 0;
        foreach (var w in waiting)
            if (which(w)) n++;
        return n;
    }

    public List<ListedForm> Next(bool dark, double budget, int most)
    {
        var next = new List<ListedForm>();
        double all = 0.0;
        for (int round = dark ? 0 : 2; round < 3 && next.Count < most; round++)
            for (int at = 0; at < waiting.Count && next.Count < most;)
            {
                var w = waiting[at];
                bool dear = Dear(w.form);
                if (round == 0 && w.place != 0 || round == 1 && !dear || !dark && dear)
                {
                    at++;
                    continue;
                }
                if (next.Count > 0 && all + Takes(w.form) > budget) return next;
                waiting.RemoveAt(at);
                settled.Add(w.form.form.name);
                if (!has(w.form.form))
                {
                    Gone++;
                    continue;
                }
                next.Add(w.form);
                all += Takes(w.form);
            }
        return next;
    }

    public void Took(List<ListedForm> forms, double ms, bool alone = true)
    {
        Made += forms.Count;
        if (!alone && timed >= KnownAfter) return;
        for (int i = 0; i < forms.Count; i++)
        {
            if (forms[i].ms <= 0.0) continue;
            recorded += forms[i].ms;
            timed++;
        }
        took += Math.Max(ms, 0.0);
    }
}

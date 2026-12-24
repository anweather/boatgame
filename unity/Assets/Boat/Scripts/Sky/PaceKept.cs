// The world's pace as a fog's or a calm's plan is known by: one object for all paces that are equal once what the plan does not read is set aside, so that a key holds a reference, and neither hashes nor compares the pace's seventy-odd numbers at each asking.
using System.Collections.Concurrent;

public sealed class PaceKept
{
    const int Last = 4;

    public readonly int number;

    PaceKept(int number) => this.number = number;

    public sealed class For
    {
        readonly System.Func<PaceSettings, PaceSettings> asRead;
        readonly ConcurrentDictionary<PaceSettings, PaceKept> all = new();
        readonly System.Threading.ThreadLocal<Asked> asked = new(() => new Asked());

        sealed class Asked
        {
            public readonly PaceSettings[] pace = new PaceSettings[Last];
            public readonly PaceKept[] kept = new PaceKept[Last];
            public int next;
        }

        public For(System.Func<PaceSettings, PaceSettings> asRead) => this.asRead = asRead;

        public PaceKept Of(in PaceSettings pace)
        {
            var mine = asked.Value;
            for (int k = 0; k < Last; k++)
                if (mine.kept[k] != null && mine.pace[k].Equals(pace)) return mine.kept[k];
            var read = asRead(pace);
            if (!all.TryGetValue(read, out var kept)) kept = all.GetOrAdd(read, new PaceKept(all.Count));
            (mine.pace[mine.next], mine.kept[mine.next]) = (pace, kept);
            mine.next = (mine.next + 1) % Last;
            return kept;
        }
    }
}

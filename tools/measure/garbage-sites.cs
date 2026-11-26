// The Editor's eval that reads a profile a development build wrote (FrameMeter's -bench-profile) and sums every GC.Alloc sample by the marker over it and its call stack: GARBAGE_RAW is the .raw, GARBAGE_OUT the table it writes.
var path = "GARBAGE_RAW";
var outPath = "GARBAGE_OUT";
if (!UnityEditorInternal.ProfilerDriver.LoadProfile(path, false)) return "could not load " + path;
int first = UnityEditorInternal.ProfilerDriver.firstFrameIndex, last = UnityEditorInternal.ProfilerDriver.lastFrameIndex;
var bytes = new System.Collections.Generic.Dictionary<string, long>();
var counts = new System.Collections.Generic.Dictionary<string, long>();
var names = new System.Collections.Generic.Dictionary<ulong, string>();
var stack = new System.Collections.Generic.List<ulong>();
var path2 = new System.Collections.Generic.List<string>();
var left = new System.Collections.Generic.List<int>();
long all = 0; int frames = 0;
for (int f = first; f <= last; f++)
{
    frames++;
    for (int thread = 0; thread < 256; thread++)
    {
        using var v = UnityEditorInternal.ProfilerDriver.GetRawFrameDataView(f, thread);
        if (v == null || !v.valid) break;
        int gc = v.GetMarkerId("GC.Alloc");
        if (gc == UnityEditor.Profiling.FrameDataView.invalidMarkerId) continue;
        path2.Clear(); left.Clear();
        for (int i = 0; i < v.sampleCount; i++)
        {
            while (left.Count > 0 && left[left.Count - 1] == 0) { left.RemoveAt(left.Count - 1); path2.RemoveAt(path2.Count - 1); }
            if (left.Count > 0) left[left.Count - 1]--;
            int marker = v.GetSampleMarkerId(i);
            if (marker == gc)
            {
                long size = v.GetSampleMetadataCount(i) > 0 ? v.GetSampleMetadataAsLong(i, 0) : 0;
                var sb = new System.Text.StringBuilder();
                sb.Append(v.threadName).Append(" | ");
                for (int p = System.Math.Max(0, path2.Count - 2); p < path2.Count; p++) sb.Append(path2[p]).Append(" > ");
                stack.Clear();
                v.GetSampleCallstack(i, stack);
                int shown = 0;
                foreach (var a in stack)
                {
                    if (!names.TryGetValue(a, out var n))
                    {
                        var m = v.ResolveMethodInfo(a);
                        n = string.IsNullOrEmpty(m.methodName) ? "" : m.methodName + (string.IsNullOrEmpty(m.sourceFileName) ? "" : " (" + System.IO.Path.GetFileName(m.sourceFileName) + ":" + m.sourceFileLine + ")");
                        names[a] = n;
                    }
                    if (n.Length == 0) continue;
                    sb.Append(" <- ").Append(n);
                    if (++shown >= 6) break;
                }
                var key = sb.ToString();
                bytes.TryGetValue(key, out long b); bytes[key] = b + size;
                counts.TryGetValue(key, out long c); counts[key] = c + 1;
                all += size;
            }
            int children = v.GetSampleChildrenCount(i);
            if (children > 0) { path2.Add(v.GetSampleName(i)); left.Add(children); }
        }
    }
}
var rows = new System.Collections.Generic.List<System.Collections.Generic.KeyValuePair<string, long>>(bytes);
rows.Sort((a, b) => b.Value.CompareTo(a.Value));
var o = new System.Text.StringBuilder();
o.AppendLine(string.Format(System.Globalization.CultureInfo.InvariantCulture, "# {0}: {1} frames, {2:0} bytes a frame in all", path, frames, all / (double)System.Math.Max(frames, 1)));
o.AppendLine("bytes_a_frame\tallocs_a_frame\tsite");
foreach (var r in rows) o.AppendLine(string.Format(System.Globalization.CultureInfo.InvariantCulture, "{0:0}\t{1:0.00}\t{2}", r.Value / (double)frames, counts[r.Key] / (double)frames, r.Key));
System.IO.File.WriteAllText(outPath, o.ToString());
return string.Format(System.Globalization.CultureInfo.InvariantCulture, "{0} frames, {1:0} bytes a frame, {2} sites", frames, all / (double)System.Math.Max(frames, 1), rows.Count);

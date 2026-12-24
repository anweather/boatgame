using System.Collections.Generic;
using System.IO;
using System.Text;

// What the bench writes beside its table (-bench <file>): a file a subject, <file>.<subject>.txt, written whole again after each view so a run cut short keeps what it had.
public sealed class BenchFiles
{
    readonly string table;
    readonly Dictionary<string, StringBuilder> texts = new();

    public BenchFiles(string table) => this.table = table;

    public string Table => table;

    public StringBuilder this[string subject]
    {
        get
        {
            if (!texts.TryGetValue(subject, out var text)) texts[subject] = text = new StringBuilder();
            return text;
        }
    }

    public void Write(string subject) => File.WriteAllText(Path.ChangeExtension(table, subject + ".txt"), this[subject].ToString());

    public void Add(string subject, string line)
    {
        this[subject].AppendLine(line);
        Write(subject);
    }
}

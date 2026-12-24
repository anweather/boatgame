using System.IO;

// The saves kept as files in a folder (B173): a name is a file's name there, and a text put is on the disk itself before it is said to be, so a power cut leaves no empty file under a good name.
public sealed class FileSaveStore : ISaveStore
{
    public readonly string Folder;

    public FileSaveStore(string folder) => Folder = folder;

    public string PathOf(string name) => Path.Combine(Folder, name);

    public bool Has(string name) => File.Exists(PathOf(name));

    public string Text(string name) => File.ReadAllText(PathOf(name));

    public void Put(string name, string text)
    {
        var bytes = new System.Text.UTF8Encoding(false).GetBytes(text);
        using var file = new FileStream(PathOf(name), FileMode.Create, FileAccess.Write);
        file.Write(bytes, 0, bytes.Length);
        file.Flush(true);
    }

    public void Copy(string from, string to) => File.Copy(PathOf(from), PathOf(to), true);

    public void Move(string from, string to) => File.Move(PathOf(from), PathOf(to));

    public void Remove(string name) => File.Delete(PathOf(name));
}

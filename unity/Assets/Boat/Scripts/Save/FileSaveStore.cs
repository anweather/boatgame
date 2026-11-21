using System.IO;

// The saves kept as files in a folder (B173): a name is a file's name there.
public sealed class FileSaveStore : ISaveStore
{
    public readonly string Folder;

    public FileSaveStore(string folder) => Folder = folder;

    public string PathOf(string name) => Path.Combine(Folder, name);

    public bool Has(string name) => File.Exists(PathOf(name));

    public string Text(string name) => File.ReadAllText(PathOf(name));

    public void Put(string name, string text) => File.WriteAllText(PathOf(name), text);

    public void Copy(string from, string to) => File.Copy(PathOf(from), PathOf(to), true);

    public void Move(string from, string to) => File.Move(PathOf(from), PathOf(to));

    public void Remove(string name) => File.Delete(PathOf(name));
}

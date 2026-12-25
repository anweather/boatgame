using System.IO;

// The saves kept as files in a folder (B173): a name is a file's name there, and a text put is on the disk itself before it is said to be, so a power cut leaves no empty file under a good name. A file another program holds for a moment, as a virus scanner holds one just written, is asked for again a few times (Patiently, HeldFile); one that stays held or refused is an IOException whatever Windows called it, so whoever reads the saves goes on to the next.
public sealed class FileSaveStore : ISaveStore
{
    public readonly string Folder;

    public FileSaveStore(string folder) => Folder = folder;

    public string PathOf(string name) => Path.Combine(Folder, name);

    public bool Has(string name) => File.Exists(PathOf(name));

    public string Text(string name) => Patiently(() => File.ReadAllText(PathOf(name)));

    public void Put(string name, string text)
    {
        var bytes = new System.Text.UTF8Encoding(false).GetBytes(text);
        Patiently(() =>
        {
            using var file = new FileStream(PathOf(name), FileMode.Create, FileAccess.Write);
            file.Write(bytes, 0, bytes.Length);
            file.Flush(true);
            return true;
        });
    }

    public void Copy(string from, string to) => Patiently(() => { File.Copy(PathOf(from), PathOf(to), true); return true; });

    public void Move(string from, string to) => Patiently(() => { File.Move(PathOf(from), PathOf(to)); return true; });

    public void Remove(string name) => Patiently(() => { File.Delete(PathOf(name)); return true; });

    static bool Gone(System.Exception e) => e is FileNotFoundException or DirectoryNotFoundException or PathTooLongException;

    static bool Refused(System.Exception e) => e is IOException or System.UnauthorizedAccessException;

    static bool Tried<T>(System.Func<T> work, int tried, out T done)
    {
        done = default;
        try { done = work(); return true; }
        catch (System.Exception e) when (Refused(e) && HeldFile.AskedAgain(tried, Gone(e))) { return false; }
        catch (System.UnauthorizedAccessException e) { throw new IOException(e.Message, e); }
    }

    public static T Patiently<T>(System.Func<T> work)
    {
        T done;
        for (int tried = 1; !Tried(work, tried, out done); tried++) System.Threading.Thread.Sleep(HeldFile.RestMilliseconds);
        return done;
    }
}

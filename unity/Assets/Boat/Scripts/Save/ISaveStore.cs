// Where saves are kept (B173): texts by name, put whole, copied, moved and removed. FileSaveStore keeps them in a folder, MemorySaveStore in memory for tests.
public interface ISaveStore
{
    bool Has(string name);
    string Text(string name);
    void Put(string name, string text);
    void Copy(string from, string to);
    void Move(string from, string to);
    void Remove(string name);
}

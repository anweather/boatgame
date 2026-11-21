// A save's text (B173): a SaveGame written as text and read back. The game writes it with Unity's JSON (UnitySaveJson); the core with SaveJson, its twin.
public interface ISaveFormat
{
    string Write(SaveGame save);
    SaveGame Read(string text);
}

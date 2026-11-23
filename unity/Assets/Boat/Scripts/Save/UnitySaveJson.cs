using UnityEngine;

// A save's text as the game writes it (B173): Unity's JSON, set out on lines, as every save before was written.
public sealed class UnitySaveJson : ISaveFormat
{
    public string Write(SaveGame save) => JsonUtility.ToJson(save, true);

    public SaveGame Read(string text) => JsonUtility.FromJson<SaveGame>(text);
}

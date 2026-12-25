using UnityEngine;

// A save's text as the game writes it (B173): Unity's JSON, set out on lines, as every save before was written; a crew with nothing of the old song has no line of it, nor one with no new home of that, nor one whose village no great storm has come to, so its text is as it was before there was any.
public sealed class UnitySaveJson : ISaveFormat
{
    public string Write(SaveGame save) => SaveGame.WithNoRuin(SaveGame.WithNoSong(JsonUtility.ToJson(save, true)));

    public SaveGame Read(string text) => JsonUtility.FromJson<SaveGame>(text);
}

using UnityEngine;

// The singers of the old song wherever they are in the sailing world (behind -song-in-pieces): so far only the voice each sings with, the one they talk with.
public static class SingersShown
{
    public sealed class Voiced
    {
        public HumMouth mouth;
        public bool old, child;
    }

    public static Voiced Voice(int place)
    {
        var singer = SongInPlay.Instance?.Cities is { } cities && cities.Exists(c => c.place == place) ? Singers.Of(SongInPlay.Instance.CityOf(place).kind) : null;
        return singer == null ? null : new Voiced { mouth = MouthOf(singer), old = singer.age == AgeBand.Old, child = singer.age == AgeBand.Child };
    }

    public static HumMouth MouthOf(CitySinger s) => HumMouth.Of(1628 + s.name.Length * 31 + s.name[0], s.woman, s.age == AgeBand.Child, s.age == AgeBand.Old);

    public static Vector3? MouthOf(int line) => null;
}

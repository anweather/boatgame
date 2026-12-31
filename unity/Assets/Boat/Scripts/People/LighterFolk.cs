using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Text;

// The villages' and the castle's people as two lighter figures each (-city-clothes, #566), read from one small file (Resources/PeopleLess/less) made by core/PeoplePosed (`less`): one of CityWardrobe.Less triangles for whoever is past CityFolk.MiddleTo, and one of a few in the same clothes for those past CrowdCost.Baked, in place of the plain figure; and how far each one's soles reach under the ground, which they are lifted by.
public sealed class LighterFolk
{
    public const string File = "PeopleLess/less";

    public readonly struct Two
    {
        public readonly PersonShape less, afar;
        public readonly float sole;

        public Two(PersonShape less, PersonShape afar, float sole) => (this.less, this.afar, this.sole) = (less, afar, sole);
    }

    readonly Dictionary<string, Two> all = new();

    public int Count => all.Count;

    public LighterFolk(byte[] kept)
    {
        using var small = new DeflateStream(new MemoryStream(kept), CompressionMode.Decompress);
        using var r = new BinaryReader(small, Encoding.UTF8);
        for (int n = r.ReadInt32(); n > 0; n--)
        {
            string name = r.ReadString();
            float sole = r.ReadSingle();
            all[name] = new Two(new PersonShape(name, r.ReadBytes(r.ReadInt32())), new PersonShape(name, r.ReadBytes(r.ReadInt32())), sole);
        }
    }

    public Two? Of(string model) => all.TryGetValue(model, out var two) ? two : null;

    public float SoleOf(string model) => all.TryGetValue(model, out var two) ? two.sole : 0f;
}

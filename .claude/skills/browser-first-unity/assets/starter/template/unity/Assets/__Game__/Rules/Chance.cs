// Chance from a seed: the same seed gives the same row of numbers in Unity, in a test and on the page.
namespace __Game__.Rules
{
    public sealed class Chance
    {
        uint at;

        public Chance(int seed)
        {
            unchecked { at = (uint)seed * 2654435761u + 1013904223u; }
            if (at == 0u) at = 1u;
        }

        public float Next()
        {
            unchecked
            {
                at ^= at << 13;
                at ^= at >> 17;
                at ^= at << 5;
            }
            return (at >> 8) / 16777216f;
        }

        public float Between(float least, float most) => least + (most - least) * Next();
    }
}

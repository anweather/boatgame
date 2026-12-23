using __Game__.Rules;
using UnityEngine;

// Shows the crag, and says how high it is under one's feet.
namespace __Game__.Play
{
    public sealed class CragShown : MonoBehaviour, IStoodOn
    {
        Crag.Rock rock;

        public float Height(Vector3 at) => Crag.Height(rock, at);

        void Awake()
        {
            rock = Crag.Make(Places.Crag);
            Laid.Shape(rock.shape, transform);
            transform.position = Places.Crag;
        }
    }
}

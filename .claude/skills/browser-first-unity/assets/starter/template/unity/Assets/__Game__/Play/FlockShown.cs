using __Game__.Rules;
using UnityEngine;

// Shows the flock: asks Flock for the next moment and puts a body where each bird is.
namespace __Game__.Play
{
    public sealed class FlockShown : MonoBehaviour
    {
        Bodies bodies;

        public Flock.State State { get; private set; }

        void Start()
        {
            State = Flock.Make(Places.Flock, 7);
            bodies = new Bodies(transform, State.birds.Length, 0.42f, 0.14f, new Color(0.29f, 0.33f, 0.38f));
        }

        void Update()
        {
            var walker = Field.Here.Walker.State;
            Flock.Step(State, walker.at, new Vector2(walker.way.x, walker.way.z).magnitude, Time.deltaTime);
            for (int i = 0; i < State.birds.Length; i++) bodies.Put(i, State.birds[i].at, State.birds[i].turned);
        }
    }
}

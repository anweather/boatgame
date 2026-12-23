using UnityEngine;

// Where each thing stands, in metres: the page and Unity both read it here. x is to the right, y up, z ahead.
namespace __Game__.Rules
{
    public static class Places
    {
        public static readonly Vector3 Flock = new Vector3(0f, 0f, 14f);
        public static readonly Vector3 Crag = new Vector3(-12f, 0f, 12f);
    }
}

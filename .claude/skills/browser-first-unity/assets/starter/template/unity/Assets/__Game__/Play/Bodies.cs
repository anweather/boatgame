using UnityEngine;

// The page's plain bodies in Unity: capsules with a nose. Put a model in their place when there is one.
namespace __Game__.Play
{
    public sealed class Bodies
    {
        readonly Transform[] all;

        public Bodies(Transform parent, int many, float tall, float wide, Color colour)
        {
            all = new Transform[many];
            for (int i = 0; i < many; i++)
            {
                all[i] = new GameObject("Body " + i).transform;
                all[i].SetParent(parent, false);
                Part(PrimitiveType.Capsule, all[i], new Vector3(0f, tall * 0.5f, 0f), new Vector3(wide * 2f, tall * 0.5f, wide * 2f), colour);
                Part(PrimitiveType.Cube, all[i], new Vector3(0f, tall * 0.8f, wide * 1.2f), Vector3.one * wide * 0.5f, colour);
            }
        }

        public void Put(int i, Vector3 at, float turned) => all[i].SetPositionAndRotation(at, Quaternion.Euler(0f, turned, 0f));

        static void Part(PrimitiveType kind, Transform on, Vector3 at, Vector3 size, Color colour)
        {
            var part = GameObject.CreatePrimitive(kind);
            Object.Destroy(part.GetComponent<Collider>());
            part.transform.SetParent(on, false);
            part.transform.localPosition = at;
            part.transform.localScale = size;
            part.GetComponent<Renderer>().material.color = colour;
        }
    }
}

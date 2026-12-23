using System;
using __Game__.Rules;
using UnityEngine;

// The field of the page, in Unity: a floor, the one who walks, and every thing of the list. It lays itself when Play is pressed in an empty, unsaved scene; in a scene of your own, put this component on an empty object.
namespace __Game__.Play
{
    public interface IStoodOn
    {
        float Height(Vector3 at);
    }

    public sealed class Field : MonoBehaviour
    {
        static readonly Type[] things =
        {
            typeof(FlockShown),
            typeof(CragShown),
        };

        public static Field Here { get; private set; }

        public WalkerShown Walker { get; private set; }

        IStoodOn[] stoodOn = Array.Empty<IStoodOn>();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void LaysItself()
        {
            bool empty = string.IsNullOrEmpty(UnityEngine.SceneManagement.SceneManager.GetActiveScene().path);
            if (empty && FindFirstObjectByType<Field>() == null) new GameObject("Field").AddComponent<Field>();
        }

        public T Of<T>() where T : Component => GetComponentInChildren<T>();

        public float Ground(Vector3 at)
        {
            float high = 0f;
            foreach (var one in stoodOn) high = Mathf.Max(high, one.Height(at));
            return high;
        }

        void Awake()
        {
            Here = this;
            var floor = GameObject.CreatePrimitive(PrimitiveType.Plane);
            floor.transform.SetParent(transform, false);
            floor.transform.localScale = Vector3.one * 40f;
            floor.GetComponent<Renderer>().material.color = new Color(0.62f, 0.7f, 0.62f);
            Walker = Add(typeof(WalkerShown)).GetComponent<WalkerShown>();
            foreach (var thing in things) Add(thing);
            stoodOn = GetComponentsInChildren<IStoodOn>();
        }

        GameObject Add(Type thing)
        {
            var one = new GameObject(thing.Name);
            one.transform.SetParent(transform, false);
            one.AddComponent(thing);
            return one;
        }
    }
}

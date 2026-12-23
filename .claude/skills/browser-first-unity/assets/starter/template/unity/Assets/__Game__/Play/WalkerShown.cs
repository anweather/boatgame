using __Game__.Rules;
using UnityEngine;

// Reads the keys and the mouse, asks Walker what becomes of them, and puts the camera there.
namespace __Game__.Play
{
    public sealed class WalkerShown : MonoBehaviour
    {
        Transform eye;
        float turned, up;

        public Walker.State State { get; private set; }

        void Awake()
        {
            State = Walker.Make(Vector3.zero);
            var seen = Camera.main != null ? Camera.main : new GameObject("Eye") { tag = "MainCamera" }.AddComponent<Camera>();
            seen.nearClipPlane = 0.06f;
            eye = seen.transform;
        }

        void Start()
        {
            var above = State.at + new Vector3(0f, 1000f, 0f);
            State.at = new Vector3(State.at.x, Field.Here.Ground(above), State.at.z);
        }

        void Update()
        {
            if (Input.GetMouseButtonDown(0)) Cursor.lockState = CursorLockMode.Locked;
            if (Cursor.lockState == CursorLockMode.Locked)
            {
                turned += Input.GetAxisRaw("Mouse X") * 2f;
                up = Mathf.Clamp(up + Input.GetAxisRaw("Mouse Y") * 2f, -85f, 85f);
            }
            var wish = new Vector2(Held(KeyCode.D) - Held(KeyCode.A), Held(KeyCode.W) - Held(KeyCode.S));
            if (Input.GetKey(KeyCode.LeftShift)) wish *= 0.3f;
            var way = Quaternion.Euler(0f, turned, 0f) * new Vector3(wish.x, 0f, wish.y);
            Walker.Step(State, new Vector2(way.x, way.z), Input.GetKey(KeyCode.Space), Field.Here.Ground, Time.deltaTime);
            eye.SetPositionAndRotation(State.Eye, Quaternion.Euler(-up, turned, 0f));
        }

        static float Held(KeyCode key) => Input.GetKey(key) ? 1f : 0f;
    }
}

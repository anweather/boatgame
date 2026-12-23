using System.Collections.Generic;
using UnityEngine;

// A shape made by code: corners, colours and triangles, drawn by the page as it is and laid into a Mesh by Unity. Every face has corners of its own, so it is lit flat. Give a face's corners clockwise as seen from outside, as Unity wants them.
namespace __Game__.Rules
{
    public sealed class Shape
    {
        public readonly List<Vector3> corners = new List<Vector3>();
        public readonly List<Color> colours = new List<Color>();
        public readonly List<int> triangles = new List<int>();

        public void Triangle(Vector3 a, Vector3 b, Vector3 c, Color colour)
        {
            triangles.Add(Corner(a, colour));
            triangles.Add(Corner(b, colour));
            triangles.Add(Corner(c, colour));
        }

        public void Quad(Vector3 a, Vector3 b, Vector3 c, Vector3 d, Color colour)
        {
            int first = Corner(a, colour), second = Corner(b, colour), third = Corner(c, colour), fourth = Corner(d, colour);
            triangles.Add(first);
            triangles.Add(second);
            triangles.Add(third);
            triangles.Add(first);
            triangles.Add(third);
            triangles.Add(fourth);
        }

        public void Box(Vector3 middle, Vector3 size, Color colour)
        {
            Vector3 x = new Vector3(size.x * 0.5f, 0f, 0f), y = new Vector3(0f, size.y * 0.5f, 0f), z = new Vector3(0f, 0f, size.z * 0.5f);
            Face(middle + y, x, z, colour);
            Face(middle - y, x, -z, colour);
            Face(middle + x, y, -z, colour);
            Face(middle - x, y, z, colour);
            Face(middle + z, x, -y, colour);
            Face(middle - z, x, y, colour);
        }

        public void Tube(Vector3 foot, float wideBelow, float wideAbove, float tall, int sides, Color colour)
        {
            Vector3 top = foot + new Vector3(0f, tall, 0f);
            for (int i = 0; i < sides; i++)
            {
                Vector3 one = Way(360f * i / sides), next = Way(360f * (i + 1) / sides);
                Quad(top + one * wideAbove, foot + one * wideBelow, foot + next * wideBelow, top + next * wideAbove, colour);
                Triangle(top, top + one * wideAbove, top + next * wideAbove, colour);
                Triangle(foot, foot + next * wideBelow, foot + one * wideBelow, colour);
            }
        }

        public void Fan(Vector3 at, float turned, float half, float far, Color colour)
        {
            int many = Mathf.Max(2, Mathf.CeilToInt(half / 4f));
            for (int i = 0; i < many; i++)
                Triangle(at, at + Way(turned - half + 2f * half * i / many) * far, at + Way(turned - half + 2f * half * (i + 1) / many) * far, colour);
        }

        public static Vector3 Way(float turned) => new Vector3(Mathf.Sin(turned * Mathf.Deg2Rad), 0f, Mathf.Cos(turned * Mathf.Deg2Rad));

        void Face(Vector3 middle, Vector3 across, Vector3 along, Color colour) =>
            Quad(middle - across - along, middle - across + along, middle + across + along, middle + across - along, colour);

        int Corner(Vector3 at, Color colour)
        {
            corners.Add(at);
            colours.Add(colour);
            return corners.Count - 1;
        }
    }
}

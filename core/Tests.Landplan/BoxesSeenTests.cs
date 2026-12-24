using NUnit.Framework;
using UnityEngine;

// The boxes of a stand in the eye's picture (BoxesSeen): in it is every box no plane has all eight corners outside of, as the engine says, and how far one is, is how far its nearest point is.
public class BoxesSeenTests
{
    const int Boxes = 4000;

    static float R(int k, int salt, float from, float to) => Mathf.Lerp(from, to, Seeded.Unit(k, salt));

    static Vector3 V(int k, int salt, float half) => new(R(k, salt, -half, half), R(k, salt + 1, -half * 0.1f, half * 0.1f), R(k, salt + 2, -half, half));

    [Test]
    public void EachIsInThePictureAndAsFarAsAskedOfItAlone()
    {
        Vector3[] lo = new Vector3[Boxes], hi = new Vector3[Boxes];
        for (int k = 0; k < Boxes; k++)
        {
            var at = V(k, 1, 900f);
            var half = new Vector3(R(k, 11, 1f, 20f), R(k, 12, 1f, 9f), R(k, 13, 1f, 20f));
            (lo[k], hi[k]) = (at - half, at + half);
        }
        var seen = new BoxesSeen();
        int inside = 0;
        for (int look = 0; look < 12; look++)
        {
            var eye = V(look, 21, 300f);
            var planes = new (Vector3 way, float far)[6];
            for (int p = 0; p < 6; p++)
            {
                var way = V(look * 6 + p, 31, 1f).normalized;
                planes[p] = (way, 260f - Vector3.Dot(way, eye));
                seen.Plane(p, planes[p].way, planes[p].far);
            }
            seen.Look(eye, lo, hi, Boxes);
            for (int k = 0; k < Boxes; k++)
            {
                bool inPicture = true;
                foreach (var (way, far) in planes)
                {
                    bool any = false;
                    for (int c = 0; c < 8; c++) any |= Vector3.Dot(way, new Vector3((c & 1) == 0 ? lo[k].x : hi[k].x, (c & 2) == 0 ? lo[k].y : hi[k].y, (c & 4) == 0 ? lo[k].z : hi[k].z)) + far >= 0f;
                    inPicture &= any;
                }
                var nearest = new Vector3(Mathf.Clamp(eye.x, lo[k].x, hi[k].x), Mathf.Clamp(eye.y, lo[k].y, hi[k].y), Mathf.Clamp(eye.z, lo[k].z, hi[k].z));
                Assert.AreEqual((nearest - eye).magnitude, seen.Away[k], 0.001f);
                Assert.AreEqual(inPicture, seen.InPicture[k], $"look {look}, box {k}");
                if (inPicture) inside++;
            }
        }
        Assert.That(inside, Is.InRange(Boxes / 2, Boxes * 11), "some in and some out");
    }
}

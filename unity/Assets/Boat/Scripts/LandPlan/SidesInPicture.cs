// Which of the six sides of a light's shadow a picture can read at all (614): a dot in the picture asks only the side it lies toward, so a side with nothing of its reach in what the camera takes in need not be thrown. Asked both ways, the side's points against the picture's edges and the picture's own rays against the side's: a side is left out only when one of these parts them, never in doubt. Plain sums, a few hundred of them a light.
using UnityEngine;

public static class SidesInPicture
{
    public const int All = (1 << FireMeets.Sides) - 1;
    const float Wide = 1.03f;

    public static int Seen(Vector3 light, float reach, Vector3 eye, Vector3 ray0, Vector3 ray1, Vector3 ray2, Vector3 ray3)
    {
        var middle = ray0 + ray1 + ray2 + ray3;
        int seen = 0;
        for (int side = 0; side < FireMeets.Sides; side++)
        {
            var ahead = FireMeets.Ahead[side];
            var (right, up) = FireMeets.Across(side);
            if (Parted(ahead) || Parted(ahead * Wide + right) || Parted(ahead * Wide - right) || Parted(ahead * Wide + up) || Parted(ahead * Wide - up)) continue;
            if (Beyond(ray0, ray1) || Beyond(ray1, ray2) || Beyond(ray2, ray3) || Beyond(ray3, ray0)) continue;
            seen |= 1 << side;

            bool Parted(Vector3 inward) => Vector3.Dot(inward, eye - light) < 0f && Vector3.Dot(inward, ray0) <= 0f && Vector3.Dot(inward, ray1) <= 0f && Vector3.Dot(inward, ray2) <= 0f && Vector3.Dot(inward, ray3) <= 0f;

            bool Beyond(Vector3 one, Vector3 next)
            {
                var inward = Vector3.Cross(one, next);
                if (Vector3.Dot(inward, middle) < 0f) inward = -inward;
                float most = Vector3.Dot(inward, light - eye);
                if (most >= 0f) return false;
                for (int k = 0; k < 4; k++)
                    if (Vector3.Dot(inward, light + (ahead + right * ((k & 1) == 0 ? Wide : -Wide) + up * ((k & 2) == 0 ? Wide : -Wide)) * reach - eye) >= 0f) return false;
                return true;
            }
        }
        return seen;
    }
}

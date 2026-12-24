using UnityEngine;

// Waits for the ears that are dulled under water (UnderEar), wherever the camera is, and puts the third note's throats after them (ThirdPlayed). There only with -the-third-note (brief 390).
public sealed class ThirdListener : MonoBehaviour
{
    void Update()
    {
        using var cost = Cost.Of("ThirdListener.Update");
        var cam = Camera.main;
        if (cam != null && cam.GetComponent<UnderEar>() != null && cam.GetComponent<ThirdPlayed>() == null) cam.gameObject.AddComponent<ThirdPlayed>();
    }
}

using NUnit.Framework;
using UnityEngine;

// The city's boats on a joiner (B423): a joiner's copy of the shared raft is moved only by the host's reports, so the city laying the raft at its quay leaves a joiner's copy where it is.
public class CityBoatsTests
{
    [Test]
    public void AJoinersCopyOfTheRaftIsNotLaidAtTheQuay()
    {
        var go = new GameObject("raft") { hideFlags = HideFlags.HideAndDontSave };
        var boat = go.AddComponent<Boat>();
        boat.design = BoatDesign.Raft;
        boat.remote = true;
        Every<Boat>.Join(boat);
        try
        {
            var sailing = new Vector3(101167.1f, 0.25f, 24627.9f);
            var heeled = Quaternion.Euler(4f, 353f, 7.5f);
            go.transform.SetPositionAndRotation(sailing, heeled);
            CityBoats.LayRaft(new Vector3(101169f, 0f, 24627.1f), Quaternion.Euler(0f, 21f, 0f));
            Assert.AreEqual(sailing, go.transform.position);
            Assert.AreEqual(heeled.eulerAngles, go.transform.rotation.eulerAngles);
        }
        finally
        {
            Every<Boat>.Leave(boat);
            Object.DestroyImmediate(go);
        }
    }
}

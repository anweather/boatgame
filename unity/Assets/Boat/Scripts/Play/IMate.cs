using UnityEngine;

// Another machine's player as this one's player and menu see it (R22): where it is, the boat it is on, the id a save keeps it by, pulled aboard by a crew mate's hand and put back where a save has it, and when down which way its body lies and a crew mate's hand on it to help it up (B296). The network's sailor wears it (Net/NetSailor) and stands in Crews.Shared, so neither the player nor the menu names the network.
public interface IMate : IShared, ICrewMember
{
    Boat OnBoat { get; }
    string CrewId { get; }
    Vector4 VoyageTold { get; }
    bool ChartUp { get; }
    bool IsCrewPlace(string saved);
    void PullAboard(Boat boat, Vector3 deckPlace);
    void PutBack(Boat aboard, Vector3 at, float yaw);
    float BodyYawSeen { get; }
    void HelpUp();
    Handle HandleIn(int hand);
}

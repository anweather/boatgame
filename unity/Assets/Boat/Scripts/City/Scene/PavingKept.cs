using UnityEngine;

// What a city's paving was made with (CityPaved): its material and the map of its stones, let go with the city.
public sealed class PavingKept : MonoBehaviour
{
    Material material;
    Texture2D stones;

    public void Keep(Material material, Texture2D stones)
    {
        this.material = material;
        this.stones = stones;
    }

    void OnDestroy()
    {
        Destroy(material);
        Destroy(stones);
    }
}

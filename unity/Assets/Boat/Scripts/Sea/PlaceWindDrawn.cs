using UnityEngine;

// The sea's side of the wind at a place (PlaceWind; only with -wind-shadow or -calm-discs): each frame the lees and the calm discs near the view handed to its shader (Shaders/PlaceWind.hlsl), a disc a view holds in place of the weather's (CalmDiscs.Held).
public partial class Sea
{
    readonly PlaceWind place = new PlaceWind();
    static readonly int PlaceWayId = Shader.PropertyToID("_SeaPlaceWay"), PlaceLeeId = Shader.PropertyToID("_SeaPlaceLee"), PlaceEdgeId = Shader.PropertyToID("_SeaPlaceEdge"),
        PlaceCalmId = Shader.PropertyToID("_SeaPlaceCalm"), PlaceLeesId = Shader.PropertyToID("_SeaPlaceLees"), PlaceDiscsId = Shader.PropertyToID("_SeaPlaceDiscs");

    void PublishPlaceWind()
    {
        if (CalmDiscs.On) place.Hold(CalmDiscs.Held, weather);
        Shader.SetGlobalVector(PlaceWayId, place.Facing(weather));
        Shader.SetGlobalVector(PlaceLeeId, PlaceWind.LeeShape);
        Shader.SetGlobalVector(PlaceEdgeId, PlaceWind.LeeEdge);
        Shader.SetGlobalVector(PlaceCalmId, place.CalmShape);
        Shader.SetGlobalVectorArray(PlaceLeesId, place.lees);
        Shader.SetGlobalVectorArray(PlaceDiscsId, place.discs);
    }
}

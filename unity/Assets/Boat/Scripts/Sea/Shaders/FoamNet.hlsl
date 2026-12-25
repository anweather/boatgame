// Foam right before the eye (-foam-torn, -beach), as a wader sees it: a net of fine threads round bubbles of every size, from a few centimetres to an arm's length, closing
// to cream where it is thick and thinning to a few broken threads at its rim. It takes how thick the foam lies (0 to 1) and gives how white the pixel is; the cells' walls
// are read twice from the lace's picture (SeaTextures.LacePixels: 0 on a wall, 1 in a cell's middle), pulled about by the ripples over them so the net slides and tears with
// the water. Past a hand's breadth a pixel it is not drawn (FoamNetClose) and the foam is the patterns' of FoamTorn.hlsl alone.
#ifndef BOAT_FOAM_NET_INCLUDED
#define BOAT_FOAM_NET_INCLUDED

static const float NetWide = 3.7, NetFine = 0.83, NetCloseFrom = 0.018, NetCloseGone = 0.05, NetSlides = 0.16, NetFineFrom = 0.004, NetFineGone = 0.012, NetSmallFrom = 0.012, NetSmallGone = 0.035;
static const float NetEdge = 0.07, NetSteep = 1.2, NetFilm = 0.16, NetRimFrom = 0.02, NetRimWhole = 0.2, NetCreamFrom = 0.8, NetEases = 1.4, NetNone = 0.0115;

struct FoamNet
{
    float4 walls, blur, lost;
    float close, uneven;
};

float FoamNetClose(float2 dx, float2 dy)
{
    return 1.0 - smoothstep(NetCloseFrom, NetCloseGone, max(length(dx), length(dy)));
}

FoamNet FoamNetRead(float2 still, float2 dx, float2 dy, float2 leans)
{
    FoamNet o;
    o.walls = 1.0;
    o.blur = o.lost = 0.0;
    o.uneven = 1.0;
    o.close = FoamNetClose(dx, dy);
    [branch] if (o.close <= 0.0) return o;
    float pixel = max(length(dx), length(dy));
    float2 at = still + leans * NetSlides;
    float2 broad = float2(GustNoise(at * 1.1 + 3.0), GustNoise(at * 1.1 + 53.0)), small = float2(GustNoise(at * 4.7 + 7.0), GustNoise(at * 4.7 + 47.0));
    float2 bent = at + 0.62 * broad + 0.11 * small;
    o.uneven = 0.3 * broad.x + 0.45 * small.x + 0.6 * small.y + 0.35;
    float2 turned = float2(bent.x * 0.8 - bent.y * 0.6, bent.x * 0.6 + bent.y * 0.8);
    float2 wide = SAMPLE_TEXTURE2D_GRAD(_SeaLace, sampler_SeaDetail, bent / NetWide, dx / NetWide, dy / NetWide).rg;
    float2 fine = SAMPLE_TEXTURE2D_GRAD(_SeaLace, sampler_SeaDetail, turned / NetFine, dx / NetFine, dy / NetFine).rg;
    o.walls = float4(wide, fine);
    o.blur = pixel * 3.2 * float4(9.0 / NetWide, 29.0 / NetWide, 9.0 / NetFine, 29.0 / NetFine);
    o.lost = float4(0.0, smoothstep(NetSmallFrom, NetSmallGone, pixel).xx, smoothstep(NetFineFrom, NetFineGone, pixel));
    return o;
}

static const float NetMidWide = 13.1, NetMidFine = 3.1, NetMidFrom = 0.12, NetMidGone = 0.5, NetMidSmallFrom = 0.035, NetMidSmallGone = 0.12, NetMidSoft = 0.09;

FoamNet FoamNetAhead(float2 still, float2 dx, float2 dy)
{
    FoamNet o;
    o.walls = 1.0;
    o.blur = o.lost = 0.0;
    o.uneven = 1.0;
    float pixel = max(length(dx), length(dy)), across = min(length(dx), length(dy));
    o.close = 1.0 - smoothstep(NetMidFrom, NetMidGone, pixel);
    [branch] if (o.close <= 0.0) return o;
    float2 broad = float2(GustNoise(still * 0.31 + 11.0), GustNoise(still * 0.31 + 71.0)), small = float2(GustNoise(still * 1.3 + 17.0), GustNoise(still * 1.3 + 37.0));
    float2 bent = still + 2.2 * broad + 0.4 * small, turned = float2(bent.x * 0.6 - bent.y * 0.8, bent.x * 0.8 + bent.y * 0.6);
    o.uneven = 0.35 * broad.x + 0.55 * small.x + 0.55 * small.y + 0.3;
    float2 wide = SAMPLE_TEXTURE2D_GRAD(_SeaLace, sampler_SeaDetail, turned / NetMidWide, float2(dx.x * 0.6 - dx.y * 0.8, dx.x * 0.8 + dx.y * 0.6) / NetMidWide,
        float2(dy.x * 0.6 - dy.y * 0.8, dy.x * 0.8 + dy.y * 0.6) / NetMidWide).rg;
    float2 fine = SAMPLE_TEXTURE2D_GRAD(_SeaLace, sampler_SeaDetail, bent / NetMidFine, dx / NetMidFine, dy / NetMidFine).rg;
    o.walls = float4(wide, fine);
    o.blur = sqrt(pixel * across) * 3.2 * float4(9.0 / NetMidWide, 29.0 / NetMidWide, 9.0 / NetMidFine, 29.0 / NetMidFine) + NetMidSoft;
    o.lost = float4(0.0, smoothstep(NetMidSmallFrom, NetMidSmallGone, sqrt(pixel * across)).xx, smoothstep(0.5 * NetMidSmallFrom, 0.5 * NetMidSmallGone, sqrt(pixel * across)));
    return o;
}

float FoamNetted(FoamNet net, float thick)
{
    thick *= lerp(net.uneven, 1.0, saturate(thick));
    [branch] if (thick <= NetRimFrom) return 0.0;
    float4 threads = lerp(float4(0.035, -0.12, -0.3, -0.45), float4(0.62, 0.8, 0.9, 1.0), saturate(thick) * saturate(thick));
    float4 drawn = 1.0 - smoothstep(threads - 0.5 * net.blur, threads + NetEdge + net.blur, net.walls);
    drawn = lerp(drawn, saturate(threads * 0.9), net.lost) * saturate(threads * 40.0 + 1.0);
    float most = max(drawn.x, max(drawn.y * 0.95, max(drawn.z * 0.85, drawn.w * 0.75)));
    most = max(most, NetFilm * thick);
    return lerp(most, 1.0, smoothstep(NetCreamFrom, 1.15, thick)) * smoothstep(NetRimFrom, NetRimWhole, thick);
}

float FoamBefore(FoamNet net, float afar, float thick)
{
    return lerp(afar, FoamNetted(net, thick), net.close);
}

#endif

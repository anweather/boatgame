// The parts of the sky that come and go while one plays, as compiled variants (#1647, SkyParts.cs; the rays' marching is a pass of its own, LowSunRays.hlsl): the lightning in the clouds and the rain,
// a low sun's rays, and the skybox's own march through the clouds, which only a camera with no cloud pass draws by. A part a variant leaves
// out is a constant here, so the compiler drops every line that asks for it. CloudFeature.cs picks the variant before each draw.
#ifndef BOAT_SKY_PARTS
#define BOAT_SKY_PARTS

#ifdef SKY_FLASH
float4 _FlashColor;
#else
static const float4 _FlashColor = 0.0;
#endif

#if defined(SKY_RAYS) || defined(SKY_KEPT_RAYS)
static const bool RaysInIt = true;
#else
static const bool RaysInIt = false;
#endif

#if defined(SKY_KEPT) || defined(SKY_KEPT_RAYS)
static const bool CloudsFromPass = true;
#else
static const bool CloudsFromPass = false;
#endif

#endif

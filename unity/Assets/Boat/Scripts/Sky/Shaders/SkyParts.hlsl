// The parts of the sky that come and go while one plays, as compiled variants (#1647, SkyParts.cs; the rays' marching is a pass of its own, LowSunRays.hlsl): the lightning in the clouds and the rain,
// a low sun's rays, and the skybox's own march through the clouds, which only a camera with no cloud pass draws by. A part a variant leaves
// out is a constant here, so the compiler drops every line that asks for it. CloudFeature.cs picks the variant before each draw.
// A storm over the sea (SKY_STORM, StormWayOut.hlsl) comes in while one is about.
// The night's many stars (-many-stars, ManyStars.hlsl) come with the clouds of the pass alone, so the sky's probe, and the light it gives, keep the stars they had.
// SKY_STARS_HELD (-dark-nights, DarkNights.cs) is that march with each star it draws wider than one sees it fainter by the same share, so its small
// picture gives no more light than the stars do, and what they lent a moonlit night laid evenly over it instead.
// Two more stand in passes of their own: SKY_COAST, the floor of cloud meeting a mountain (CloudPass.shader Over), and SKY_POUR, the cloud falling over a saddle (PeakCap.shader).
// SKY_STORM_ALOFT, in the clouds' Trace alone, is a storm seen from over the clouds (StormAloft.hlsl).
// SKY_HIGH_CLOUDS (HighClouds.hlsl) is the high thin cloud as one soft sheet, SKY_CLEAR_EVENING (ClearEvening.hlsl) the evening whose sky stays blue; both only with SKY_ALL or SKY_MIXED.
// SKY_AT_ONCE (CloudsAtOnce.cs), in the clouds' Resolve alone, is the gathering that counts how often each dot was worked out.
// SKY_NO_STRIPES (NoStripes.cs), in the clouds' Trace alone and only with those two, is the march with its askings shifted.
#ifndef BOAT_SKY_PARTS
#define BOAT_SKY_PARTS

#if defined(SKY_KEPT_STARS) || defined(SKY_KEPT_RAYS_STARS)
#define STARS_MANY
#endif

#ifdef SKY_FLASH
float4 _FlashColor;
#else
static const float4 _FlashColor = 0.0;
#endif

#if defined(SKY_RAYS) || defined(SKY_KEPT_RAYS) || defined(SKY_KEPT_RAYS_STARS)
static const bool RaysInIt = true;
#else
static const bool RaysInIt = false;
#endif

#ifdef SKY_STARS_HELD
static const bool StarsHeld = true;
#else
static const bool StarsHeld = false;
#endif

#if defined(SKY_KEPT) || defined(SKY_KEPT_RAYS) || defined(STARS_MANY)
static const bool CloudsFromPass = true;
#else
static const bool CloudsFromPass = false;
#endif

#endif

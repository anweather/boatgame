// The new looks of the sky as compiled variants (#1647): the one place that says which looks each keyword draws (SkyLooks.cs sets it
// once, from the same switches). A look a variant leaves out is a constant 0 here, so the compiler drops every line that asks for it; its
// number is read only where it is drawn. A pass that draws no look names no keyword and compiles once. The steady dusk (#1518, SunsDisc.cs)
// comes with every look and is a constant too: asked at each sample of the march by a number, it cost 4 ms a frame at 1080p with nothing on.
// The slow sun or the blue sunset alone draw with the mix (SkyLooks.For).
// The clouds marched several places at once (CLOUDS_TOGETHER) are drawn with every look, the fluff whole and the eye under the clouds alone
// (CloudsLight.Together), so there the fluff is a constant 1 and nothing of a sea of cloud is compiled (SkyCommon.hlsl SeaOfCloudSeen).
#ifndef BOAT_SKY_LOOKS
#define BOAT_SKY_LOOKS

#if defined(SKY_ALL) || defined(SKY_MIXED)
#define LOOK_FLUFF
#define LOOK_LOW_SUN
#define LOOK_SEA
#define LOOK_GLOW
#define LOOK_SILVER
#define LOOK_FOG
#define LOOK_COMBED
#elif defined(SKY_HEAPS)
#define LOOK_FLUFF
#define LOOK_LOW_SUN
#elif defined(SKY_FLUFF)
#define LOOK_FLUFF
#elif defined(SKY_LOW_SUN)
#define LOOK_LOW_SUN
#elif defined(SKY_SEA)
#define LOOK_SEA
#elif defined(SKY_COMBED)
#define LOOK_COMBED
#elif defined(SKY_GLOW)
#define LOOK_GLOW
#endif

#if (defined(SKY_ALL) || defined(SKY_MIXED)) && !defined(AIR_LOOKS)
#define AIR_LOOKS
#endif

#ifdef CLOUDS_TOGETHER
static const float _CloudFluff = 1.0;
#elif defined(LOOK_FLUFF)
float _CloudFluff;
#else
static const float _CloudFluff = 0.0;
#endif

#ifdef LOOK_LOW_SUN
float4 _CloudGold, _CloudRim;
#else
static const float4 _CloudGold = 0.0, _CloudRim = 0.0;
#endif

#ifdef LOOK_SEA
float _CloudSea;
#else
static const float _CloudSea = 0.0;
#endif

#ifdef LOOK_COMBED
float _CirrusCombed;
#else
static const float _CirrusCombed = 0.0;
#endif

#ifdef LOOK_GLOW
float4 _Afterglow;
#else
static const float4 _Afterglow = 0.0;
#endif

#ifdef LOOK_SILVER
float _MoonSilver;
#else
static const float _MoonSilver = 0.0;
#endif

#ifdef LOOK_FOG
float _FogDrifts;
#else
static const float _FogDrifts = 0.0;
#endif

#if defined(SKY_ALL) || defined(SKY_MIXED) || defined(SKY_HEAPS) || defined(SKY_FLUFF) || defined(SKY_LOW_SUN) || defined(SKY_SEA) || defined(SKY_COMBED) || defined(SKY_GLOW)
static const float _DuskSteady = 1.0;
#else
static const float _DuskSteady = 0.0;
#endif

#ifdef SKY_ALL
static const bool SeaShapesClouds = false;
#else
static const bool SeaShapesClouds = true;
#endif

#endif

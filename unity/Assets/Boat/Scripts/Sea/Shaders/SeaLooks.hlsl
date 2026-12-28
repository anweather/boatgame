// The new looks of the sea as compiled variants (#1647, SeaLooks.cs sets the keyword once, from the same switches): a look a variant leaves
// out is a constant 0 here, so the compiler drops every line that asks for it; its number is read only where it is drawn.
// SEA_ALL_STARS is the mix with the night's many stars (-many-stars, Sky/Shaders/ManyStars.hlsl) in its mirror;
// SEA_ALL_STARS_LAMP is that with a raft's lamp in the water (SeaLamp.hlsl); SEA_ALL_LOW the first at low detail, less
// what nobody misses there (SEA_LOW): the light in the crests' thin tops, two of the far whitecaps' three grids, the lanes a storm's foam is blown along.
#ifndef BOAT_SEA_LOOKS
#define BOAT_SEA_LOOKS

#if defined(SEA_ALL_STARS_LAMP)
#define SEA_ALL_STARS
#define SEA_LAMP
#endif

#if defined(SEA_ALL_LOW)
#define SEA_LOW
#endif

#if defined(SEA_ALL_STARS) || defined(SEA_ALL_LOW)
#define SEA_ALL
#define STARS_MANY
#endif

#if defined(SEA_ALL) || defined(SEA_BLUE)
float _SeaBlue;
#else
static const float _SeaBlue = 0.0;
#endif

#if defined(SEA_ALL) || defined(SEA_TORN)
float4 _FoamTorn;
#else
static const float4 _FoamTorn = 0.0;
#endif

#if defined(SEA_ALL) || defined(SEA_GLOW)
float4 _SeaGlow;
#else
static const float4 _SeaGlow = 0.0;
#endif

#if defined(SEA_ALL) || defined(SEA_SILVER)
float _MoonSilver;
#else
static const float _MoonSilver = 0.0;
#endif

#ifdef SEA_ALL
float4 _BeachLook;
float _DuskSteady;
#else
static const float4 _BeachLook = 0.0;
static const float _DuskSteady = 0.0;
#endif

#endif

// The numbers the sky's shaders and the far haze share, made from Scripts/Sea/SkySums.cs (F25): never edited by hand; SkySumsTests fails when it is out of date, BOAT_WRITE_SKY_SUMS=1 dotnet test core --filter SkySumsTests writes it again.
#ifndef BOAT_SKY_SUMS
#define BOAT_SKY_SUMS

static const float3 LowSunWarmth = float3(1.0, 0.62, 0.36);
static const float3 DeckGreyTint = float3(0.94, 1.0, 1.08);
static const float3 Luminance709 = float3(0.2126, 0.7152, 0.0722);
static const int FarHazeWays = 128;
static const int AirSteps = 24;
static const int DeckSamples = 6;
static const int DeckNearSamples = 3;
static const float EyeKmLeast = 0.001;
static const float GreyLeast = 1E-06;
static const float DeckFull = 0.3;
static const float UnderDeckLight = 0.12;
static const float DeckReach = 25000.0;
static const float DeckFirst = 1500.0;
static const float DeckHazeDepth = 0.04;
static const float DeckBaseFade = 400.0;
static const float DeckBelowLeast = 0.15;
static const float DryDeckHaze = 0.12;
static const float WetDeckHazeFull = 0.3;
static const float MurkShieldFull = 0.6;
static const float MurkDepth = 0.4;
static const float LowestRise = 0.02;
static const float HazeRise = 0.005;
static const float SunLowFrom = 0.1;
static const float GloomDims = 0.55;
static const float GloomOvercast = 0.6;
static const float GloomRainSheet = 0.8;
static const float GloomStratus = 0.7;

#endif

// The deep bench's own two small programs: the shade drawn from the sun, and the water where nothing stands (the game's ball of water, UnderOpen, which the veil lies over).
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

float4 ShadeVert(float3 p : POSITION) : SV_POSITION { return TransformWorldToHClip(p); }

float4 ShadeFrag() : SV_Target { return 0.0; }

float4 PlainVert(uint corner : SV_VertexID) : SV_POSITION { return float4(float2((corner << 1) & 2, corner & 2) * 2.0 - 1.0, 0.0, 1.0); }

float4 PlainFrag() : SV_Target { return float4(0.0, 0.0, 0.0, 1.0); }

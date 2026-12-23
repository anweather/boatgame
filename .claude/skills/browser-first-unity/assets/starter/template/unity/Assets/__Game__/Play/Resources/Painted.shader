// A shape's own colours in plain daylight, for Unity's built-in renderer. In URP make a Shader Graph with a Vertex Color node in its stead.
Shader "__Game__/Painted"
{
    SubShader
    {
        Tags { "RenderType" = "Opaque" }
        Pass
        {
            Tags { "LightMode" = "ForwardBase" }
            CGPROGRAM
            #pragma vertex Laid
            #pragma fragment Seen
            #include "UnityCG.cginc"

            struct Corner { float4 at : POSITION; float3 normal : NORMAL; fixed4 colour : COLOR; };
            struct Point { float4 at : SV_POSITION; float3 normal : TEXCOORD0; fixed4 colour : COLOR; };

            Point Laid(Corner c)
            {
                Point p;
                p.at = UnityObjectToClipPos(c.at);
                p.normal = UnityObjectToWorldNormal(c.normal);
                p.colour = c.colour;
                return p;
            }

            fixed4 Seen(Point p) : SV_Target
            {
                float3 n = normalize(p.normal);
                float sun = saturate(dot(n, normalize(_WorldSpaceLightPos0.xyz)));
                return fixed4(p.colour.rgb * (lerp(float3(0.42, 0.46, 0.54), float3(0.62, 0.63, 0.62), n.y * 0.5 + 0.5) + sun * 0.5), 1);
            }
            ENDCG
        }
        UsePass "Legacy Shaders/VertexLit/SHADOWCASTER"
    }
}

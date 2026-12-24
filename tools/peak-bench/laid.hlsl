// The peak bench's stand-in for how the game lays its clouds before land: CloudsBefore.shader's own Lay (its program put before this by before.mjs) mixed with the drawn picture here, for the bench has no blend state; and what stands beyond all the clouds of its look takes CloudPass.shader's Over by the same sums.
TEXTURE2D(_BenchLit);
TEXTURE2D(_BenchDeep);
TEXTURE2D(_BenchClouds); SAMPLER(sampler_BenchClouds);
float4 _BenchPlain;

float4 Laid(float4 at : SV_POSITION) : SV_Target
{
    int3 pixel = int3(at.xy, 0);
    float3 lit = _BenchLit.Load(pixel).rgb;
    if (_BenchDeep.Load(pixel).r <= 1.0e-9) return float4(_BenchPlain.x > 0.0 ? -1.0 : lit, 1.0);
    Varyings i;
    i.positionCS = at;
    i.uv = float2(at.x, _CloudSolidSize.y - at.y) * _CloudSolidSize.zw;
    float3 d = ViewDirection(i.uv);
    float met = SAMPLE_TEXTURE2D_LOD(_CloudsBeforeMet, sampler_CloudsBeforeMet, (floor(i.uv * _CloudTexel.zw) + 0.5) * _CloudTexel.xy, 0).r, deep = KmTo(_BenchDeep.Load(pixel).r, d), far = _Air.z * 0.001 * SolidDrawnWithin;
    bool over = CloudsSeenBeneath() && (deep >= far ? !(met > far && met < LandBeyondAll) : StopOf(deep, d, 0.0) >= LandBeyondAll);
    float4 c = over ? float4(0.0, 0.0, 0.0, 1.0) : Lay(i);
    if (over) c = SAMPLE_TEXTURE2D_LOD(_BenchClouds, sampler_BenchClouds, i.uv, 0);
    return _BenchPlain.x > 0.0 ? (over ? float4(0.0, 0.0, 0.0, 1.0) : c) : float4(c.rgb + lit * c.a, 1.0);
}

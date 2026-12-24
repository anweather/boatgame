// The middle size of broken rock (#1661), ten centimetres to a metre, between the blocks cut in shape and the grain: the stone parted by three sets of
// cracks in the island's own metres into courses and blocks, some standing proud, some gone with the sheet they lay in, each leaning a little, their
// corners bitten off. One set of sums gives the height, the turned normal, the shade under what stands out and the dark of the joints, so that they
// agree whichever way a face looks. Two sizes; each fades out as a pixel grows to swallow it, and is not worked out at all beyond. Low detail leaves
// it out (_ROCK_PLAIN, SettingsApplied).
#ifndef BOAT_ROCK_MIDDLE
#define BOAT_ROCK_MIDDLE

struct RockMiddle
{
    float3 bump;
    float shade, joint, ledge, lip, chip, own;
};

static const float3 MiddleBlock = float3(1.7, 0.46, 1.4);
static const float MiddleFine = 0.27, MiddleFarthest = 0.45, FraysFrom = 0.045;

float MiddleCut(float v, float row, out float low, out float high)
{
    float i = floor(v), at = i + 0.1 + 0.8 * RockHash(float3(i, row, 3.7));
    if (v < at)
    {
        high = at - v;
        low = v - (i - 0.9 + 0.8 * RockHash(float3(i - 1.0, row, 3.7)));
        return i - 1.0;
    }
    low = v - at;
    high = i + 1.1 + 0.8 * RockHash(float3(i + 1.0, row, 3.7)) - v;
    return i;
}

float3 MiddleHere(float3 q, float salt, out float3 low, out float3 high)
{
    float3 cell;
    cell.y = MiddleCut(q.y, salt, low.y, high.y);
    float bed = floor(cell.y / 3.0), thick = cell.y - 3.0 * bed, parted = RockHash(float3(bed, salt, 9.1));
    if (parted > 0.35)
    {
        float2 kept = parted > 0.75 ? float2(0.0, 2.0) : parted > 0.55 ? float2(0.0, 1.0) : float2(1.0, 2.0);
        if (thick >= kept.x && thick <= kept.y)
        {
            float under, over;
            if (thick > kept.x) MiddleCut(q.y - low.y - 0.01, salt, under, over), low.y += under + 0.01;
            if (thick > kept.x + 1.0) MiddleCut(q.y - low.y - 0.01, salt, under, over), low.y += under + 0.01;
            if (thick < kept.y) MiddleCut(q.y + high.y + 0.01, salt, under, over), high.y += over + 0.01;
            if (thick < kept.y - 1.0) MiddleCut(q.y + high.y + 0.01, salt, under, over), high.y += over + 0.01;
            cell.y = 3.0 * bed + kept.x;
        }
    }
    float row = cell.y * 3.0 + salt, lean = RockHash(float3(cell.y, salt, 5.3)) - 0.5, up = q.y - cell.y;
    cell.x = MiddleCut(q.x + 0.37 * cell.y + 0.3 * lean * up, row + 1.0, low.x, high.x);
    cell.z = MiddleCut(q.z + 0.61 * cell.y - 0.3 * lean * up, row + 2.0, low.z, high.z);
    return cell;
}

float MiddleHigh(float3 cell, float salt)
{
    float own = RockHash(cell + salt), sheet = RockHash(floor(cell / float3(2.0, 3.0, 2.0)) + salt + 31.0);
    return 0.05 * own + 0.13 * sheet * sheet;
}

float3 MiddleTurned(float3 q)
{
    return float3(0.8 * q.x - 0.6 * q.z, q.y, 0.6 * q.x + 0.8 * q.z);
}

RockMiddle MiddleOf(float3 p, float3 n, float2 bends, float3 frays, float size, float salt, float footprint)
{
    RockMiddle m;
    float3 wide = MiddleBlock * size, turned = float3(0.8 * p.x + 0.6 * p.z, p.y, 0.8 * p.z - 0.6 * p.x);
    turned += float3(0.45 * bends.y, 2.6 * bends.x + 0.3 * bends.y, -0.4 * bends.y);
    turned.y += 0.14 * turned.x - 0.09 * turned.z;
    turned += size * (0.09 * sin(p.yzx * (2.3 / size) + salt) + 0.2 * sin(p.zxy * (0.71 / size) + 1.7 * salt));
    turned += frays;
    float3 low, high, q = turned / wide, cell = MiddleHere(q, salt, low, high);
    float3 facing = float3(0.8 * n.x + 0.6 * n.z, n.y, 0.8 * n.z - 0.6 * n.x), lying = sqrt(max(1.0 - facing * facing, 0.0));
    float3 off = min(low, high) * wide / max(lying, 0.12), side = lerp(-1.0, 1.0, step(high, low));
    float3 first = off.y <= off.x && off.y <= off.z ? float3(0, 1, 0) : off.x <= off.z ? float3(1, 0, 0) : float3(0, 0, 1);
    float d = dot(off, first), next = min(min(off.x + 9.0 * first.x, off.y + 9.0 * first.y), off.z + 9.0 * first.z);
    float3 second = off.x * (1.0 - first.x) == next ? float3(1, 0, 0) : off.y * (1.0 - first.y) == next ? float3(0, 1, 0) : float3(0, 0, 1);
    float3 lowB, highB, beside = MiddleHere(q + first * side * (min(low, high) + 0.02), salt, lowB, highB);
    float mine = size * MiddleHigh(cell, salt), rise = size * MiddleHigh(beside, salt) - mine;
    float plain = smoothstep(0.25, 0.6, dot(lying, first));
    float3 toward = MiddleTurned(first * side), along = toward - n * dot(toward, n);
    along /= max(length(along), 0.2);
    float own = RockHash(cell + salt + 57.0), other = RockHash(cell.zxy + salt + 71.0), open = saturate(0.6 * abs(rise) / (0.05 * size) - 0.25 + 1.6 * saturate(RockHash(cell + beside + salt) - 0.6));

    float wall = max(0.7 * abs(rise) + 0.02 * size, 0.8 * footprint);
    m.bump = along * (plain * clamp(1.5 * rise / wall, -2.2, 2.2) * saturate(1.0 - d / wall));
    m.bump += MiddleTurned(float3(own - 0.5, 0.7 * (other - 0.5), RockHash(cell.yzx + salt + 83.0) - 0.5)) * 0.34;
    float above = saturate(0.35 + 0.65 * toward.y), under = max(rise, 0.0);
    m.shade = plain * under / (under + 0.012 * size) * saturate(1.0 - d / (3.2 * under + 0.03 * size + footprint)) * lerp(0.45, 1.0, above);
    float thin = (0.004 + 0.024 * other * saturate(0.5 + 14.0 * (frays.x + frays.z))) * (0.4 + 0.6 * size), soft = max(0.012 * size, 0.7 * footprint);
    float ragged = saturate(1.0 - 22.0 * (frays.y + 0.6 * frays.x));
    m.joint = plain * open * ragged * lerp(1.0, 0.45, smoothstep(0.06, 0.2, footprint)) * (1.0 - smoothstep(thin, thin + soft, d)) * saturate(2.0 * (thin + 0.4 * soft) / max(footprint, 0.02 * size));
    m.ledge = plain * saturate(-rise / (0.05 * size)) * saturate(toward.y) * saturate(1.0 - d / (0.09 * size + footprint));
    m.lip = plain * saturate(-rise / (0.05 * size)) * saturate(1.0 - d / (0.05 * size + footprint));
    float bitten = size * (0.1 + 0.3 * own * own) * step(0.45, other), corner = length(float2(d, next));
    m.chip = plain * smoothstep(0.0, 0.25, 1.0 - corner / max(bitten, 1e-3)) * step(0.01, bitten);
    float3 outward = MiddleTurned(first * side * d + second * side * next);
    m.bump -= outward / max(corner, 1e-3) * (m.chip * 0.9 * saturate(corner / max(bitten, 1e-3) + 0.25));
    m.bump += frays * 9.0;
    m.own = own;
    return m;
}

RockMiddle RockMiddleAt(float3 p, float3 n, float2 bends, float footprint)
{
    RockMiddle m = (RockMiddle)0;
    m.own = 0.5;
    #ifndef _ROCK_PLAIN
    [branch] if (footprint < MiddleFarthest)
    {
        float worn = 0.2 + 0.8 * smoothstep(-0.45, 0.2, RockNoise(p / float3(5.1, 3.7, 5.1) + 17.0)), seen = RockSeen(MiddleFarthest, footprint) * worn;
        float3 frays = 0.0;
        [branch] if (footprint < FraysFrom)
        {
            float3 a = p / 0.21, b = p / 0.06 + 5.0;
            frays = float3(RockNoise(a), RockNoise(a + 13.0), RockNoise(a + 29.0)) * 0.05 + float3(RockNoise(b), RockNoise(b + 13.0), RockNoise(b + 29.0)) * 0.024;
            frays *= saturate(1.5 - 1.5 * footprint / FraysFrom);
        }
        m = MiddleOf(p, n, bends, frays, 1.0, 5.0, footprint);
        m.own = lerp(0.5, m.own, seen);
        m.bump *= seen;
        m.shade *= seen;
        m.joint *= seen;
        m.ledge *= seen;
        m.lip *= seen;
        m.chip *= seen;
        [branch] if (footprint < 0.7 * MiddleFine)
        {
            float shown = RockSeen(0.7 * MiddleFine, footprint) * smoothstep(0.0, 0.45, RockNoise(p / float3(2.3, 1.6, 2.3) + 29.0));
            RockMiddle f = MiddleOf(p, n, bends, 0.6 * frays, MiddleFine, 11.0, footprint);
            m.bump += f.bump * (0.75 * shown);
            m.shade = max(m.shade, 0.8 * shown * f.shade);
            m.joint = max(m.joint, 0.8 * shown * f.joint);
            m.ledge = max(m.ledge, 0.5 * shown * f.ledge);
            m.lip = max(m.lip, 0.6 * shown * f.lip);
            m.chip = max(m.chip, 0.6 * shown * f.chip);
        }
    }
    #endif
    return m;
}

#endif

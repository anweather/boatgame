// Draws triangles in plain colours under a sun and an open sky, on a floor or a sea, in a fraction of a second: the films and strips of the people.
#include <math.h>
#include <stdlib.h>
#include <string.h>

typedef struct { float x, y, z; } V3;
static V3 v3(double x, double y, double z) { V3 r = {x, y, z}; return r; }
static V3 add(V3 a, V3 b) { return v3(a.x + b.x, a.y + b.y, a.z + b.z); }
static V3 mul(V3 a, float k) { return v3(a.x * k, a.y * k, a.z * k); }
static float dot(V3 a, V3 b) { return a.x * b.x + a.y * b.y + a.z * b.z; }
static V3 cross(V3 a, V3 b) { return v3(a.y * b.z - a.z * b.y, a.z * b.x - a.x * b.z, a.x * b.y - a.y * b.x); }
static V3 unit(V3 a) { return mul(a, 1 / sqrtf(dot(a, a) + 1e-20f)); }
static float clampf(float x, float a, float b) { return x < a ? a : x > b ? b : x; }

typedef struct { V3 d, u, v, c; float r; int m; float *z; } Shade;

static void shade_make(Shade *s, V3 d, V3 c, float r, int m, int n, const float *P) {
    s->d = unit(d);
    s->u = unit(cross(s->d, fabsf(s->d.z) < .9f ? v3(0, 0, 1) : v3(1, 0, 0)));
    s->v = cross(s->u, s->d);
    s->c = c; s->r = r; s->m = m;
    s->z = malloc(sizeof(float) * m * m);
    for (int i = 0; i < m * m; i++) s->z[i] = -1e9f;
    for (int t = 0; t < n; t++) {
        float a[3], b[3], z[3];
        for (int k = 0; k < 3; k++) {
            const float *p = P + t * 9 + k * 3;
            V3 q = v3(p[0] - c.x, p[1] - c.y, p[2] - c.z);
            a[k] = (dot(q, s->u) / r + 1) * .5f * m - .5f;
            b[k] = (dot(q, s->v) / r + 1) * .5f * m - .5f;
            z[k] = dot(q, s->d);
        }
        float D = (a[1] - a[0]) * (b[2] - b[0]) - (a[2] - a[0]) * (b[1] - b[0]);
        if (fabsf(D) < 1e-9f) continue;
        int x0 = fmaxf(0, ceilf(fminf(a[0], fminf(a[1], a[2])))), x1 = fminf(m - 1, floorf(fmaxf(a[0], fmaxf(a[1], a[2]))));
        int y0 = fmaxf(0, ceilf(fminf(b[0], fminf(b[1], b[2])))), y1 = fminf(m - 1, floorf(fmaxf(b[0], fmaxf(b[1], b[2]))));
        for (int y = y0; y <= y1; y++) for (int x = x0; x <= x1; x++) {
            float w1 = ((x - a[0]) * (b[2] - b[0]) - (a[2] - a[0]) * (y - b[0])) / D;
            float w2 = ((a[1] - a[0]) * (y - b[0]) - (x - a[0]) * (b[1] - b[0])) / D;
            if (w1 < 0 || w2 < 0 || w1 + w2 > 1) continue;
            float q = z[0] + w1 * (z[1] - z[0]) + w2 * (z[2] - z[0]);
            if (q > s->z[y * m + x]) s->z[y * m + x] = q;
        }
    }
}

static float shade_at(const Shade *s, V3 p, float slack, int wide) {
    V3 q = add(p, mul(s->c, -1));
    float a = (dot(q, s->u) / s->r + 1) * .5f * s->m - .5f, b = (dot(q, s->v) / s->r + 1) * .5f * s->m - .5f, z = dot(q, s->d) + slack;
    if (a < 1 || b < 1 || a > s->m - 3 || b > s->m - 3) return 1;
    float open = 0, sum = 0;
    int i = floorf(a), j = floorf(b);
    float fa = a - i, fb = b - j;
    for (int y = -wide; y <= wide + 1; y++) for (int x = -wide; x <= wide + 1; x++) {
        int X = i + x, Y = j + y;
        if (X < 0 || Y < 0 || X >= s->m || Y >= s->m) continue;
        float w = (x == -wide ? 1 - fa : x == wide + 1 ? fa : 1) * (y == -wide ? 1 - fb : y == wide + 1 ? fb : 1);
        sum += w;
        if (s->z[Y * s->m + X] <= z) open += w;
    }
    return sum > 0 ? open / sum : 1;
}

typedef struct {
    float eye[3], at[3], half, ortho, sun[3], sunc[3], sky[3], ground[3], centre[3], radius, floorz, floorc[3], back[3], high[3], time, haze;
    int w, h, ss, mode, skies, sunmap, skymap;
} Look;

static V3 sky_colour(const Look *L, V3 d) {
    float k = clampf(d.z * 1.8f, 0, 1);
    k = sqrtf(k);
    V3 lo = v3(L->back[0], L->back[1], L->back[2]), hi = v3(L->high[0], L->high[1], L->high[2]);
    return add(mul(lo, 1 - k), mul(hi, k));
}

static float to_srgb(float c) { c = clampf(c, 0, 1); return c <= .0031308f ? 12.92f * c : 1.055f * powf(c, 1 / 2.4f) - .055f; }

void draw(const Look *L, int n, const float *P, const float *N, const float *C, unsigned char *out) {
    int W = L->w * L->ss, H = L->h * L->ss, K = L->skies;
    V3 eye = v3(L->eye[0], L->eye[1], L->eye[2]), at = v3(L->at[0], L->at[1], L->at[2]);
    V3 f = unit(add(at, mul(eye, -1))), r = unit(cross(f, v3(0, 0, 1))), u = cross(r, f);
    V3 c = v3(L->centre[0], L->centre[1], L->centre[2]), S = unit(v3(L->sun[0], L->sun[1], L->sun[2]));
    Shade *sh = calloc(K + 1, sizeof(Shade));
    V3 *dirs = malloc(sizeof(V3) * K);
    for (int i = 0; i < K; i++) {
        float z = 1 - 2 * (i + .5f) / K, a = i * 2.39996323f;
        dirs[i] = v3(sqrtf(1 - z * z) * cosf(a), sqrtf(1 - z * z) * sinf(a), z);
    }
#pragma omp parallel for schedule(dynamic, 1)
    for (int i = 0; i <= K; i++) shade_make(sh + i, i ? dirs[i - 1] : S, c, L->radius, i ? L->skymap : L->sunmap, n, P);
    float *Z = malloc(sizeof(float) * W * H);
    int *T = malloc(sizeof(int) * W * H);
    float *B = malloc(sizeof(float) * W * H * 2);
    for (int i = 0; i < W * H; i++) { Z[i] = 1e9f; T[i] = -1; }
    int bands = 16;
#pragma omp parallel for schedule(dynamic, 1)
    for (int band = 0; band < bands; band++) {
        int ya = H * band / bands, yb = H * (band + 1) / bands;
        for (int t = 0; t < n; t++) {
            float a[3], b[3], z[3], q[3];
            int bad = 0;
            for (int k = 0; k < 3; k++) {
                const float *p = P + t * 9 + k * 3;
                V3 e = v3(p[0] - eye.x, p[1] - eye.y, p[2] - eye.z);
                z[k] = dot(e, f);
                if (z[k] < .05f) { bad = 1; break; }
                q[k] = L->ortho > 0 ? 1 : 1 / z[k];
                float s = L->ortho > 0 ? 1 / L->ortho : q[k] / L->half;
                a[k] = W * .5f + dot(e, r) * s * H * .5f - .5f;
                b[k] = H * .5f - dot(e, u) * s * H * .5f - .5f;
            }
            if (bad) continue;
            int y0 = fmaxf(ya, ceilf(fminf(b[0], fminf(b[1], b[2])))), y1 = fminf(yb - 1, floorf(fmaxf(b[0], fmaxf(b[1], b[2]))));
            if (y0 > y1) continue;
            int x0 = fmaxf(0, ceilf(fminf(a[0], fminf(a[1], a[2])))), x1 = fminf(W - 1, floorf(fmaxf(a[0], fmaxf(a[1], a[2]))));
            float D = (a[1] - a[0]) * (b[2] - b[0]) - (a[2] - a[0]) * (b[1] - b[0]);
            if (fabsf(D) < 1e-9f) continue;
            for (int y = y0; y <= y1; y++) for (int x = x0; x <= x1; x++) {
                float w1 = ((x - a[0]) * (b[2] - b[0]) - (a[2] - a[0]) * (y - b[0])) / D;
                float w2 = ((a[1] - a[0]) * (y - b[0]) - (x - a[0]) * (b[1] - b[0])) / D;
                if (w1 < 0 || w2 < 0 || w1 + w2 > 1) continue;
                float w0 = 1 - w1 - w2, iz = w0 * q[0] + w1 * q[1] + w2 * q[2];
                float zz = L->ortho > 0 ? w0 * z[0] + w1 * z[1] + w2 * z[2] : 1 / iz;
                int i = y * W + x;
                if (zz < Z[i]) { Z[i] = zz; T[i] = t; B[i * 2] = w1 * q[1] / iz; B[i * 2 + 1] = w2 * q[2] / iz; }
            }
        }
    }
    V3 sunc = v3(L->sunc[0], L->sunc[1], L->sunc[2]), sky = v3(L->sky[0], L->sky[1], L->sky[2]), gr = v3(L->ground[0], L->ground[1], L->ground[2]);
    float slack = L->radius / L->sunmap * 3.0f, slack2 = L->radius / L->skymap * 5.f;
    float *lin = calloc(W * H * 3, sizeof(float));
#pragma omp parallel for schedule(dynamic, 8)
    for (int y = 0; y < H; y++) for (int x = 0; x < W; x++) {
        int i = y * W + x;
        float sx = (x + .5f - W * .5f) / (H * .5f), sy = (H * .5f - y - .5f) / (H * .5f);
        V3 ray = L->ortho > 0 ? f : unit(add(f, add(mul(r, sx * L->half), mul(u, sy * L->half))));
        V3 from = L->ortho > 0 ? add(eye, add(mul(r, sx * L->ortho), mul(u, sy * L->ortho))) : eye;
        V3 p, nn, alb, col;
        float far = 1e9f;
        if (T[i] >= 0) {
            const float *q = P + T[i] * 9, *m = N + T[i] * 9, *k = C + T[i] * 3;
            float w1 = B[i * 2], w2 = B[i * 2 + 1], w0 = 1 - w1 - w2;
            p = v3(w0 * q[0] + w1 * q[3] + w2 * q[6], w0 * q[1] + w1 * q[4] + w2 * q[7], w0 * q[2] + w1 * q[5] + w2 * q[8]);
            nn = unit(v3(w0 * m[0] + w1 * m[3] + w2 * m[6], w0 * m[1] + w1 * m[4] + w2 * m[7], w0 * m[2] + w1 * m[5] + w2 * m[8]));
            V3 g = unit(cross(v3(q[3] - q[0], q[4] - q[1], q[5] - q[2]), v3(q[6] - q[0], q[7] - q[1], q[8] - q[2])));
            if (dot(g, ray) > 0) g = mul(g, -1);
            if (dot(nn, g) < 0) nn = mul(nn, -1);
            alb = v3(k[0], k[1], k[2]);
            far = sqrtf(dot(add(p, mul(from, -1)), add(p, mul(from, -1))));
        } else if (ray.z < -1e-4f && L->mode < 2) {
            far = (L->floorz - from.z) / ray.z;
            p = add(from, mul(ray, far));
            nn = v3(0, 0, 1);
            alb = v3(L->floorc[0], L->floorc[1], L->floorc[2]);
            if (L->mode == 1) {
                float gx = 0, gy = 0, fade = 1 / (1 + far * far * .0012f);
                static const float wv[7][4] = {{.55f, .30f, 1.1f, .050f}, {-.42f, .75f, 1.4f, .045f}, {1.25f, .85f, 1.8f, .05f}, {-1.5f, 1.25f, 2.2f, .045f}, {2.6f, .5f, 2.8f, .035f}, {.6f, 3.1f, 3.0f, .035f}, {-3.4f, 2.7f, 3.7f, .03f}};
                for (int j = 0; j < 7; j++) {
                    float g = wv[j][3] * cosf(wv[j][0] * p.x + wv[j][1] * p.y + wv[j][2] * L->time + j * 1.7f);
                    float l = sqrtf(wv[j][0] * wv[j][0] + wv[j][1] * wv[j][1]);
                    gx += g * wv[j][0] / l; gy += g * wv[j][1] / l;
                }
                nn = unit(v3(-gx * fade, -gy * fade, 1));
                float fr = .03f + .97f * powf(1 - clampf(-dot(ray, nn), 0, 1), 4.f);
                V3 re = add(ray, mul(nn, -2 * dot(ray, nn)));
                re.z = fabsf(re.z);
                float lit = .55f + .45f * shade_at(sh, add(p, mul(S, .02f)), slack, 1);
                col = add(mul(sky_colour(L, re), fr), mul(v3(alb.x, alb.y, alb.z), (1 - fr) * lit * (1 + 1.3f * (gx * S.x + gy * S.y))));
                float h = 1 - expf(-far * L->haze);
                col = add(mul(col, 1 - h), mul(sky_colour(L, v3(0, 0, 0)), h));
                goto done;
            }
        } else { col = sky_colour(L, ray); goto done; }
        {
            V3 e = add(p, mul(nn, slack * .7f)), e2 = add(p, mul(nn, slack2 * .5f));
            float d = clampf(dot(nn, S), 0, 1);
            if (d > 0) d *= shade_at(sh, e, slack * .3f, 1);
            V3 s = v3(0, 0, 0);
            float all = 0;
            for (int k = 0; k < K; k++) {
                float w = dot(nn, dirs[k]);
                if (w <= 0) continue;
                all += w;
                w *= shade_at(sh + k + 1, e2, slack2 * .3f, 0);
                s = add(s, mul(dirs[k].z > 0 ? sky : gr, w));
            }
            s = mul(s, 1 / (all + 1e-6f));
            V3 li = add(mul(sunc, d), s);
            col = v3(alb.x * li.x, alb.y * li.y, alb.z * li.z);
            if (T[i] < 0) {
                float h = 1 - expf(-fmaxf(0, far - 6) * L->haze);
                col = add(mul(col, 1 - h), mul(sky_colour(L, v3(0, 0, 0)), h));
            }
        }
    done:
        lin[i * 3] = clampf(col.x, 0, 1); lin[i * 3 + 1] = clampf(col.y, 0, 1); lin[i * 3 + 2] = clampf(col.z, 0, 1);
    }
#pragma omp parallel for
    for (int y = 0; y < L->h; y++) for (int x = 0; x < L->w; x++) for (int k = 0; k < 3; k++) {
        float s = 0;
        for (int b = 0; b < L->ss; b++) for (int a = 0; a < L->ss; a++) s += lin[((y * L->ss + b) * W + x * L->ss + a) * 3 + k];
        out[(y * L->w + x) * 3 + k] = to_srgb(s / (L->ss * L->ss)) * 255 + .5f;
    }
    for (int i = 0; i <= K; i++) free(sh[i].z);
    free(sh); free(dirs); free(Z); free(T); free(B); free(lin);
}

// SeaWaves.SampleMany for the page, four places at once, as SeaWavesSideBySide.cs is .NET's own way through the same sum: the same terms in the same order with SureTrig's own sine and cosine, so the same bits (tools/walk-sail's test holds it). Built by waves.mjs into Turner/waves.js.
typedef float f4 __attribute__((vector_size(16), aligned(4)));
typedef double d4 __attribute__((vector_size(32)));
typedef int i4 __attribute__((vector_size(16)));
typedef long long l4 __attribute__((vector_size(32)));
#define wide(v) __builtin_convertvector(v, d4)

__attribute__((import_module("sure"), import_name("sin"))) double sure_sin(double);
__attribute__((import_module("sure"), import_name("cos"))) double sure_cos(double);

enum { Most = 256, Places = 1024 };
float waves[10][Most], places[3][Places + 4], out[4][Places + 4];

__attribute__((export_name("waves"))) float *waves_at(void) { return waves[0]; }
__attribute__((export_name("places"))) float *places_at(void) { return places[0]; }
__attribute__((export_name("out"))) float *out_at(void) { return out[0]; }

typedef double d2 __attribute__((vector_size(16)));
typedef float s4 __attribute__((vector_size(16)));
static inline s4 halved(d2 v) {
  s4 out;
  __asm__("local.get %1\n f32x4.demote_f64x2_zero\n local.set %0" : "=r"(out) : "r"(v));
  return out;
}
static inline f4 slim(d4 v) { return __builtin_shufflevector(halved(__builtin_shufflevector(v, v, 0, 1)), halved(__builtin_shufflevector(v, v, 2, 3)), 0, 1, 4, 5); }
static inline d4 size(d4 v) { return (d4)((l4)v & 0x7FFFFFFFFFFFFFFFLL); }

static inline f4 rounded(d4 v, f4 at, int cosine) {
  d4 doubt = size(v) * 0x1p-42 + 1e-21;
  f4 lo = slim(v - doubt), hi = slim(v + doubt);
  i4 off = lo != hi;
  if (__builtin_expect(__builtin_reduce_or(off), 0))
    for (int k = 0; k < 4; k++) if (off[k]) lo[k] = (float)(cosine ? sure_cos(at[k]) : sure_sin(at[k]));
  return lo;
}

static inline d4 arch(d4 r, l4 flip) {
  d4 z = r * r;
  d4 v = r + r * (z * (-0.16666666666466431 + z * (0.008333333320345448 + z * (-0.00019841266680622403 + z * (2.7556952695110885e-06 + z * (-2.5030259562979548e-08 + z * 1.5411092661219133e-10))))));
  return (d4)((l4)v ^ (flip << 63));
}

static inline f4 sines(f4 at) {
  d4 x = wide(at), big = x * 0.3183098861837907 + 6755399441055744.0, n = big - 6755399441055744.0;
  return rounded(arch(x - n * 3.1415926534682512 - n * 1.2154201013012384e-10, (l4)big), at, 0);
}

static inline f4 cosines(f4 at) {
  d4 x = wide(at), big = (x * 0.3183098861837907 - 0.5) + 6755399441055744.0, n = big - 6755399441055744.0, half = n + 0.5;
  return rounded(arch(x - half * 3.1415926534682512 - half * 1.2154201013012384e-10, (l4)big + 1), at, 1);
}

static inline f4 four(const float *v) { return *(const f4 *)v; }
static inline void lay(float *to, f4 v) { *(f4 *)to = v; }

__attribute__((export_name("sample"))) int sample(int count, int n, float level, int drifts) {
  const float *k = waves[0], *dirX = waves[1], *dirZ = waves[2], *sideX = waves[3], *sideZ = waves[4], *up = waves[5], *flowX = waves[6], *flowZ = waves[7], *down = waves[8], *phase = waves[9];
  for (int from = 0; from < n; from += 4) {
    f4 px = four(places[0] + from), pz = four(places[1] + from), rough = four(places[2] + from), x0 = px, z0 = pz;
    for (int step = 0; step < 4; step++) {
      f4 sx = { 0 }, sz = { 0 };
      for (int i = 0; i < count; i++) {
        f4 at = k[i] * (dirX[i] * x0 + dirZ[i] * z0) - phase[i], c = cosines(at);
        sx += sideX[i] * c;
        sz += sideZ[i] * c;
      }
      x0 = px - sx * rough;
      z0 = pz - sz * rough;
    }
    f4 high = { 0 }, vx = { 0 }, vy = { 0 }, vz = { 0 };
    for (int i = 0; i < count; i++) {
      f4 at = k[i] * (dirX[i] * x0 + dirZ[i] * z0) - phase[i];
      f4 s = sines(at), c = cosines(at);
      high += up[i] * s;
      vx += flowX[i] * s;
      vz += flowZ[i] * s;
      vy -= down[i] * c;
    }
    if (drifts) {
      vx = vz = (f4){ 0 };
      for (int i = 0; i < count; i++) {
        f4 at = k[i] * (dirX[i] * px + dirZ[i] * pz) - phase[i], s = sines(at) + 0.5f * (up[i] * rough) * k[i];
        vx += flowX[i] * s;
        vz += flowZ[i] * s;
      }
    }
    lay(out[0] + from, level + high * rough);
    lay(out[1] + from, vx * rough);
    lay(out[2] + from, vy * rough);
    lay(out[3] + from, vz * rough);
  }
  return n;
}

__attribute__((export_name("breaking"))) int breaking(int count, int n, float fold) {
  const float *k = waves[0], *dirX = waves[1], *dirZ = waves[2], *steep = waves[3], *phase = waves[9];
  for (int from = 0; from < n; from += 4) {
    f4 px = four(places[0] + from), pz = four(places[1] + from), x0 = px, z0 = pz;
    for (int step = 0; step < 3; step++) {
      f4 dx = { 0 }, dz = { 0 };
      for (int i = 0; i < count; i++) {
        f4 c = steep[i] * cosines(k[i] * (dirX[i] * x0 + dirZ[i] * z0) - phase[i]);
        dx += dirX[i] * c;
        dz += dirZ[i] * c;
      }
      x0 = px - dx;
      z0 = pz - dz;
    }
    f4 xx = { 1, 1, 1, 1 }, xz = { 0 }, zz = { 1, 1, 1, 1 };
    for (int i = 0; i < count; i++) {
      f4 f = steep[i] * k[i] * sines(k[i] * (dirX[i] * x0 + dirZ[i] * z0) - phase[i]);
      xx -= f * dirX[i] * dirX[i];
      xz -= f * dirX[i] * dirZ[i];
      zz -= f * dirZ[i] * dirZ[i];
    }
    lay(out[0] + from, (fold - (xx * zz - xz * xz)) / fold);
  }
  return n;
}

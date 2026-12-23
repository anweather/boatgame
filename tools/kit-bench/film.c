// The film's host: the sky bench's host (../sky-bench/host.c) kept running, so a town's meshes, textures and pipelines are made once and only the eye and the light move. Its manifest's passes are drawn again for each frame of frames.bin (its number, whether the sun's shadows are cast anew, the eye, then each program's block of globals), a mesh pass draws only the runs of its look in view and at their distance (runs.bin), what moves by itself (people, birds, spray) is one mesh read anew for each frame (moving/<number>.bin), and each frame is written as 8-bit sRGB bytes.
#define HOST_LINES FilmLine
#include "../sky-bench/host.c"
#include <math.h>

#define MOST_KEEPS 8
#define MOST_BLOCKS 16

typedef struct
{
    uint32_t first, count;
    float lo[3], hi[3], middle[2], from, to;
} Run;

typedef struct
{
    int block, cast, firstRun, runCount, keeps, moves;
    uint32_t at[MOST_KEEPS], size[MOST_KEEPS];
    unsigned char *mapped, *own;
} More;

static More more[MOST_PASSES];
static uint32_t blockSizes[MOST_BLOCKS], blockCount;
static Run *runs;
static Mesh *moving;
static VkDeviceMemory movingMemories[2];
static uint32_t movingMost[2], movingCount;
static unsigned char *movingMapped[2];
static float finest = 1.0f;

static int FilmLine(const char *kind, const char *line, Pass *p)
{
    if (!strcmp(kind, "runs"))
    {
        char file[256];
        size_t size;
        if (sscanf(line, "%*s %255s %f", file, &finest) != 2) Refuse("bad line", line);
        runs = ReadAll(file, &size);
        return 1;
    }
    if (!strcmp(kind, "block"))
    {
        if (blockCount == MOST_BLOCKS || sscanf(line, "%*s %u", &blockSizes[blockCount++]) != 1) Refuse("bad line", line);
        return 1;
    }
    if (!strcmp(kind, "moving"))
    {
        if (meshCount == MOST_MESHES) Refuse("too many meshes", line);
        moving = &meshes[meshCount++];
        if (sscanf(line, "%*s %63s %u %u", moving->name, &movingMost[0], &movingMost[1]) != 3) Refuse("bad line", line);
        MakeBuffer((VkDeviceSize)movingMost[0] * 32, VK_BUFFER_USAGE_VERTEX_BUFFER_BIT, &moving->vertices, &movingMemories[0]);
        MakeBuffer((VkDeviceSize)movingMost[1] * 4, VK_BUFFER_USAGE_INDEX_BUFFER_BIT, &moving->triangles, &movingMemories[1]);
        for (int i = 0; i < 2; i++) CHECK(vkMapMemory(device, movingMemories[i], 0, VK_WHOLE_SIZE, 0, (void **)&movingMapped[i]));
        return 1;
    }
    if (!p) return 0;
    More *m = &more[p - passes];
    if (!strcmp(kind, "of")) return sscanf(line, "%*s %d %d", &m->block, &m->cast) == 2;
    if (!strcmp(kind, "moves")) return m->moves = 1;
    if (!strcmp(kind, "lift")) return sscanf(line, "%*s %f", &p->lift) == 1;
    if (!strcmp(kind, "run")) return sscanf(line, "%*s %d %d", &m->firstRun, &m->runCount) == 2;
    if (!strcmp(kind, "keep") && m->keeps < MOST_KEEPS)
    {
        int k = m->keeps++;
        return sscanf(line, "%*s %u %u", &m->at[k], &m->size[k]) == 2;
    }
    return 0;
}

typedef struct
{
    uint32_t number, cast;
    float clip[16], eye[3], castEye[3], mirror[16];
} Head;

static void Moved(uint32_t number)
{
    movingCount = 0;
    if (!moving) return;
    char path[1100];
    snprintf(path, sizeof path, "%s/moving/%06u.bin", folder, number);
    FILE *f = fopen(path, "rb");
    if (!f) Refuse("cannot read", path);
    uint32_t counts[2];
    if (fread(counts, 4, 2, f) != 2 || counts[0] > movingMost[0] || counts[1] > movingMost[1]) Refuse("too much moves", path);
    if (fread(movingMapped[0], 32, counts[0], f) != counts[0] || fread(movingMapped[1], 4, counts[1], f) != counts[1]) Refuse("a short file", path);
    fclose(f);
    movingCount = counts[1];
}

static int Seen(const Run *r, const Head *h, int cast)
{
    if (r->to > 1.5e9f) return 1;
    const float *eye = cast == 1 ? h->castEye : h->eye;
    float dx = r->middle[0] - eye[0], dz = r->middle[1] - eye[2], d = sqrtf(dx * dx + dz * dz);
    if (d < r->from || d >= r->to) return 0;
    if (cast == 1) return 1;
    int out[5] = { 0 };
    for (int i = 0; i < 8; i++)
    {
        float p[3] = { i & 1 ? r->hi[0] : r->lo[0], i & 2 ? r->hi[1] : r->lo[1], i & 4 ? r->hi[2] : r->lo[2] };
        const float *c = cast == 2 ? h->mirror : h->clip;
        float x = c[0] * p[0] + c[4] * p[1] + c[8] * p[2] + c[12], y = c[1] * p[0] + c[5] * p[1] + c[9] * p[2] + c[13], w = c[3] * p[0] + c[7] * p[1] + c[11] * p[2] + c[15];
        out[0] += x > w;
        out[1] += x < -w;
        out[2] += y > w;
        out[3] += y < -w;
        out[4] += w <= 0.0f;
    }
    for (int i = 0; i < 5; i++) if (out[i] == 8) return 0;
    float near = 0.0f, across = 0.0f;
    for (int i = 0; i < 3; i++)
    {
        float off = fmaxf(fmaxf(r->lo[i] - h->eye[i], h->eye[i] - r->hi[i]), 0.0f), size = r->hi[i] - r->lo[i];
        near += off * off;
        across += size * size;
    }
    float least = cast == 2 ? 6.0f * finest : finest;
    return across > near * least * least;
}

static unsigned char toBytes[65536];

static void Curve(void)
{
    for (int i = 0; i < 65536; i++)
    {
        double c = i / 65535.0, s = c <= 0.0031308 ? c * 12.92 : 1.055 * pow(c, 1 / 2.4) - 0.055;
        toBytes[i] = (unsigned char)(s * 255 + 0.5);
    }
}

int main(int argc, char **argv)
{
    if (argc != 5) { fprintf(stderr, "usage: film <folder with manifest.txt> <frames.bin> <share> <of>\n"); return 2; }
    folder = argv[1];
    uint32_t share = (uint32_t)atoi(argv[3]), of = (uint32_t)atoi(argv[4]);
    for (uint32_t i = 0; i < MOST_PASSES; i++) more[i].block = -1;
    Curve();
    Begin();
    ReadManifest();
    Laid();
    Bound();
    for (uint32_t k = 0; k < passCount; k++)
    {
        if (more[k].block < 0) continue;
        if (passes[k].uboSize != blockSizes[more[k].block]) Refuse("a pass's block is not its program's size", passes[k].frag);
        CHECK(vkMapMemory(device, passes[k].uboMemory, 0, passes[k].uboSize, 0, (void **)&more[k].mapped));
        more[k].own = malloc(passes[k].uboSize);
        memcpy(more[k].own, more[k].mapped, passes[k].uboSize);
    }
    Image *out = &images[Named(saves[0][0])];
    size_t pixels = (size_t)out->width * out->height;
    VkBuffer readback;
    VkDeviceMemory readbackMemory;
    MakeBuffer(pixels * 16, VK_BUFFER_USAGE_TRANSFER_DST_BIT, &readback, &readbackMemory);
    float *picture;
    CHECK(vkMapMemory(device, readbackMemory, 0, pixels * 16, 0, (void **)&picture));
    unsigned char *bytes = malloc(pixels * 3), *blocks[MOST_BLOCKS];
    for (uint32_t b = 0; b < blockCount; b++) blocks[b] = malloc(blockSizes[b]);
    FILE *frames = fopen(argv[2], "rb");
    if (!frames) Refuse("cannot read", argv[2]);
    Head h;
    uint32_t lastCast = 0;
    for (uint32_t n = 0; fread(&h, sizeof h, 1, frames) == 1; n++)
    {
        for (uint32_t b = 0; b < blockCount; b++) if (fread(blocks[b], 1, blockSizes[b], frames) != blockSizes[b]) Refuse("short frames", argv[2]);
        if (n % of != share) continue;
        char path[1100], half[1124];
        snprintf(path, sizeof path, "%s/frames/%06u.rgb", folder, h.number);
        FILE *there = fopen(path, "rb");
        if (there) { fclose(there); continue; }
        for (uint32_t k = 0; k < passCount; k++)
        {
            More *m = &more[k];
            if (m->block < 0) continue;
            memcpy(m->mapped, blocks[m->block], blockSizes[m->block]);
            for (int i = 0; i < m->keeps; i++) memcpy(m->mapped + m->at[i], m->own + m->at[i], m->size[i]);
        }
        Moved(h.number);
        VkCommandBuffer cmd = BeginOnce();
        int began = 0, last = -1;
        uint32_t drawn = 0;
        for (uint32_t k = 0; k < passCount; k++)
        {
            Pass *p = &passes[k];
            Pipeline *q = &pipelines[p->pipeline];
            if (more[k].cast == 1 && h.cast == lastCast) continue;
            if (began && !SameTargets(&passes[last], p))
            {
                vkCmdEndRenderPass(cmd);
                Everything(cmd);
                began = 0;
            }
            for (uint32_t i = 0; i < p->wipeCount; i++) Clear(cmd, &images[p->wipes[i].image], p->wipes[i].colour);
            if (p->wipeCount) Everything(cmd);
            if (!began)
            {
                VkRenderPassBeginInfo begin = { VK_STRUCTURE_TYPE_RENDER_PASS_BEGIN_INFO, .renderPass = q->renderPass, .framebuffer = p->framebuffer, .renderArea = { { 0, 0 }, { q->width, q->height } } };
                vkCmdBeginRenderPass(cmd, &begin, VK_SUBPASS_CONTENTS_INLINE);
                began = 1;
            }
            last = (int)k;
            int bound = 0;
            for (int i = 0; i < (more[k].runCount ? more[k].runCount : 1); i++)
            {
                const Run *r = more[k].runCount ? &runs[more[k].firstRun + i] : NULL;
                if (r && !Seen(r, &h, more[k].cast)) continue;
                if (more[k].moves && !movingCount) continue;
                if (!bound)
                {
                    vkCmdBindPipeline(cmd, VK_PIPELINE_BIND_POINT_GRAPHICS, q->pipeline);
                    vkCmdBindDescriptorSets(cmd, VK_PIPELINE_BIND_POINT_GRAPHICS, q->layout, 0, 1, &p->set, 0, NULL);
                    if (p->mesh >= 0)
                    {
                        VkDeviceSize start = 0;
                        vkCmdBindVertexBuffers(cmd, 0, 1, &meshes[p->mesh].vertices, &start);
                        vkCmdBindIndexBuffer(cmd, meshes[p->mesh].triangles, 0, VK_INDEX_TYPE_UINT32);
                    }
                    bound = 1;
                }
                if (p->mesh >= 0) vkCmdDrawIndexed(cmd, r ? r->count : more[k].moves ? movingCount : p->count, 1, r ? r->first : p->first, 0, 0);
                else vkCmdDraw(cmd, 3, 1, 0, 0);
                drawn += r ? r->count / 3 : 0;
            }
        }
        if (began) vkCmdEndRenderPass(cmd);
        Everything(cmd);
        VkBufferImageCopy copy = { .imageSubresource = { VK_IMAGE_ASPECT_COLOR_BIT, 0, 0, 1 }, .imageExtent = { out->width, out->height, 1 } };
        vkCmdCopyImageToBuffer(cmd, out->image, VK_IMAGE_LAYOUT_GENERAL, readback, 1, &copy);
        EndOnce(cmd);
        lastCast = h.cast;
        for (size_t i = 0; i < pixels; i++)
            for (int c = 0; c < 3; c++)
            {
                float v = picture[i * 4 + c];
                bytes[i * 3 + c] = toBytes[v > 0.0f ? v < 1.0f ? (int)(v * 65535.0f + 0.5f) : 65535 : 0];
            }
        snprintf(half, sizeof half, "%s.part%u", path, share);
        FILE *f = fopen(half, "wb");
        if (!f || fwrite(bytes, 1, pixels * 3, f) != pixels * 3) Refuse("cannot write", half);
        fclose(f);
        if (rename(half, path)) Refuse("cannot keep", path);
        printf("%u %u\n", h.number, drawn);
        fflush(stdout);
    }
    return 0;
}

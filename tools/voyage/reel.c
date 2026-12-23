// The voyage's host: the sky bench's host (../sky-bench/host.c) kept running over a scene record.mjs has kept, so a place's meshes, textures and pipelines are made once: each frame of frames.bin is its number and the run and globals of every pass after the first still ones (the sun's shadows, drawn once unless asked for again), patch/<number>.bin lays moved corners into the first mesh, and the frame is written as 8-bit sRGB bytes. Usage: reel <folder> <still passes> <share> <of> [again (the shadows cast anew each frame)]
#define HOST_LINES NoLines
#include "../sky-bench/host.c"
#include <math.h>

static int NoLines(const char *kind, const char *line, Pass *p)
{
    (void)kind, (void)line, (void)p;
    return 0;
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

static void Moved(uint32_t number)
{
    char path[1100];
    snprintf(path, sizeof path, "%s/patch/%06u.bin", folder, number);
    FILE *f = fopen(path, "rb");
    if (!f) return;
    unsigned char *mapped;
    CHECK(vkMapMemory(device, meshes[0].vertexMemory, 0, VK_WHOLE_SIZE, 0, (void **)&mapped));
    uint32_t head[2];
    while (fread(head, 4, 2, f) == 2)
        if (fread(mapped + (size_t)head[0] * VERTEX_FLOATS * 4, VERTEX_FLOATS * 4, head[1], f) != head[1]) Refuse("a short patch", path);
    vkUnmapMemory(device, meshes[0].vertexMemory);
    fclose(f);
}

static void Drawn(VkCommandBuffer cmd, uint32_t first)
{
    int began = 0;
    for (uint32_t k = first; k < passCount; k++)
    {
        Pass *p = &passes[k];
        Pipeline *q = &pipelines[p->pipeline];
        for (uint32_t i = 0; i < p->wipeCount; i++) Clear(cmd, &images[p->wipes[i].image], p->wipes[i].colour);
        if (p->wipeCount) Everything(cmd);
        if (!began)
        {
            VkRenderPassBeginInfo begin = { VK_STRUCTURE_TYPE_RENDER_PASS_BEGIN_INFO, .renderPass = q->renderPass, .framebuffer = p->framebuffer, .renderArea = { { 0, 0 }, { q->width, q->height } } };
            vkCmdBeginRenderPass(cmd, &begin, VK_SUBPASS_CONTENTS_INLINE);
            began = 1;
        }
        vkCmdBindPipeline(cmd, VK_PIPELINE_BIND_POINT_GRAPHICS, q->pipeline);
        vkCmdBindDescriptorSets(cmd, VK_PIPELINE_BIND_POINT_GRAPHICS, q->layout, 0, 1, &p->set, 0, NULL);
        if (p->pushSize) vkCmdPushConstants(cmd, q->layout, VK_SHADER_STAGE_VERTEX_BIT, 0, (uint32_t)p->pushSize, p->pushData);
        if (p->mesh >= 0)
        {
            VkDeviceSize start = 0;
            vkCmdBindVertexBuffers(cmd, 0, 1, &meshes[p->mesh].vertices, &start);
            vkCmdBindIndexBuffer(cmd, meshes[p->mesh].triangles, 0, VK_INDEX_TYPE_UINT32);
            vkCmdDrawIndexed(cmd, p->count, 1, p->first, 0, 0);
        }
        else vkCmdDraw(cmd, 3, 1, 0, 0);
        if (k + 1 < passCount && SameTargets(p, &passes[k + 1]) && !passes[k + 1].wipeCount) continue;
        vkCmdEndRenderPass(cmd);
        Everything(cmd);
        began = 0;
    }
}

int main(int argc, char **argv)
{
    if (argc < 5) { fprintf(stderr, "usage: reel <folder> <still passes> <share> <of> [again]\n"); return 2; }
    folder = argv[1];
    uint32_t still = (uint32_t)atoi(argv[2]), share = (uint32_t)atoi(argv[3]), of = (uint32_t)atoi(argv[4]), again = argc > 5;
    Curve();
    Begin();
    ReadManifest();
    Laid();
    Bound();
    Image *out = &images[Named(saves[0][0])];
    size_t pixels = (size_t)out->width * out->height, whole = 0;
    VkBuffer readback;
    VkDeviceMemory readbackMemory;
    MakeBuffer(pixels * 16, VK_BUFFER_USAGE_TRANSFER_DST_BIT, &readback, &readbackMemory);
    float *picture;
    CHECK(vkMapMemory(device, readbackMemory, 0, pixels * 16, 0, (void **)&picture));
    for (uint32_t k = still; k < passCount; k++) whole += 8 + passes[k].uboSize;
    unsigned char *bytes = malloc(pixels * 3), *block = malloc(whole);
    char path[1100], half[1124];
    snprintf(path, sizeof path, "%s/frames.bin", folder);
    FILE *frames = fopen(path, "rb");
    if (!frames) Refuse("cannot read", path);
    uint32_t number;
    int cast = 0;
    for (uint32_t n = 0; fread(&number, 4, 1, frames) == 1; n++)
    {
        if (fread(block, 1, whole, frames) != whole) Refuse("short frames", path);
        if (n % of != share) continue;
        snprintf(path, sizeof path, "%s/frames/%06u.rgb", folder, number);
        FILE *there = fopen(path, "rb");
        if (there) { fclose(there); continue; }
        size_t at = 0;
        for (uint32_t k = still; k < passCount; at += 8 + passes[k++].uboSize)
        {
            if (passes[k].mesh >= 0)
            {
                memcpy(&passes[k].first, block + at, 4);
                memcpy(&passes[k].count, block + at + 4, 4);
            }
            Fill(passes[k].uboMemory, block + at + 8, passes[k].uboSize);
        }
        Moved(number);
        VkCommandBuffer cmd = BeginOnce();
        Drawn(cmd, cast && !again ? still : 0);
        cast = 1;
        VkBufferImageCopy copy = { .imageSubresource = { VK_IMAGE_ASPECT_COLOR_BIT, 0, 0, 1 }, .imageExtent = { out->width, out->height, 1 } };
        vkCmdCopyImageToBuffer(cmd, out->image, VK_IMAGE_LAYOUT_GENERAL, readback, 1, &copy);
        EndOnce(cmd);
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
        printf("%u\n", number);
        fflush(stdout);
    }
    return 0;
}

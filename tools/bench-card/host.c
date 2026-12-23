// The three benches' host (sky, sea and kit): runs a list of steps on a Vulkan driver, the software one unless it is asked for the machine's card; each step a pass (a SPIR-V vertex and fragment shader with its globals, push constants and textures, drawing a full-screen triangle or a run of a mesh's triangles into render targets), a compute shader's dispatch, or a picture's mips. The manifest names all of it, and may mark frames to play over and over, each part timed on the driver's own clock, or a film whose frames go out as raw pixels, its moving mesh coming in. The lines it reads and what it writes: tools/bench-card/README.md.
#ifdef _WIN32
#include <windows.h>
#include <fcntl.h>
#include <io.h>
#define strtok_r strtok_s
#else
#include <dlfcn.h>
#include <time.h>
#endif
#define VK_NO_PROTOTYPES
#include <vulkan/vulkan.h>
#include <math.h>
#include <stdio.h>
#include <stdlib.h>
#include <string.h>

#define FIRST_CALLS(X) X(vkCreateInstance) X(vkEnumerateInstanceExtensionProperties)
#define CALLS(X) \
    X(vkEnumeratePhysicalDevices) X(vkGetPhysicalDeviceProperties) X(vkGetPhysicalDeviceProperties2) X(vkGetPhysicalDeviceFeatures) \
    X(vkGetPhysicalDeviceFormatProperties) X(vkGetPhysicalDeviceMemoryProperties) X(vkGetPhysicalDeviceQueueFamilyProperties) X(vkEnumerateDeviceExtensionProperties) \
    X(vkCreateDevice) X(vkDeviceWaitIdle) X(vkGetDeviceQueue) X(vkCreateCommandPool) X(vkAllocateCommandBuffers) X(vkFreeCommandBuffers) \
    X(vkBeginCommandBuffer) X(vkEndCommandBuffer) X(vkResetCommandBuffer) X(vkQueueSubmit) X(vkQueueWaitIdle) X(vkCreateFence) X(vkWaitForFences) X(vkResetFences) \
    X(vkCreateBuffer) X(vkDestroyBuffer) X(vkGetBufferMemoryRequirements) X(vkAllocateMemory) X(vkFreeMemory) X(vkBindBufferMemory) X(vkMapMemory) X(vkUnmapMemory) \
    X(vkCreateImage) X(vkGetImageMemoryRequirements) X(vkBindImageMemory) X(vkCreateImageView) X(vkCreateSampler) X(vkCreateShaderModule) \
    X(vkCreateDescriptorSetLayout) X(vkCreatePipelineLayout) X(vkCreateRenderPass) X(vkCreateFramebuffer) X(vkCreateGraphicsPipelines) X(vkCreateComputePipelines) \
    X(vkCreatePipelineCache) X(vkGetPipelineCacheData) X(vkCreateDescriptorPool) X(vkAllocateDescriptorSets) X(vkUpdateDescriptorSets) X(vkCreateQueryPool) X(vkGetQueryPoolResults) \
    X(vkCmdPipelineBarrier) X(vkCmdClearDepthStencilImage) X(vkCmdClearColorImage) X(vkCmdCopyBuffer) X(vkCmdCopyBufferToImage) X(vkCmdCopyImageToBuffer) X(vkCmdBlitImage) \
    X(vkCmdBeginRenderPass) X(vkCmdEndRenderPass) X(vkCmdBindPipeline) X(vkCmdBindDescriptorSets) X(vkCmdPushConstants) X(vkCmdBindVertexBuffers) X(vkCmdBindIndexBuffer) \
    X(vkCmdDraw) X(vkCmdDrawIndexed) X(vkCmdDispatch) X(vkCmdResetQueryPool) X(vkCmdWriteTimestamp)
#define DECLARED(name) static PFN_##name name;
FIRST_CALLS(DECLARED)
CALLS(DECLARED)

#define MOST_IMAGES 512
#define MOST_STEPS_A_SUBMIT 512
#define MOST_STEPS_A_SUBMIT_ON_A_CARD 32
#define MOST_SCOPES 4
#define MOST_PARTS 32
#define MOST_STAMPS 1024
#define FLIGHTS 3
#define NAME 160
#define MOST_BINDS 48
#define MOST_OUTPUTS 4
#define MOST_PIPELINES 128
#define MOST_MESHES 16
#define MOST_SAMPLERS 16
#define VERTEX_FLOATS 8

typedef struct
{
    char name[NAME], file[NAME];
    uint32_t dims, width, height, depth, mips, channels, repeat, nearest, aniso, target, deep, layers, stored, half, narrowed;
    VkFormat format;
    VkImage image;
    VkDeviceMemory memory;
    VkImageView view, storedView;
    VkSampler sampler;
} Image;

typedef struct
{
    char name[NAME];
    int moving;
    VkBuffer vertices, triangles;
    VkDeviceMemory vertexMemory, triangleMemory;
} Mesh;

typedef struct
{
    int image;
    float colour[4];
} Wipe;

typedef struct
{
    uint32_t binding;
    int image;
    int sampler, store;
    VkSampler own;
} Bind;

typedef struct
{
    char vert[NAME], frag[NAME], push[NAME];
    uint32_t uboBinding, blockAt, blockSize;
    int scope, part, range;
    int outputs[MOST_OUTPUTS];
    uint32_t outputCount;
    Bind binds[MOST_BINDS];
    uint32_t bindCount;
    size_t pushSize;
    void *pushData;
    VkDescriptorSet set;
    VkDescriptorSetLayout setLayout;
    int pipeline, depth, mesh;
    int compute, mipsOf;
    uint32_t groups[3];
    uint32_t first, count, cull, wipeCount;
    Wipe wipes[MOST_OUTPUTS];
    VkFramebuffer framebuffer;
} Pass;

typedef struct
{
    char vert[NAME], frag[NAME];
    uint32_t outputCount, width, height, pushSize, cull;
    int meshed, deep, compute;
    VkFormat formats[MOST_OUTPUTS];
    VkDescriptorSetLayout setLayout;
    VkPipelineLayout layout;
    VkRenderPass renderPass;
    VkPipeline pipeline;
    char layoutKey[1024];
} Pipeline;

typedef struct
{
    char name[NAME];
    VkBuffer blocks;
    VkDeviceMemory memory;
} Scope;

typedef struct
{
    int part;
    uint32_t range;
} Stamp;

typedef struct
{
    VkCommandBuffer cmd;
    VkFence fence;
    VkQueryPool clock;
    VkBuffer read, people;
    VkDeviceMemory readMemory, peopleMemory;
    void *pixels, *moved;
    uint32_t peopleRoom, peopleCount;
    int flying;
} Flight;

static VkDevice device;
static VkPhysicalDevice physical;
static VkQueue queue;
static VkCommandPool pool;
static const char *folder;
static Image images[MOST_IMAGES];
static uint32_t imageCount;
static Mesh meshes[MOST_MESHES];
static uint32_t meshCount;
static VkSampler samplers[MOST_SAMPLERS];
static char samplerKeys[MOST_SAMPLERS][64];
static uint32_t samplerCount;
static Pass *passes;
static uint32_t passCount, passRoom;
static Pipeline pipelines[MOST_PIPELINES];
static uint32_t pipelineCount;
static char saves[MOST_IMAGES][2][NAME];
static uint32_t saveCount;
static Scope scopes[MOST_SCOPES];
static uint32_t scopeCount;
static char parts[MOST_PARTS][64];
static uint32_t partCount;
static int scopeNow, partNow, rangeNow = -1;
static uint32_t rounds = 1, rangeCount;
static char filmed[NAME];
static int onCard, narrow, timed;
static VkPhysicalDeviceProperties props;
static VkPhysicalDeviceMemoryProperties memories;
static VkPipelineCache pipelineCache;
static uint32_t family, stampBits;
static Flight *flightNow;

static void Fail(const char *what, VkResult r)
{
    fprintf(stderr, "bench host: %s failed (%d)\n", what, (int)r);
    exit(1);
}

#define CHECK(call) do { VkResult r_ = (call); if (r_ != VK_SUCCESS) Fail(#call, r_); } while (0)

static void Refuse(const char *what, const char *line)
{
    fprintf(stderr, "bench host: %s: %s\n", what, line);
    exit(1);
}

static void *ReadAll(const char *name, size_t *size)
{
    char path[1100];
    snprintf(path, sizeof path, "%s/%s", folder, name);
    FILE *f = fopen(path, "rb");
    if (!f) Refuse("cannot read", path);
    fseek(f, 0, SEEK_END);
    long n = ftell(f);
    fseek(f, 0, SEEK_SET);
    void *data = malloc(n > 0 ? n : 1);
    if (fread(data, 1, n, f) != (size_t)n) Refuse("short read", path);
    fclose(f);
    *size = n;
    return data;
}

static double Seconds(void)
{
#ifdef _WIN32
    LARGE_INTEGER now, rate;
    QueryPerformanceCounter(&now);
    QueryPerformanceFrequency(&rate);
    return (double)now.QuadPart / (double)rate.QuadPart;
#else
    struct timespec now;
    clock_gettime(CLOCK_MONOTONIC, &now);
    return (double)now.tv_sec + now.tv_nsec * 1e-9;
#endif
}

static void InScope(char *out, const char *name)
{
    const char *scope = scopes[scopeNow].name;
    if (strlen(scope) + strlen(name) + 2 > NAME) Refuse("too long a name", name);
    snprintf(out, NAME, "%s%s%s", scope, *scope ? "/" : "", name);
}

static int ImageCalled(const char *name)
{
    for (uint32_t i = 0; i < imageCount; i++)
        if (!strcmp(images[i].name, name)) return (int)i;
    Refuse("no texture or target named", name);
    return -1;
}

static int Named(const char *said)
{
    char name[NAME];
    InScope(name, said);
    return ImageCalled(name);
}

static int MeshNamed(const char *said)
{
    char name[NAME];
    InScope(name, said);
    for (uint32_t i = 0; i < meshCount; i++)
        if (!strcmp(meshes[i].name, name)) return (int)i;
    Refuse("no mesh named", name);
    return -1;
}

static VkFormat FormatOf(uint32_t channels)
{
    return channels == 4 ? VK_FORMAT_R32G32B32A32_SFLOAT : channels == 2 ? VK_FORMAT_R32G32_SFLOAT : VK_FORMAT_R32_SFLOAT;
}

static uint32_t MemoryType(uint32_t bits, VkMemoryPropertyFlags need, VkMemoryPropertyFlags better)
{
    for (int plain = better ? 0 : 1; plain < 2; plain++)
        for (uint32_t i = 0; i < memories.memoryTypeCount; i++)
        {
            VkMemoryPropertyFlags want = plain ? need : need | better;
            if ((bits & (1u << i)) && (memories.memoryTypes[i].propertyFlags & want) == want) return i;
        }
    Refuse("no memory type", "");
    return 0;
}

static const VkMemoryPropertyFlags Reached = VK_MEMORY_PROPERTY_HOST_VISIBLE_BIT | VK_MEMORY_PROPERTY_HOST_COHERENT_BIT;

static void MakeBufferIn(VkDeviceSize size, VkBufferUsageFlags usage, VkMemoryPropertyFlags need, VkMemoryPropertyFlags better, VkBuffer *buffer, VkDeviceMemory *memory)
{
    VkBufferCreateInfo info = { VK_STRUCTURE_TYPE_BUFFER_CREATE_INFO, .size = size ? size : 16, .usage = usage };
    CHECK(vkCreateBuffer(device, &info, NULL, buffer));
    VkMemoryRequirements req;
    vkGetBufferMemoryRequirements(device, *buffer, &req);
    VkMemoryAllocateInfo alloc = { VK_STRUCTURE_TYPE_MEMORY_ALLOCATE_INFO, .allocationSize = req.size,
                                   .memoryTypeIndex = MemoryType(req.memoryTypeBits, need, better) };
    CHECK(vkAllocateMemory(device, &alloc, NULL, memory));
    CHECK(vkBindBufferMemory(device, *buffer, *memory, 0));
}

static void MakeBuffer(VkDeviceSize size, VkBufferUsageFlags usage, VkBuffer *buffer, VkDeviceMemory *memory)
{
    MakeBufferIn(size, usage, Reached, 0, buffer, memory);
}

static void Fill(VkDeviceMemory memory, const void *data, size_t size)
{
    void *mapped;
    CHECK(vkMapMemory(device, memory, 0, size ? size : 16, 0, &mapped));
    memcpy(mapped, data, size);
    vkUnmapMemory(device, memory);
}

static VkCommandBuffer BeginOnce(void)
{
    VkCommandBufferAllocateInfo info = { VK_STRUCTURE_TYPE_COMMAND_BUFFER_ALLOCATE_INFO, .commandPool = pool, .level = VK_COMMAND_BUFFER_LEVEL_PRIMARY, .commandBufferCount = 1 };
    VkCommandBuffer cmd;
    CHECK(vkAllocateCommandBuffers(device, &info, &cmd));
    VkCommandBufferBeginInfo begin = { VK_STRUCTURE_TYPE_COMMAND_BUFFER_BEGIN_INFO, .flags = VK_COMMAND_BUFFER_USAGE_ONE_TIME_SUBMIT_BIT };
    CHECK(vkBeginCommandBuffer(cmd, &begin));
    return cmd;
}

static void EndOnce(VkCommandBuffer cmd)
{
    CHECK(vkEndCommandBuffer(cmd));
    VkSubmitInfo submit = { VK_STRUCTURE_TYPE_SUBMIT_INFO, .commandBufferCount = 1, .pCommandBuffers = &cmd };
    CHECK(vkQueueSubmit(queue, 1, &submit, VK_NULL_HANDLE));
    CHECK(vkQueueWaitIdle(queue));
    vkFreeCommandBuffers(device, pool, 1, &cmd);
}

static void Everything(VkCommandBuffer cmd)
{
    VkMemoryBarrier b = { VK_STRUCTURE_TYPE_MEMORY_BARRIER, .srcAccessMask = VK_ACCESS_MEMORY_WRITE_BIT, .dstAccessMask = VK_ACCESS_MEMORY_READ_BIT | VK_ACCESS_MEMORY_WRITE_BIT };
    vkCmdPipelineBarrier(cmd, VK_PIPELINE_STAGE_ALL_COMMANDS_BIT, VK_PIPELINE_STAGE_ALL_COMMANDS_BIT, 0, 1, &b, 0, NULL, 0, NULL);
}

static VkImageAspectFlags AspectOf(const Image *t)
{
    return t->deep ? VK_IMAGE_ASPECT_DEPTH_BIT : VK_IMAGE_ASPECT_COLOR_BIT;
}

static void ToGeneral(VkCommandBuffer cmd, Image *t)
{
    VkImageMemoryBarrier b = { VK_STRUCTURE_TYPE_IMAGE_MEMORY_BARRIER, .srcAccessMask = 0, .dstAccessMask = VK_ACCESS_MEMORY_READ_BIT | VK_ACCESS_MEMORY_WRITE_BIT,
                               .oldLayout = VK_IMAGE_LAYOUT_UNDEFINED, .newLayout = VK_IMAGE_LAYOUT_GENERAL,
                               .srcQueueFamilyIndex = VK_QUEUE_FAMILY_IGNORED, .dstQueueFamilyIndex = VK_QUEUE_FAMILY_IGNORED, .image = t->image,
                               .subresourceRange = { AspectOf(t), 0, t->mips, 0, t->layers } };
    vkCmdPipelineBarrier(cmd, VK_PIPELINE_STAGE_TOP_OF_PIPE_BIT, VK_PIPELINE_STAGE_ALL_COMMANDS_BIT, 0, 0, NULL, 0, NULL, 1, &b);
}

static void Clear(VkCommandBuffer cmd, const Image *t, const float *c)
{
    VkImageSubresourceRange range = { AspectOf(t), 0, 1, 0, t->layers };
    VkClearDepthStencilValue depth = { c[0], 0 };
    VkClearColorValue colour = { { c[0], c[1], c[2], c[3] } };
    if (t->deep) vkCmdClearDepthStencilImage(cmd, t->image, VK_IMAGE_LAYOUT_GENERAL, &depth, 1, &range);
    else vkCmdClearColorImage(cmd, t->image, VK_IMAGE_LAYOUT_GENERAL, &colour, 1, &range);
}

static uint32_t Shrunk(uint32_t n, uint32_t mip)
{
    uint32_t s = n >> mip;
    return s ? s : 1;
}

static void MakeImage(Image *t)
{
    if (narrow && !t->deep && !t->half && !t->nearest) t->half = t->narrowed = 1;
    if (t->width > props.limits.maxImageDimension2D || t->height > props.limits.maxImageDimension2D) Refuse("a picture larger than this card can hold", t->name);
    t->format = t->deep ? VK_FORMAT_D32_SFLOAT : t->half ? (t->channels == 4 ? VK_FORMAT_R16G16B16A16_SFLOAT : t->channels == 2 ? VK_FORMAT_R16G16_SFLOAT : VK_FORMAT_R16_SFLOAT) : FormatOf(t->channels);
    VkImageUsageFlags usage = VK_IMAGE_USAGE_SAMPLED_BIT | VK_IMAGE_USAGE_TRANSFER_DST_BIT | VK_IMAGE_USAGE_TRANSFER_SRC_BIT;
    if (!t->layers) t->layers = 1;
    if (t->stored) usage |= VK_IMAGE_USAGE_STORAGE_BIT;
    if (t->target) usage |= t->deep ? VK_IMAGE_USAGE_DEPTH_STENCIL_ATTACHMENT_BIT : VK_IMAGE_USAGE_COLOR_ATTACHMENT_BIT;
    VkImageCreateInfo info = { VK_STRUCTURE_TYPE_IMAGE_CREATE_INFO, .imageType = t->dims == 3 ? VK_IMAGE_TYPE_3D : VK_IMAGE_TYPE_2D, .format = t->format,
                               .extent = { t->width, t->height, t->dims == 3 ? t->depth : 1 }, .mipLevels = t->mips, .arrayLayers = t->layers,
                               .samples = VK_SAMPLE_COUNT_1_BIT, .tiling = VK_IMAGE_TILING_OPTIMAL, .usage = usage, .initialLayout = VK_IMAGE_LAYOUT_UNDEFINED };
    CHECK(vkCreateImage(device, &info, NULL, &t->image));
    VkMemoryRequirements req;
    vkGetImageMemoryRequirements(device, t->image, &req);
    VkMemoryAllocateInfo alloc = { VK_STRUCTURE_TYPE_MEMORY_ALLOCATE_INFO, .allocationSize = req.size, .memoryTypeIndex = MemoryType(req.memoryTypeBits, 0, VK_MEMORY_PROPERTY_DEVICE_LOCAL_BIT) };
    CHECK(vkAllocateMemory(device, &alloc, NULL, &t->memory));
    CHECK(vkBindImageMemory(device, t->image, t->memory, 0));
    VkImageViewCreateInfo view = { VK_STRUCTURE_TYPE_IMAGE_VIEW_CREATE_INFO, .image = t->image, .viewType = t->dims == 3 ? VK_IMAGE_VIEW_TYPE_3D : t->layers > 1 ? VK_IMAGE_VIEW_TYPE_2D_ARRAY : VK_IMAGE_VIEW_TYPE_2D,
                                   .format = t->format, .subresourceRange = { AspectOf(t), 0, t->mips, 0, t->layers } };
    CHECK(vkCreateImageView(device, &view, NULL, &t->view));
    view.subresourceRange.levelCount = 1;
    if (t->stored) CHECK(vkCreateImageView(device, &view, NULL, &t->storedView));
    VkSamplerAddressMode wrap = t->repeat ? VK_SAMPLER_ADDRESS_MODE_REPEAT : VK_SAMPLER_ADDRESS_MODE_CLAMP_TO_EDGE;
    VkFilter filter = t->nearest ? VK_FILTER_NEAREST : VK_FILTER_LINEAR;
    VkSamplerCreateInfo sampler = { VK_STRUCTURE_TYPE_SAMPLER_CREATE_INFO, .magFilter = filter, .minFilter = filter,
                                    .mipmapMode = t->nearest ? VK_SAMPLER_MIPMAP_MODE_NEAREST : VK_SAMPLER_MIPMAP_MODE_LINEAR,
                                    .addressModeU = wrap, .addressModeV = wrap, .addressModeW = wrap, .maxLod = (float)t->mips,
                                    .anisotropyEnable = t->aniso, .maxAnisotropy = 8.0f };
    CHECK(vkCreateSampler(device, &sampler, NULL, &t->sampler));
}

static VkSampler SamplerOf(const char *wrap, const char *filter, const char *compare)
{
    char key[64];
    snprintf(key, sizeof key, "%s %s %s", wrap, filter, compare);
    for (uint32_t i = 0; i < samplerCount; i++)
        if (!strcmp(samplerKeys[i], key)) return samplers[i];
    if (samplerCount == MOST_SAMPLERS) Refuse("too many samplers", key);
    VkSamplerAddressMode mode = !strcmp(wrap, "repeat") ? VK_SAMPLER_ADDRESS_MODE_REPEAT : VK_SAMPLER_ADDRESS_MODE_CLAMP_TO_EDGE;
    int nearest = !strcmp(filter, "nearest");
    VkSamplerCreateInfo info = { VK_STRUCTURE_TYPE_SAMPLER_CREATE_INFO, .magFilter = nearest ? VK_FILTER_NEAREST : VK_FILTER_LINEAR, .minFilter = nearest ? VK_FILTER_NEAREST : VK_FILTER_LINEAR,
                                 .mipmapMode = nearest ? VK_SAMPLER_MIPMAP_MODE_NEAREST : VK_SAMPLER_MIPMAP_MODE_LINEAR, .addressModeU = mode, .addressModeV = mode, .addressModeW = mode,
                                 .anisotropyEnable = !strcmp(compare, "slanted") && props.limits.maxSamplerAnisotropy >= 8.0f, .maxAnisotropy = 8.0f, .compareEnable = !strcmp(compare, "compare"), .compareOp = VK_COMPARE_OP_GREATER_OR_EQUAL, .maxLod = VK_LOD_CLAMP_NONE };
    CHECK(vkCreateSampler(device, &info, NULL, &samplers[samplerCount]));
    strcpy(samplerKeys[samplerCount], key);
    return samplers[samplerCount++];
}

static void MakeKept(const char *file, VkBufferUsageFlags usage, VkBuffer *buffer, VkDeviceMemory *memory)
{
    size_t size;
    void *data = ReadAll(file, &size);
    VkBuffer staging;
    VkDeviceMemory stagingMemory;
    MakeBuffer(size, VK_BUFFER_USAGE_TRANSFER_SRC_BIT, &staging, &stagingMemory);
    Fill(stagingMemory, data, size);
    free(data);
    MakeBufferIn(size, usage | VK_BUFFER_USAGE_TRANSFER_DST_BIT, 0, VK_MEMORY_PROPERTY_DEVICE_LOCAL_BIT, buffer, memory);
    if (size)
    {
        VkCommandBuffer cmd = BeginOnce();
        VkBufferCopy whole = { 0, 0, size };
        vkCmdCopyBuffer(cmd, staging, *buffer, 1, &whole);
        Everything(cmd);
        EndOnce(cmd);
    }
    vkDestroyBuffer(device, staging, NULL);
    vkFreeMemory(device, stagingMemory, NULL);
}

static uint16_t Halved(float v)
{
    uint32_t bits;
    memcpy(&bits, &v, 4);
    uint32_t sign = (bits >> 16) & 0x8000, power = (bits >> 23) & 255, rest = bits & 0x7fffff;
    if (power == 255) return (uint16_t)(sign | 0x7c00 | (rest ? 0x200 : 0));
    int p = (int)power - 112;
    if (p >= 31) return (uint16_t)(sign | 0x7bff);
    if (p <= 0)
    {
        if (p < -10) return (uint16_t)sign;
        rest |= 0x800000;
        uint32_t shift = (uint32_t)(14 - p), kept = rest >> shift, left = rest & ((1u << shift) - 1), middle = 1u << (shift - 1);
        return (uint16_t)(sign | (kept + (left > middle || (left == middle && (kept & 1)))));
    }
    uint32_t kept = ((uint32_t)p << 10) | (rest >> 13), left = rest & 0x1fff;
    kept += left > 0x1000 || (left == 0x1000 && (kept & 1));
    return (uint16_t)(sign | (kept >= 0x7c00 ? 0x7bff : kept));
}

static float Widened(uint16_t h)
{
    uint32_t power = (h >> 10) & 31, rest = h & 1023;
    float v = power == 31 ? (rest ? NAN : INFINITY) : power ? ldexpf(1.0f + rest / 1024.0f, (int)power - 15) : ldexpf((float)rest, -24);
    return h & 0x8000 ? -v : v;
}

static void Upload(VkCommandBuffer cmd, Image *t, const char *file, VkBuffer *staging, VkDeviceMemory *stagingMemory)
{
    size_t size;
    void *data = ReadAll(file, &size);
    size_t want = 0;
    for (uint32_t mip = 0; mip < t->mips; mip++)
        want += (size_t)Shrunk(t->width, mip) * Shrunk(t->height, mip) * (t->dims == 3 ? Shrunk(t->depth, mip) : 1) * t->layers * t->channels * 4;
    if (size != want) Refuse("a texture file is not the size its line says", file);
    if (t->half)
    {
        size_t numbers = size / 4;
        for (size_t i = 0; i < numbers; i++) ((uint16_t *)data)[i] = Halved(((float *)data)[i]);
        size = numbers * 2;
    }
    MakeBuffer(size, VK_BUFFER_USAGE_TRANSFER_SRC_BIT, staging, stagingMemory);
    Fill(*stagingMemory, data, size);
    free(data);
    VkDeviceSize offset = 0;
    for (uint32_t mip = 0; mip < t->mips; mip++)
    {
        uint32_t w = Shrunk(t->width, mip), h = Shrunk(t->height, mip), d = t->dims == 3 ? Shrunk(t->depth, mip) : 1;
        VkBufferImageCopy copy = { .bufferOffset = offset, .imageSubresource = { VK_IMAGE_ASPECT_COLOR_BIT, mip, 0, t->layers }, .imageExtent = { w, h, d } };
        vkCmdCopyBufferToImage(cmd, *staging, t->image, VK_IMAGE_LAYOUT_GENERAL, 1, &copy);
        offset += (VkDeviceSize)w * h * d * t->layers * t->channels * (t->half ? 2 : 4);
    }
}

static VkShaderModule Module(const char *name)
{
    size_t size;
    void *code = ReadAll(name, &size);
    VkShaderModuleCreateInfo info = { VK_STRUCTURE_TYPE_SHADER_MODULE_CREATE_INFO, .codeSize = size, .pCode = code };
    VkShaderModule module;
    CHECK(vkCreateShaderModule(device, &info, NULL, &module));
    free(code);
    return module;
}

static void LayoutKey(Pass *p, char *key, size_t room)
{
    int n = snprintf(key, room, "u%u", p->uboBinding);
    for (uint32_t i = 0; i < p->bindCount && n < (int)room; i++) n += snprintf(key + n, room - n, ",%u%c", p->binds[i].binding, p->binds[i].sampler ? 's' : p->binds[i].store ? 'w' : 'i');
}

static VkDescriptorType TypeOf(const Bind *b)
{
    return b->sampler ? VK_DESCRIPTOR_TYPE_SAMPLER : b->store ? VK_DESCRIPTOR_TYPE_STORAGE_IMAGE : VK_DESCRIPTOR_TYPE_SAMPLED_IMAGE;
}

static int PipelineFor(Pass *p)
{
    static Image none;
    Image *first = p->compute ? &none : &images[p->outputCount ? p->outputs[0] : p->depth];
    char key[1024];
    LayoutKey(p, key, sizeof key);
    for (uint32_t i = 0; i < pipelineCount; i++)
    {
        Pipeline *q = &pipelines[i];
        if (!strcmp(q->vert, p->vert) && !strcmp(q->frag, p->frag) && q->outputCount == p->outputCount && q->width == first->width && q->height == first->height
            && q->pushSize == p->pushSize && q->meshed == (p->mesh >= 0) && q->deep == (p->depth >= 0) && q->cull == p->cull && q->compute == p->compute && !strcmp(q->layoutKey, key))
            return (int)i;
    }
    if (pipelineCount == MOST_PIPELINES) Refuse("too many pipelines", p->frag);
    Pipeline *q = &pipelines[pipelineCount];
    strcpy(q->vert, p->vert);
    strcpy(q->frag, p->frag);
    strcpy(q->layoutKey, key);
    q->outputCount = p->outputCount;
    q->width = first->width;
    q->height = first->height;
    q->pushSize = (uint32_t)p->pushSize;
    q->meshed = p->mesh >= 0;
    q->deep = p->depth >= 0;
    q->cull = p->cull;
    q->compute = p->compute;
    VkShaderStageFlags stagesRead = p->compute ? VK_SHADER_STAGE_COMPUTE_BIT : VK_SHADER_STAGE_FRAGMENT_BIT | VK_SHADER_STAGE_VERTEX_BIT;

    VkDescriptorSetLayoutBinding bindings[MOST_BINDS + 1];
    uint32_t count = 0;
    bindings[count++] = (VkDescriptorSetLayoutBinding){ p->uboBinding, VK_DESCRIPTOR_TYPE_UNIFORM_BUFFER, 1, stagesRead, NULL };
    for (uint32_t i = 0; i < p->bindCount; i++)
        bindings[count++] = (VkDescriptorSetLayoutBinding){ p->binds[i].binding, TypeOf(&p->binds[i]), 1, stagesRead, NULL };
    VkDescriptorSetLayoutCreateInfo layoutInfo = { VK_STRUCTURE_TYPE_DESCRIPTOR_SET_LAYOUT_CREATE_INFO, .bindingCount = count, .pBindings = bindings };
    CHECK(vkCreateDescriptorSetLayout(device, &layoutInfo, NULL, &q->setLayout));
    VkPushConstantRange pushRange = { VK_SHADER_STAGE_VERTEX_BIT, 0, q->pushSize };
    VkPipelineLayoutCreateInfo pipelineLayoutInfo = { VK_STRUCTURE_TYPE_PIPELINE_LAYOUT_CREATE_INFO, .setLayoutCount = 1, .pSetLayouts = &q->setLayout,
                                                      .pushConstantRangeCount = q->pushSize ? 1 : 0, .pPushConstantRanges = &pushRange };
    CHECK(vkCreatePipelineLayout(device, &pipelineLayoutInfo, NULL, &q->layout));

    if (p->compute)
    {
        VkComputePipelineCreateInfo computeInfo = { VK_STRUCTURE_TYPE_COMPUTE_PIPELINE_CREATE_INFO, .layout = q->layout,
                                                    .stage = { VK_STRUCTURE_TYPE_PIPELINE_SHADER_STAGE_CREATE_INFO, .stage = VK_SHADER_STAGE_COMPUTE_BIT, .module = Module(p->frag), .pName = "main" } };
        CHECK(vkCreateComputePipelines(device, pipelineCache, 1, &computeInfo, NULL, &q->pipeline));
        return (int)pipelineCount++;
    }

    VkAttachmentDescription attachments[MOST_OUTPUTS + 1];
    VkAttachmentReference refs[MOST_OUTPUTS];
    VkPipelineColorBlendAttachmentState blends[MOST_OUTPUTS];
    for (uint32_t i = 0; i < p->outputCount; i++)
    {
        q->formats[i] = images[p->outputs[i]].format;
        attachments[i] = (VkAttachmentDescription){ 0, q->formats[i], VK_SAMPLE_COUNT_1_BIT, VK_ATTACHMENT_LOAD_OP_LOAD, VK_ATTACHMENT_STORE_OP_STORE,
                                                    VK_ATTACHMENT_LOAD_OP_DONT_CARE, VK_ATTACHMENT_STORE_OP_DONT_CARE, VK_IMAGE_LAYOUT_GENERAL, VK_IMAGE_LAYOUT_GENERAL };
        refs[i] = (VkAttachmentReference){ i, VK_IMAGE_LAYOUT_GENERAL };
        blends[i] = (VkPipelineColorBlendAttachmentState){ .colorWriteMask = 0xF };
    }
    uint32_t attached = p->outputCount;
    VkAttachmentReference deep = { attached, VK_IMAGE_LAYOUT_GENERAL };
    if (q->deep)
        attachments[attached++] = (VkAttachmentDescription){ 0, VK_FORMAT_D32_SFLOAT, VK_SAMPLE_COUNT_1_BIT, VK_ATTACHMENT_LOAD_OP_LOAD, VK_ATTACHMENT_STORE_OP_STORE,
                                                             VK_ATTACHMENT_LOAD_OP_DONT_CARE, VK_ATTACHMENT_STORE_OP_DONT_CARE, VK_IMAGE_LAYOUT_GENERAL, VK_IMAGE_LAYOUT_GENERAL };
    VkSubpassDescription subpass = { .pipelineBindPoint = VK_PIPELINE_BIND_POINT_GRAPHICS, .colorAttachmentCount = p->outputCount, .pColorAttachments = refs, .pDepthStencilAttachment = q->deep ? &deep : NULL };
    VkRenderPassCreateInfo passInfo = { VK_STRUCTURE_TYPE_RENDER_PASS_CREATE_INFO, .attachmentCount = attached, .pAttachments = attachments, .subpassCount = 1, .pSubpasses = &subpass };
    CHECK(vkCreateRenderPass(device, &passInfo, NULL, &q->renderPass));

    VkPipelineShaderStageCreateInfo stages[2] = {
        { VK_STRUCTURE_TYPE_PIPELINE_SHADER_STAGE_CREATE_INFO, .stage = VK_SHADER_STAGE_VERTEX_BIT, .module = Module(p->vert), .pName = "main" },
        { VK_STRUCTURE_TYPE_PIPELINE_SHADER_STAGE_CREATE_INFO, .stage = VK_SHADER_STAGE_FRAGMENT_BIT, .module = Module(p->frag), .pName = "main" } };
    VkVertexInputBindingDescription corner = { 0, VERTEX_FLOATS * 4, VK_VERTEX_INPUT_RATE_VERTEX };
    VkVertexInputAttributeDescription corners[3] = { { 0, 0, VK_FORMAT_R32G32B32_SFLOAT, 0 }, { 1, 0, VK_FORMAT_R32G32B32_SFLOAT, 12 }, { 2, 0, VK_FORMAT_R32G32_SFLOAT, 24 } };
    VkPipelineVertexInputStateCreateInfo vertexInput = { VK_STRUCTURE_TYPE_PIPELINE_VERTEX_INPUT_STATE_CREATE_INFO, .vertexBindingDescriptionCount = q->meshed ? 1 : 0, .pVertexBindingDescriptions = &corner,
                                                         .vertexAttributeDescriptionCount = q->meshed ? 3 : 0, .pVertexAttributeDescriptions = corners };
    VkPipelineDepthStencilStateCreateInfo depthTest = { VK_STRUCTURE_TYPE_PIPELINE_DEPTH_STENCIL_STATE_CREATE_INFO, .depthTestEnable = q->deep, .depthWriteEnable = q->deep, .depthCompareOp = VK_COMPARE_OP_GREATER_OR_EQUAL };
    VkPipelineInputAssemblyStateCreateInfo assembly = { VK_STRUCTURE_TYPE_PIPELINE_INPUT_ASSEMBLY_STATE_CREATE_INFO, .topology = VK_PRIMITIVE_TOPOLOGY_TRIANGLE_LIST };
    VkViewport viewport = { 0, 0, (float)q->width, (float)q->height, 0, 1 };
    VkRect2D scissor = { { 0, 0 }, { q->width, q->height } };
    VkPipelineViewportStateCreateInfo viewportState = { VK_STRUCTURE_TYPE_PIPELINE_VIEWPORT_STATE_CREATE_INFO, .viewportCount = 1, .pViewports = &viewport, .scissorCount = 1, .pScissors = &scissor };
    VkPipelineRasterizationStateCreateInfo raster = { VK_STRUCTURE_TYPE_PIPELINE_RASTERIZATION_STATE_CREATE_INFO, .polygonMode = VK_POLYGON_MODE_FILL, .cullMode = q->cull ? VK_CULL_MODE_BACK_BIT : VK_CULL_MODE_NONE, .frontFace = VK_FRONT_FACE_CLOCKWISE, .lineWidth = 1 };
    VkPipelineMultisampleStateCreateInfo multisample = { VK_STRUCTURE_TYPE_PIPELINE_MULTISAMPLE_STATE_CREATE_INFO, .rasterizationSamples = VK_SAMPLE_COUNT_1_BIT };
    VkPipelineColorBlendStateCreateInfo blend = { VK_STRUCTURE_TYPE_PIPELINE_COLOR_BLEND_STATE_CREATE_INFO, .attachmentCount = p->outputCount, .pAttachments = blends };
    VkGraphicsPipelineCreateInfo pipelineInfo = { VK_STRUCTURE_TYPE_GRAPHICS_PIPELINE_CREATE_INFO, .stageCount = 2, .pStages = stages, .pVertexInputState = &vertexInput,
                                                  .pInputAssemblyState = &assembly, .pViewportState = &viewportState, .pRasterizationState = &raster,
                                                  .pMultisampleState = &multisample, .pDepthStencilState = q->deep ? &depthTest : NULL, .pColorBlendState = &blend, .layout = q->layout, .renderPass = q->renderPass };
    CHECK(vkCreateGraphicsPipelines(device, pipelineCache, 1, &pipelineInfo, NULL, &q->pipeline));
    return (int)pipelineCount++;
}

static Bind *AddBind(Pass *p, uint32_t binding, const char *line)
{
    for (uint32_t i = 0; i < p->bindCount; i++)
        if (p->binds[i].binding == binding) return &p->binds[i];
    if (p->bindCount == MOST_BINDS) Refuse("too many binds", line);
    return &p->binds[p->bindCount++];
}

static Pass *AddPass(void)
{
    if (passCount == passRoom)
    {
        passRoom = passRoom ? passRoom * 2 : 1024;
        passes = realloc(passes, passRoom * sizeof *passes);
        if (!passes) Refuse("no memory for so many steps", "");
    }
    Pass *p = &passes[passCount++];
    memset(p, 0, sizeof *p);
    p->depth = p->mesh = p->mipsOf = -1;
    p->scope = scopeNow;
    p->part = partNow;
    p->range = rangeNow;
    return p;
}

static int PartNamed(const char *name)
{
    for (uint32_t i = 0; i < partCount; i++)
        if (!strcmp(parts[i], name)) return (int)i;
    if (partCount == MOST_PARTS) Refuse("too many parts", name);
    snprintf(parts[partCount], sizeof parts[0], "%s", name);
    return (int)partCount++;
}

static void ScopeNamed(const char *name)
{
    for (uint32_t i = 0; i < scopeCount; i++)
        if (!strcmp(scopes[i].name, name)) { scopeNow = (int)i; return; }
    if (scopeCount == MOST_SCOPES) Refuse("too many folders", name);
    snprintf(scopes[scopeCount].name, NAME, "%s", name);
    scopeNow = (int)scopeCount++;
}

static void ReadBlock(Pass *p, const char *said)
{
    if (sscanf(said, "@%u:%u", &p->blockAt, &p->blockSize) != 2) Refuse("a block is @where:size", said);
    if (p->blockSize > props.limits.maxUniformBufferRange) Refuse("the shader's numbers are more than this card reads at once", p->frag);
}

static void ReadManifest(void)
{
    size_t size;
    char *text = ReadAll("manifest.txt", &size);
    text = realloc(text, size + 1);
    text[size] = 0;
    Pass *p = NULL;
    char *lines;
    for (char *line = strtok_r(text, "\n", &lines); line; line = strtok_r(NULL, "\n", &lines))
    {
        char kind[32] = { 0 };
        if (sscanf(line, "%31s", kind) != 1) continue;
        char said[NAME], file[NAME], other[NAME];
        if (!strcmp(kind, "in"))
        {
            if (sscanf(line, "%*s %159s", said) != 1) Refuse("bad line", line);
            ScopeNamed(said);
            p = NULL;
            continue;
        }
        if (!strcmp(kind, "part"))
        {
            if (sscanf(line, "%*s %63s", said) != 1) Refuse("bad line", line);
            partNow = PartNamed(said);
            continue;
        }
        if (!strcmp(kind, "frame"))
        {
            rangeNow = (int)rangeCount++;
            continue;
        }
        if (!strcmp(kind, "again"))
        {
            if (sscanf(line, "%*s %u", &rounds) != 1 || !rounds) Refuse("bad line", line);
            continue;
        }
        if (!strcmp(kind, "clock"))
        {
            timed = 1;
            continue;
        }
        if (!strcmp(kind, "film"))
        {
            if (sscanf(line, "%*s %159s", said) != 1) Refuse("bad line", line);
            InScope(filmed, said);
            continue;
        }
        if (!strcmp(kind, "tex") || !strcmp(kind, "target"))
        {
            if (imageCount == MOST_IMAGES) Refuse("too many images", line);
            Image *t = &images[imageCount++];
            memset(t, 0, sizeof *t);
            char wrap[16] = "clamp", filter[16] = "linear";
            if (!strcmp(kind, "tex"))
            {
                if (sscanf(line, "%*s %159s %u %u %u %u %u %u %15s %15s %159s", said, &t->dims, &t->width, &t->height, &t->depth, &t->mips, &t->channels, wrap, filter, file) != 10)
                    Refuse("bad line", line);
                InScope(t->file, file);
                if (t->dims == 4)
                {
                    t->dims = 2;
                    t->layers = t->depth;
                    t->depth = 1;
                }
            }
            else
            {
                if (sscanf(line, "%*s %159s %u %u %u %15s %15s", said, &t->width, &t->height, &t->channels, wrap, filter) < 4) Refuse("bad line", line);
                t->dims = 2;
                t->depth = 1;
                t->mips = 1;
                t->target = 1;
            }
            t->repeat = !strcmp(wrap, "repeat");
            t->nearest = !strcmp(filter, "nearest");
            t->aniso = !strcmp(filter, "aniso") && props.limits.maxSamplerAnisotropy >= 8.0f;
            InScope(t->name, said);
            MakeImage(t);
        }
        else if (!strcmp(kind, "depth"))
        {
            if (imageCount == MOST_IMAGES) Refuse("too many images", line);
            Image *t = &images[imageCount++];
            memset(t, 0, sizeof *t);
            if (sscanf(line, "%*s %159s %u %u", said, &t->width, &t->height) != 3) Refuse("bad line", line);
            InScope(t->name, said);
            t->dims = 2;
            t->depth = t->mips = t->target = t->deep = t->nearest = 1;
            MakeImage(t);
        }
        else if (!strcmp(kind, "wipe"))
        {
            if (!p) Refuse("a wipe before any pass", line);
            if (p->wipeCount == MOST_OUTPUTS) Refuse("too many wipes", line);
            char name[NAME];
            Wipe *w = &p->wipes[p->wipeCount++];
            if (sscanf(line, "%*s %159s %f %f %f %f", name, &w->colour[0], &w->colour[1], &w->colour[2], &w->colour[3]) != 5) Refuse("bad line", line);
            w->image = Named(name);
        }
        else if (!strcmp(kind, "mesh"))
        {
            if (meshCount == MOST_MESHES) Refuse("too many meshes", line);
            Mesh *m = &meshes[meshCount++];
            if (sscanf(line, "%*s %159s %159s %159s", said, file, other) != 3) Refuse("bad line", line);
            InScope(m->name, said);
            m->moving = !strcmp(file, "moving");
            if (m->moving) continue;
            char path[NAME];
            InScope(path, file);
            MakeKept(path, VK_BUFFER_USAGE_VERTEX_BUFFER_BIT, &m->vertices, &m->vertexMemory);
            InScope(path, other);
            MakeKept(path, VK_BUFFER_USAGE_INDEX_BUFFER_BIT, &m->triangles, &m->triangleMemory);
        }
        else if (!strcmp(kind, "storage"))
        {
            if (imageCount == MOST_IMAGES) Refuse("too many images", line);
            Image *t = &images[imageCount++];
            memset(t, 0, sizeof *t);
            char wrap[16], filter[16], kept[16] = "whole";
            if (sscanf(line, "%*s %159s %u %u %u %u %u %15s %15s %15s", said, &t->width, &t->height, &t->layers, &t->mips, &t->channels, wrap, filter, kept) < 8) Refuse("bad line", line);
            t->half = !strcmp(kept, "half");
            if (t->half && t->channels != 2 && t->channels != 4) Refuse("only two or four channels are kept in half floats", line);
            t->dims = 2;
            t->depth = t->stored = 1;
            t->repeat = !strcmp(wrap, "repeat");
            t->nearest = !strcmp(filter, "nearest");
            InScope(t->name, said);
            MakeImage(t);
        }
        else if (!strcmp(kind, "mips") || !strcmp(kind, "compute"))
        {
            p = AddPass();
            char name[NAME];
            if (!strcmp(kind, "mips"))
            {
                if (sscanf(line, "%*s %159s", name) != 1) Refuse("bad line", line);
                p->mipsOf = Named(name);
            }
            else
            {
                p->compute = 1;
                strcpy(p->push, "-");
                if (sscanf(line, "%*s %159s %u %159s %u %u %u", said, &p->uboBinding, file, &p->groups[0], &p->groups[1], &p->groups[2]) != 6) Refuse("bad line", line);
                InScope(p->frag, said);
                ReadBlock(p, file);
            }
        }
        else if (!strcmp(kind, "store"))
        {
            char name[NAME];
            uint32_t binding;
            if (!p) Refuse("a line for a pass before any pass", line);
            if (sscanf(line, "%*s %u %159s", &binding, name) != 2) Refuse("bad line", line);
            *AddBind(p, binding, line) = (Bind){ binding, Named(name), 0, 1, VK_NULL_HANDLE };
        }
        else if (!strcmp(kind, "into") || !strcmp(kind, "draw") || !strcmp(kind, "image") || !strcmp(kind, "sampler"))
        {
            if (!p) Refuse("a line for a pass before any pass", line);
            char name[NAME], wrap[16], filter[16], compare[16] = "plain";
            uint32_t binding;
            if (!strcmp(kind, "into"))
            {
                if (sscanf(line, "%*s %159s", name) != 1) Refuse("bad line", line);
                p->depth = Named(name);
            }
            else if (!strcmp(kind, "draw"))
            {
                if (sscanf(line, "%*s %159s %u %u %u", name, &p->first, &p->count, &p->cull) != 4) Refuse("bad line", line);
                p->mesh = MeshNamed(name);
            }
            else if (!strcmp(kind, "image"))
            {
                if (sscanf(line, "%*s %u %159s", &binding, name) != 2) Refuse("bad line", line);
                *AddBind(p, binding, line) = (Bind){ binding, Named(name), 0, 0, VK_NULL_HANDLE };
            }
            else
            {
                if (sscanf(line, "%*s %u %15s %15s %15s", &binding, wrap, filter, compare) < 3) Refuse("bad line", line);
                *AddBind(p, binding, line) = (Bind){ binding, -1, 1, 0, SamplerOf(wrap, filter, compare) };
            }
        }
        else if (!strcmp(kind, "pass"))
        {
            p = AddPass();
            char outs[256], block[NAME];
            if (sscanf(line, "%*s %159s %159s %u %159s %159s %255s", said, file, &p->uboBinding, block, other, outs) != 6) Refuse("bad line", line);
            InScope(p->vert, said);
            InScope(p->frag, file);
            ReadBlock(p, block);
            if (strcmp(other, "-")) InScope(p->push, other);
            else strcpy(p->push, "-");
            char *rest;
            for (char *o = strcmp(outs, "-") ? strtok_r(outs, ",", &rest) : NULL; o; o = strtok_r(NULL, ",", &rest))
            {
                if (p->outputCount == MOST_OUTPUTS) Refuse("too many outputs", line);
                p->outputs[p->outputCount++] = Named(o);
            }
        }
        else if (!strcmp(kind, "bind"))
        {
            if (!p) Refuse("a bind before any pass", line);
            char name[NAME];
            uint32_t imageBinding, samplerBinding;
            if (sscanf(line, "%*s %u %u %159s", &imageBinding, &samplerBinding, name) != 3) Refuse("bad line", line);
            int at = Named(name);
            *AddBind(p, imageBinding, line) = (Bind){ imageBinding, at, 0, 0, VK_NULL_HANDLE };
            *AddBind(p, samplerBinding, line) = (Bind){ samplerBinding, at, 1, 0, images[at].sampler };
        }
        else if (!strcmp(kind, "save"))
        {
            if (saveCount == MOST_IMAGES) Refuse("too many saves", line);
            if (sscanf(line, "%*s %159s %159s", said, file) != 2) Refuse("bad line", line);
            InScope(saves[saveCount][0], said);
            InScope(saves[saveCount++][1], file);
        }
        else Refuse("unknown line", line);
    }
    free(text);
}

static int SameTargets(const Pass *a, const Pass *b)
{
    if ((timed && a->part != b->part) || a->range != b->range || a->scope != b->scope) return 0;
    if (a->compute || b->compute || a->mesh < 0 || b->mesh < 0 || b->wipeCount || a->depth != b->depth || a->outputCount != b->outputCount) return 0;
    for (uint32_t i = 0; i < a->outputCount; i++)
        if (a->outputs[i] != b->outputs[i]) return 0;
    return 1;
}

static void Halve(VkCommandBuffer cmd, const Image *t)
{
    for (uint32_t mip = 1; mip < t->mips; mip++)
    {
        VkImageBlit half = { .srcSubresource = { VK_IMAGE_ASPECT_COLOR_BIT, mip - 1, 0, t->layers }, .srcOffsets = { { 0, 0, 0 }, { (int)Shrunk(t->width, mip - 1), (int)Shrunk(t->height, mip - 1), 1 } },
                             .dstSubresource = { VK_IMAGE_ASPECT_COLOR_BIT, mip, 0, t->layers }, .dstOffsets = { { 0, 0, 0 }, { (int)Shrunk(t->width, mip), (int)Shrunk(t->height, mip), 1 } } };
        vkCmdBlitImage(cmd, t->image, VK_IMAGE_LAYOUT_GENERAL, t->image, VK_IMAGE_LAYOUT_GENERAL, 1, &half, VK_FILTER_LINEAR);
        Everything(cmd);
    }
}


static size_t SavedSize(const Image *t)
{
    return (size_t)t->width * t->height * t->channels * (t->half ? 2 : 4);
}

static int OpenVulkan(void)
{
    const char *given = getenv("BENCH_VULKAN");
    const char *usual[] = {
#ifdef _WIN32
        "vulkan-1.dll",
#elif defined(__APPLE__)
        "libvulkan.1.dylib", "/usr/local/lib/libvulkan.1.dylib", "/opt/homebrew/lib/libvulkan.1.dylib",
#else
        "libvulkan.so.1", "libvulkan.so",
#endif
    };
    PFN_vkGetInstanceProcAddr found = NULL;
    for (size_t i = 0; i < sizeof usual / sizeof *usual && !found; i++)
    {
        const char *name = given && *given ? given : usual[i];
#ifdef _WIN32
        HMODULE library = LoadLibraryA(name);
        if (library) found = (PFN_vkGetInstanceProcAddr)(void *)GetProcAddress(library, "vkGetInstanceProcAddr");
#else
        void *library = dlopen(name, RTLD_NOW | RTLD_LOCAL);
        if (library) found = (PFN_vkGetInstanceProcAddr)dlsym(library, "vkGetInstanceProcAddr");
#endif
    }
    if (!found) return 0;
#define FOUND_FIRST(call) call = (PFN_##call)found(NULL, #call);
    FIRST_CALLS(FOUND_FIRST)
    uint32_t count = 0;
    vkEnumerateInstanceExtensionProperties(NULL, &count, NULL);
    VkExtensionProperties *has = calloc(count + 1, sizeof *has);
    vkEnumerateInstanceExtensionProperties(NULL, &count, has);
    int portable = 0;
    for (uint32_t i = 0; i < count; i++) portable |= !strcmp(has[i].extensionName, "VK_KHR_portability_enumeration");
    free(has);
    const char *more[] = { "VK_KHR_portability_enumeration" };
    VkApplicationInfo app = { VK_STRUCTURE_TYPE_APPLICATION_INFO, .pApplicationName = "boat bench", .apiVersion = VK_API_VERSION_1_2 };
    VkInstanceCreateInfo info = { VK_STRUCTURE_TYPE_INSTANCE_CREATE_INFO, .flags = portable ? 1 : 0, .pApplicationInfo = &app, .enabledExtensionCount = (uint32_t)portable, .ppEnabledExtensionNames = more };
    VkInstance instance;
    VkResult made = vkCreateInstance(&info, NULL, &instance);
    if (made == VK_ERROR_INCOMPATIBLE_DRIVER) return 0;
    CHECK(made);
#define FOUND(call) call = (PFN_##call)found(instance, #call); if (!call) Refuse("this Vulkan has no", #call);
    CALLS(FOUND)
    VkPhysicalDevice all[16];
    count = 16;
    VkResult listed = vkEnumeratePhysicalDevices(instance, &count, all);
    if (listed != VK_SUCCESS && listed != VK_INCOMPLETE) count = 0;
    const VkPhysicalDeviceType likedOnACard[] = { VK_PHYSICAL_DEVICE_TYPE_DISCRETE_GPU, VK_PHYSICAL_DEVICE_TYPE_INTEGRATED_GPU, VK_PHYSICAL_DEVICE_TYPE_VIRTUAL_GPU };
    int asked = onCard;
    onCard = 0;
    for (int k = 0; asked && k < 3 && !onCard; k++)
        for (uint32_t i = 0; i < count && !onCard; i++)
        {
            vkGetPhysicalDeviceProperties(all[i], &props);
            if (props.deviceType != likedOnACard[k]) continue;
            physical = all[i];
            onCard = 1;
        }
    for (uint32_t i = 0; i < count && !physical; i++)
    {
        vkGetPhysicalDeviceProperties(all[i], &props);
        if (props.deviceType == VK_PHYSICAL_DEVICE_TYPE_CPU) physical = all[i];
    }
    if (asked && !onCard && physical) fprintf(stderr, "bench host: no graphics card here answers Vulkan, so this is drawn by the software driver\n");
    return physical != NULL;
}

static int Filters(VkFormat format)
{
    VkFormatProperties can;
    vkGetPhysicalDeviceFormatProperties(physical, format, &can);
    return (can.optimalTilingFeatures & VK_FORMAT_FEATURE_SAMPLED_IMAGE_FILTER_LINEAR_BIT) != 0;
}

static void OpenDevice(void)
{
    vkGetPhysicalDeviceProperties(physical, &props);
    vkGetPhysicalDeviceMemoryProperties(physical, &memories);
    fprintf(stderr, "bench host: drawing on %s\n", props.deviceName);
    VkQueueFamilyProperties families[16];
    uint32_t count = 16;
    vkGetPhysicalDeviceQueueFamilyProperties(physical, &count, families);
    const VkQueueFlags both = VK_QUEUE_GRAPHICS_BIT | VK_QUEUE_COMPUTE_BIT;
    while (family < count && (families[family].queueFlags & both) != both) family++;
    if (family == count) Refuse("no queue draws and computes on", props.deviceName);
    stampBits = families[family].timestampValidBits;

    static VkExtensionProperties has[512];
    count = 512;
    vkEnumerateDeviceExtensionProperties(physical, NULL, &count, has);
    const char *more[] = { "VK_KHR_portability_subset" };
    uint32_t portable = 0;
    for (uint32_t i = 0; i < count; i++) portable |= !strcmp(has[i].extensionName, more[0]);

    float priority = 1.0f;
    VkDeviceQueueCreateInfo queueInfo = { VK_STRUCTURE_TYPE_DEVICE_QUEUE_CREATE_INFO, .queueFamilyIndex = family, .queueCount = 1, .pQueuePriorities = &priority };
    VkPhysicalDeviceFeatures can, wanted = { 0 };
    vkGetPhysicalDeviceFeatures(physical, &can);
    wanted.samplerAnisotropy = can.samplerAnisotropy;
    wanted.shaderStorageImageWriteWithoutFormat = can.shaderStorageImageWriteWithoutFormat;
    wanted.shaderStorageImageReadWithoutFormat = can.shaderStorageImageReadWithoutFormat;
    if (!can.samplerAnisotropy) props.limits.maxSamplerAnisotropy = 1.0f;
    narrow = getenv("BENCH_HALF") || !Filters(VK_FORMAT_R32G32B32A32_SFLOAT) || !Filters(VK_FORMAT_R32G32_SFLOAT) || !Filters(VK_FORMAT_R32_SFLOAT);
    VkDeviceCreateInfo deviceInfo = { VK_STRUCTURE_TYPE_DEVICE_CREATE_INFO, .queueCreateInfoCount = 1, .pQueueCreateInfos = &queueInfo, .enabledExtensionCount = portable, .ppEnabledExtensionNames = more, .pEnabledFeatures = &wanted };
    CHECK(vkCreateDevice(physical, &deviceInfo, NULL, &device));
    vkGetDeviceQueue(device, family, 0, &queue);
    VkCommandPoolCreateInfo poolInfo = { VK_STRUCTURE_TYPE_COMMAND_POOL_CREATE_INFO, .flags = VK_COMMAND_POOL_CREATE_RESET_COMMAND_BUFFER_BIT, .queueFamilyIndex = family };
    CHECK(vkCreateCommandPool(device, &poolInfo, NULL, &pool));
}

static void Quoted(FILE *f, const char *text)
{
    fputc('"', f);
    for (; *text; text++)
        if (*text == '"' || *text == '\\') fprintf(f, "\\%c", *text);
        else if ((unsigned char)*text >= ' ') fputc(*text, f);
    fputc('"', f);
}

static void SayTheCard(void)
{
    char path[1100];
    snprintf(path, sizeof path, "%s/card.json", folder);
    FILE *f = fopen(path, "wb");
    if (!f) Refuse("cannot write", path);
    VkPhysicalDeviceDriverProperties driver = { VK_STRUCTURE_TYPE_PHYSICAL_DEVICE_DRIVER_PROPERTIES };
    VkPhysicalDeviceProperties2 both = { VK_STRUCTURE_TYPE_PHYSICAL_DEVICE_PROPERTIES_2, .pNext = &driver };
    if (props.apiVersion >= VK_API_VERSION_1_2) vkGetPhysicalDeviceProperties2(physical, &both);
    VkPhysicalDeviceFeatures can;
    vkGetPhysicalDeviceFeatures(physical, &can);
    uint32_t images1 = 0, samplers1 = 0, stores1 = 0, block = 0, across = 0, push = 0;
    for (uint32_t k = 0; k < passCount; k++)
    {
        uint32_t i1 = 0, s1 = 0, w1 = 0;
        for (uint32_t i = 0; i < passes[k].bindCount; i++)
        {
            i1 += !passes[k].binds[i].sampler && !passes[k].binds[i].store;
            s1 += passes[k].binds[i].sampler != 0;
            w1 += passes[k].binds[i].store != 0;
        }
        if (i1 > images1) images1 = i1;
        if (s1 > samplers1) samplers1 = s1;
        if (w1 > stores1) stores1 = w1;
        if (passes[k].blockSize > block) block = passes[k].blockSize;
        if (passes[k].pushSize > push) push = (uint32_t)passes[k].pushSize;
    }
    for (uint32_t i = 0; i < imageCount; i++)
    {
        if (images[i].width > across) across = images[i].width;
        if (images[i].height > across) across = images[i].height;
    }
    const VkPhysicalDeviceLimits *l = &props.limits;
    fprintf(f, "{\"name\":");
    Quoted(f, props.deviceName);
    fprintf(f, ",\"driver\":");
    Quoted(f, driver.driverName);
    fprintf(f, ",\"driverVersion\":");
    Quoted(f, driver.driverInfo);
    fprintf(f, ",\"vulkan\":\"%u.%u\",\"card\":%s,\"halves\":%s,\"stampBits\":%u,\"stampNanoseconds\":%g,\"needs\":[", VK_API_VERSION_MAJOR(props.apiVersion), VK_API_VERSION_MINOR(props.apiVersion), onCard ? "true" : "false", narrow ? "true" : "false", stampBits, l->timestampPeriod);
    const struct { const char *what; double need, has; } limits[] = {
        { "smooth reading of 32-bit pictures", 1, Filters(VK_FORMAT_R32G32B32A32_SFLOAT) && Filters(VK_FORMAT_R32G32_SFLOAT) && Filters(VK_FORMAT_R32_SFLOAT) },
        { "smooth reading of depth", 1, Filters(VK_FORMAT_D32_SFLOAT) },
        { "slanted reading of 8", 8, can.samplerAnisotropy ? l->maxSamplerAnisotropy : 1 },
        { "writing pictures of any kind", 1, can.shaderStorageImageWriteWithoutFormat },
        { "reading written pictures of any kind", 1, can.shaderStorageImageReadWithoutFormat },
        { "pictures in one pass", images1, l->maxPerStageDescriptorSampledImages },
        { "samplers in one pass", samplers1, l->maxPerStageDescriptorSamplers },
        { "written pictures in one pass", stores1, l->maxPerStageDescriptorStorageImages },
        { "bytes of numbers in one pass", block, l->maxUniformBufferRange },
        { "bytes pushed", push, l->maxPushConstantsSize },
        { "texels across a picture", across, l->maxImageDimension2D },
        { "bits of the clock", 32, stampBits },
    };
    for (size_t i = 0; i < sizeof limits / sizeof *limits; i++) fprintf(f, "%s{\"what\":\"%s\",\"need\":%g,\"has\":%.0f}", i ? "," : "", limits[i].what, limits[i].need, limits[i].has);
    fprintf(f, "]}\n");
    fclose(f);
}

static void OpenCache(void)
{
    const char *path = getenv("BENCH_PIPELINES");
    void *kept = NULL;
    size_t size = 0;
    FILE *f = onCard && path && *path ? fopen(path, "rb") : NULL;
    if (f)
    {
        fseek(f, 0, SEEK_END);
        size = (size_t)ftell(f);
        fseek(f, 0, SEEK_SET);
        kept = malloc(size + 1);
        size = fread(kept, 1, size, f);
        fclose(f);
    }
    VkPipelineCacheCreateInfo info = { VK_STRUCTURE_TYPE_PIPELINE_CACHE_CREATE_INFO, .initialDataSize = size, .pInitialData = kept };
    if (vkCreatePipelineCache(device, &info, NULL, &pipelineCache) != VK_SUCCESS) pipelineCache = VK_NULL_HANDLE;
    free(kept);
}

static void KeepCache(void)
{
    const char *path = getenv("BENCH_PIPELINES");
    size_t size = 0;
    if (!onCard || !path || !*path || !pipelineCache || vkGetPipelineCacheData(device, pipelineCache, &size, NULL) != VK_SUCCESS || !size) return;
    void *data = malloc(size);
    FILE *f = vkGetPipelineCacheData(device, pipelineCache, &size, data) == VK_SUCCESS ? fopen(path, "wb") : NULL;
    if (f)
    {
        fwrite(data, 1, size, f);
        fclose(f);
    }
    free(data);
}

static void FillImages(void)
{
    VkCommandBuffer cmd = BeginOnce();
    for (uint32_t i = 0; i < imageCount; i++) ToGeneral(cmd, &images[i]);
    static VkBuffer stagings[MOST_IMAGES];
    static VkDeviceMemory stagingMemories[MOST_IMAGES];
    uint32_t stagingCount = 0;
    for (uint32_t i = 0; i < imageCount; i++)
        if (images[i].file[0])
        {
            Upload(cmd, &images[i], images[i].file, &stagings[stagingCount], &stagingMemories[stagingCount]);
            stagingCount++;
        }
    for (uint32_t i = 0; i < imageCount; i++)
        if (images[i].target || images[i].stored)
        {
            const float zero[4] = { 0, 0, 0, 0 };
            Clear(cmd, &images[i], zero);
        }
    Everything(cmd);
    EndOnce(cmd);
    for (uint32_t i = 0; i < stagingCount; i++)
    {
        vkDestroyBuffer(device, stagings[i], NULL);
        vkFreeMemory(device, stagingMemories[i], NULL);
    }
}

static void MakeStepsReady(void)
{
    uint32_t kinds[4] = { 0 };
    for (uint32_t k = 0; k < passCount; k++)
    {
        kinds[0]++;
        for (uint32_t i = 0; i < passes[k].bindCount; i++) kinds[passes[k].binds[i].sampler ? 2 : passes[k].binds[i].store ? 3 : 1]++;
    }
    const VkDescriptorType types[4] = { VK_DESCRIPTOR_TYPE_UNIFORM_BUFFER, VK_DESCRIPTOR_TYPE_SAMPLED_IMAGE, VK_DESCRIPTOR_TYPE_SAMPLER, VK_DESCRIPTOR_TYPE_STORAGE_IMAGE };
    VkDescriptorPoolSize sizes[4];
    for (int i = 0; i < 4; i++) sizes[i] = (VkDescriptorPoolSize){ types[i], kinds[i] + 1 };
    VkDescriptorPoolCreateInfo descriptorPoolInfo = { VK_STRUCTURE_TYPE_DESCRIPTOR_POOL_CREATE_INFO, .maxSets = passCount + 1, .poolSizeCount = 4, .pPoolSizes = sizes };
    VkDescriptorPool descriptorPool;
    CHECK(vkCreateDescriptorPool(device, &descriptorPoolInfo, NULL, &descriptorPool));
    for (uint32_t i = 0; i < scopeCount; i++)
    {
        uint32_t used = 0;
        while (used < passCount && passes[used].scope != (int)i) used++;
        if (used == passCount) continue;
        char path[NAME];
        scopeNow = (int)i;
        InScope(path, "blocks.bin");
        size_t size;
        void *blocks = ReadAll(path, &size);
        MakeBufferIn(size, VK_BUFFER_USAGE_UNIFORM_BUFFER_BIT, Reached, VK_MEMORY_PROPERTY_DEVICE_LOCAL_BIT, &scopes[i].blocks, &scopes[i].memory);
        Fill(scopes[i].memory, blocks, size);
        free(blocks);
    }

    for (uint32_t k = 0; k < passCount; k++)
    {
        Pass *p = &passes[k];
        if (p->mipsOf >= 0) continue;
        p->pushData = strcmp(p->push, "-") ? ReadAll(p->push, &p->pushSize) : NULL;
        p->pipeline = PipelineFor(p);
        Pipeline *q = &pipelines[p->pipeline];
        VkDescriptorSetAllocateInfo setInfo = { VK_STRUCTURE_TYPE_DESCRIPTOR_SET_ALLOCATE_INFO, .descriptorPool = descriptorPool, .descriptorSetCount = 1, .pSetLayouts = &q->setLayout };
        CHECK(vkAllocateDescriptorSets(device, &setInfo, &p->set));
        VkDescriptorBufferInfo blockInfo = { scopes[p->scope].blocks, p->blockAt, p->blockSize ? p->blockSize : 16 };
        VkWriteDescriptorSet writes[MOST_BINDS + 1];
        VkDescriptorImageInfo infos[MOST_BINDS];
        uint32_t w = 0;
        writes[w++] = (VkWriteDescriptorSet){ VK_STRUCTURE_TYPE_WRITE_DESCRIPTOR_SET, .dstSet = p->set, .dstBinding = p->uboBinding, .descriptorCount = 1,
                                              .descriptorType = VK_DESCRIPTOR_TYPE_UNIFORM_BUFFER, .pBufferInfo = &blockInfo };
        for (uint32_t i = 0; i < p->bindCount; i++)
        {
            Bind *b = &p->binds[i];
            infos[i] = b->sampler ? (VkDescriptorImageInfo){ b->own, VK_NULL_HANDLE, VK_IMAGE_LAYOUT_UNDEFINED } : (VkDescriptorImageInfo){ VK_NULL_HANDLE, b->store ? images[b->image].storedView : images[b->image].view, VK_IMAGE_LAYOUT_GENERAL };
            writes[w++] = (VkWriteDescriptorSet){ VK_STRUCTURE_TYPE_WRITE_DESCRIPTOR_SET, .dstSet = p->set, .dstBinding = p->binds[i].binding, .descriptorCount = 1,
                                                  .descriptorType = TypeOf(&p->binds[i]), .pImageInfo = &infos[i] };
        }
        vkUpdateDescriptorSets(device, w, writes, 0, NULL);
        if (p->compute) continue;
        VkImageView views[MOST_OUTPUTS + 1];
        uint32_t attached = p->outputCount;
        for (uint32_t i = 0; i < p->outputCount; i++) views[i] = images[p->outputs[i]].view;
        if (p->depth >= 0) views[attached++] = images[p->depth].view;
        VkFramebufferCreateInfo fbInfo = { VK_STRUCTURE_TYPE_FRAMEBUFFER_CREATE_INFO, .renderPass = q->renderPass, .attachmentCount = attached, .pAttachments = views,
                                           .width = q->width, .height = q->height, .layers = 1 };
        if (k && SameTargets(&passes[k - 1], p) && passes[k - 1].framebuffer) p->framebuffer = passes[k - 1].framebuffer;
        else CHECK(vkCreateFramebuffer(device, &fbInfo, NULL, &p->framebuffer));
    }
}

static void Record(VkCommandBuffer cmd, uint32_t k)
{
    Pass *p = &passes[k];
    if (p->mipsOf >= 0)
    {
        Halve(cmd, &images[p->mipsOf]);
        return;
    }
    Pipeline *q = &pipelines[p->pipeline];
    if (p->compute)
    {
        vkCmdBindPipeline(cmd, VK_PIPELINE_BIND_POINT_COMPUTE, q->pipeline);
        vkCmdBindDescriptorSets(cmd, VK_PIPELINE_BIND_POINT_COMPUTE, q->layout, 0, 1, &p->set, 0, NULL);
        vkCmdDispatch(cmd, p->groups[0], p->groups[1], p->groups[2]);
        Everything(cmd);
        return;
    }
    for (uint32_t i = 0; i < p->wipeCount; i++) Clear(cmd, &images[p->wipes[i].image], p->wipes[i].colour);
    if (p->wipeCount) Everything(cmd);
    VkRenderPassBeginInfo begin = { VK_STRUCTURE_TYPE_RENDER_PASS_BEGIN_INFO, .renderPass = q->renderPass, .framebuffer = p->framebuffer,
                                    .renderArea = { { 0, 0 }, { q->width, q->height } } };
    if (!k || !SameTargets(&passes[k - 1], p)) vkCmdBeginRenderPass(cmd, &begin, VK_SUBPASS_CONTENTS_INLINE);
    vkCmdBindPipeline(cmd, VK_PIPELINE_BIND_POINT_GRAPHICS, q->pipeline);
    vkCmdBindDescriptorSets(cmd, VK_PIPELINE_BIND_POINT_GRAPHICS, q->layout, 0, 1, &p->set, 0, NULL);
    if (p->pushSize) vkCmdPushConstants(cmd, q->layout, VK_SHADER_STAGE_VERTEX_BIT, 0, (uint32_t)p->pushSize, p->pushData);
    VkDeviceSize start = 0;
    if (p->mesh >= 0 && meshes[p->mesh].moving)
    {
        if (flightNow && flightNow->peopleCount)
        {
            vkCmdBindVertexBuffers(cmd, 0, 1, &flightNow->people, &start);
            vkCmdDraw(cmd, flightNow->peopleCount, 1, 0, 0);
        }
    }
    else if (p->mesh >= 0)
    {
        vkCmdBindVertexBuffers(cmd, 0, 1, &meshes[p->mesh].vertices, &start);
        vkCmdBindIndexBuffer(cmd, meshes[p->mesh].triangles, 0, VK_INDEX_TYPE_UINT32);
        vkCmdDrawIndexed(cmd, p->count, 1, p->first, 0, 0);
    }
    else vkCmdDraw(cmd, 3, 1, 0, 0);
    if (k + 1 < passCount && SameTargets(p, &passes[k + 1])) return;
    vkCmdEndRenderPass(cmd);
    Everything(cmd);
}

static void PlayOnce(uint32_t from, uint32_t to)
{
    uint32_t most = onCard ? MOST_STEPS_A_SUBMIT_ON_A_CARD : MOST_STEPS_A_SUBMIT, steps = 0;
    VkCommandBuffer cmd = BeginOnce();
    for (uint32_t k = from; k < to; k++)
    {
        int joined = k > from && SameTargets(&passes[k - 1], &passes[k]);
        if (steps >= most && !joined)
        {
            EndOnce(cmd);
            cmd = BeginOnce();
            steps = 0;
        }
        Record(cmd, k);
        steps += onCard ? !joined : 1;
    }
    EndOnce(cmd);
}

static VkQueryPool MakeClock(void)
{
    VkQueryPoolCreateInfo info = { VK_STRUCTURE_TYPE_QUERY_POOL_CREATE_INFO, .queryType = VK_QUERY_TYPE_TIMESTAMP, .queryCount = MOST_STAMPS };
    VkQueryPool clock;
    CHECK(vkCreateQueryPool(device, &info, NULL, &clock));
    return clock;
}

static void ReadClock(VkQueryPool clock, uint32_t count, uint64_t *ticks)
{
    CHECK(vkGetQueryPoolResults(device, clock, 0, count, count * sizeof *ticks, ticks, sizeof *ticks, VK_QUERY_RESULT_64_BIT | VK_QUERY_RESULT_WAIT_BIT));
}

static double Between(uint64_t from, uint64_t to)
{
    uint64_t mask = stampBits >= 64 ? ~0ull : (1ull << stampBits) - 1;
    return (double)((to - from) & mask) * props.limits.timestampPeriod * 1e-6;
}

static void RangeOf(uint32_t range, uint32_t *from, uint32_t *to)
{
    *from = 0;
    while (*from < passCount && passes[*from].range != (int)range) (*from)++;
    *to = *from;
    while (*to < passCount && passes[*to].range == (int)range) (*to)++;
}

static void PlayTimed(void)
{
    char path[1100];
    snprintf(path, sizeof path, "%s/times.txt", folder);
    FILE *f = fopen(path, "wb");
    if (!f) Refuse("cannot write", path);
    if (!stampBits) fprintf(stderr, "bench host: this driver has no clock of its own, so only whole frames are timed\n");
    VkQueryPool clock = stampBits ? MakeClock() : VK_NULL_HANDLE;
    uint32_t (*ends)[2] = malloc((rangeCount + 1) * sizeof *ends);
    for (uint32_t r = 0; r < rangeCount; r++) RangeOf(r, &ends[r][0], &ends[r][1]);
    for (uint32_t round = 0; round < rounds; round++)
        for (uint32_t i = 0; i < rangeCount; i++)
        {
            uint32_t r = round % 2 ? rangeCount - 1 - i : i, from = ends[r][0], to = ends[r][1], count = 0;
            if (from == to) continue;
            int part[MOST_STAMPS];
            VkCommandBuffer cmd = BeginOnce();
            if (clock) vkCmdResetQueryPool(cmd, clock, 0, MOST_STAMPS);
            Everything(cmd);
            if (clock) vkCmdWriteTimestamp(cmd, VK_PIPELINE_STAGE_BOTTOM_OF_PIPE_BIT, clock, count++);
            for (uint32_t k = from; k < to; k++)
            {
                Record(cmd, k);
                if (!clock || (k + 1 < to && passes[k + 1].part == passes[k].part)) continue;
                if (count == MOST_STAMPS) Refuse("too many parts by turns in one frame", parts[passes[k].part]);
                part[count] = passes[k].part;
                vkCmdWriteTimestamp(cmd, VK_PIPELINE_STAGE_BOTTOM_OF_PIPE_BIT, clock, count++);
            }
            double since = Seconds();
            EndOnce(cmd);
            const char *scope = scopes[passes[from].scope].name;
            fprintf(f, "%u %u %s whole %.6f\n", round, r, *scope ? scope : "-", (Seconds() - since) * 1000);
            if (!clock) continue;
            uint64_t ticks[MOST_STAMPS];
            ReadClock(clock, count, ticks);
            for (uint32_t n = 1; n < count; n++) fprintf(f, "%u %u %s %s %.6f\n", round, r, *scope ? scope : "-", parts[part[n]], Between(ticks[n - 1], ticks[n]));
        }
    free(ends);
    fclose(f);
}

static int ReadPeople(Flight *f)
{
    uint32_t count;
    if (fread(&count, 1, 4, stdin) != 4) Refuse("the moving mesh ended before the film", filmed);
    if (count > f->peopleRoom)
    {
        if (f->people)
        {
            vkUnmapMemory(device, f->peopleMemory);
            vkDestroyBuffer(device, f->people, NULL);
            vkFreeMemory(device, f->peopleMemory, NULL);
        }
        f->peopleRoom = count + count / 4;
        VkDeviceSize size = (VkDeviceSize)f->peopleRoom * VERTEX_FLOATS * 4;
        MakeBufferIn(size, VK_BUFFER_USAGE_VERTEX_BUFFER_BIT, Reached, VK_MEMORY_PROPERTY_DEVICE_LOCAL_BIT, &f->people, &f->peopleMemory);
        CHECK(vkMapMemory(device, f->peopleMemory, 0, size, 0, &f->moved));
    }
    f->peopleCount = count;
    return fread(f->moved, VERTEX_FLOATS * 4, count, stdin) == count;
}

static void PlayFilm(void)
{
#ifdef _WIN32
    _setmode(_fileno(stdout), _O_BINARY);
    _setmode(_fileno(stdin), _O_BINARY);
#endif
    Image *shown = &images[ImageCalled(filmed)];
    size_t size = (size_t)shown->width * shown->height * 4;
    uint32_t from, to;
    RangeOf(0, &from, &to);
    if (from == to) Refuse("no frame to film", filmed);
    int moving = 0;
    for (uint32_t i = 0; i < meshCount; i++) moving |= meshes[i].moving;
    static Image seen;
    seen = (Image){ .dims = 2, .width = shown->width, .height = shown->height, .depth = 1, .mips = 1, .layers = 1, .channels = 4 };
    VkImageCreateInfo info = { VK_STRUCTURE_TYPE_IMAGE_CREATE_INFO, .imageType = VK_IMAGE_TYPE_2D, .format = VK_FORMAT_R8G8B8A8_SRGB, .extent = { seen.width, seen.height, 1 }, .mipLevels = 1, .arrayLayers = 1,
                               .samples = VK_SAMPLE_COUNT_1_BIT, .tiling = VK_IMAGE_TILING_OPTIMAL, .usage = VK_IMAGE_USAGE_TRANSFER_DST_BIT | VK_IMAGE_USAGE_TRANSFER_SRC_BIT };
    CHECK(vkCreateImage(device, &info, NULL, &seen.image));
    VkMemoryRequirements req;
    vkGetImageMemoryRequirements(device, seen.image, &req);
    VkMemoryAllocateInfo alloc = { VK_STRUCTURE_TYPE_MEMORY_ALLOCATE_INFO, .allocationSize = req.size, .memoryTypeIndex = MemoryType(req.memoryTypeBits, 0, VK_MEMORY_PROPERTY_DEVICE_LOCAL_BIT) };
    CHECK(vkAllocateMemory(device, &alloc, NULL, &seen.memory));
    CHECK(vkBindImageMemory(device, seen.image, seen.memory, 0));
    VkCommandBuffer first = BeginOnce();
    ToGeneral(first, &seen);
    EndOnce(first);

    static Flight flights[FLIGHTS];
    for (int i = 0; i < FLIGHTS; i++)
    {
        Flight *f = &flights[i];
        VkCommandBufferAllocateInfo cmdInfo = { VK_STRUCTURE_TYPE_COMMAND_BUFFER_ALLOCATE_INFO, .commandPool = pool, .level = VK_COMMAND_BUFFER_LEVEL_PRIMARY, .commandBufferCount = 1 };
        CHECK(vkAllocateCommandBuffers(device, &cmdInfo, &f->cmd));
        VkFenceCreateInfo fenceInfo = { VK_STRUCTURE_TYPE_FENCE_CREATE_INFO };
        CHECK(vkCreateFence(device, &fenceInfo, NULL, &f->fence));
        if (stampBits) f->clock = MakeClock();
        MakeBufferIn(size, VK_BUFFER_USAGE_TRANSFER_DST_BIT, Reached, VK_MEMORY_PROPERTY_HOST_CACHED_BIT, &f->read, &f->readMemory);
        CHECK(vkMapMemory(device, f->readMemory, 0, size, 0, &f->pixels));
    }
    double began = Seconds(), people = 0, waited = 0, telling = 0, piped = 0, drawing = 0, copying = 0;
    for (uint32_t n = 0; n < rounds + FLIGHTS; n++)
    {
        Flight *f = &flights[n % FLIGHTS];
        if (f->flying)
        {
            double since = Seconds();
            CHECK(vkWaitForFences(device, 1, &f->fence, VK_TRUE, UINT64_MAX));
            CHECK(vkResetFences(device, 1, &f->fence));
            if (f->clock)
            {
                uint64_t ticks[3];
                ReadClock(f->clock, 3, ticks);
                drawing += Between(ticks[0], ticks[1]) / 1000;
                copying += Between(ticks[1], ticks[2]) / 1000;
            }
            waited += Seconds() - since;
            since = Seconds();
            if (fwrite(f->pixels, 1, size, stdout) != size) Refuse("whoever takes the film has gone", filmed);
            piped += Seconds() - since;
            f->flying = 0;
        }
        if (n >= rounds) continue;
        double since = Seconds();
        if (moving && !ReadPeople(f)) Refuse("the moving mesh ended inside a frame", filmed);
        people += Seconds() - since;
        flightNow = f;
        since = Seconds();
        VkCommandBufferBeginInfo begin = { VK_STRUCTURE_TYPE_COMMAND_BUFFER_BEGIN_INFO, .flags = VK_COMMAND_BUFFER_USAGE_ONE_TIME_SUBMIT_BIT };
        CHECK(vkBeginCommandBuffer(f->cmd, &begin));
        if (f->clock) vkCmdResetQueryPool(f->cmd, f->clock, 0, 3);
        Everything(f->cmd);
        if (f->clock) vkCmdWriteTimestamp(f->cmd, VK_PIPELINE_STAGE_BOTTOM_OF_PIPE_BIT, f->clock, 0);
        for (uint32_t k = from; k < to; k++) Record(f->cmd, k);
        if (f->clock) vkCmdWriteTimestamp(f->cmd, VK_PIPELINE_STAGE_BOTTOM_OF_PIPE_BIT, f->clock, 1);
        VkImageSubresourceLayers colour = { VK_IMAGE_ASPECT_COLOR_BIT, 0, 0, 1 };
        VkImageBlit whole = { colour, { { 0, 0, 0 }, { (int)seen.width, (int)seen.height, 1 } }, colour, { { 0, 0, 0 }, { (int)seen.width, (int)seen.height, 1 } } };
        vkCmdBlitImage(f->cmd, shown->image, VK_IMAGE_LAYOUT_GENERAL, seen.image, VK_IMAGE_LAYOUT_GENERAL, 1, &whole, VK_FILTER_NEAREST);
        Everything(f->cmd);
        VkBufferImageCopy copy = { .imageSubresource = colour, .imageExtent = { seen.width, seen.height, 1 } };
        vkCmdCopyImageToBuffer(f->cmd, seen.image, VK_IMAGE_LAYOUT_GENERAL, f->read, 1, &copy);
        VkMemoryBarrier seenHere = { VK_STRUCTURE_TYPE_MEMORY_BARRIER, .srcAccessMask = VK_ACCESS_TRANSFER_WRITE_BIT, .dstAccessMask = VK_ACCESS_HOST_READ_BIT };
        vkCmdPipelineBarrier(f->cmd, VK_PIPELINE_STAGE_TRANSFER_BIT, VK_PIPELINE_STAGE_HOST_BIT, 0, 1, &seenHere, 0, NULL, 0, NULL);
        if (f->clock) vkCmdWriteTimestamp(f->cmd, VK_PIPELINE_STAGE_BOTTOM_OF_PIPE_BIT, f->clock, 2);
        CHECK(vkEndCommandBuffer(f->cmd));
        VkSubmitInfo submit = { VK_STRUCTURE_TYPE_SUBMIT_INFO, .commandBufferCount = 1, .pCommandBuffers = &f->cmd };
        telling += Seconds() - since;
        since = Seconds();
        CHECK(vkQueueSubmit(queue, 1, &submit, f->fence));
        waited += Seconds() - since;
        f->flying = 1;
    }
    fflush(stdout);
    char path[1100];
    snprintf(path, sizeof path, "%s/film.json", folder);
    FILE *said = fopen(path, "wb");
    if (!said) Refuse("cannot write", path);
    fprintf(said, "{\"frames\":%u,\"seconds\":%.4f,\"people\":%.4f,\"waited\":%.4f,\"telling\":%.4f,\"piped\":%.4f,\"drawing\":%.4f,\"copying\":%.4f}\n", rounds, Seconds() - began, people, waited, telling, piped, drawing, copying);
    fclose(said);
    flightNow = NULL;
}

static void SavePictures(void)
{
    static VkBuffer readbacks[MOST_IMAGES];
    static VkDeviceMemory readbackMemories[MOST_IMAGES];
    VkCommandBuffer cmd = BeginOnce();
    for (uint32_t s = 0; s < saveCount; s++)
    {
        Image *t = &images[ImageCalled(saves[s][0])];
        MakeBufferIn(SavedSize(t), VK_BUFFER_USAGE_TRANSFER_DST_BIT, Reached, VK_MEMORY_PROPERTY_HOST_CACHED_BIT, &readbacks[s], &readbackMemories[s]);
        VkBufferImageCopy copy = { .imageSubresource = { VK_IMAGE_ASPECT_COLOR_BIT, 0, 0, 1 }, .imageExtent = { t->width, t->height, 1 } };
        vkCmdCopyImageToBuffer(cmd, t->image, VK_IMAGE_LAYOUT_GENERAL, readbacks[s], 1, &copy);
    }
    EndOnce(cmd);
    for (uint32_t s = 0; s < saveCount; s++)
    {
        Image *t = &images[ImageCalled(saves[s][0])];
        size_t size = SavedSize(t);
        void *mapped, *wide = NULL;
        CHECK(vkMapMemory(device, readbackMemories[s], 0, size, 0, &mapped));
        if (t->narrowed)
        {
            size_t numbers = size / 2;
            wide = malloc(numbers * 4);
            for (size_t i = 0; i < numbers; i++) ((float *)wide)[i] = Widened(((uint16_t *)mapped)[i]);
            size = numbers * 4;
        }
        char path[1100];
        snprintf(path, sizeof path, "%s/%s", folder, saves[s][1]);
        FILE *f = fopen(path, "wb");
        if (!f || fwrite(wide ? wide : mapped, 1, size, f) != size) Refuse("cannot write", path);
        fclose(f);
        free(wide);
        vkUnmapMemory(device, readbackMemories[s]);
    }
}

int main(int argc, char **argv)
{
    if (argc != 2 && !(argc == 3 && !strcmp(argv[2], "card")))
    {
        fprintf(stderr, "usage: host <folder with manifest.txt> [card]\n");
        return 2;
    }
    folder = argv[1];
    onCard = argc == 3;
    if (!OpenVulkan())
    {
        fprintf(stderr, onCard || argc == 3 ? "bench host: neither a graphics card nor a software driver answers Vulkan here\n" : "bench host: no software driver answers Vulkan here; with --card the machine's own card draws\n");
        return 3;
    }
    OpenDevice();
    OpenCache();
    ScopeNamed("");
    PartNamed("all");
    ReadManifest();
    FillImages();
    MakeStepsReady();
    KeepCache();
    SayTheCard();
    uint32_t setUp = 0;
    while (setUp < passCount && passes[setUp].range < 0) setUp++;
    if (setUp) PlayOnce(0, setUp);
    if (filmed[0]) PlayFilm();
    else if (timed) PlayTimed();
    else if (setUp < passCount) PlayOnce(setUp, passCount);
    if (saveCount) SavePictures();
    fprintf(stderr, "bench host: %u passes, %u pipelines\n", passCount, pipelineCount);
    vkDeviceWaitIdle(device);
    return 0;
}

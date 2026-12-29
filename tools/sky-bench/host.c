// The sky bench's, the kit bench's and the sea bench's host: runs a list of steps on any Vulkan driver (Mesa's lavapipe here), each a pass (a SPIR-V vertex and fragment shader with its globals, push constants and textures, drawing a full-screen triangle, or a run of a mesh's triangles (its corners laid out as its line says, once or an instance a place in a list the shader reads) tested against a depth target, into render targets), a compute shader's dispatch writing storage pictures, or a picture's mips made by halving, later steps reading what earlier ones made; the manifest names textures read from raw float files, the meshes, the targets, the storage pictures, the steps in order and the pictures saved as raw floats.
#include <vulkan/vulkan.h>
#include <stdio.h>
#include <stdlib.h>
#include <string.h>

#define MOST_IMAGES 2000
#define MOST_PASSES 65536
#define MOST_STEPS_A_SUBMIT 64
#define MOST_BINDS 48
#define MOST_OUTPUTS 4
#define MOST_PIPELINES 64
#define MOST_MESHES 2048
#define MOST_ATTRIBUTES 8
#define MOST_BUFFERS 8192
#define MOST_SAMPLERS 16

typedef struct
{
    char name[64], file[256];
    uint32_t dims, width, height, depth, mips, channels, repeat, nearest, aniso, target, deep, layers, stored, half;
    VkFormat format;
    VkImage image;
    VkDeviceMemory memory;
    VkImageView view, storedView;
    VkSampler sampler;
} Image;

typedef struct
{
    char name[64];
    VkBuffer vertices, triangles;
    VkDeviceMemory vertexMemory, triangleMemory;
    uint32_t stride, attributes, sizes[MOST_ATTRIBUTES];
} Mesh;

typedef struct
{
    char name[64];
    VkBuffer buffer;
    VkDeviceMemory memory;
    size_t size;
} Places;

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
    int places;
} Bind;

typedef struct
{
    char vert[128], frag[128], ubo[128], push[128];
    uint32_t uboBinding;
    int outputs[MOST_OUTPUTS];
    uint32_t outputCount;
    Bind binds[MOST_BINDS];
    uint32_t bindCount;
    VkBuffer uboBuffer;
    VkDeviceMemory uboMemory;
    size_t uboSize, pushSize;
    void *pushData;
    VkDescriptorSet set;
    VkDescriptorSetLayout setLayout;
    int pipeline, depth, mesh, mix;
    uint32_t masks[MOST_OUTPUTS];
    int compute, mipsOf;
    uint32_t groups[3];
    uint32_t first, count, cull, laidOver, instances, wipeCount;
    Wipe wipes[MOST_OUTPUTS];
    VkFramebuffer framebuffer;
} Pass;

typedef struct
{
    char vert[128], frag[128];
    uint32_t outputCount, width, height, pushSize, cull, laidOver;
    int meshed, deep, compute, laid, mix;
    uint32_t masks[MOST_OUTPUTS];
    VkFormat formats[MOST_OUTPUTS];
    VkDescriptorSetLayout setLayout;
    VkPipelineLayout layout;
    VkRenderPass renderPass;
    VkPipeline pipeline;
    char layoutKey[1024];
} Pipeline;

static VkDevice device;
static VkPhysicalDevice physical;
static VkQueue queue;
static VkCommandPool pool;
static const char *folder;
static Image images[MOST_IMAGES];
static uint32_t imageCount;
static Mesh meshes[MOST_MESHES];
static uint32_t meshCount;
static Places places[MOST_BUFFERS];
static uint32_t placesCount;
static VkSampler samplers[MOST_SAMPLERS];
static char samplerKeys[MOST_SAMPLERS][64];
static uint32_t samplerCount;
static Pass passes[MOST_PASSES];
static uint32_t passCount;
static Pipeline pipelines[MOST_PIPELINES];
static uint32_t pipelineCount;
static char saves[MOST_IMAGES][2][128];
static uint32_t saveCount;

static void Fail(const char *what, VkResult r)
{
    fprintf(stderr, "sky-bench host: %s failed (%d)\n", what, (int)r);
    exit(1);
}

#define CHECK(call) do { VkResult r_ = (call); if (r_ != VK_SUCCESS) Fail(#call, r_); } while (0)

static void Refuse(const char *what, const char *line)
{
    fprintf(stderr, "sky-bench host: %s: %s\n", what, line);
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

static int Named(const char *name)
{
    for (uint32_t i = 0; i < imageCount; i++)
        if (!strcmp(images[i].name, name)) return (int)i;
    Refuse("no texture or target named", name);
    return -1;
}

static int MeshNamed(const char *name)
{
    for (uint32_t i = 0; i < meshCount; i++)
        if (!strcmp(meshes[i].name, name)) return (int)i;
    Refuse("no mesh named", name);
    return -1;
}

static int PlacesNamed(const char *name)
{
    for (uint32_t i = 0; i < placesCount; i++)
        if (!strcmp(places[i].name, name)) return (int)i;
    Refuse("no places named", name);
    return -1;
}

static int LaidAs(int mesh)
{
    if (mesh < 0) return -1;
    for (int i = 0; i < mesh; i++)
        if (meshes[i].stride == meshes[mesh].stride && meshes[i].attributes == meshes[mesh].attributes && !memcmp(meshes[i].sizes, meshes[mesh].sizes, sizeof meshes[i].sizes)) return i;
    return mesh;
}

static VkFormat FormatOf(uint32_t channels)
{
    return channels == 4 ? VK_FORMAT_R32G32B32A32_SFLOAT : channels == 2 ? VK_FORMAT_R32G32_SFLOAT : VK_FORMAT_R32_SFLOAT;
}

static uint32_t MemoryType(uint32_t bits, VkMemoryPropertyFlags want)
{
    VkPhysicalDeviceMemoryProperties props;
    vkGetPhysicalDeviceMemoryProperties(physical, &props);
    for (uint32_t i = 0; i < props.memoryTypeCount; i++)
        if ((bits & (1u << i)) && (props.memoryTypes[i].propertyFlags & want) == want) return i;
    Refuse("no memory type", "");
    return 0;
}

static void MakeBuffer(VkDeviceSize size, VkBufferUsageFlags usage, VkBuffer *buffer, VkDeviceMemory *memory)
{
    VkBufferCreateInfo info = { VK_STRUCTURE_TYPE_BUFFER_CREATE_INFO, .size = size ? size : 16, .usage = usage };
    CHECK(vkCreateBuffer(device, &info, NULL, buffer));
    VkMemoryRequirements req;
    vkGetBufferMemoryRequirements(device, *buffer, &req);
    VkMemoryAllocateInfo alloc = { VK_STRUCTURE_TYPE_MEMORY_ALLOCATE_INFO, .allocationSize = req.size,
                                   .memoryTypeIndex = MemoryType(req.memoryTypeBits, VK_MEMORY_PROPERTY_HOST_VISIBLE_BIT | VK_MEMORY_PROPERTY_HOST_COHERENT_BIT) };
    CHECK(vkAllocateMemory(device, &alloc, NULL, memory));
    CHECK(vkBindBufferMemory(device, *buffer, *memory, 0));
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
    t->format = t->deep ? VK_FORMAT_D32_SFLOAT : t->half ? (t->channels == 4 ? VK_FORMAT_R16G16B16A16_SFLOAT : VK_FORMAT_R16G16_SFLOAT) : FormatOf(t->channels);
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
    VkMemoryAllocateInfo alloc = { VK_STRUCTURE_TYPE_MEMORY_ALLOCATE_INFO, .allocationSize = req.size, .memoryTypeIndex = MemoryType(req.memoryTypeBits, VK_MEMORY_PROPERTY_DEVICE_LOCAL_BIT) };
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
                                 .anisotropyEnable = !strcmp(compare, "slanted"), .maxAnisotropy = 8.0f, .compareEnable = !strcmp(compare, "compare"), .compareOp = VK_COMPARE_OP_GREATER_OR_EQUAL, .maxLod = VK_LOD_CLAMP_NONE };
    CHECK(vkCreateSampler(device, &info, NULL, &samplers[samplerCount]));
    strcpy(samplerKeys[samplerCount], key);
    return samplers[samplerCount++];
}

static void Load(Mesh *m, const char *vertexFile, const char *triangleFile)
{
    size_t size;
    void *data = ReadAll(vertexFile, &size);
    MakeBuffer(size, VK_BUFFER_USAGE_VERTEX_BUFFER_BIT, &m->vertices, &m->vertexMemory);
    Fill(m->vertexMemory, data, size);
    free(data);
    data = ReadAll(triangleFile, &size);
    MakeBuffer(size, VK_BUFFER_USAGE_INDEX_BUFFER_BIT, &m->triangles, &m->triangleMemory);
    Fill(m->triangleMemory, data, size);
    free(data);
}

static void Upload(VkCommandBuffer cmd, Image *t, const char *file, VkBuffer *staging, VkDeviceMemory *stagingMemory)
{
    size_t size;
    void *data = ReadAll(file, &size);
    size_t want = 0;
    for (uint32_t mip = 0; mip < t->mips; mip++)
        want += (size_t)Shrunk(t->width, mip) * Shrunk(t->height, mip) * (t->dims == 3 ? Shrunk(t->depth, mip) : 1) * t->layers * t->channels * 4;
    if (size != want) Refuse("a texture file is not the size its line says", file);
    MakeBuffer(size, VK_BUFFER_USAGE_TRANSFER_SRC_BIT, staging, stagingMemory);
    Fill(*stagingMemory, data, size);
    free(data);
    VkDeviceSize offset = 0;
    for (uint32_t mip = 0; mip < t->mips; mip++)
    {
        uint32_t w = Shrunk(t->width, mip), h = Shrunk(t->height, mip), d = t->dims == 3 ? Shrunk(t->depth, mip) : 1;
        VkBufferImageCopy copy = { .bufferOffset = offset, .imageSubresource = { VK_IMAGE_ASPECT_COLOR_BIT, mip, 0, t->layers }, .imageExtent = { w, h, d } };
        vkCmdCopyBufferToImage(cmd, *staging, t->image, VK_IMAGE_LAYOUT_GENERAL, 1, &copy);
        offset += (VkDeviceSize)w * h * d * t->layers * t->channels * 4;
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
    for (uint32_t i = 0; i < p->bindCount && n < (int)room; i++) n += snprintf(key + n, room - n, ",%u%c", p->binds[i].binding, p->binds[i].sampler ? 's' : p->binds[i].store ? 'w' : p->binds[i].places ? 'b' : 'i');
}

static VkDescriptorType TypeOf(const Bind *b)
{
    return b->places ? VK_DESCRIPTOR_TYPE_STORAGE_BUFFER : b->sampler ? VK_DESCRIPTOR_TYPE_SAMPLER : b->store ? VK_DESCRIPTOR_TYPE_STORAGE_IMAGE : VK_DESCRIPTOR_TYPE_SAMPLED_IMAGE;
}

static int AskedBefore(const Pass *p, uint32_t which)
{
    for (uint32_t i = 0; i < which; i++)
        if (p->binds[i].binding == p->binds[which].binding) return 1;
    return 0;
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
            && q->pushSize == p->pushSize && q->meshed == (p->mesh >= 0) && q->deep == (p->depth >= 0) && q->cull == p->cull && q->laid == LaidAs(p->mesh) && q->compute == p->compute && q->mix == p->mix && q->laidOver == p->laidOver && !memcmp(q->masks, p->masks, sizeof q->masks) && !strcmp(q->layoutKey, key))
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
    q->laidOver = p->laidOver;
    q->laid = LaidAs(p->mesh);
    q->compute = p->compute;
    q->mix = p->mix;
    memcpy(q->masks, p->masks, sizeof q->masks);
    VkShaderStageFlags stagesRead = p->compute ? VK_SHADER_STAGE_COMPUTE_BIT : VK_SHADER_STAGE_FRAGMENT_BIT | VK_SHADER_STAGE_VERTEX_BIT;

    VkDescriptorSetLayoutBinding bindings[MOST_BINDS + 1];
    uint32_t count = 0;
    bindings[count++] = (VkDescriptorSetLayoutBinding){ p->uboBinding, VK_DESCRIPTOR_TYPE_UNIFORM_BUFFER, 1, stagesRead, NULL };
    for (uint32_t i = 0; i < p->bindCount; i++)
        if (!AskedBefore(p, i)) bindings[count++] = (VkDescriptorSetLayoutBinding){ p->binds[i].binding, TypeOf(&p->binds[i]), 1, stagesRead, NULL };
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
        CHECK(vkCreateComputePipelines(device, VK_NULL_HANDLE, 1, &computeInfo, NULL, &q->pipeline));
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
        blends[i] = (VkPipelineColorBlendAttachmentState){ .colorWriteMask = p->masks[i] };
        if (q->mix)
            blends[i] = (VkPipelineColorBlendAttachmentState){ VK_TRUE, VK_BLEND_FACTOR_SRC_ALPHA, VK_BLEND_FACTOR_ONE_MINUS_SRC_ALPHA, VK_BLEND_OP_ADD,
                                                               VK_BLEND_FACTOR_ZERO, VK_BLEND_FACTOR_ONE, VK_BLEND_OP_ADD, 0xF };
        if (q->laidOver)
            blends[i] = (VkPipelineColorBlendAttachmentState){ .blendEnable = VK_TRUE, .srcColorBlendFactor = VK_BLEND_FACTOR_ONE, .dstColorBlendFactor = VK_BLEND_FACTOR_SRC_ALPHA, .colorBlendOp = VK_BLEND_OP_ADD,
                                                           .srcAlphaBlendFactor = VK_BLEND_FACTOR_ZERO, .dstAlphaBlendFactor = VK_BLEND_FACTOR_ONE, .alphaBlendOp = VK_BLEND_OP_ADD, .colorWriteMask = 0xF };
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
    VkVertexInputBindingDescription corner = { 0, q->meshed ? meshes[p->mesh].stride : 0, VK_VERTEX_INPUT_RATE_VERTEX };
    VkVertexInputAttributeDescription corners[MOST_ATTRIBUTES];
    uint32_t laid = q->meshed ? meshes[p->mesh].attributes : 0;
    const VkFormat formats[5] = { VK_FORMAT_UNDEFINED, VK_FORMAT_R32_SFLOAT, VK_FORMAT_R32G32_SFLOAT, VK_FORMAT_R32G32B32_SFLOAT, VK_FORMAT_R32G32B32A32_SFLOAT };
    for (uint32_t i = 0, at = 0; i < laid; at += meshes[p->mesh].sizes[i++] * 4)
        corners[i] = (VkVertexInputAttributeDescription){ i, 0, formats[meshes[p->mesh].sizes[i]], at };
    VkPipelineVertexInputStateCreateInfo vertexInput = { VK_STRUCTURE_TYPE_PIPELINE_VERTEX_INPUT_STATE_CREATE_INFO, .vertexBindingDescriptionCount = q->meshed ? 1 : 0, .pVertexBindingDescriptions = &corner,
                                                         .vertexAttributeDescriptionCount = laid, .pVertexAttributeDescriptions = corners };
    VkPipelineDepthStencilStateCreateInfo depthTest = { VK_STRUCTURE_TYPE_PIPELINE_DEPTH_STENCIL_STATE_CREATE_INFO, .depthTestEnable = q->deep, .depthWriteEnable = q->deep && !q->mix && !q->laidOver, .depthCompareOp = VK_COMPARE_OP_GREATER_OR_EQUAL };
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
    CHECK(vkCreateGraphicsPipelines(device, VK_NULL_HANDLE, 1, &pipelineInfo, NULL, &q->pipeline));
    return (int)pipelineCount++;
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
        if (!strcmp(kind, "tex") || !strcmp(kind, "target"))
        {
            if (imageCount == MOST_IMAGES) Refuse("too many images", line);
            Image *t = &images[imageCount++];
            memset(t, 0, sizeof *t);
            char wrap[16] = "clamp", filter[16] = "linear", kept[16] = "whole";
            if (!strcmp(kind, "tex"))
            {
                if (sscanf(line, "%*s %63s %u %u %u %u %u %u %15s %15s %255s", t->name, &t->dims, &t->width, &t->height, &t->depth, &t->mips, &t->channels, wrap, filter, t->file) != 10)
                    Refuse("bad line", line);
                if (t->dims == 4)
                {
                    t->dims = 2;
                    t->layers = t->depth;
                    t->depth = 1;
                }
            }
            else
            {
                if (sscanf(line, "%*s %63s %u %u %u %15s %15s %15s", t->name, &t->width, &t->height, &t->channels, wrap, filter, kept) < 4) Refuse("bad line", line);
                t->half = !strcmp(kept, "half");
                if (t->half && t->channels != 2 && t->channels != 4) Refuse("only two or four channels are kept in half floats", line);
                t->dims = 2;
                t->depth = 1;
                t->mips = 1;
                t->target = 1;
            }
            t->repeat = !strcmp(wrap, "repeat");
            t->nearest = !strcmp(filter, "nearest");
            t->aniso = !strcmp(filter, "aniso");
            MakeImage(t);
        }
        else if (!strcmp(kind, "depth"))
        {
            if (imageCount == MOST_IMAGES) Refuse("too many images", line);
            Image *t = &images[imageCount++];
            memset(t, 0, sizeof *t);
            if (sscanf(line, "%*s %63s %u %u", t->name, &t->width, &t->height) != 3) Refuse("bad line", line);
            t->dims = 2;
            t->depth = t->mips = t->target = t->deep = t->nearest = 1;
            MakeImage(t);
        }
        else if (!strcmp(kind, "wipe"))
        {
            if (!p) Refuse("a wipe before any pass", line);
            if (p->wipeCount == MOST_OUTPUTS) Refuse("too many wipes", line);
            char name[64];
            Wipe *w = &p->wipes[p->wipeCount++];
            if (sscanf(line, "%*s %63s %f %f %f %f", name, &w->colour[0], &w->colour[1], &w->colour[2], &w->colour[3]) != 5) Refuse("bad line", line);
            w->image = Named(name);
        }
        else if (!strcmp(kind, "mesh"))
        {
            if (meshCount == MOST_MESHES) Refuse("too many meshes", line);
            Mesh *m = &meshes[meshCount++];
            char vertexFile[256], triangleFile[256], sizes[64] = "3,3,2";
            if (sscanf(line, "%*s %63s %255s %255s %63s", m->name, vertexFile, triangleFile, sizes) < 3) Refuse("bad line", line);
            char *rest;
            for (char *o = strtok_r(sizes, ",", &rest); o; o = strtok_r(NULL, ",", &rest))
            {
                int size = atoi(o);
                if (size < 1 || size > 4 || m->attributes == MOST_ATTRIBUTES) Refuse("a mesh's attributes are at most eight, of one to four floats", line);
                m->sizes[m->attributes++] = (uint32_t)size;
                m->stride += (uint32_t)size * 4;
            }
            Load(m, vertexFile, triangleFile);
        }
        else if (!strcmp(kind, "places"))
        {
            if (placesCount == MOST_BUFFERS) Refuse("too many lists of places", line);
            Places *l = &places[placesCount++];
            char file[256];
            if (sscanf(line, "%*s %63s %255s", l->name, file) != 2) Refuse("bad line", line);
            void *data = ReadAll(file, &l->size);
            MakeBuffer(l->size, VK_BUFFER_USAGE_STORAGE_BUFFER_BIT, &l->buffer, &l->memory);
            Fill(l->memory, data, l->size);
            free(data);
        }
        else if (!strcmp(kind, "buffer"))
        {
            char name[64];
            uint32_t binding;
            if (!p) Refuse("a line for a pass before any pass", line);
            if (p->bindCount + 1 > MOST_BINDS) Refuse("too many binds", line);
            if (sscanf(line, "%*s %u %63s", &binding, name) != 2) Refuse("bad line", line);
            p->binds[p->bindCount++] = (Bind){ .binding = binding, .image = -1, .places = 1 + PlacesNamed(name) };
        }
        else if (!strcmp(kind, "storage"))
        {
            if (imageCount == MOST_IMAGES) Refuse("too many images", line);
            Image *t = &images[imageCount++];
            memset(t, 0, sizeof *t);
            char wrap[16], filter[16], kept[16] = "whole";
            if (sscanf(line, "%*s %63s %u %u %u %u %u %15s %15s %15s", t->name, &t->width, &t->height, &t->layers, &t->mips, &t->channels, wrap, filter, kept) < 8) Refuse("bad line", line);
            t->half = !strcmp(kept, "half");
            if (t->half && t->channels != 2 && t->channels != 4) Refuse("only two or four channels are kept in half floats", line);
            t->dims = 2;
            t->depth = t->stored = 1;
            t->repeat = !strcmp(wrap, "repeat");
            t->nearest = !strcmp(filter, "nearest");
            MakeImage(t);
        }
        else if (!strcmp(kind, "mips") || !strcmp(kind, "compute"))
        {
            if (passCount == MOST_PASSES) Refuse("too many passes", line);
            p = &passes[passCount++];
            memset(p, 0, sizeof *p);
            p->depth = p->mesh = p->mipsOf = -1;
            char name[64];
            if (!strcmp(kind, "mips"))
            {
                if (sscanf(line, "%*s %63s", name) != 1) Refuse("bad line", line);
                p->mipsOf = Named(name);
            }
            else
            {
                p->compute = 1;
                strcpy(p->push, "-");
                if (sscanf(line, "%*s %127s %u %127s %u %u %u", p->frag, &p->uboBinding, p->ubo, &p->groups[0], &p->groups[1], &p->groups[2]) != 6) Refuse("bad line", line);
            }
        }
        else if (!strcmp(kind, "store"))
        {
            char name[64];
            uint32_t binding;
            if (!p) Refuse("a line for a pass before any pass", line);
            if (p->bindCount + 1 > MOST_BINDS) Refuse("too many binds", line);
            if (sscanf(line, "%*s %u %63s", &binding, name) != 2) Refuse("bad line", line);
            p->binds[p->bindCount++] = (Bind){ binding, Named(name), 0, 1, VK_NULL_HANDLE };
        }
        else if (!strcmp(kind, "mix"))
        {
            if (!p) Refuse("a line for a pass before any pass", line);
            p->mix = 1;
        }
        else if (!strcmp(kind, "mask"))
        {
            uint32_t target, channels;
            if (!p || sscanf(line, "%*s %u %u", &target, &channels) != 2 || target >= MOST_OUTPUTS) Refuse("bad line", line);
            p->masks[target] = channels;
        }
        else if (!strcmp(kind, "over"))
        {
            if (!p) Refuse("a line for a pass before any pass", line);
            p->laidOver = 1;
        }
        else if (!strcmp(kind, "into") || !strcmp(kind, "draw") || !strcmp(kind, "image") || !strcmp(kind, "sampler"))
        {
            if (!p) Refuse("a line for a pass before any pass", line);
            char name[64], wrap[16], filter[16], compare[16] = "plain";
            uint32_t binding;
            if (!strcmp(kind, "into"))
            {
                if (sscanf(line, "%*s %63s", name) != 1) Refuse("bad line", line);
                p->depth = Named(name);
            }
            else if (!strcmp(kind, "draw"))
            {
                if (sscanf(line, "%*s %63s %u %u %u %u", name, &p->first, &p->count, &p->cull, &p->instances) < 4) Refuse("bad line", line);
                p->mesh = MeshNamed(name);
            }
            else if (p->bindCount + 1 > MOST_BINDS) Refuse("too many binds", line);
            else if (!strcmp(kind, "image"))
            {
                if (sscanf(line, "%*s %u %63s", &binding, name) != 2) Refuse("bad line", line);
                p->binds[p->bindCount++] = (Bind){ binding, Named(name), 0, 0, VK_NULL_HANDLE };
            }
            else
            {
                if (sscanf(line, "%*s %u %15s %15s %15s", &binding, wrap, filter, compare) < 3) Refuse("bad line", line);
                p->binds[p->bindCount++] = (Bind){ binding, -1, 1, 0, SamplerOf(wrap, filter, compare) };
            }
        }
        else if (!strcmp(kind, "pass"))
        {
            if (passCount == MOST_PASSES) Refuse("too many passes", line);
            p = &passes[passCount++];
            memset(p, 0, sizeof *p);
            p->depth = p->mesh = p->mipsOf = -1;
            for (uint32_t i = 0; i < MOST_OUTPUTS; i++) p->masks[i] = 0xF;
            char outs[256];
            if (sscanf(line, "%*s %127s %127s %u %127s %127s %255s", p->vert, p->frag, &p->uboBinding, p->ubo, p->push, outs) != 6) Refuse("bad line", line);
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
            char name[64];
            uint32_t imageBinding, samplerBinding;
            if (sscanf(line, "%*s %u %u %63s", &imageBinding, &samplerBinding, name) != 3) Refuse("bad line", line);
            if (p->bindCount + 2 > MOST_BINDS) Refuse("too many binds", line);
            int at = Named(name);
            p->binds[p->bindCount++] = (Bind){ imageBinding, at, 0, 0, VK_NULL_HANDLE };
            p->binds[p->bindCount++] = (Bind){ samplerBinding, at, 1, 0, images[at].sampler };
        }
        else if (!strcmp(kind, "save"))
        {
            if (sscanf(line, "%*s %127s %127s", saves[saveCount][0], saves[saveCount][1]) != 2) Refuse("bad line", line);
            saveCount++;
        }
        else Refuse("unknown line", line);
    }
    free(text);
}

static int SameTargets(const Pass *a, const Pass *b)
{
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

int main(int argc, char **argv)
{
    if (argc != 2) { fprintf(stderr, "usage: host <folder with manifest.txt>\n"); return 2; }
    folder = argv[1];

    VkApplicationInfo app = { VK_STRUCTURE_TYPE_APPLICATION_INFO, .pApplicationName = "sky-bench", .apiVersion = VK_API_VERSION_1_2 };
    VkInstanceCreateInfo instanceInfo = { VK_STRUCTURE_TYPE_INSTANCE_CREATE_INFO, .pApplicationInfo = &app };
    VkInstance instance;
    CHECK(vkCreateInstance(&instanceInfo, NULL, &instance));
    uint32_t count = 1;
    VkResult listed = vkEnumeratePhysicalDevices(instance, &count, &physical);
    if ((listed != VK_SUCCESS && listed != VK_INCOMPLETE) || count == 0) Fail("vkEnumeratePhysicalDevices", listed);
    VkPhysicalDeviceProperties props;
    vkGetPhysicalDeviceProperties(physical, &props);
    fprintf(stderr, "sky-bench host: drawing on %s\n", props.deviceName);
    float priority = 1.0f;
    VkDeviceQueueCreateInfo queueInfo = { VK_STRUCTURE_TYPE_DEVICE_QUEUE_CREATE_INFO, .queueFamilyIndex = 0, .queueCount = 1, .pQueuePriorities = &priority };
    VkPhysicalDeviceFeatures can, wanted = { 0 };
    vkGetPhysicalDeviceFeatures(physical, &can);
    wanted.samplerAnisotropy = can.samplerAnisotropy;
    wanted.shaderStorageImageWriteWithoutFormat = can.shaderStorageImageWriteWithoutFormat;
    VkDeviceCreateInfo deviceInfo = { VK_STRUCTURE_TYPE_DEVICE_CREATE_INFO, .queueCreateInfoCount = 1, .pQueueCreateInfos = &queueInfo, .pEnabledFeatures = &wanted };
    CHECK(vkCreateDevice(physical, &deviceInfo, NULL, &device));
    vkGetDeviceQueue(device, 0, 0, &queue);
    VkCommandPoolCreateInfo poolInfo = { VK_STRUCTURE_TYPE_COMMAND_POOL_CREATE_INFO, .queueFamilyIndex = 0 };
    CHECK(vkCreateCommandPool(device, &poolInfo, NULL, &pool));

    ReadManifest();

    VkCommandBuffer cmd = BeginOnce();
    for (uint32_t i = 0; i < imageCount; i++) ToGeneral(cmd, &images[i]);
    VkBuffer stagings[MOST_IMAGES];
    VkDeviceMemory stagingMemories[MOST_IMAGES];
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

    VkDescriptorPoolSize sizes[5] = { { VK_DESCRIPTOR_TYPE_UNIFORM_BUFFER, passCount }, { VK_DESCRIPTOR_TYPE_SAMPLED_IMAGE, passCount * MOST_BINDS },
                                      { VK_DESCRIPTOR_TYPE_SAMPLER, passCount * MOST_BINDS }, { VK_DESCRIPTOR_TYPE_STORAGE_IMAGE, passCount * 2 }, { VK_DESCRIPTOR_TYPE_STORAGE_BUFFER, passCount * 2 } };
    VkDescriptorPoolCreateInfo descriptorPoolInfo = { VK_STRUCTURE_TYPE_DESCRIPTOR_POOL_CREATE_INFO, .maxSets = passCount, .poolSizeCount = 5, .pPoolSizes = sizes };
    VkDescriptorPool descriptorPool;
    CHECK(vkCreateDescriptorPool(device, &descriptorPoolInfo, NULL, &descriptorPool));

    for (uint32_t k = 0; k < passCount; k++)
    {
        Pass *p = &passes[k];
        if (p->mipsOf >= 0) continue;
        void *ubo = ReadAll(p->ubo, &p->uboSize);
        MakeBuffer(p->uboSize, VK_BUFFER_USAGE_UNIFORM_BUFFER_BIT, &p->uboBuffer, &p->uboMemory);
        Fill(p->uboMemory, ubo, p->uboSize);
        free(ubo);
        p->pushData = strcmp(p->push, "-") ? ReadAll(p->push, &p->pushSize) : NULL;
        p->pipeline = PipelineFor(p);
        Pipeline *q = &pipelines[p->pipeline];
        VkDescriptorSetAllocateInfo setInfo = { VK_STRUCTURE_TYPE_DESCRIPTOR_SET_ALLOCATE_INFO, .descriptorPool = descriptorPool, .descriptorSetCount = 1, .pSetLayouts = &q->setLayout };
        CHECK(vkAllocateDescriptorSets(device, &setInfo, &p->set));
        VkDescriptorBufferInfo uboInfo = { p->uboBuffer, 0, p->uboSize };
        VkWriteDescriptorSet writes[MOST_BINDS + 1];
        VkDescriptorImageInfo infos[MOST_BINDS];
        VkDescriptorBufferInfo lists[MOST_BINDS];
        uint32_t w = 0;
        writes[w++] = (VkWriteDescriptorSet){ VK_STRUCTURE_TYPE_WRITE_DESCRIPTOR_SET, .dstSet = p->set, .dstBinding = p->uboBinding, .descriptorCount = 1,
                                              .descriptorType = VK_DESCRIPTOR_TYPE_UNIFORM_BUFFER, .pBufferInfo = &uboInfo };
        for (uint32_t i = 0; i < p->bindCount; i++)
        {
            Bind *b = &p->binds[i];
            if (b->places)
            {
                lists[i] = (VkDescriptorBufferInfo){ places[b->places - 1].buffer, 0, places[b->places - 1].size };
                writes[w++] = (VkWriteDescriptorSet){ VK_STRUCTURE_TYPE_WRITE_DESCRIPTOR_SET, .dstSet = p->set, .dstBinding = b->binding, .descriptorCount = 1,
                                                      .descriptorType = VK_DESCRIPTOR_TYPE_STORAGE_BUFFER, .pBufferInfo = &lists[i] };
                continue;
            }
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
        CHECK(vkCreateFramebuffer(device, &fbInfo, NULL, &p->framebuffer));
    }

    cmd = BeginOnce();
    for (uint32_t k = 0; k < passCount; k++)
    {
        Pass *p = &passes[k];
        if (k && k % MOST_STEPS_A_SUBMIT == 0 && !SameTargets(&passes[k - 1], p))
        {
            EndOnce(cmd);
            cmd = BeginOnce();
        }
        if (p->mipsOf >= 0)
        {
            Halve(cmd, &images[p->mipsOf]);
            continue;
        }
        Pipeline *q = &pipelines[p->pipeline];
        if (p->compute)
        {
            vkCmdBindPipeline(cmd, VK_PIPELINE_BIND_POINT_COMPUTE, q->pipeline);
            vkCmdBindDescriptorSets(cmd, VK_PIPELINE_BIND_POINT_COMPUTE, q->layout, 0, 1, &p->set, 0, NULL);
            vkCmdDispatch(cmd, p->groups[0], p->groups[1], p->groups[2]);
            Everything(cmd);
            continue;
        }
        for (uint32_t i = 0; i < p->wipeCount; i++) Clear(cmd, &images[p->wipes[i].image], p->wipes[i].colour);
        if (p->wipeCount) Everything(cmd);
        VkRenderPassBeginInfo begin = { VK_STRUCTURE_TYPE_RENDER_PASS_BEGIN_INFO, .renderPass = q->renderPass, .framebuffer = p->framebuffer,
                                        .renderArea = { { 0, 0 }, { q->width, q->height } } };
        if (!k || !SameTargets(&passes[k - 1], p)) vkCmdBeginRenderPass(cmd, &begin, VK_SUBPASS_CONTENTS_INLINE);
        vkCmdBindPipeline(cmd, VK_PIPELINE_BIND_POINT_GRAPHICS, q->pipeline);
        vkCmdBindDescriptorSets(cmd, VK_PIPELINE_BIND_POINT_GRAPHICS, q->layout, 0, 1, &p->set, 0, NULL);
        if (p->pushSize) vkCmdPushConstants(cmd, q->layout, VK_SHADER_STAGE_VERTEX_BIT, 0, (uint32_t)p->pushSize, p->pushData);
        if (p->mesh >= 0)
        {
            VkDeviceSize start = 0;
            vkCmdBindVertexBuffers(cmd, 0, 1, &meshes[p->mesh].vertices, &start);
            vkCmdBindIndexBuffer(cmd, meshes[p->mesh].triangles, 0, VK_INDEX_TYPE_UINT32);
            vkCmdDrawIndexed(cmd, p->count, p->instances ? p->instances : 1, p->first, 0, 0);
        }
        else vkCmdDraw(cmd, 3, 1, 0, 0);
        if (k + 1 < passCount && SameTargets(p, &passes[k + 1])) continue;
        vkCmdEndRenderPass(cmd);
        Everything(cmd);
    }
    VkBuffer readbacks[MOST_IMAGES];
    VkDeviceMemory readbackMemories[MOST_IMAGES];
    for (uint32_t s = 0; s < saveCount; s++)
    {
        Image *t = &images[Named(saves[s][0])];
        MakeBuffer((VkDeviceSize)t->width * t->height * t->channels * (t->half ? 2 : 4), VK_BUFFER_USAGE_TRANSFER_DST_BIT, &readbacks[s], &readbackMemories[s]);
        VkBufferImageCopy copy = { .imageSubresource = { VK_IMAGE_ASPECT_COLOR_BIT, 0, 0, 1 }, .imageExtent = { t->width, t->height, 1 } };
        vkCmdCopyImageToBuffer(cmd, t->image, VK_IMAGE_LAYOUT_GENERAL, readbacks[s], 1, &copy);
    }
    EndOnce(cmd);

    for (uint32_t s = 0; s < saveCount; s++)
    {
        Image *t = &images[Named(saves[s][0])];
        size_t size = (size_t)t->width * t->height * t->channels * (t->half ? 2 : 4);
        void *mapped;
        CHECK(vkMapMemory(device, readbackMemories[s], 0, size, 0, &mapped));
        char path[1100];
        snprintf(path, sizeof path, "%s/%s", folder, saves[s][1]);
        FILE *f = fopen(path, "wb");
        if (!f || fwrite(mapped, 1, size, f) != size) Refuse("cannot write", path);
        fclose(f);
        vkUnmapMemory(device, readbackMemories[s]);
    }
    fprintf(stderr, "sky-bench host: %u passes, %u pipelines\n", passCount, pipelineCount);
    vkDestroyDevice(device, NULL);
    vkDestroyInstance(instance, NULL);
    return 0;
}

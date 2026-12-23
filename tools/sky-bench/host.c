// The sky bench's host: runs a list of full-screen passes on any Vulkan driver (Mesa's lavapipe here), each a SPIR-V vertex and fragment shader with its globals, push constants and textures, drawing into render targets that later passes read, all in one submit; the manifest names textures read from raw float files, the targets, the passes in order and the targets saved as raw floats.
#include <vulkan/vulkan.h>
#include <stdio.h>
#include <stdlib.h>
#include <string.h>

#define MOST_IMAGES 64
#define MOST_PASSES 512
#define MOST_BINDS 48
#define MOST_OUTPUTS 4
#define MOST_PIPELINES 16

typedef struct
{
    char name[64], file[256];
    uint32_t dims, width, height, depth, mips, channels, repeat, nearest, aniso, target;
    VkFormat format;
    VkImage image;
    VkDeviceMemory memory;
    VkImageView view;
    VkSampler sampler;
} Image;

typedef struct
{
    uint32_t binding;
    int image;
    int sampler;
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
    int pipeline;
    VkFramebuffer framebuffer;
} Pass;

typedef struct
{
    char vert[128], frag[128];
    uint32_t outputCount, width, height, pushSize;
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

static void ToGeneral(VkCommandBuffer cmd, Image *t)
{
    VkImageMemoryBarrier b = { VK_STRUCTURE_TYPE_IMAGE_MEMORY_BARRIER, .srcAccessMask = 0, .dstAccessMask = VK_ACCESS_MEMORY_READ_BIT | VK_ACCESS_MEMORY_WRITE_BIT,
                               .oldLayout = VK_IMAGE_LAYOUT_UNDEFINED, .newLayout = VK_IMAGE_LAYOUT_GENERAL,
                               .srcQueueFamilyIndex = VK_QUEUE_FAMILY_IGNORED, .dstQueueFamilyIndex = VK_QUEUE_FAMILY_IGNORED, .image = t->image,
                               .subresourceRange = { VK_IMAGE_ASPECT_COLOR_BIT, 0, t->mips, 0, 1 } };
    vkCmdPipelineBarrier(cmd, VK_PIPELINE_STAGE_TOP_OF_PIPE_BIT, VK_PIPELINE_STAGE_ALL_COMMANDS_BIT, 0, 0, NULL, 0, NULL, 1, &b);
}

static uint32_t Shrunk(uint32_t n, uint32_t mip)
{
    uint32_t s = n >> mip;
    return s ? s : 1;
}

static void MakeImage(Image *t)
{
    t->format = FormatOf(t->channels);
    VkImageUsageFlags usage = VK_IMAGE_USAGE_SAMPLED_BIT | VK_IMAGE_USAGE_TRANSFER_DST_BIT | VK_IMAGE_USAGE_TRANSFER_SRC_BIT;
    if (t->target) usage |= VK_IMAGE_USAGE_COLOR_ATTACHMENT_BIT;
    VkImageCreateInfo info = { VK_STRUCTURE_TYPE_IMAGE_CREATE_INFO, .imageType = t->dims == 3 ? VK_IMAGE_TYPE_3D : VK_IMAGE_TYPE_2D, .format = t->format,
                               .extent = { t->width, t->height, t->dims == 3 ? t->depth : 1 }, .mipLevels = t->mips, .arrayLayers = 1,
                               .samples = VK_SAMPLE_COUNT_1_BIT, .tiling = VK_IMAGE_TILING_OPTIMAL, .usage = usage, .initialLayout = VK_IMAGE_LAYOUT_UNDEFINED };
    CHECK(vkCreateImage(device, &info, NULL, &t->image));
    VkMemoryRequirements req;
    vkGetImageMemoryRequirements(device, t->image, &req);
    VkMemoryAllocateInfo alloc = { VK_STRUCTURE_TYPE_MEMORY_ALLOCATE_INFO, .allocationSize = req.size, .memoryTypeIndex = MemoryType(req.memoryTypeBits, VK_MEMORY_PROPERTY_DEVICE_LOCAL_BIT) };
    CHECK(vkAllocateMemory(device, &alloc, NULL, &t->memory));
    CHECK(vkBindImageMemory(device, t->image, t->memory, 0));
    VkImageViewCreateInfo view = { VK_STRUCTURE_TYPE_IMAGE_VIEW_CREATE_INFO, .image = t->image, .viewType = t->dims == 3 ? VK_IMAGE_VIEW_TYPE_3D : VK_IMAGE_VIEW_TYPE_2D,
                                   .format = t->format, .subresourceRange = { VK_IMAGE_ASPECT_COLOR_BIT, 0, t->mips, 0, 1 } };
    CHECK(vkCreateImageView(device, &view, NULL, &t->view));
    VkSamplerAddressMode wrap = t->repeat ? VK_SAMPLER_ADDRESS_MODE_REPEAT : VK_SAMPLER_ADDRESS_MODE_CLAMP_TO_EDGE;
    VkFilter filter = t->nearest ? VK_FILTER_NEAREST : VK_FILTER_LINEAR;
    VkSamplerCreateInfo sampler = { VK_STRUCTURE_TYPE_SAMPLER_CREATE_INFO, .magFilter = filter, .minFilter = filter,
                                    .mipmapMode = t->nearest ? VK_SAMPLER_MIPMAP_MODE_NEAREST : VK_SAMPLER_MIPMAP_MODE_LINEAR,
                                    .addressModeU = wrap, .addressModeV = wrap, .addressModeW = wrap, .maxLod = (float)t->mips,
                                    .anisotropyEnable = t->aniso, .maxAnisotropy = 8.0f };
    CHECK(vkCreateSampler(device, &sampler, NULL, &t->sampler));
}

static void Upload(VkCommandBuffer cmd, Image *t, const char *file, VkBuffer *staging, VkDeviceMemory *stagingMemory)
{
    size_t size;
    void *data = ReadAll(file, &size);
    size_t want = 0;
    for (uint32_t mip = 0; mip < t->mips; mip++)
        want += (size_t)Shrunk(t->width, mip) * Shrunk(t->height, mip) * (t->dims == 3 ? Shrunk(t->depth, mip) : 1) * t->channels * 4;
    if (size != want) Refuse("a texture file is not the size its line says", file);
    MakeBuffer(size, VK_BUFFER_USAGE_TRANSFER_SRC_BIT, staging, stagingMemory);
    Fill(*stagingMemory, data, size);
    free(data);
    VkDeviceSize offset = 0;
    for (uint32_t mip = 0; mip < t->mips; mip++)
    {
        uint32_t w = Shrunk(t->width, mip), h = Shrunk(t->height, mip), d = t->dims == 3 ? Shrunk(t->depth, mip) : 1;
        VkBufferImageCopy copy = { .bufferOffset = offset, .imageSubresource = { VK_IMAGE_ASPECT_COLOR_BIT, mip, 0, 1 }, .imageExtent = { w, h, d } };
        vkCmdCopyBufferToImage(cmd, *staging, t->image, VK_IMAGE_LAYOUT_GENERAL, 1, &copy);
        offset += (VkDeviceSize)w * h * d * t->channels * 4;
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
    for (uint32_t i = 0; i < p->bindCount && n < (int)room; i++) n += snprintf(key + n, room - n, ",%u%c", p->binds[i].binding, p->binds[i].sampler ? 's' : 'i');
}

static int PipelineFor(Pass *p)
{
    Image *first = &images[p->outputs[0]];
    char key[1024];
    LayoutKey(p, key, sizeof key);
    for (uint32_t i = 0; i < pipelineCount; i++)
    {
        Pipeline *q = &pipelines[i];
        if (!strcmp(q->vert, p->vert) && !strcmp(q->frag, p->frag) && q->outputCount == p->outputCount && q->width == first->width && q->height == first->height
            && q->pushSize == p->pushSize && !strcmp(q->layoutKey, key))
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

    VkDescriptorSetLayoutBinding bindings[MOST_BINDS + 1];
    uint32_t count = 0;
    bindings[count++] = (VkDescriptorSetLayoutBinding){ p->uboBinding, VK_DESCRIPTOR_TYPE_UNIFORM_BUFFER, 1, VK_SHADER_STAGE_FRAGMENT_BIT | VK_SHADER_STAGE_VERTEX_BIT, NULL };
    for (uint32_t i = 0; i < p->bindCount; i++)
        bindings[count++] = (VkDescriptorSetLayoutBinding){ p->binds[i].binding, p->binds[i].sampler ? VK_DESCRIPTOR_TYPE_SAMPLER : VK_DESCRIPTOR_TYPE_SAMPLED_IMAGE, 1, VK_SHADER_STAGE_FRAGMENT_BIT, NULL };
    VkDescriptorSetLayoutCreateInfo layoutInfo = { VK_STRUCTURE_TYPE_DESCRIPTOR_SET_LAYOUT_CREATE_INFO, .bindingCount = count, .pBindings = bindings };
    CHECK(vkCreateDescriptorSetLayout(device, &layoutInfo, NULL, &q->setLayout));
    VkPushConstantRange pushRange = { VK_SHADER_STAGE_VERTEX_BIT, 0, q->pushSize };
    VkPipelineLayoutCreateInfo pipelineLayoutInfo = { VK_STRUCTURE_TYPE_PIPELINE_LAYOUT_CREATE_INFO, .setLayoutCount = 1, .pSetLayouts = &q->setLayout,
                                                      .pushConstantRangeCount = q->pushSize ? 1 : 0, .pPushConstantRanges = &pushRange };
    CHECK(vkCreatePipelineLayout(device, &pipelineLayoutInfo, NULL, &q->layout));

    VkAttachmentDescription attachments[MOST_OUTPUTS];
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
    VkSubpassDescription subpass = { .pipelineBindPoint = VK_PIPELINE_BIND_POINT_GRAPHICS, .colorAttachmentCount = p->outputCount, .pColorAttachments = refs };
    VkRenderPassCreateInfo passInfo = { VK_STRUCTURE_TYPE_RENDER_PASS_CREATE_INFO, .attachmentCount = p->outputCount, .pAttachments = attachments, .subpassCount = 1, .pSubpasses = &subpass };
    CHECK(vkCreateRenderPass(device, &passInfo, NULL, &q->renderPass));

    VkPipelineShaderStageCreateInfo stages[2] = {
        { VK_STRUCTURE_TYPE_PIPELINE_SHADER_STAGE_CREATE_INFO, .stage = VK_SHADER_STAGE_VERTEX_BIT, .module = Module(p->vert), .pName = "main" },
        { VK_STRUCTURE_TYPE_PIPELINE_SHADER_STAGE_CREATE_INFO, .stage = VK_SHADER_STAGE_FRAGMENT_BIT, .module = Module(p->frag), .pName = "main" } };
    VkPipelineVertexInputStateCreateInfo vertexInput = { VK_STRUCTURE_TYPE_PIPELINE_VERTEX_INPUT_STATE_CREATE_INFO };
    VkPipelineInputAssemblyStateCreateInfo assembly = { VK_STRUCTURE_TYPE_PIPELINE_INPUT_ASSEMBLY_STATE_CREATE_INFO, .topology = VK_PRIMITIVE_TOPOLOGY_TRIANGLE_LIST };
    VkViewport viewport = { 0, 0, (float)q->width, (float)q->height, 0, 1 };
    VkRect2D scissor = { { 0, 0 }, { q->width, q->height } };
    VkPipelineViewportStateCreateInfo viewportState = { VK_STRUCTURE_TYPE_PIPELINE_VIEWPORT_STATE_CREATE_INFO, .viewportCount = 1, .pViewports = &viewport, .scissorCount = 1, .pScissors = &scissor };
    VkPipelineRasterizationStateCreateInfo raster = { VK_STRUCTURE_TYPE_PIPELINE_RASTERIZATION_STATE_CREATE_INFO, .polygonMode = VK_POLYGON_MODE_FILL, .cullMode = VK_CULL_MODE_NONE, .lineWidth = 1 };
    VkPipelineMultisampleStateCreateInfo multisample = { VK_STRUCTURE_TYPE_PIPELINE_MULTISAMPLE_STATE_CREATE_INFO, .rasterizationSamples = VK_SAMPLE_COUNT_1_BIT };
    VkPipelineColorBlendStateCreateInfo blend = { VK_STRUCTURE_TYPE_PIPELINE_COLOR_BLEND_STATE_CREATE_INFO, .attachmentCount = p->outputCount, .pAttachments = blends };
    VkGraphicsPipelineCreateInfo pipelineInfo = { VK_STRUCTURE_TYPE_GRAPHICS_PIPELINE_CREATE_INFO, .stageCount = 2, .pStages = stages, .pVertexInputState = &vertexInput,
                                                  .pInputAssemblyState = &assembly, .pViewportState = &viewportState, .pRasterizationState = &raster,
                                                  .pMultisampleState = &multisample, .pColorBlendState = &blend, .layout = q->layout, .renderPass = q->renderPass };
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
            char wrap[16] = "clamp", filter[16] = "linear";
            if (!strcmp(kind, "tex"))
            {
                if (sscanf(line, "%*s %63s %u %u %u %u %u %u %15s %15s %255s", t->name, &t->dims, &t->width, &t->height, &t->depth, &t->mips, &t->channels, wrap, filter, t->file) != 10)
                    Refuse("bad line", line);
            }
            else
            {
                if (sscanf(line, "%*s %63s %u %u %u %15s %15s", t->name, &t->width, &t->height, &t->channels, wrap, filter) < 4) Refuse("bad line", line);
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
        else if (!strcmp(kind, "pass"))
        {
            if (passCount == MOST_PASSES) Refuse("too many passes", line);
            p = &passes[passCount++];
            memset(p, 0, sizeof *p);
            char outs[256];
            if (sscanf(line, "%*s %127s %127s %u %127s %127s %255s", p->vert, p->frag, &p->uboBinding, p->ubo, p->push, outs) != 6) Refuse("bad line", line);
            char *rest;
            for (char *o = strtok_r(outs, ",", &rest); o; o = strtok_r(NULL, ",", &rest))
            {
                if (p->outputCount == MOST_OUTPUTS) Refuse("too many outputs", line);
                p->outputs[p->outputCount++] = Named(o);
            }
        }
        else if (!strcmp(kind, "image") || !strcmp(kind, "sampler"))
        {
            if (!p) Refuse("a binding before any pass", line);
            char name[64];
            uint32_t binding;
            if (sscanf(line, "%*s %u %63s", &binding, name) != 2) Refuse("bad line", line);
            if (p->bindCount + 1 > MOST_BINDS) Refuse("too many textures in a pass", line);
            p->binds[p->bindCount++] = (Bind){ binding, Named(name), kind[0] == 's' };
        }
        else if (!strcmp(kind, "bind"))
        {
            if (!p) Refuse("a bind before any pass", line);
            char name[64];
            uint32_t imageBinding, samplerBinding;
            if (sscanf(line, "%*s %u %u %63s", &imageBinding, &samplerBinding, name) != 3) Refuse("bad line", line);
            if (p->bindCount + 2 > MOST_BINDS) Refuse("too many binds", line);
            int at = Named(name);
            p->binds[p->bindCount++] = (Bind){ imageBinding, at, 0 };
            p->binds[p->bindCount++] = (Bind){ samplerBinding, at, 1 };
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
    VkPhysicalDeviceFeatures wanted = { .samplerAnisotropy = VK_TRUE };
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
        if (images[i].target)
        {
            VkClearColorValue zero = { { 0, 0, 0, 0 } };
            VkImageSubresourceRange range = { VK_IMAGE_ASPECT_COLOR_BIT, 0, 1, 0, 1 };
            vkCmdClearColorImage(cmd, images[i].image, VK_IMAGE_LAYOUT_GENERAL, &zero, 1, &range);
        }
    Everything(cmd);
    EndOnce(cmd);
    for (uint32_t i = 0; i < stagingCount; i++)
    {
        vkDestroyBuffer(device, stagings[i], NULL);
        vkFreeMemory(device, stagingMemories[i], NULL);
    }

    VkDescriptorPoolSize sizes[3] = { { VK_DESCRIPTOR_TYPE_UNIFORM_BUFFER, passCount }, { VK_DESCRIPTOR_TYPE_SAMPLED_IMAGE, passCount * MOST_BINDS },
                                      { VK_DESCRIPTOR_TYPE_SAMPLER, passCount * MOST_BINDS } };
    VkDescriptorPoolCreateInfo descriptorPoolInfo = { VK_STRUCTURE_TYPE_DESCRIPTOR_POOL_CREATE_INFO, .maxSets = passCount, .poolSizeCount = 3, .pPoolSizes = sizes };
    VkDescriptorPool descriptorPool;
    CHECK(vkCreateDescriptorPool(device, &descriptorPoolInfo, NULL, &descriptorPool));

    for (uint32_t k = 0; k < passCount; k++)
    {
        Pass *p = &passes[k];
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
        uint32_t w = 0;
        writes[w++] = (VkWriteDescriptorSet){ VK_STRUCTURE_TYPE_WRITE_DESCRIPTOR_SET, .dstSet = p->set, .dstBinding = p->uboBinding, .descriptorCount = 1,
                                              .descriptorType = VK_DESCRIPTOR_TYPE_UNIFORM_BUFFER, .pBufferInfo = &uboInfo };
        for (uint32_t i = 0; i < p->bindCount; i++)
        {
            Image *t = &images[p->binds[i].image];
            infos[i] = p->binds[i].sampler ? (VkDescriptorImageInfo){ t->sampler, VK_NULL_HANDLE, VK_IMAGE_LAYOUT_UNDEFINED } : (VkDescriptorImageInfo){ VK_NULL_HANDLE, t->view, VK_IMAGE_LAYOUT_GENERAL };
            writes[w++] = (VkWriteDescriptorSet){ VK_STRUCTURE_TYPE_WRITE_DESCRIPTOR_SET, .dstSet = p->set, .dstBinding = p->binds[i].binding, .descriptorCount = 1,
                                                  .descriptorType = p->binds[i].sampler ? VK_DESCRIPTOR_TYPE_SAMPLER : VK_DESCRIPTOR_TYPE_SAMPLED_IMAGE, .pImageInfo = &infos[i] };
        }
        vkUpdateDescriptorSets(device, w, writes, 0, NULL);
        VkImageView views[MOST_OUTPUTS];
        for (uint32_t i = 0; i < p->outputCount; i++) views[i] = images[p->outputs[i]].view;
        VkFramebufferCreateInfo fbInfo = { VK_STRUCTURE_TYPE_FRAMEBUFFER_CREATE_INFO, .renderPass = q->renderPass, .attachmentCount = p->outputCount, .pAttachments = views,
                                           .width = q->width, .height = q->height, .layers = 1 };
        CHECK(vkCreateFramebuffer(device, &fbInfo, NULL, &p->framebuffer));
    }

    cmd = BeginOnce();
    for (uint32_t k = 0; k < passCount; k++)
    {
        Pass *p = &passes[k];
        Pipeline *q = &pipelines[p->pipeline];
        VkRenderPassBeginInfo begin = { VK_STRUCTURE_TYPE_RENDER_PASS_BEGIN_INFO, .renderPass = q->renderPass, .framebuffer = p->framebuffer,
                                        .renderArea = { { 0, 0 }, { q->width, q->height } } };
        vkCmdBeginRenderPass(cmd, &begin, VK_SUBPASS_CONTENTS_INLINE);
        vkCmdBindPipeline(cmd, VK_PIPELINE_BIND_POINT_GRAPHICS, q->pipeline);
        vkCmdBindDescriptorSets(cmd, VK_PIPELINE_BIND_POINT_GRAPHICS, q->layout, 0, 1, &p->set, 0, NULL);
        if (p->pushSize) vkCmdPushConstants(cmd, q->layout, VK_SHADER_STAGE_VERTEX_BIT, 0, (uint32_t)p->pushSize, p->pushData);
        vkCmdDraw(cmd, 3, 1, 0, 0);
        vkCmdEndRenderPass(cmd);
        Everything(cmd);
    }
    VkBuffer readbacks[MOST_IMAGES];
    VkDeviceMemory readbackMemories[MOST_IMAGES];
    for (uint32_t s = 0; s < saveCount; s++)
    {
        Image *t = &images[Named(saves[s][0])];
        MakeBuffer((VkDeviceSize)t->width * t->height * t->channels * 4, VK_BUFFER_USAGE_TRANSFER_DST_BIT, &readbacks[s], &readbackMemories[s]);
        VkBufferImageCopy copy = { .imageSubresource = { VK_IMAGE_ASPECT_COLOR_BIT, 0, 0, 1 }, .imageExtent = { t->width, t->height, 1 } };
        vkCmdCopyImageToBuffer(cmd, t->image, VK_IMAGE_LAYOUT_GENERAL, readbacks[s], 1, &copy);
    }
    EndOnce(cmd);

    for (uint32_t s = 0; s < saveCount; s++)
    {
        Image *t = &images[Named(saves[s][0])];
        size_t size = (size_t)t->width * t->height * t->channels * 4;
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

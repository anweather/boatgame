// The sky bench's host: draws one full-screen picture with a SPIR-V vertex and fragment shader on any Vulkan driver (Mesa's lavapipe here), its globals and textures read from the files a manifest names, and writes the picture as raw floats.
#include <vulkan/vulkan.h>
#include <stdio.h>
#include <stdlib.h>
#include <string.h>

#define MAX_TEXTURES 32

typedef struct
{
    uint32_t binding, samplerBinding, dims, width, height, depth, mips, channels, repeat;
    char file[512];
    VkImage image;
    VkDeviceMemory memory;
    VkImageView view;
    VkSampler sampler;
} Texture;

typedef struct
{
    uint32_t width, height, uboBinding, uboSize, pushSize;
    char vert[512], frag[512], ubo[512], push[512], out[512];
    Texture textures[MAX_TEXTURES];
    uint32_t textureCount;
} Manifest;

static VkDevice device;
static VkPhysicalDevice physical;
static VkQueue queue;
static VkCommandPool pool;

static void Fail(const char *what, VkResult r)
{
    fprintf(stderr, "sky-bench host: %s failed (%d)\n", what, (int)r);
    exit(1);
}

#define CHECK(call) do { VkResult r_ = (call); if (r_ != VK_SUCCESS) Fail(#call, r_); } while (0)

static void *ReadAll(const char *dir, const char *name, size_t *size)
{
    char path[1100];
    snprintf(path, sizeof path, "%s/%s", dir, name);
    FILE *f = fopen(path, "rb");
    if (!f) { fprintf(stderr, "sky-bench host: cannot read %s\n", path); exit(1); }
    fseek(f, 0, SEEK_END);
    long n = ftell(f);
    fseek(f, 0, SEEK_SET);
    void *data = malloc(n > 0 ? n : 1);
    if (fread(data, 1, n, f) != (size_t)n) { fprintf(stderr, "sky-bench host: short read %s\n", path); exit(1); }
    fclose(f);
    *size = n;
    return data;
}

static void ReadManifest(const char *dir, Manifest *m)
{
    size_t size;
    char *text = ReadAll(dir, "manifest.txt", &size);
    text = realloc(text, size + 1);
    text[size] = 0;
    memset(m, 0, sizeof *m);
    for (char *line = strtok(text, "\n"); line; line = strtok(NULL, "\n"))
    {
        char kind[32] = { 0 };
        if (sscanf(line, "%31s", kind) != 1) continue;
        if (!strcmp(kind, "size")) sscanf(line, "%*s %u %u", &m->width, &m->height);
        else if (!strcmp(kind, "vert")) sscanf(line, "%*s %511s", m->vert);
        else if (!strcmp(kind, "frag")) sscanf(line, "%*s %511s", m->frag);
        else if (!strcmp(kind, "ubo")) sscanf(line, "%*s %u %511s", &m->uboBinding, m->ubo);
        else if (!strcmp(kind, "push")) sscanf(line, "%*s %511s", m->push);
        else if (!strcmp(kind, "out")) sscanf(line, "%*s %511s", m->out);
        else if (!strcmp(kind, "tex"))
        {
            if (m->textureCount == MAX_TEXTURES) { fprintf(stderr, "sky-bench host: too many textures\n"); exit(1); }
            Texture *t = &m->textures[m->textureCount++];
            char wrap[16];
            if (sscanf(line, "%*s %u %u %u %u %u %u %u %u %15s %511s", &t->binding, &t->samplerBinding, &t->dims, &t->width, &t->height,
                       &t->depth, &t->mips, &t->channels, wrap, t->file) != 10) { fprintf(stderr, "sky-bench host: bad line: %s\n", line); exit(1); }
            t->repeat = !strcmp(wrap, "repeat");
        }
    }
    free(text);
}

static uint32_t MemoryType(uint32_t bits, VkMemoryPropertyFlags want)
{
    VkPhysicalDeviceMemoryProperties props;
    vkGetPhysicalDeviceMemoryProperties(physical, &props);
    for (uint32_t i = 0; i < props.memoryTypeCount; i++)
        if ((bits & (1u << i)) && (props.memoryTypes[i].propertyFlags & want) == want) return i;
    fprintf(stderr, "sky-bench host: no memory type\n");
    exit(1);
}

static void MakeBuffer(VkDeviceSize size, VkBufferUsageFlags usage, VkBuffer *buffer, VkDeviceMemory *memory)
{
    VkBufferCreateInfo info = { VK_STRUCTURE_TYPE_BUFFER_CREATE_INFO, .size = size, .usage = usage };
    CHECK(vkCreateBuffer(device, &info, NULL, buffer));
    VkMemoryRequirements req;
    vkGetBufferMemoryRequirements(device, *buffer, &req);
    VkMemoryAllocateInfo alloc = { VK_STRUCTURE_TYPE_MEMORY_ALLOCATE_INFO, .allocationSize = req.size,
                                   .memoryTypeIndex = MemoryType(req.memoryTypeBits, VK_MEMORY_PROPERTY_HOST_VISIBLE_BIT | VK_MEMORY_PROPERTY_HOST_COHERENT_BIT) };
    CHECK(vkAllocateMemory(device, &alloc, NULL, memory));
    CHECK(vkBindBufferMemory(device, *buffer, *memory, 0));
}

static VkCommandBuffer BeginOnce(void)
{
    VkCommandBufferAllocateInfo info = { VK_STRUCTURE_TYPE_COMMAND_BUFFER_ALLOCATE_INFO, .commandPool = pool,
                                         .level = VK_COMMAND_BUFFER_LEVEL_PRIMARY, .commandBufferCount = 1 };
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

static void Barrier(VkCommandBuffer cmd, VkImage image, uint32_t mips, VkImageLayout from, VkImageLayout to,
                    VkAccessFlags src, VkAccessFlags dst, VkPipelineStageFlags srcStage, VkPipelineStageFlags dstStage)
{
    VkImageMemoryBarrier b = { VK_STRUCTURE_TYPE_IMAGE_MEMORY_BARRIER, .srcAccessMask = src, .dstAccessMask = dst, .oldLayout = from, .newLayout = to,
                               .srcQueueFamilyIndex = VK_QUEUE_FAMILY_IGNORED, .dstQueueFamilyIndex = VK_QUEUE_FAMILY_IGNORED, .image = image,
                               .subresourceRange = { VK_IMAGE_ASPECT_COLOR_BIT, 0, mips, 0, 1 } };
    vkCmdPipelineBarrier(cmd, srcStage, dstStage, 0, 0, NULL, 0, NULL, 1, &b);
}

static uint32_t Shrunk(uint32_t n, uint32_t mip)
{
    uint32_t s = n >> mip;
    return s ? s : 1;
}

static void UploadTexture(const char *dir, Texture *t)
{
    VkFormat format = t->channels == 4 ? VK_FORMAT_R32G32B32A32_SFLOAT : t->channels == 2 ? VK_FORMAT_R32G32_SFLOAT : VK_FORMAT_R32_SFLOAT;
    size_t size;
    void *data = ReadAll(dir, t->file, &size);
    size_t want = 0;
    for (uint32_t mip = 0; mip < t->mips; mip++)
        want += (size_t)Shrunk(t->width, mip) * Shrunk(t->height, mip) * (t->dims == 3 ? Shrunk(t->depth, mip) : 1) * t->channels * 4;
    if (size != want) { fprintf(stderr, "sky-bench host: %s holds %zu bytes, the manifest says %zu\n", t->file, size, want); exit(1); }
    VkImageCreateInfo info = { VK_STRUCTURE_TYPE_IMAGE_CREATE_INFO, .imageType = t->dims == 3 ? VK_IMAGE_TYPE_3D : VK_IMAGE_TYPE_2D, .format = format,
                               .extent = { t->width, t->height, t->dims == 3 ? t->depth : 1 }, .mipLevels = t->mips, .arrayLayers = 1,
                               .samples = VK_SAMPLE_COUNT_1_BIT, .tiling = VK_IMAGE_TILING_OPTIMAL,
                               .usage = VK_IMAGE_USAGE_SAMPLED_BIT | VK_IMAGE_USAGE_TRANSFER_DST_BIT, .initialLayout = VK_IMAGE_LAYOUT_UNDEFINED };
    CHECK(vkCreateImage(device, &info, NULL, &t->image));
    VkMemoryRequirements req;
    vkGetImageMemoryRequirements(device, t->image, &req);
    VkMemoryAllocateInfo alloc = { VK_STRUCTURE_TYPE_MEMORY_ALLOCATE_INFO, .allocationSize = req.size,
                                   .memoryTypeIndex = MemoryType(req.memoryTypeBits, VK_MEMORY_PROPERTY_DEVICE_LOCAL_BIT) };
    CHECK(vkAllocateMemory(device, &alloc, NULL, &t->memory));
    CHECK(vkBindImageMemory(device, t->image, t->memory, 0));

    VkBuffer staging;
    VkDeviceMemory stagingMemory;
    MakeBuffer(size, VK_BUFFER_USAGE_TRANSFER_SRC_BIT, &staging, &stagingMemory);
    void *mapped;
    CHECK(vkMapMemory(device, stagingMemory, 0, size, 0, &mapped));
    memcpy(mapped, data, size);
    vkUnmapMemory(device, stagingMemory);
    free(data);

    VkCommandBuffer cmd = BeginOnce();
    Barrier(cmd, t->image, t->mips, VK_IMAGE_LAYOUT_UNDEFINED, VK_IMAGE_LAYOUT_TRANSFER_DST_OPTIMAL, 0, VK_ACCESS_TRANSFER_WRITE_BIT,
            VK_PIPELINE_STAGE_TOP_OF_PIPE_BIT, VK_PIPELINE_STAGE_TRANSFER_BIT);
    VkDeviceSize offset = 0;
    for (uint32_t mip = 0; mip < t->mips; mip++)
    {
        uint32_t w = Shrunk(t->width, mip), h = Shrunk(t->height, mip), d = t->dims == 3 ? Shrunk(t->depth, mip) : 1;
        VkBufferImageCopy copy = { .bufferOffset = offset, .imageSubresource = { VK_IMAGE_ASPECT_COLOR_BIT, mip, 0, 1 }, .imageExtent = { w, h, d } };
        vkCmdCopyBufferToImage(cmd, staging, t->image, VK_IMAGE_LAYOUT_TRANSFER_DST_OPTIMAL, 1, &copy);
        offset += (VkDeviceSize)w * h * d * t->channels * 4;
    }
    Barrier(cmd, t->image, t->mips, VK_IMAGE_LAYOUT_TRANSFER_DST_OPTIMAL, VK_IMAGE_LAYOUT_SHADER_READ_ONLY_OPTIMAL, VK_ACCESS_TRANSFER_WRITE_BIT,
            VK_ACCESS_SHADER_READ_BIT, VK_PIPELINE_STAGE_TRANSFER_BIT, VK_PIPELINE_STAGE_FRAGMENT_SHADER_BIT);
    EndOnce(cmd);
    vkDestroyBuffer(device, staging, NULL);
    vkFreeMemory(device, stagingMemory, NULL);

    VkImageViewCreateInfo view = { VK_STRUCTURE_TYPE_IMAGE_VIEW_CREATE_INFO, .image = t->image,
                                   .viewType = t->dims == 3 ? VK_IMAGE_VIEW_TYPE_3D : VK_IMAGE_VIEW_TYPE_2D, .format = format,
                                   .subresourceRange = { VK_IMAGE_ASPECT_COLOR_BIT, 0, t->mips, 0, 1 } };
    CHECK(vkCreateImageView(device, &view, NULL, &t->view));
    VkSamplerAddressMode wrap = t->repeat ? VK_SAMPLER_ADDRESS_MODE_REPEAT : VK_SAMPLER_ADDRESS_MODE_CLAMP_TO_EDGE;
    VkSamplerCreateInfo sampler = { VK_STRUCTURE_TYPE_SAMPLER_CREATE_INFO, .magFilter = VK_FILTER_LINEAR, .minFilter = VK_FILTER_LINEAR,
                                    .mipmapMode = VK_SAMPLER_MIPMAP_MODE_LINEAR, .addressModeU = wrap, .addressModeV = wrap, .addressModeW = wrap,
                                    .maxLod = (float)t->mips };
    CHECK(vkCreateSampler(device, &sampler, NULL, &t->sampler));
}

static VkShaderModule Module(const char *dir, const char *name)
{
    size_t size;
    void *code = ReadAll(dir, name, &size);
    VkShaderModuleCreateInfo info = { VK_STRUCTURE_TYPE_SHADER_MODULE_CREATE_INFO, .codeSize = size, .pCode = code };
    VkShaderModule module;
    CHECK(vkCreateShaderModule(device, &info, NULL, &module));
    free(code);
    return module;
}

int main(int argc, char **argv)
{
    if (argc != 2) { fprintf(stderr, "usage: host <folder with manifest.txt>\n"); return 2; }
    const char *dir = argv[1];
    static Manifest m;
    ReadManifest(dir, &m);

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
    VkDeviceCreateInfo deviceInfo = { VK_STRUCTURE_TYPE_DEVICE_CREATE_INFO, .queueCreateInfoCount = 1, .pQueueCreateInfos = &queueInfo };
    CHECK(vkCreateDevice(physical, &deviceInfo, NULL, &device));
    vkGetDeviceQueue(device, 0, 0, &queue);
    VkCommandPoolCreateInfo poolInfo = { VK_STRUCTURE_TYPE_COMMAND_POOL_CREATE_INFO, .queueFamilyIndex = 0 };
    CHECK(vkCreateCommandPool(device, &poolInfo, NULL, &pool));

    for (uint32_t i = 0; i < m.textureCount; i++) UploadTexture(dir, &m.textures[i]);

    size_t uboSize;
    void *uboData = ReadAll(dir, m.ubo, &uboSize);
    VkBuffer ubo;
    VkDeviceMemory uboMemory;
    MakeBuffer(uboSize, VK_BUFFER_USAGE_UNIFORM_BUFFER_BIT, &ubo, &uboMemory);
    void *mapped;
    CHECK(vkMapMemory(device, uboMemory, 0, uboSize, 0, &mapped));
    memcpy(mapped, uboData, uboSize);
    vkUnmapMemory(device, uboMemory);
    size_t pushSize = 0;
    void *pushData = m.push[0] ? ReadAll(dir, m.push, &pushSize) : NULL;

    VkDescriptorSetLayoutBinding bindings[1 + 2 * MAX_TEXTURES];
    uint32_t bindingCount = 0;
    bindings[bindingCount++] = (VkDescriptorSetLayoutBinding){ m.uboBinding, VK_DESCRIPTOR_TYPE_UNIFORM_BUFFER, 1, VK_SHADER_STAGE_FRAGMENT_BIT | VK_SHADER_STAGE_VERTEX_BIT, NULL };
    for (uint32_t i = 0; i < m.textureCount; i++)
    {
        bindings[bindingCount++] = (VkDescriptorSetLayoutBinding){ m.textures[i].binding, VK_DESCRIPTOR_TYPE_SAMPLED_IMAGE, 1, VK_SHADER_STAGE_FRAGMENT_BIT, NULL };
        bindings[bindingCount++] = (VkDescriptorSetLayoutBinding){ m.textures[i].samplerBinding, VK_DESCRIPTOR_TYPE_SAMPLER, 1, VK_SHADER_STAGE_FRAGMENT_BIT, NULL };
    }
    VkDescriptorSetLayoutCreateInfo layoutInfo = { VK_STRUCTURE_TYPE_DESCRIPTOR_SET_LAYOUT_CREATE_INFO, .bindingCount = bindingCount, .pBindings = bindings };
    VkDescriptorSetLayout setLayout;
    CHECK(vkCreateDescriptorSetLayout(device, &layoutInfo, NULL, &setLayout));
    VkDescriptorPoolSize sizes[3] = { { VK_DESCRIPTOR_TYPE_UNIFORM_BUFFER, 1 }, { VK_DESCRIPTOR_TYPE_SAMPLED_IMAGE, MAX_TEXTURES }, { VK_DESCRIPTOR_TYPE_SAMPLER, MAX_TEXTURES } };
    VkDescriptorPoolCreateInfo descriptorPoolInfo = { VK_STRUCTURE_TYPE_DESCRIPTOR_POOL_CREATE_INFO, .maxSets = 1, .poolSizeCount = 3, .pPoolSizes = sizes };
    VkDescriptorPool descriptorPool;
    CHECK(vkCreateDescriptorPool(device, &descriptorPoolInfo, NULL, &descriptorPool));
    VkDescriptorSetAllocateInfo setInfo = { VK_STRUCTURE_TYPE_DESCRIPTOR_SET_ALLOCATE_INFO, .descriptorPool = descriptorPool, .descriptorSetCount = 1, .pSetLayouts = &setLayout };
    VkDescriptorSet set;
    CHECK(vkAllocateDescriptorSets(device, &setInfo, &set));
    VkDescriptorBufferInfo uboInfo = { ubo, 0, uboSize };
    VkWriteDescriptorSet writes[1 + 2 * MAX_TEXTURES];
    VkDescriptorImageInfo images[2 * MAX_TEXTURES];
    uint32_t writeCount = 0;
    writes[writeCount++] = (VkWriteDescriptorSet){ VK_STRUCTURE_TYPE_WRITE_DESCRIPTOR_SET, .dstSet = set, .dstBinding = m.uboBinding, .descriptorCount = 1,
                                                   .descriptorType = VK_DESCRIPTOR_TYPE_UNIFORM_BUFFER, .pBufferInfo = &uboInfo };
    for (uint32_t i = 0; i < m.textureCount; i++)
    {
        images[2 * i] = (VkDescriptorImageInfo){ VK_NULL_HANDLE, m.textures[i].view, VK_IMAGE_LAYOUT_SHADER_READ_ONLY_OPTIMAL };
        images[2 * i + 1] = (VkDescriptorImageInfo){ m.textures[i].sampler, VK_NULL_HANDLE, VK_IMAGE_LAYOUT_UNDEFINED };
        writes[writeCount++] = (VkWriteDescriptorSet){ VK_STRUCTURE_TYPE_WRITE_DESCRIPTOR_SET, .dstSet = set, .dstBinding = m.textures[i].binding, .descriptorCount = 1,
                                                       .descriptorType = VK_DESCRIPTOR_TYPE_SAMPLED_IMAGE, .pImageInfo = &images[2 * i] };
        writes[writeCount++] = (VkWriteDescriptorSet){ VK_STRUCTURE_TYPE_WRITE_DESCRIPTOR_SET, .dstSet = set, .dstBinding = m.textures[i].samplerBinding, .descriptorCount = 1,
                                                       .descriptorType = VK_DESCRIPTOR_TYPE_SAMPLER, .pImageInfo = &images[2 * i + 1] };
    }
    vkUpdateDescriptorSets(device, writeCount, writes, 0, NULL);

    VkFormat targetFormat = VK_FORMAT_R32G32B32A32_SFLOAT;
    VkImageCreateInfo targetInfo = { VK_STRUCTURE_TYPE_IMAGE_CREATE_INFO, .imageType = VK_IMAGE_TYPE_2D, .format = targetFormat, .extent = { m.width, m.height, 1 },
                                     .mipLevels = 1, .arrayLayers = 1, .samples = VK_SAMPLE_COUNT_1_BIT, .tiling = VK_IMAGE_TILING_OPTIMAL,
                                     .usage = VK_IMAGE_USAGE_COLOR_ATTACHMENT_BIT | VK_IMAGE_USAGE_TRANSFER_SRC_BIT };
    VkImage target;
    CHECK(vkCreateImage(device, &targetInfo, NULL, &target));
    VkMemoryRequirements req;
    vkGetImageMemoryRequirements(device, target, &req);
    VkMemoryAllocateInfo alloc = { VK_STRUCTURE_TYPE_MEMORY_ALLOCATE_INFO, .allocationSize = req.size, .memoryTypeIndex = MemoryType(req.memoryTypeBits, VK_MEMORY_PROPERTY_DEVICE_LOCAL_BIT) };
    VkDeviceMemory targetMemory;
    CHECK(vkAllocateMemory(device, &alloc, NULL, &targetMemory));
    CHECK(vkBindImageMemory(device, target, targetMemory, 0));
    VkImageViewCreateInfo targetView = { VK_STRUCTURE_TYPE_IMAGE_VIEW_CREATE_INFO, .image = target, .viewType = VK_IMAGE_VIEW_TYPE_2D, .format = targetFormat,
                                         .subresourceRange = { VK_IMAGE_ASPECT_COLOR_BIT, 0, 1, 0, 1 } };
    VkImageView targetImageView;
    CHECK(vkCreateImageView(device, &targetView, NULL, &targetImageView));

    VkAttachmentDescription attachment = { 0, targetFormat, VK_SAMPLE_COUNT_1_BIT, VK_ATTACHMENT_LOAD_OP_CLEAR, VK_ATTACHMENT_STORE_OP_STORE,
                                           VK_ATTACHMENT_LOAD_OP_DONT_CARE, VK_ATTACHMENT_STORE_OP_DONT_CARE, VK_IMAGE_LAYOUT_UNDEFINED, VK_IMAGE_LAYOUT_TRANSFER_SRC_OPTIMAL };
    VkAttachmentReference colorRef = { 0, VK_IMAGE_LAYOUT_COLOR_ATTACHMENT_OPTIMAL };
    VkSubpassDescription subpass = { .pipelineBindPoint = VK_PIPELINE_BIND_POINT_GRAPHICS, .colorAttachmentCount = 1, .pColorAttachments = &colorRef };
    VkRenderPassCreateInfo passInfo = { VK_STRUCTURE_TYPE_RENDER_PASS_CREATE_INFO, .attachmentCount = 1, .pAttachments = &attachment, .subpassCount = 1, .pSubpasses = &subpass };
    VkRenderPass renderPass;
    CHECK(vkCreateRenderPass(device, &passInfo, NULL, &renderPass));
    VkFramebufferCreateInfo fbInfo = { VK_STRUCTURE_TYPE_FRAMEBUFFER_CREATE_INFO, .renderPass = renderPass, .attachmentCount = 1, .pAttachments = &targetImageView,
                                       .width = m.width, .height = m.height, .layers = 1 };
    VkFramebuffer framebuffer;
    CHECK(vkCreateFramebuffer(device, &fbInfo, NULL, &framebuffer));

    VkPushConstantRange pushRange = { VK_SHADER_STAGE_VERTEX_BIT, 0, (uint32_t)pushSize };
    VkPipelineLayoutCreateInfo pipelineLayoutInfo = { VK_STRUCTURE_TYPE_PIPELINE_LAYOUT_CREATE_INFO, .setLayoutCount = 1, .pSetLayouts = &setLayout,
                                                      .pushConstantRangeCount = pushSize ? 1 : 0, .pPushConstantRanges = &pushRange };
    VkPipelineLayout pipelineLayout;
    CHECK(vkCreatePipelineLayout(device, &pipelineLayoutInfo, NULL, &pipelineLayout));
    VkPipelineShaderStageCreateInfo stages[2] = {
        { VK_STRUCTURE_TYPE_PIPELINE_SHADER_STAGE_CREATE_INFO, .stage = VK_SHADER_STAGE_VERTEX_BIT, .module = Module(dir, m.vert), .pName = "main" },
        { VK_STRUCTURE_TYPE_PIPELINE_SHADER_STAGE_CREATE_INFO, .stage = VK_SHADER_STAGE_FRAGMENT_BIT, .module = Module(dir, m.frag), .pName = "main" } };
    VkPipelineVertexInputStateCreateInfo vertexInput = { VK_STRUCTURE_TYPE_PIPELINE_VERTEX_INPUT_STATE_CREATE_INFO };
    VkPipelineInputAssemblyStateCreateInfo assembly = { VK_STRUCTURE_TYPE_PIPELINE_INPUT_ASSEMBLY_STATE_CREATE_INFO, .topology = VK_PRIMITIVE_TOPOLOGY_TRIANGLE_LIST };
    VkViewport viewport = { 0, 0, (float)m.width, (float)m.height, 0, 1 };
    VkRect2D scissor = { { 0, 0 }, { m.width, m.height } };
    VkPipelineViewportStateCreateInfo viewportState = { VK_STRUCTURE_TYPE_PIPELINE_VIEWPORT_STATE_CREATE_INFO, .viewportCount = 1, .pViewports = &viewport, .scissorCount = 1, .pScissors = &scissor };
    VkPipelineRasterizationStateCreateInfo raster = { VK_STRUCTURE_TYPE_PIPELINE_RASTERIZATION_STATE_CREATE_INFO, .polygonMode = VK_POLYGON_MODE_FILL, .cullMode = VK_CULL_MODE_NONE, .lineWidth = 1 };
    VkPipelineMultisampleStateCreateInfo multisample = { VK_STRUCTURE_TYPE_PIPELINE_MULTISAMPLE_STATE_CREATE_INFO, .rasterizationSamples = VK_SAMPLE_COUNT_1_BIT };
    VkPipelineColorBlendAttachmentState blendAttachment = { .colorWriteMask = 0xF };
    VkPipelineColorBlendStateCreateInfo blend = { VK_STRUCTURE_TYPE_PIPELINE_COLOR_BLEND_STATE_CREATE_INFO, .attachmentCount = 1, .pAttachments = &blendAttachment };
    VkGraphicsPipelineCreateInfo pipelineInfo = { VK_STRUCTURE_TYPE_GRAPHICS_PIPELINE_CREATE_INFO, .stageCount = 2, .pStages = stages, .pVertexInputState = &vertexInput,
                                                  .pInputAssemblyState = &assembly, .pViewportState = &viewportState, .pRasterizationState = &raster,
                                                  .pMultisampleState = &multisample, .pColorBlendState = &blend, .layout = pipelineLayout, .renderPass = renderPass };
    VkPipeline pipeline;
    CHECK(vkCreateGraphicsPipelines(device, VK_NULL_HANDLE, 1, &pipelineInfo, NULL, &pipeline));

    VkDeviceSize outSize = (VkDeviceSize)m.width * m.height * 16;
    VkBuffer readback;
    VkDeviceMemory readbackMemory;
    MakeBuffer(outSize, VK_BUFFER_USAGE_TRANSFER_DST_BIT, &readback, &readbackMemory);

    VkCommandBuffer cmd = BeginOnce();
    VkClearValue clear = { .color = { { 0, 0, 0, 1 } } };
    VkRenderPassBeginInfo begin = { VK_STRUCTURE_TYPE_RENDER_PASS_BEGIN_INFO, .renderPass = renderPass, .framebuffer = framebuffer,
                                    .renderArea = { { 0, 0 }, { m.width, m.height } }, .clearValueCount = 1, .pClearValues = &clear };
    vkCmdBeginRenderPass(cmd, &begin, VK_SUBPASS_CONTENTS_INLINE);
    vkCmdBindPipeline(cmd, VK_PIPELINE_BIND_POINT_GRAPHICS, pipeline);
    vkCmdBindDescriptorSets(cmd, VK_PIPELINE_BIND_POINT_GRAPHICS, pipelineLayout, 0, 1, &set, 0, NULL);
    if (pushSize) vkCmdPushConstants(cmd, pipelineLayout, VK_SHADER_STAGE_VERTEX_BIT, 0, (uint32_t)pushSize, pushData);
    vkCmdDraw(cmd, 3, 1, 0, 0);
    vkCmdEndRenderPass(cmd);
    VkBufferImageCopy copy = { .imageSubresource = { VK_IMAGE_ASPECT_COLOR_BIT, 0, 0, 1 }, .imageExtent = { m.width, m.height, 1 } };
    vkCmdCopyImageToBuffer(cmd, target, VK_IMAGE_LAYOUT_TRANSFER_SRC_OPTIMAL, readback, 1, &copy);
    EndOnce(cmd);

    CHECK(vkMapMemory(device, readbackMemory, 0, outSize, 0, &mapped));
    char path[1100];
    snprintf(path, sizeof path, "%s/%s", dir, m.out);
    FILE *f = fopen(path, "wb");
    if (!f || fwrite(mapped, 1, outSize, f) != outSize) { fprintf(stderr, "sky-bench host: cannot write %s\n", path); return 1; }
    fclose(f);
    vkUnmapMemory(device, readbackMemory);
    vkDestroyDevice(device, NULL);
    vkDestroyInstance(instance, NULL);
    return 0;
}

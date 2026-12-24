// What a compiled shader asks of a graphics card, with no card here (#1647): Mesa's own compiler for AMD's cards (RADV, told by RADV_FORCE_FAMILY which card to stand for) builds the pipeline and says its instructions, registers and spills. Usage: cost <vert.spv> <frag.spv> <how many pictures it writes> <has a mesh 0|1> [<binding>:u|i|s|c ...]
#include <stdio.h>
#include <stdlib.h>
#include <string.h>
#include <vulkan/vulkan.h>

#define OK(x) do { VkResult r = (x); if (r != VK_SUCCESS) { fprintf(stderr, "%s: %d\n", #x, r); exit(1); } } while (0)

static VkShaderModule module_of(VkDevice d, const char *path)
{
    FILE *f = fopen(path, "rb");
    if (!f) { fprintf(stderr, "no %s\n", path); exit(1); }
    fseek(f, 0, SEEK_END);
    long n = ftell(f);
    rewind(f);
    uint32_t *code = malloc(n);
    if (fread(code, 1, n, f) != (size_t)n) exit(1);
    fclose(f);
    VkShaderModuleCreateInfo i = { VK_STRUCTURE_TYPE_SHADER_MODULE_CREATE_INFO, .codeSize = n, .pCode = code };
    VkShaderModule m;
    OK(vkCreateShaderModule(d, &i, NULL, &m));
    return m;
}

int main(int argc, char **argv)
{
    if (argc < 5) return 2;
    int outputs = atoi(argv[3]), mesh = atoi(argv[4]), bindings = argc - 5;
    VkApplicationInfo app = { VK_STRUCTURE_TYPE_APPLICATION_INFO, .apiVersion = VK_API_VERSION_1_3 };
    VkInstanceCreateInfo ici = { VK_STRUCTURE_TYPE_INSTANCE_CREATE_INFO, .pApplicationInfo = &app };
    VkInstance instance;
    OK(vkCreateInstance(&ici, NULL, &instance));
    uint32_t n = 1;
    VkPhysicalDevice gpu;
    vkEnumeratePhysicalDevices(instance, &n, &gpu);
    if (n == 0) { fprintf(stderr, "no card to stand for\n"); return 1; }
    VkPhysicalDeviceProperties props;
    vkGetPhysicalDeviceProperties(gpu, &props);
    float one = 1.0f;
    VkDeviceQueueCreateInfo q = { VK_STRUCTURE_TYPE_DEVICE_QUEUE_CREATE_INFO, .queueCount = 1, .pQueuePriorities = &one };
    VkPhysicalDevicePipelineExecutablePropertiesFeaturesKHR stats = { VK_STRUCTURE_TYPE_PHYSICAL_DEVICE_PIPELINE_EXECUTABLE_PROPERTIES_FEATURES_KHR, .pipelineExecutableInfo = VK_TRUE };
    VkPhysicalDeviceVulkan13Features v13 = { VK_STRUCTURE_TYPE_PHYSICAL_DEVICE_VULKAN_1_3_FEATURES, &stats, .dynamicRendering = VK_TRUE, .shaderDemoteToHelperInvocation = VK_TRUE };
    VkPhysicalDeviceVulkan12Features v12 = { VK_STRUCTURE_TYPE_PHYSICAL_DEVICE_VULKAN_1_2_FEATURES, &v13, .shaderFloat16 = VK_TRUE };
    VkPhysicalDeviceFeatures2 f = { VK_STRUCTURE_TYPE_PHYSICAL_DEVICE_FEATURES_2, &v12, .features = { .shaderInt16 = VK_TRUE } };
    const char *ext[] = { VK_KHR_PIPELINE_EXECUTABLE_PROPERTIES_EXTENSION_NAME };
    VkDeviceCreateInfo dci = { VK_STRUCTURE_TYPE_DEVICE_CREATE_INFO, &f, .queueCreateInfoCount = 1, .pQueueCreateInfos = &q, .enabledExtensionCount = 1, .ppEnabledExtensionNames = ext };
    VkDevice d;
    OK(vkCreateDevice(gpu, &dci, NULL, &d));

    VkDescriptorSetLayoutBinding b[128];
    for (int k = 0; k < bindings; k++) {
        char kind;
        unsigned at;
        if (sscanf(argv[5 + k], "%u:%c", &at, &kind) != 2) return 2;
        VkDescriptorType type = kind == 'u' ? VK_DESCRIPTOR_TYPE_UNIFORM_BUFFER : kind == 'c' ? VK_DESCRIPTOR_TYPE_COMBINED_IMAGE_SAMPLER : kind == 'i' ? VK_DESCRIPTOR_TYPE_SAMPLED_IMAGE : VK_DESCRIPTOR_TYPE_SAMPLER;
        b[k] = (VkDescriptorSetLayoutBinding){ at, type, 1, VK_SHADER_STAGE_ALL_GRAPHICS, NULL };
    }
    VkDescriptorSetLayoutCreateInfo sl = { VK_STRUCTURE_TYPE_DESCRIPTOR_SET_LAYOUT_CREATE_INFO, .bindingCount = bindings, .pBindings = b };
    VkDescriptorSetLayout set;
    OK(vkCreateDescriptorSetLayout(d, &sl, NULL, &set));
    VkPushConstantRange push = { VK_SHADER_STAGE_ALL_GRAPHICS, 0, 128 };
    VkPipelineLayoutCreateInfo pl = { VK_STRUCTURE_TYPE_PIPELINE_LAYOUT_CREATE_INFO, .setLayoutCount = 1, .pSetLayouts = &set, .pushConstantRangeCount = 1, .pPushConstantRanges = &push };
    VkPipelineLayout layout;
    OK(vkCreatePipelineLayout(d, &pl, NULL, &layout));

    VkPipelineShaderStageCreateInfo stages[] = {
        { VK_STRUCTURE_TYPE_PIPELINE_SHADER_STAGE_CREATE_INFO, .stage = VK_SHADER_STAGE_VERTEX_BIT, .module = module_of(d, argv[1]), .pName = "main" },
        { VK_STRUCTURE_TYPE_PIPELINE_SHADER_STAGE_CREATE_INFO, .stage = VK_SHADER_STAGE_FRAGMENT_BIT, .module = module_of(d, argv[2]), .pName = "main" },
    };
    VkVertexInputBindingDescription vb = { 0, 16, VK_VERTEX_INPUT_RATE_VERTEX };
    VkVertexInputAttributeDescription va = { 0, 0, VK_FORMAT_R32G32B32A32_SFLOAT, 0 };
    VkPipelineVertexInputStateCreateInfo vi = { VK_STRUCTURE_TYPE_PIPELINE_VERTEX_INPUT_STATE_CREATE_INFO, .vertexBindingDescriptionCount = mesh, .pVertexBindingDescriptions = &vb, .vertexAttributeDescriptionCount = mesh, .pVertexAttributeDescriptions = &va };
    VkPipelineInputAssemblyStateCreateInfo ia = { VK_STRUCTURE_TYPE_PIPELINE_INPUT_ASSEMBLY_STATE_CREATE_INFO, .topology = VK_PRIMITIVE_TOPOLOGY_TRIANGLE_LIST };
    VkViewport port = { 0, 0, 1280, 720, 0, 1 };
    VkRect2D cut = { { 0, 0 }, { 1280, 720 } };
    VkPipelineViewportStateCreateInfo vp = { VK_STRUCTURE_TYPE_PIPELINE_VIEWPORT_STATE_CREATE_INFO, .viewportCount = 1, .pViewports = &port, .scissorCount = 1, .pScissors = &cut };
    VkPipelineRasterizationStateCreateInfo rs = { VK_STRUCTURE_TYPE_PIPELINE_RASTERIZATION_STATE_CREATE_INFO, .lineWidth = 1.0f };
    VkPipelineMultisampleStateCreateInfo ms = { VK_STRUCTURE_TYPE_PIPELINE_MULTISAMPLE_STATE_CREATE_INFO, .rasterizationSamples = VK_SAMPLE_COUNT_1_BIT };
    VkPipelineDepthStencilStateCreateInfo ds = { VK_STRUCTURE_TYPE_PIPELINE_DEPTH_STENCIL_STATE_CREATE_INFO };
    VkPipelineColorBlendAttachmentState blend[4];
    VkFormat formats[4];
    for (int k = 0; k < 4; k++) {
        blend[k] = (VkPipelineColorBlendAttachmentState){ .colorWriteMask = 15 };
        formats[k] = VK_FORMAT_R16G16B16A16_SFLOAT;
    }
    VkPipelineColorBlendStateCreateInfo cb = { VK_STRUCTURE_TYPE_PIPELINE_COLOR_BLEND_STATE_CREATE_INFO, .attachmentCount = outputs, .pAttachments = blend };
    VkPipelineRenderingCreateInfo into = { VK_STRUCTURE_TYPE_PIPELINE_RENDERING_CREATE_INFO, .colorAttachmentCount = outputs, .pColorAttachmentFormats = formats };
    VkGraphicsPipelineCreateInfo g = { VK_STRUCTURE_TYPE_GRAPHICS_PIPELINE_CREATE_INFO, &into, VK_PIPELINE_CREATE_CAPTURE_STATISTICS_BIT_KHR, 2, stages, &vi, &ia, NULL, &vp, &rs, &ms, &ds, &cb, NULL, layout };
    VkPipeline p;
    OK(vkCreateGraphicsPipelines(d, VK_NULL_HANDLE, 1, &g, NULL, &p));

    PFN_vkGetPipelineExecutablePropertiesKHR parts_of = (void *)vkGetDeviceProcAddr(d, "vkGetPipelineExecutablePropertiesKHR");
    PFN_vkGetPipelineExecutableStatisticsKHR stats_of = (void *)vkGetDeviceProcAddr(d, "vkGetPipelineExecutableStatisticsKHR");
    VkPipelineInfoKHR pi = { VK_STRUCTURE_TYPE_PIPELINE_INFO_KHR, .pipeline = p };
    VkPipelineExecutablePropertiesKHR parts[8];
    for (int k = 0; k < 8; k++) parts[k] = (VkPipelineExecutablePropertiesKHR){ VK_STRUCTURE_TYPE_PIPELINE_EXECUTABLE_PROPERTIES_KHR };
    uint32_t count = 8;
    OK(parts_of(d, &pi, &count, parts));
    for (uint32_t k = 0; k < count; k++) {
        if (!(parts[k].stages & VK_SHADER_STAGE_FRAGMENT_BIT)) continue;
        VkPipelineExecutableInfoKHR ei = { VK_STRUCTURE_TYPE_PIPELINE_EXECUTABLE_INFO_KHR, .pipeline = p, .executableIndex = k };
        VkPipelineExecutableStatisticKHR s[64];
        for (int j = 0; j < 64; j++) s[j] = (VkPipelineExecutableStatisticKHR){ VK_STRUCTURE_TYPE_PIPELINE_EXECUTABLE_STATISTIC_KHR };
        uint32_t m = 64;
        OK(stats_of(d, &ei, &m, s));
        printf("{\"card\": \"%s\", \"pixels at once\": %u", props.deviceName, parts[k].subgroupSize);
        for (uint32_t j = 0; j < m; j++) {
            if (s[j].format == VK_PIPELINE_EXECUTABLE_STATISTIC_FORMAT_UINT64_KHR) printf(", \"%s\": %llu", s[j].name, (unsigned long long)s[j].value.u64);
            else if (s[j].format == VK_PIPELINE_EXECUTABLE_STATISTIC_FORMAT_FLOAT64_KHR) printf(", \"%s\": %g", s[j].name, s[j].value.f64);
        }
        printf("}\n");
    }
    return 0;
}

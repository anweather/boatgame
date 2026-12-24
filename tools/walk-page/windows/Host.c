// The small Windows program that asks a browser's own way to Direct3D 11 (ANGLE, av_libglesv2.dll, with Microsoft's d3dcompiler_47.dll beside it) whether it can draw with a page's shaders: run by Wine for windows.mjs, which builds it. The answer's file and a file of names in, a name a line without its .vert or .frag; a line for each out: the name, 1 or 0 for drawn or not, the seconds it took, and what went wrong. Each is linked and drawn with once in a context of its own, as WebGL asks for it: the compiler is asked for the last time at the first draw, not at the link.
#include <windows.h>
#include <stddef.h>
#include <stdio.h>
#include <stdlib.h>
#include <string.h>

typedef PROC(WINAPI *Finder)(const char *);
static HMODULE library;
static Finder finder;
static char wrong[4096];

static PROC Found(const char *name)
{
    PROC found = GetProcAddress(library, name);
    if (found == NULL && finder != NULL) found = finder(name);
    if (found == NULL) { fprintf(stderr, "no %s\n", name); exit(4); }
    return found;
}

#define ASK(result, name, ...) ((result(WINAPI *)(__VA_ARGS__))(void *)Found(name))

static char *Read(const char *name, const char *kind)
{
    char path[2048];
    snprintf(path, sizeof path, "%s%s", name, kind);
    FILE *file = fopen(path, "rb");
    if (file == NULL) { fprintf(stderr, "no %s\n", path); exit(5); }
    fseek(file, 0, SEEK_END);
    long length = ftell(file);
    rewind(file);
    char *text = malloc(length + 1);
    text[fread(text, 1, length, file)] = 0;
    fclose(file);
    return text;
}

static void Wrong(const char *said)
{
    size_t at = strlen(wrong);
    for (; *said && at < sizeof wrong - 2; said++) wrong[at++] = *said < ' ' ? ' ' : *said;
    wrong[at++] = ' ';
    wrong[at] = 0;
}

static void WINAPI Said(unsigned from, unsigned kind, unsigned id, unsigned weight, int length, const char *text, const void *own)
{
    if (kind == 0x824C) Wrong(text);
}

static unsigned Shader(unsigned kind, const char *text)
{
    unsigned shader = ASK(unsigned, "glCreateShader", unsigned)(kind);
    int fine = 0;
    char said[1024] = "";
    ASK(void, "glShaderSource", unsigned, int, const char **, const int *)(shader, 1, &text, NULL);
    ASK(void, "glCompileShader", unsigned)(shader);
    ASK(void, "glGetShaderiv", unsigned, unsigned, int *)(shader, 0x8B81, &fine);
    if (!fine) { ASK(void, "glGetShaderInfoLog", unsigned, int, int *, char *)(shader, sizeof said, NULL, said); Wrong(said); }
    return shader;
}

static void Handed(unsigned program)
{
    int count = 0, size, unit = 0;
    unsigned kind;
    char name[256];
    ASK(void, "glGetProgramiv", unsigned, unsigned, int *)(program, 0x8B86, &count);
    for (int i = 0; i < count; i++)
    {
        ASK(void, "glGetActiveUniform", unsigned, unsigned, int, int *, int *, unsigned *, char *)(program, i, sizeof name, NULL, &size, &kind, name);
        BOOL image = kind == 0x8B5E || kind == 0x8B5F || kind == 0x8B60 || kind == 0x8B62 || kind == 0x8DC1 || kind == 0x8DC4;
        if (!image) continue;
        int units[32];
        for (int k = 0; k < size && k < 32; k++) units[k] = unit++;
        ASK(void, "glUniform1iv", int, int, const int *)(ASK(int, "glGetUniformLocation", unsigned, const char *)(program, name), size, units);
    }
    ASK(void, "glGetProgramiv", unsigned, unsigned, int *)(program, 0x8B89, &count);
    for (int i = 0; i < count; i++)
    {
        ASK(void, "glGetActiveAttrib", unsigned, unsigned, int, int *, int *, unsigned *, char *)(program, i, sizeof name, NULL, &size, &kind, name);
        int at = ASK(int, "glGetAttribLocation", unsigned, const char *)(program, name);
        if (at < 0) continue;
        if (kind == 0x1404 || (kind >= 0x8B53 && kind <= 0x8B55)) ASK(void, "glVertexAttribI4i", unsigned, int, int, int, int)(at, 0, 0, 0, 0);
        if (kind == 0x1405 || (kind >= 0x8DC6 && kind <= 0x8DC8)) ASK(void, "glVertexAttribI4ui", unsigned, unsigned, unsigned, unsigned, unsigned)(at, 0, 0, 0, 0);
    }
}

static void Filled(unsigned program)
{
    int count = 0;
    static const char zeros[65536];
    ASK(void, "glGetProgramiv", unsigned, unsigned, int *)(program, 0x8A36, &count);
    for (int i = 0; i < count; i++)
    {
        unsigned buffer = 0;
        ASK(void, "glGenBuffers", int, unsigned *)(1, &buffer);
        ASK(void, "glUniformBlockBinding", unsigned, unsigned, unsigned)(program, i, i);
        ASK(void, "glBindBufferBase", unsigned, unsigned, unsigned)(0x8A11, i, buffer);
        ASK(void, "glBufferData", unsigned, ptrdiff_t, const void *, unsigned)(0x8A11, sizeof zeros, zeros, 0x88E4);
    }
}

static BOOL Drawn(const char *name)
{
    int fine = 0;
    const unsigned none = 0;
    const char *paints = Read(name, ".frag");
    char said[2048] = "";
    unsigned program = ASK(unsigned, "glCreateProgram", void)();
    ASK(void, "glAttachShader", unsigned, unsigned)(program, Shader(0x8B31, Read(name, ".vert")));
    ASK(void, "glAttachShader", unsigned, unsigned)(program, Shader(0x8B30, paints));
    ASK(void, "glLinkProgram", unsigned)(program);
    ASK(void, "glGetProgramiv", unsigned, unsigned, int *)(program, 0x8B82, &fine);
    if (!fine) { ASK(void, "glGetProgramInfoLog", unsigned, int, int *, char *)(program, sizeof said, NULL, said); Wrong("not linked:"); Wrong(said); return FALSE; }
    ASK(void, "glUseProgram", unsigned)(program);
    Handed(program);
    Filled(program);
    if (strstr(paints, "\nout ") == NULL) ASK(void, "glDrawBuffers", int, const unsigned *)(1, &none);
    ASK(void, "glDrawArrays", unsigned, int, int)(4, 0, 3);
    unsigned error = ASK(unsigned, "glGetError", void)();
    if (error) { snprintf(said, sizeof said, "(the draw gave %x)", error); Wrong(said); }
    return error == 0;
}

int main(int count, char **words)
{
    if (count != 3) return 2;
    library = LoadLibraryA("av_libglesv2.dll");
    if (library == NULL) return 3;
    finder = (Finder)(void *)GetProcAddress(library, "EGL_GetProcAddress");
    const int way[] = { 0x3203, 0x3208, 0x3038 }, wanted[] = { 0x3033, 1, 0x3040, 0x40, 0x3024, 8, 0x3025, 24, 0x3038 }, web[] = { 0x3098, 3, 0x33AC, 1, 0x3453, 1, 0x31B0, 1, 0x3038 }, small[] = { 0x3057, 64, 0x3056, 64, 0x3038 };
    void *display = ASK(void *, "eglGetPlatformDisplayEXT", int, void *, const int *)(0x3202, NULL, way), *config = NULL;
    int configs = 0;
    if (!ASK(int, "eglInitialize", void *, int *, int *)(display, NULL, NULL) || !ASK(int, "eglChooseConfig", void *, const int *, void **, int, int *)(display, wanted, &config, 1, &configs) || configs == 0) return 6;
    void *surface = ASK(void *, "eglCreatePbufferSurface", void *, void *, const int *)(display, config, small);
    FILE *answer = fopen(words[1], "wb"), *names = fopen(words[2], "rb");
    char name[2048];
    while (fgets(name, sizeof name, names))
    {
        name[strcspn(name, "\r\n")] = 0;
        void *context = ASK(void *, "eglCreateContext", void *, void *, void *, const int *)(display, config, NULL, web);
        if (context == NULL || !ASK(int, "eglMakeCurrent", void *, void *, void *, void *)(display, surface, surface, context)) return 7;
        ASK(void, "glEnable", unsigned)(0x92E0);
        ASK(void, "glEnable", unsigned)(0x8242);
        ASK(void, "glDebugMessageCallbackKHR", void *, const void *)((void *)Said, NULL);
        wrong[0] = 0;
        ULONGLONG began = GetTickCount64();
        BOOL drawn = Drawn(name);
        fprintf(answer, "%s\t%d\t%.1f\t%s\n", name, drawn, (GetTickCount64() - began) / 1000.0, drawn ? "" : wrong);
        fflush(answer);
        ASK(int, "eglMakeCurrent", void *, void *, void *, void *)(display, NULL, NULL, NULL);
        ASK(int, "eglDestroyContext", void *, void *)(display, context);
    }
    fclose(answer);
    TerminateProcess(GetCurrentProcess(), 0);
    return 0;
}

// The small Windows program that asks Unity's older shader compiler (d3dcompiler_47.dll) from Linux, run by Wine for unity-compile (older.mjs builds it, Shaders.cs starts one a variant): the compiler, the expanded text, the entry, the shader model, the flags and the answer's file in. The answer is a line, 1 or 0 for compiled or not and the seconds of the processor it took, then the compiler's words. It says nothing on its standard output: Wine's own servers take a pipe over from whoever starts them and hold it open, and the asker would wait for them.
#include <windows.h>
#include <stdio.h>
#include <stdlib.h>

typedef struct Blob Blob;
typedef struct
{
    HRESULT(WINAPI *query)(Blob *, const void *, void **);
    ULONG(WINAPI *hold)(Blob *);
    ULONG(WINAPI *release)(Blob *);
    void *(WINAPI *data)(Blob *);
    SIZE_T(WINAPI *size)(Blob *);
} Table;
struct Blob
{
    Table *table;
};
typedef HRESULT(WINAPI *Compiler)(const void *, SIZE_T, const char *, const void *, void *, const char *, const char *, UINT, UINT, Blob **, Blob **);
typedef struct
{
    Compiler compile;
    char *text, *entry, *model, *answer;
    SIZE_T length;
    UINT flags;
} Asked;

static double Seconds(void)
{
    FILETIME began, ended, kernel, user;
    GetProcessTimes(GetCurrentProcess(), &began, &ended, &kernel, &user);
    return (4294967296.0 * ((double)user.dwHighDateTime + kernel.dwHighDateTime) + user.dwLowDateTime + kernel.dwLowDateTime) * 1e-7;
}

static DWORD WINAPI Answer(void *given)
{
    Asked *asked = given;
    Blob *code = NULL, *said = NULL;
    HRESULT got = asked->compile(asked->text, asked->length, "expanded.hlsl", NULL, NULL, asked->entry, asked->model, asked->flags, 0, &code, &said);
    FILE *file = fopen(asked->answer, "wb");
    fprintf(file, "%d %.1f\n", got == 0, Seconds());
    if (said != NULL) fwrite(said->table->data(said), 1, strnlen(said->table->data(said), said->table->size(said)), file);
    else if (got != 0) fprintf(file, "error: the older compiler gave %08lx\n", (unsigned long)got);
    fclose(file);
    TerminateProcess(GetCurrentProcess(), 0);
    return 0;
}

int main(int count, char **words)
{
    if (count != 7) return 2;
    HMODULE compiler = LoadLibraryA(words[1]);
    FILE *file = fopen(words[2], "rb");
    if (compiler == NULL || file == NULL) return 3;
    Asked asked = { (Compiler)(void *)GetProcAddress(compiler, "D3DCompile"), NULL, words[3], words[4], words[6], 0, strtoul(words[5], NULL, 0) };
    fseek(file, 0, SEEK_END);
    asked.length = ftell(file);
    rewind(file);
    asked.text = malloc(asked.length + 1);
    asked.length = fread(asked.text, 1, asked.length, file);
    HANDLE thread = CreateThread(NULL, 256u << 20, Answer, &asked, STACK_SIZE_PARAM_IS_A_RESERVATION, NULL);
    WaitForSingleObject(thread, INFINITE);
    return 4;
}

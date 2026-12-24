// Asks Microsoft's older shader compiler (d3dcompiler_47.dll, the one Unity uses for Windows and, by way of it, for the Mac) about one text, for unity-compile on Linux: run by Wine (older.mjs), given the compiler's file, the text's file, the entry and the model, with the flags Unity gives. It says what the compiler says, and ends 0 when the text compiles, on a thread with room for the clouds' march.
#include <stdio.h>
#include <stdlib.h>
#include <windows.h>

typedef struct Blob Blob;
typedef struct { void *query; ULONG(WINAPI *hold)(Blob *); ULONG(WINAPI *release)(Blob *); void *(WINAPI *data)(Blob *); SIZE_T(WINAPI *size)(Blob *); } BlobFace;
struct Blob { BlobFace *face; };
typedef HRESULT(WINAPI *Compile)(const void *, SIZE_T, const char *, void *, void *, const char *, const char *, UINT, UINT, Blob **, Blob **);

static Compile compile;
static char **given;
static int ended = 3;

static DWORD WINAPI Asked(void *unused)
{
    FILE *file = fopen(given[2], "rb");
    if (!file) return 0;
    fseek(file, 0, SEEK_END);
    long length = ftell(file);
    rewind(file);
    char *text = malloc(length + 1);
    length = (long)fread(text, 1, length, file);
    fclose(file);
    Blob *code = NULL, *said = NULL;
    HRESULT got = compile(text, length, "expanded.hlsl", NULL, NULL, given[3], given[4], 0x9000, 0, &code, &said);
    if (said) fwrite(said->face->data(said), 1, said->face->size(said), stdout);
    if (FAILED(got) && !said) printf("error: the older compiler gave %08lx\n", (unsigned long)got);
    fflush(stdout);
    ended = SUCCEEDED(got) ? 0 : 1;
    return 0;
}

int main(int count, char **words)
{
    given = words;
    HMODULE library = count == 5 ? LoadLibraryA(words[1]) : NULL;
    compile = library ? (Compile)(void *)GetProcAddress(library, "D3DCompile") : NULL;
    if (!compile) { printf("error: no older compiler\n"); return 2; }
    WaitForSingleObject(CreateThread(NULL, 255 << 20, Asked, NULL, STACK_SIZE_PARAM_IS_A_RESERVATION, NULL), INFINITE);
    return ended;
}

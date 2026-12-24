// One shader read by Microsoft's own compiler (d3dcompiler_47.dll beside this program) as a browser on Windows has it read: fxc.exe <shader> [strict] prints the seconds, its size and what went wrong. Built and run under Wine by fxc.mjs.
#include <windows.h>
#include <d3dcompiler.h>
#include <cstdio>
#include <string>

typedef HRESULT(WINAPI *Compiles)(LPCVOID, SIZE_T, LPCSTR, const D3D_SHADER_MACRO*, ID3DInclude*, LPCSTR, LPCSTR, UINT, UINT, ID3DBlob**, ID3DBlob**);

int main(int many, char** asked) {
  std::string text;
  char part[65536];
  FILE* from = fopen(asked[1], "rb");
  for (size_t got; (got = fread(part, 1, sizeof part, from));) text.append(part, got);
  fclose(from);
  Compiles compiles = (Compiles)(void*)GetProcAddress(LoadLibraryA("d3dcompiler_47_ms.dll"), "D3DCompile");
  if (!compiles) return printf("no compiler\n"), 2;
  ID3DBlob *code = nullptr, *said = nullptr;
  DWORD began = GetTickCount();
  HRESULT done = compiles(text.data(), text.size(), "shader", nullptr, nullptr, "main", "ps_5_0", D3DCOMPILE_OPTIMIZATION_LEVEL2 | (many > 2 ? D3DCOMPILE_IEEE_STRICTNESS : 0), 0, &code, &said);
  printf("%.1f %lu\n", (GetTickCount() - began) / 1000.0, code ? (unsigned long)code->GetBufferSize() : 0ul);
  if (FAILED(done)) printf("%s\n", said ? (char*)said->GetBufferPointer() : "it failed");
  return FAILED(done);
}

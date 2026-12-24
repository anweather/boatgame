// A page's fragment shader said in Direct3D's language by the browser's own translator (ANGLE), as Chrome and Edge do it on Windows: angle <shader.glsl> prints it, with the places its caller fills still marked @@. Built by fxc.mjs from a checkout of ANGLE.
#include "GLSLANG/ShaderLang.h"
#include <cstdio>
#include <fstream>
#include <iostream>
#include <iterator>
#include <string>

int main(int, char** asked) {
  std::ifstream from(asked[1]);
  std::string text((std::istreambuf_iterator<char>(from)), {});
  sh::Initialize();
  ShBuiltInResources limits;
  sh::InitBuiltInResources(&limits);
  limits.MaxDrawBuffers = 8;
  limits.FragmentPrecisionHigh = 1;
  limits.MaxTextureImageUnits = 16;
  limits.MaxCombinedTextureImageUnits = 32;
  const unsigned fragment = 0x8B30;
  ShHandle translator = sh::ConstructCompiler(fragment, SH_WEBGL2_SPEC, SH_HLSL_4_1_OUTPUT, &limits);
  ShCompileOptions options{};
  options.objectCode = true;
  options.initializeUninitializedLocals = true;
  options.initOutputVariables = true;
  const char* told = text.c_str();
  if (!sh::Compile(translator, &told, 1, options)) return fprintf(stderr, "%s\n", sh::GetInfoLog(translator).c_str()), 1;
  std::cout << sh::GetObjectCode(translator);
}

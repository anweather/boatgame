// A shader's keyword stands in one declaration of a pass: Unity 6 calls one asked for in two (once for the vertex stage and once for the fragment stage, say) an error, multiplies the forms by both, and the build is refused (30 December 2026: the cliffs, the spray and the cut leaf).
const declares = /^[ \t]*#pragma[ \t]+(?:multi_compile|shader_feature)(?:_local)?(?:_(?:vertex|fragment|hull|domain|geometry|raytracing))?(?:_local)?[ \t]+([^\n]*)/gm;

export function wordsTwiceFindings(texts) {
  const errors = [];
  for (const [path, text] of texts) {
    if (!path.endsWith('.shader')) continue;
    for (const pass of text.split(/\bHLSLPROGRAM\b/).slice(1)) {
      const met = new Set(), twice = new Set();
      for (const [, line] of pass.split(/\bENDHLSL\b/)[0].matchAll(declares)) {
        const words = new Set(line.split('//')[0].trim().split(/\s+/).filter((w) => !/^_+$/.test(w)));
        for (const w of words) (met.has(w) ? twice : met).add(w);
      }
      if (twice.size > 0) errors.push(`${path}: ${[...twice].join(', ')} in more than one declaration of a pass: Unity refuses the build; ask for each once, for both stages`);
    }
  }
  return errors;
}

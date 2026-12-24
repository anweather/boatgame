// The cut leaves' shader (Look/Shaders/CutLeaf.shader) as the benches draw it, which draw each pixel several times over in place of taking samples of it: a share of an edge covered (AlphaToMask) is turned into so many of a pixel's four small ones kept.
export function said(text, swaps) {
  return swaps.reduce((s, [from, to]) => {
    if (!s.includes(from)) throw new Error(`the cut leaves' shader no longer says ${from}`);
    return s.replace(from, to);
  }, text);
}

export const sampledCut = (text) => said(text, [
  ['return half4(rgb, cover);', 'float2 benchCell = fmod(floor(input.positionCS.xy), 2.0);\n                if (_BenchSamples > 0.5) clip(cover - (benchCell.x + 2.0 * abs(benchCell.x - benchCell.y) + 0.5) * 0.25);\n                return half4(rgb, 1.0);'],
  ['max(fwidth(a), 0.0001)', 'max(fwidth(a) * _BenchFine, 0.0001)'],
  ['static const float CutSteps', 'float _BenchFine, _BenchSamples;\n        static const float CutSteps'],
]);

// What the renderer's settings hold (C150's near shadows, B405's anti-aliasing): the numbers in the PC's pipeline asset that say how every player's game looks and what it costs, kept here so that a tool's leftover cannot be committed for a choice. On 2026-12-23 a town's walking tool had set the shadows' range to 260 m and was cut short; the Editor saved it, a commit carried it, and every near shadow was five times as coarse and the frame 2 to 3 ms dearer until it was found by the clock. A number changed on purpose is changed here too, in the same commit.
export const PipelineFile = 'unity/Assets/Settings/PC_RPAsset.asset';

export const kept = {
  m_ShadowDistance: '50',
  m_ShadowCascadeCount: '4',
  m_Cascade4Split: '{x: 0.08, y: 0.24, z: 0.5}',
  m_MainLightShadowmapResolution: '4096',
  m_ShadowDepthBias: '0.1',
  m_ShadowNormalBias: '0.3',
  m_SoftShadowQuality: '3',
  m_AdditionalLightsPerObjectLimit: '4',
  m_AdditionalLightsShadowmapResolution: '2048',
  m_MSAA: '4',
  m_RenderScale: '1',
  m_SupportsHDR: '1',
};

export function pipelineFindings(text) {
  const errors = [], rows = text.split('\n');
  for (const [name, value] of Object.entries(kept)) {
    const at = rows.findIndex((r) => r.trim().startsWith(name + ':'));
    const has = at < 0 ? 'nothing' : rows[at].slice(rows[at].indexOf(':') + 1).trim();
    if (has !== value) errors.push(`${PipelineFile}:${at + 1}: the renderer's settings: ${name} is ${has}, kept at ${value} (tools/work/rules/pipeline.mjs). If the Editor or a tool left it, put the file back (git checkout -- ${PipelineFile}); if it is meant, change it there too`);
  }
  return { errors };
}

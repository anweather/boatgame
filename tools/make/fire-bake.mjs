#!/usr/bin/env node
// The baked fire's flipbooks (X37, X41): builds core/FireBake, bakes each fire recipe (the torch, the bonfire, the meadow's wall, the ship's fire) into its 8x8 sheets in unity/Assets/Resources/Fire/ ("Fire <name>.png", "Fire <name> motion.png", each with its import settings, a 4096 sheet for the torch's and the bonfire's 512 px frames, the motion sheets taken into the game at half their size), and with --preview pictures them by the game's fire ramp (FireHeat) onto black and films them with ffmpeg when it is on the path.
import { execFileSync, spawnSync } from 'node:child_process';
import { createHash } from 'node:crypto';
import { readdirSync, rmSync, writeFileSync } from 'node:fs';
import path from 'node:path';
import { fileURLToPath } from 'node:url';

export const root = path.resolve(path.dirname(fileURLToPath(import.meta.url)), '..', '..');
export const textures = path.join(root, 'unity', 'Assets', 'Resources', 'Fire');
export const pictures = path.join(root, 'unity', 'Builds', 'pictures', 'X37');
export const fires = { torch: 2, bonfire: 4, meadow: 3, ship: 4 };
export const sheetSizes = { torch: 4096, bonfire: 4096, meadow: 2048, ship: 2048 };
export const shippedSize = (name, motion) => sheetSizes[name] / (motion ? 2 : 1);
const dll = path.join(root, 'core', 'FireBake', 'bin', 'Release', 'net8.0', 'firebake.dll');

export function guidOf(file) {
  return createHash('md5').update(`boat fire ${file}`).digest('hex');
}

export function metaOf(file, motion, size = 2048) {
  return `fileFormatVersion: 2
guid: ${guidOf(file)}
TextureImporter:
  internalIDToNameTable: []
  externalObjects: {}
  serializedVersion: 13
  mipmaps:
    mipMapMode: 0
    enableMipMap: 1
    sRGBTexture: 0
    linearTexture: 0
    fadeOut: 0
    borderMipMap: 0
    mipMapsPreserveCoverage: 0
    alphaTestReferenceValue: 0.5
    mipMapFadeDistanceStart: 1
    mipMapFadeDistanceEnd: 3
  bumpmap:
    convertToNormalMap: 0
    externalNormalMap: 0
    heightScale: 0.25
    normalMapFilter: 0
    flipGreenChannel: 0
  isReadable: 0
  streamingMipmaps: 0
  streamingMipmapsPriority: 0
  vTOnly: 0
  ignoreMipmapLimit: 0
  grayScaleToAlpha: 0
  generateCubemap: 6
  cubemapConvolution: 0
  seamlessCubemap: 0
  textureFormat: 1
  maxTextureSize: ${size}
  textureSettings:
    serializedVersion: 2
    filterMode: 1
    aniso: 1
    mipBias: 0
    wrapU: 1
    wrapV: 1
    wrapW: 1
  nPOTScale: 1
  lightmap: 0
  compressionQuality: 50
  spriteMode: 0
  spriteExtrude: 1
  spriteMeshType: 1
  alignment: 0
  spritePivot: {x: 0.5, y: 0.5}
  spritePixelsToUnits: 100
  spriteBorder: {x: 0, y: 0, z: 0, w: 0}
  spriteGenerateFallbackPhysicsShape: 1
  alphaUsage: 0
  alphaIsTransparency: 0
  spriteTessellationDetail: -1
  textureType: 0
  textureShape: 1
  singleChannelComponent: 0
  flipbookRows: 8
  flipbookColumns: 8
  maxTextureSizeSet: 0
  compressionQualitySet: 0
  textureFormatSet: 0
  ignorePngGamma: 0
  applyGammaDecoding: 0
  swizzle: 50462976
  cookieLightType: 0
  platformSettings:
${['DefaultTexturePlatform', 'Standalone'].map((target) => `  - serializedVersion: 4
    buildTarget: ${target}
    maxTextureSize: ${size}
    resizeAlgorithm: 0
    textureFormat: -1
    textureCompression: ${motion ? 2 : 1}
    compressionQuality: 50
    crunchedCompression: 0
    allowsAlphaSplitting: 0
    overridden: 0
    ignorePlatformSupport: 0
    androidETC2FallbackOverride: 0
    forceMaximumCompressionQuality_BC6H_BC7: 0
`).join('')}  spriteSheet:
    serializedVersion: 2
    sprites: []
    outline: []
    customData:
    physicsShape: []
    bones: []
    spriteID:
    internalID: 0
    vertices: []
    indices:
    edges: []
    weights: []
    secondaryTextures: []
    spriteCustomMetadata:
      entries: []
    nameFileIdTable: {}
  mipmapLimitGroupName:
  pSDRemoveMatte: 0
  userData:
  assetBundleName:
  assetBundleVariant:
`;
}

function film(name) {
  const frames = path.join(pictures, 'film', name);
  const rate = String(64 / fires[name]);
  const input = ['-y', '-loglevel', 'error', '-stream_loop', '2', '-framerate', rate, '-i', path.join(frames, '%03d.png')];
  spawnSync('ffmpeg', [...input, '-vf', 'split[a][b];[a]palettegen[p];[b][p]paletteuse', path.join(pictures, `preview-${name}.gif`)], { stdio: 'inherit' });
  spawnSync('ffmpeg', [...input, '-c:v', 'libx264', '-pix_fmt', 'yuv420p', '-crf', '16', path.join(pictures, `preview-${name}.mp4`)], { stdio: 'inherit' });
}

function main(args) {
  if (args.includes('--help') || args.includes('-h')) {
    console.log('node tools/make/fire-bake.mjs [torch|bonfire|meadow|ship ...] [--preview] [--no-sheets]');
    return;
  }
  const names = args.filter((a) => fires[a] !== undefined);
  const preview = args.includes('--preview');
  const sheets = !args.includes('--no-sheets');
  execFileSync('dotnet', ['build', path.join(root, 'core', 'FireBake'), '-c', 'Release', '--nologo', '-v', 'q'], { stdio: 'inherit' });
  const bake = [dll, ...names];
  if (sheets) bake.push('--sheets', textures);
  if (preview) {
    rmSync(path.join(pictures, 'film'), { recursive: true, force: true });
    bake.push('--preview', pictures);
  }
  execFileSync('dotnet', bake, { stdio: 'inherit' });
  if (sheets) {
    for (const name of names.length ? names : Object.keys(fires)) {
      for (const motion of [false, true]) {
        const file = `Fire ${name}${motion ? ' motion' : ''}.png`;
        writeFileSync(path.join(textures, `${file}.meta`), metaOf(file, motion, shippedSize(name, motion)));
      }
    }
  }
  if (preview && spawnSync('ffmpeg', ['-version'], { stdio: 'ignore' }).status === 0) {
    for (const name of readdirSync(path.join(pictures, 'film'))) film(name);
  }
}

if (process.argv[1] && path.resolve(process.argv[1]) === fileURLToPath(import.meta.url)) main(process.argv.slice(2));

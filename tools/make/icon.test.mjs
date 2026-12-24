// Boat's icon is where the game, the launcher, the setup and the Start menu take it from (#1726): each names a file that is there, and the .ico holds all six sizes.
import { test } from 'node:test';
import assert from 'node:assert/strict';
import { existsSync, readdirSync, readFileSync } from 'node:fs';
import path from 'node:path';
import { iconFile, launcherExe, packArgs, root } from '../lib/updates.mjs';

const sizes = [16, 24, 32, 48, 64, 256];
const study = path.join(root, 'docs', 'design', 'studies', 'an-icon');
const inGame = path.join(root, 'unity', 'Assets', 'Boat', 'Textures', 'Icon');
const pngSize = (bytes) => { assert.equal(bytes.toString('latin1', 1, 4), 'PNG'); return [bytes.readUInt32BE(16), bytes.readUInt32BE(20)]; };

function icoSizes(file) {
  const bytes = readFileSync(file);
  assert.deepEqual([bytes.readUInt16LE(0), bytes.readUInt16LE(2)], [0, 1], `${file} is no icon`);
  return Array.from({ length: bytes.readUInt16LE(4) }, (_, k) => {
    const row = 6 + 16 * k, wide = bytes[row] || 256, long = bytes.readUInt32LE(row + 8), at = bytes.readUInt32LE(row + 12);
    assert.ok(at + long <= bytes.length, `${file}: the picture of ${wide} runs past its end`);
    const inside = wide === 256 ? pngSize(bytes.subarray(at)) : [bytes.readInt32LE(at + 4), bytes.readInt32LE(at + 8) / 2];
    assert.deepEqual(inside, [wide, wide], `${file}: the picture named ${wide}`);
    return wide;
  }).sort((a, b) => a - b);
}

test('the three ideas are kept, each at all six sizes', () => {
  for (const idea of ['raft', 'door', 'tern']) {
    for (const s of sizes) assert.deepEqual(pngSize(readFileSync(path.join(study, idea, `${s}.png`))), [s, s]);
    assert.deepEqual(icoSizes(path.join(study, idea, 'boat.ico')), sizes);
  }
});

test('the launcher, which the Start menu and the desktop start, is built with the icon', () => {
  const project = path.join(root, 'tools', 'update', 'Launcher', 'Launcher.csproj');
  const named = /<ApplicationIcon>(.+)<\/ApplicationIcon>/.exec(readFileSync(project, 'utf8'))?.[1];
  assert.ok(named, 'Launcher.csproj names no icon');
  assert.equal(path.resolve(path.dirname(project), named), iconFile);
  assert.deepEqual(icoSizes(iconFile), sizes);
});

test('the setup is packed with the icon, and the shortcuts start the launcher', () => {
  const args = packArgs({ dir: 'game', version: '0.0.14', channel: 'stable', out: 'out' });
  const after = (name) => args[args.indexOf(name) + 1];
  assert.equal(after('--icon'), iconFile);
  assert.ok(existsSync(after('--icon')));
  assert.equal(after('-e'), launcherExe);
  assert.equal(after('--shortcuts'), 'StartMenuRoot,Desktop');
});

test("the game's own program names a picture for every size Unity asks for, each imported whole", () => {
  const settings = readFileSync(path.join(root, 'unity', 'ProjectSettings', 'ProjectSettings.asset'), 'utf8');
  const block = /m_BuildTargetIcons:\n {2}- m_BuildTarget: Standalone\n {4}m_Icons:\n((?: {4}.*\n| {6}.*\n)+)/.exec(settings)?.[1];
  assert.ok(block, 'ProjectSettings names no icon for the Standalone player');
  const named = [...block.matchAll(/guid: (\w+), type: 3}\n\s+m_Width: (\d+)\n\s+m_Height: (\d+)/g)].map(([, guid, w, h]) => ({ guid, w: Number(w), h: Number(h) }));
  assert.deepEqual(named.map((n) => n.w), [1024, 512, 256, 128, 48, 32, 16]);
  const metas = new Map(readdirSync(inGame).filter((f) => f.endsWith('.png.meta')).map((f) => { const said = readFileSync(path.join(inGame, f), 'utf8'); return [/^guid: (\w+)/m.exec(said)[1], { said, file: path.join(inGame, f.slice(0, -5)) }]; }));
  for (const { guid, w, h } of named) {
    const found = metas.get(guid);
    assert.ok(found, `no picture has the guid named for ${w}`);
    assert.deepEqual(pngSize(readFileSync(found.file)), [w, h]);
    for (const wanted of [/enableMipMap: 0/, /alphaIsTransparency: 1/, /textureType: 2/, /nPOTScale: 0/]) assert.match(found.said, wanted);
    assert.doesNotMatch(found.said, /textureCompression: [^0]/);
  }
});

test('the launcher and the game wear the same idea', () => {
  const worn = ['raft', 'door', 'tern'].find((idea) => readFileSync(path.join(study, idea, 'boat.ico')).equals(readFileSync(iconFile)));
  assert.ok(worn, 'the launcher wears none of the three');
  for (const s of [256, 48, 32, 16]) assert.ok(readFileSync(path.join(inGame, `Boat ${s}.png`)).equals(readFileSync(path.join(study, worn, `${s}.png`))), `${s}`);
});

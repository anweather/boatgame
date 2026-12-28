#!/usr/bin/env node
// Puts the library that keeps Mono's compiled code in one stretch into the Mac's build (#1791, code-together/code-together.c): the main program is linked again from the source Unity gives with its player, with the library beside it, and the app is signed. dyld heeds a swapped function only from a library the main program itself is linked to. Needs Apple's command line tools (clang), not Xcode.
import { execFileSync } from 'node:child_process';
import { readFileSync, renameSync } from 'node:fs';
import path from 'node:path';
import { pathToFileURL } from 'node:url';
import { here, unityDir } from '../lib/machine.mjs';
import { editorPath, versionOf } from '../lib/reopen.mjs';

const usage = `node tools/make/code-together.mjs [put-in | check] [--build <a build's folder>]     (default ${here.folder})`;
const library = 'libcode-together.dylib', named = `@executable_path/../Frameworks/${library}`;
const run = (what, ...args) => execFileSync('xcrun', [what, ...args], { encoding: 'utf8', stdio: ['ignore', 'pipe', 'pipe'] });

export const entrySource = (version) => path.join(path.dirname(editorPath(version, 'darwin')), '../PlaybackEngines/MacStandaloneSupport/Source/Player/MacPlayer/MacPlayerEntryPoint');
export const entryKnown = (main) => /int main\(int argc, const char \*argv\[\]\)\s*\{\s*#if UNITY_ASAN\s*unity_asan_configure\(\);\s*#endif\s*return PlayerMain\(argc, argv\);\s*\}/.test(main);
export const madeFor = (shown) => ({ least: /minos ([\d.]+)/.exec(shown)?.[1], sdk: /sdk ([\d.]+)/.exec(shown)?.[1] });

export function putIn(app, source = entrySource(versionOf(unityDir))) {
  const main = path.join(app, 'Contents/MacOS/Boat'), made = `${main}.new`, within = path.join(app, 'Contents/Frameworks'), entry = path.join(source, 'Main.cpp');
  if (!entryKnown(readFileSync(entry, 'utf8'))) throw new Error(`Unity's own main program is not the one known: read ${entry}`);
  const { least, sdk } = madeFor(run('vtool', '-arch', 'arm64', '-show-build', main));
  const kind = ['-arch', 'arm64', '-arch', 'x86_64', `-mmacosx-version-min=${least}`, '-O2', '-Wall', '-Werror'];
  run('clang', ...kind, '-dynamiclib', '-install_name', named, path.join(import.meta.dirname, 'code-together/code-together.c'), '-o', path.join(within, library));
  run('clang++', ...kind, entry, `-Wl,-needed_library,${path.join(within, library)}`, path.join(within, 'UnityPlayer.dylib'), '-o', made);
  for (const arch of ['arm64', 'x86_64']) run('vtool', '-arch', arch, '-set-build-version', 'macos', least, sdk, '-replace', '-output', made, made);
  renameSync(made, main);
  execFileSync('codesign', ['--force', '--deep', '--sign', '-', app], { stdio: 'ignore' });
  return check(app);
}

export function check(app) {
  if (!run('otool', '-arch', 'arm64', '-L', path.join(app, 'Contents/MacOS/Boat')).includes(named)) throw new Error(`${app} is without ${library}: node tools/make/code-together.mjs put-in`);
  if (!/^\s*_mmap$/m.test(run('nm', '-u', '-arch', 'arm64', path.join(app, 'Contents/Frameworks/libmonobdwgc-2.0.dylib')))) throw new Error("this Unity's Mono no longer asks mmap for its memory: code-together.c does nothing in it");
  execFileSync('codesign', ['--verify', '--deep', '--strict', app]);
  return `Mono's compiled code is kept together in ${app}`;
}

if (import.meta.url === pathToFileURL(process.argv[1] ?? '').href) {
  const args = process.argv.slice(2), at = args.indexOf('--build'), app = path.join(path.resolve(at >= 0 ? args[at + 1] : here.folder), 'Boat.app');
  try { console.log(args[0] === 'put-in' ? putIn(app) : args[0] === 'check' ? check(app) : usage); } catch (e) { console.log(e.stderr?.toString() || e.message); process.exit(1); }
}

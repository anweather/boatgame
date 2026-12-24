// What a Windows build carries and cannot run (#1726): the voices' library for ARM chips, two files that Vivox's own import settings put into every 64-bit Windows build, 17 MB on the disk and 10 of every download. Those settings are inside the package, so it is taken out after the build, and only when Boat.exe itself says it is for x64.
import { existsSync, readdirSync, readFileSync, rmdirSync, rmSync, statSync } from 'node:fs';
import path from 'node:path';

export const armFolder = path.join('Boat_Data', 'Plugins', 'ARM64');
export const armFiles = ['VivoxNative.dll', 'vivoxsdk.dll'];
const chips = { 0x8664: 'x64', 0xaa64: 'ARM64', 0x14c: 'x86' };

export function chipOf(exe) {
  const bytes = readFileSync(exe);
  const at = bytes.length >= 64 && bytes.toString('latin1', 0, 2) === 'MZ' ? bytes.readUInt32LE(60) : -1;
  if (at < 0 || at + 6 > bytes.length || bytes.toString('latin1', at, at + 4) !== 'PE\0\0') return 'unknown';
  return chips[bytes.readUInt16LE(at + 4)] ?? 'unknown';
}

export function leaveOutArm(build, exe = 'Boat.exe') {
  const chip = chipOf(path.join(build, exe));
  if (chip !== 'x64') return `the voices' library for ARM chips is left in: ${exe} is for ${chip}, not x64`;
  const folder = path.join(build, armFolder);
  const there = armFiles.map((f) => path.join(folder, f)).filter((f) => existsSync(f));
  if (!there.length) return "the voices' library for ARM chips is not in this build: nothing to leave out";
  const bytes = there.reduce((sum, f) => sum + statSync(f).size, 0);
  for (const f of there) rmSync(f);
  if (!readdirSync(folder).length) rmdirSync(folder);
  return `left out: the voices' library for ARM chips, ${(bytes / 1048576).toFixed(1)} MB, which this x64 build cannot run`;
}

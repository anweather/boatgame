// Finding dotnet for the .NET build (node --test tools): DOTNET first, then the PATH, then the usual places.
import { test } from 'node:test';
import assert from 'node:assert/strict';
import path from 'node:path';
import { dotnet } from './core.mjs';

const exe = process.platform === 'win32' ? 'dotnet.exe' : 'dotnet';

test('DOTNET names it outright', () => {
  assert.equal(dotnet({ DOTNET: '/opt/x/dotnet' }, '/home/a', () => false), '/opt/x/dotnet');
});

test('else the first folder on the PATH that has it', () => {
  const has = path.join('/b', exe);
  assert.equal(dotnet({ PATH: ['/a', '/b'].join(path.delimiter) }, '/home/a', (p) => p === has), has);
});

test('else the .dotnet folder at home', () => {
  const has = path.join('/home/a', '.dotnet', exe);
  assert.equal(dotnet({ PATH: '' }, '/home/a', (p) => p === has), has);
});

test('with none anywhere it says so', () => {
  assert.throws(() => dotnet({ PATH: '' }, '/home/a', () => false), /no dotnet found/);
});

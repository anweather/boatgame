// The game's code run by .NET in the browser, behind the same names as the turned code: numbers go in and out through its door (Wasm/Program.cs). Its files come packed as JSON where net/packed.json is there, for a page that may not be sent a .wasm.
export async function begun() {
  const { dotnet } = await import('./net/_framework/dotnet.js');
  const r = new URLSearchParams(location.search).has('packed') ? await (await fetch('net/packed.json')).json() : null;
  let from = dotnet;
  if (r) from = from.withResourceLoader((type, name) => (r[name] ? opened(r[name]) : undefined));
  const { getAssemblyExports, getConfig, Module } = await from.create();
  const { Door } = await getAssemblyExports(getConfig().mainAssemblyName);
  return { door: Door, held: () => Module.HEAPU8.length };
}

async function opened(text) {
  const bytes = Uint8Array.from(atob(text), (c) => c.charCodeAt(0));
  return new Response(new Response(new Blob([bytes]).stream().pipeThrough(new DecompressionStream('gzip'))).body, { headers: { 'content-type': 'application/wasm' } });
}

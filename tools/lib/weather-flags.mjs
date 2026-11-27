// The weather tool's flags checked (W20): a flag tools/measure/weather/weather.mjs would drop without a word (a name no setting has, --name=value, a setting with no number after it) is refused, so a table never says the default pace's numbers for a pace that was asked for and not taken.

export const paceOwnFlags = ['--day-minutes', '--start-hour', '--weather-pace', '--weather-start'];

export function paceFlagsFrom(kindsAnswer) {
  const flags = new Set(paceOwnFlags);
  for (const line of kindsAnswer.split('\n').filter(Boolean)) {
    const settings = line.split('|')[2] ?? '';
    for (const s of settings.split(";").filter(Boolean)) flags.add(`-${s.split(" ")[1].replace(/^-*/, "-")}`);
  }
  return flags;
}

export function flagsRefused(args, { switches, options, paceFlags }) {
  const refused = [];
  for (let i = 0; i < args.length; i++) {
    const a = args[i];
    if (!a.startsWith('--')) continue;
    if (a.includes('=')) { refused.push(`${a}: say ${a.split('=')[0]} ${a.split('=').slice(1).join('=')}, with a space`); continue; }
    if (switches.has(a)) continue;
    const value = args[i + 1];
    if (options.has(a)) {
      if (value === undefined || value.startsWith('--')) refused.push(`${a} wants a value after it`);
      i++;
      continue;
    }
    if (!paceFlags.has(a)) refused.push(`${a}: no setting of the pace is called that (weather.mjs kinds lists them)`);
    else if (value === undefined || !Number.isFinite(Number(value))) refused.push(`${a} wants a number after it, not ${value ?? 'nothing'}`);
    i++;
  }
  return refused;
}

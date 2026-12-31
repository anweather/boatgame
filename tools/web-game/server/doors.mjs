// The small door the minds stand behind, thinks(asked) -> { text, used }: `asked` is { model, stays (the texts that never change, first), now, shape, out, within, signal }. Two stand here: one that answers from a folder (somebody reads ask-<n>.json and writes answer-<n>.json: for tests and trials) and Claude's API by its own package, with the unchanging texts first and marked to be kept, no thinking before a line, a time limit and no try more of its own: whoever asks (minds.mjs) knows what a second one costs. The third, the rules, needs no door (minds/scripted.js). The key is read once from the surroundings, taken out of them and handed to the package; it is never written or said here, and the package is told to say nothing.
import { existsSync, mkdirSync, readFileSync, renameSync, writeFileSync } from 'node:fs';
import { join } from 'node:path';

const Quiet = { 'claude-haiku-5-5': { thinking: { type: 'disabled' } }, 'claude-sonnet-5-5': { thinking: { type: 'between_tools' } } };

export function fromFolder(folder, { looks = 60 } = {}) {
  mkdirSync(folder, { recursive: true });
  let n = 0;
  while (existsSync(join(folder, `ask-${n + 1}.json`))) n++;
  return async ({ model, stays, now, signal }) => {
    const own = ++n, ask = join(folder, `ask-${own}.json`), answer = join(folder, `answer-${own}.json`);
    writeFileSync(`${ask}.new`, JSON.stringify({ n: own, model, stays, now }, null, 1));
    renameSync(`${ask}.new`, ask);
    while (!existsSync(answer)) {
      if (signal?.aborted) throw signal.reason;
      await new Promise((r) => setTimeout(r, looks));
    }
    return { text: readFileSync(answer, 'utf8'), used: null };
  };
}

export function toClaude(client) {
  return async ({ model, stays, now, shape, out, within, signal }) => {
    const reply = await client.messages.create({
      model, max_tokens: out, ...Quiet[model],
      system: stays.map((text) => ({ type: 'text', text, cache_control: { type: 'ephemeral' } })),
      messages: [{ role: 'user', content: now }],
      output_config: { effort: 'low', format: { type: 'json_schema', schema: shape } },
    }, { timeout: within, maxRetries: 0, signal });
    const u = reply.usage, used = { fresh: u.input_tokens, read: u.cache_read_input_tokens ?? 0, kept: u.cache_creation_input_tokens ?? 0, out: u.output_tokens, times: u.inference_geo === 'us' ? 1.1 : 1 };
    if (reply.stop_reason === 'refusal') return { text: '{"deed":"nothing","with":"","say":"","offers":[]}', used, refusal: true };
    if (reply.stop_reason !== 'end_turn') return { text: '', used };
    return { text: reply.content.filter((b) => b.type === 'text').map((b) => b.text).join(''), used };
  };
}

export const isKey = (v) => typeof v === 'string' && /^[\x21-\x7e]{20,300}$/.test(v);

export async function doorIn(from = process.env) {
  const key = from.ANTHROPIC_API_KEY?.trim();
  delete from.ANTHROPIC_API_KEY;
  if (from.MINDS_FOLDER) return fromFolder(from.MINDS_FOLDER);
  if (!isKey(key)) return null;
  const { default: Anthropic } = await import('@anthropic-ai/sdk');
  return toClaude(new Anthropic({ apiKey: key, authToken: null, logLevel: 'off' }));
}

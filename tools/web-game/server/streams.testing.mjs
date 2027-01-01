// Answers as Claude's API does when it is asked to stream: for the tests whose API is a made one.
export const streams = (r, { text, stop_reason = 'end_turn', thinks = 0, usage = {} }, pieces = 12) => {
  const tells = (type, more) => r.write(`event: ${type}\ndata: ${JSON.stringify({ type, ...more })}\n\n`);
  r.writeHead(200, { 'content-type': 'text/event-stream' });
  tells('message_start', { message: { id: 'msg_1', type: 'message', role: 'assistant', model: 'm', content: [], stop_reason: null, stop_sequence: null, usage: { input_tokens: 500, output_tokens: 1, cache_read_input_tokens: 900, cache_creation_input_tokens: 0, ...usage } } });
  return new Promise((done) => setTimeout(() => {
    tells('content_block_start', { index: 0, content_block: { type: 'text', text: '' } });
    for (let i = 0; i < text.length; i += pieces) tells('content_block_delta', { index: 0, delta: { type: 'text_delta', text: text.slice(i, i + pieces) } });
    tells('content_block_stop', { index: 0 });
    tells('message_delta', { delta: { stop_reason, stop_sequence: null }, usage: { output_tokens: 80 } });
    tells('message_stop', {});
    r.end(done);
  }, thinks));
};

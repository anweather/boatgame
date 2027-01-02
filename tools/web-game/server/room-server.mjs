// The room server's wires: HTTP for a new party's code and for what a browser asks about the kept worlds it has the keys of (`POST /party`, with nothing or with words in it: asks.mjs), its health (`GET /healthz`) and which version it is (`GET /version`), what players tell whoever makes the game (`/heard`: GET says whether anybody hears, POST takes it; hears.mjs keeps it), what the minds have cost (`/minds`, for whoever shows the owner's secret: purse.mjs), a WebSocket at `/room` for what friends say of themselves, and for a page that asks what somebody of the game's own does now (minds.mjs). It checks where a page comes from, counts what each line and each address asks, lets go in order of whoever asks too much, and hands the rest to the parties (parties.mjs). It logs counts alone, through `says`.
import { createHash, randomBytes, timingSafeEqual } from 'node:crypto';
import { createServer } from 'node:http';
import { WebSocketServer } from 'ws';
import { Addresses, areaOf, Bucket, Limits, neighbourhood, widened } from './limits.mjs';
import { keeperOf, toldOf, wentOf } from './hears.mjs';
import { asksOf } from './asks.mjs';
import { Errands } from './errands.mjs';
import { isCode, isDid, isKey, isLeft, isPeer, isRoom, isSaw, keptOf, Parties, peerOf } from './parties.mjs';
import { movedOn, whereIn } from './nears.mjs';
import { cleaned, commonOf, crewOf, lies, isPlain as plain, ownOf } from './world.mjs';

const Ends = { wrong: 4000, taken: 4001, full: 4003, gone: 4004, shut: 4005, out: 4006, flood: 4008, later: 1013 };
const Words = { 200: 'OK', 201: 'Created', 204: 'No Content', 400: 'Bad Request', 403: 'Forbidden', 404: 'Not Found', 405: 'Method Not Allowed', 429: 'Too Many Requests', 503: 'Service Unavailable' };
const digest = (v) => createHash('sha256').update(v).digest();
const at_ = (addresses) => addresses.limits.connections;

export function sameHost(origin, request) {
  try {
    return new URL(origin).host === request.headers.host;
  } catch {
    return false;
  }
}

export function listed(origins) {
  return origins.length ? (origin) => origins.includes(origin) : sameHost;
}

class Line {
  constructor(socket, address, limits, now) {
    Object.assign(this, { socket, address, limits, seat: null, heard: now, asked: 0, beaten: now, came: now, owed: new Map(), sent: new Map(), waits: new Map(), timer: null, done: false });
    for (const k of ['states', 'bytes', 'asks', 'excess', 'thoughts', 'aheads']) this[k] = new Bucket(limits[k], now);
  }
}

export class RoomServer {
  constructor({ limits = {}, mayCome = sameHost, behindProxy = false, says = () => {}, clock = () => performance.now(), heard = null, secret = randomBytes(32), version = null, minds = null, owner = '', worlds = null, commons = null, remembers = null, time = Date.now } = {}) {
    const all = { ...Limits, ...limits, perAddress: { ...Limits.perAddress, ...limits.perAddress } };
    Object.assign(this, { limits: all, mayCome, behindProxy, says, clock, heard, secret, version, minds, owner, worlds, commons, time, lent: new Map(), wrong: new Bucket(all.wrong, clock()), tells: new Bucket(all.told, clock()), went: new Bucket(all.went, clock()), lines: new Set(), owing: new Set(), paying: null, addresses: new Addresses(all.perAddress), areas: new Addresses(widened(all.perAddress, all.wider)), counted: {} });
    this.parties = new Parties({ limits: all, time, remembers, isTaken: (code) => !!worlds?.has(code) || !!commons?.has(code), common: (code) => commons?.numberOf(code) ?? 0, believes: (row) => minds?.knows(row) ?? true, now: clock(), tell: (l, w, seat, room) => this.tell(l, w, seat, room), ends: (l, why) => this.ends(l, why), met: (n) => n <= 2 && heard?.counts([[n === 1 ? 'parties' : 'parties of friends', 1]]) });
    this.errands = remembers ? new Errands(this, remembers.world) : null;
    this.sockets = new WebSocketServer({ noServer: true, maxPayload: all.message, perMessageDeflate: false, clientTracking: false });
    this.http = createServer({ maxHeaderSize: 8192, headersTimeout: 5000, requestTimeout: 5000, keepAliveTimeout: 5000, connectionsCheckingInterval: 2000 }, (q, r) => this.asked(q, r));
    this.http.maxConnections = all.connections + 100;
    this.http.on('upgrade', (q, socket, head) => this.upgrades(q, socket, head));
    this.http.on('clientError', (_, socket) => socket.destroy());
  }

  opens(port, host = '127.0.0.1') {
    this.looking = setInterval(() => this.looks(), this.limits.look);
    this.counting = setInterval(() => this.saysCounts(), 60000);
    return new Promise((done, fails) => this.http.once('error', fails).listen(port, host, () => done(this.http.address().port)));
  }

  async closes() {
    clearInterval(this.looking);
    clearInterval(this.counting);
    clearTimeout(this.paying);
    this.http.close();
    for (const l of this.lines) l.socket.close(1012);
    for (let i = 0; i < 20 && this.lines.size; i++) await new Promise((r) => setTimeout(r, 25));
    for (const l of this.lines) l.socket.terminate();
    this.http.closeAllConnections();
    for (const p of this.parties.all.values()) if (p.stored) this.worlds?.keeps(p.code, () => this.parties.snaps(p), true);
  }

  counts(what, n = 1) {
    this.counted[what] = (this.counted[what] ?? 0) + n;
  }

  saysCounts() {
    this.says({ ...this.parties.counts(), lines: this.lines.size, ...this.counted });
    this.counted = {};
  }

  mayTake(what, name, now) {
    return [this.addresses.of(name, now), this.areas.of(areaOf(name), now)].every((a) => a[what].takes(1, now));
  }

  addressOf(request) {
    const told = this.behindProxy ? request.headers['x-real-ip'] : null;
    return neighbourhood(told || request.socket.remoteAddress || '');
  }

  asked(request, response) {
    const path = request.url.split('?')[0], answers = (code, body = '') => response.writeHead(code, { 'content-type': 'application/json', 'cache-control': 'no-store', ...(request.method === 'GET' ? {} : { connection: 'close' }) }).end(body);
    if (path === '/healthz') return answers(200, '{"ok":true}');
    if (path === '/version') return this.version ? answers(200, JSON.stringify(this.version)) : answers(404);
    if (path === '/heard') return this.listens(request, answers);
    if (path === '/minds') return this.showsMinds(request, answers);
    if (path !== '/party') return answers(404);
    if (request.method !== 'POST') return answers(405);
    if (!this.mayCome(request.headers.origin, request)) return this.counts('strangers'), answers(403);
    const now = this.clock();
    if (Number(request.headers['content-length'] ?? 0) > 0 || request.headers['transfer-encoding']) return this.answersWorlds(request, answers);
    if (!this.mayTake('makes', this.addressOf(request), now)) return this.counts('refusedParties'), answers(429);
    const party = this.parties.makes(now);
    if (!party) return this.counts('refusedParties'), answers(503);
    this.counts('made');
    return answers(201, JSON.stringify({ party: party.code, keeper: keeperOf(this.secret, party.code) }));
  }

  async answersWorlds(request, answers) {
    const body = await this.bodyOf(request);
    try {
      const { code, body: said } = await asksOf(this, body ?? {}, this.addressOf(request));
      return answers(code, said === undefined ? '' : JSON.stringify(said));
    } catch {
      this.counts('broke');
      return answers(503);
    }
  }

  stores(party, line = null, now = false) {
    const { worlds, parties } = this;
    if (!worlds?.on || !party.world.crew.length) return;
    if (!party.stored) {
      if (this.time() - party.world.made < this.limits.born || party.unkept) return;
      if (!party.common && (worlds.full || !line || !this.mayTake('births', line.address.name, this.clock()))) {
        party.unkept = true;
        this.counts('unkept');
        for (const s of party.seats.values()) if (s.line) this.tell(s.line, '{"t":"keeps","on":false}');
        return;
      }
      this.counts('born');
    }
    party.stored = worlds.keeps(party.code, () => parties.snaps(party), now);
  }

  leavesEmpty() {
    for (const p of this.parties.all.values()) {
      if (p.emptySince === null || p.laidAt === p.emptySince) continue;
      p.laidAt = p.emptySince;
      if (!p.stored) continue;
      if (p.world.crew.length || p.common) p.world.crew.length && this.stores(p, null, true);
      else this.worlds.removes(p.code);
    }
  }

  get welcomesAll() {
    return !!this.commons && !!this.worlds?.on;
  }

  manyIn(code) {
    return this.parties.all.get(code)?.seats.size ?? 0;
  }

  commonFor(been, not = '') {
    const { commons } = this, code = commons.picks(been, (c) => this.manyIn(c), not);
    if (code) return code;
    const made = this.parties.makes(this.clock(), (c) => commons.adds(c));
    if (made) this.counts('commons');
    return made?.code ?? null;
  }

  async wakes(code, now) {
    await this.worlds.settles(code);
    const world = await this.worlds.opens(code);
    if (this.parties.all.has(code)) return true;
    if (this.parties.all.size >= this.limits.parties && !this.parties.makesRoom(now)) return false;
    this.parties.opens(code, now, world).stored = true;
    this.counts(world ? 'woken' : 'lostWorlds');
    return true;
  }

  showsMinds(request, answers) {
    const shown = /^Bearer (.{1,200})$/.exec(request.headers.authorization ?? '')?.[1] ?? '', { misses } = this.addresses.of(this.addressOf(request), this.clock());
    if (!['GET', 'POST'].includes(request.method)) return answers(405);
    if (this.owner.length < 16 || !this.minds || !misses.takes(1, this.clock()) || !timingSafeEqual(digest(shown), digest(this.owner))) return answers(404);
    misses.has++;
    if (request.method === 'POST') return this.begunAfresh(request, answers);
    return answers(200, JSON.stringify({ on: this.minds.on, words: this.minds.steers.says(this.minds.world), ...this.minds.purse.says() }, null, 1));
  }

  async begunAfresh(request, answers) {
    const body = await this.bodyOf(request);
    if (body?.common !== 'fresh' || !this.welcomesAll) return answers(400);
    const were = this.commons.all.length;
    await this.commons.fresh();
    return answers(200, JSON.stringify({ common: 'fresh', were }));
  }

  async listens(request, answers) {
    if (request.method === 'GET') return answers(200, JSON.stringify({ hears: !!this.heard, ...(this.minds?.on ? { minds: true } : {}), ...(this.worlds?.on ? { worlds: true } : {}) }));
    if (request.method !== 'POST') return answers(405);
    if (!this.mayCome(request.headers.origin, request)) return this.counts('strangers'), answers(403);
    if (!this.heard) return answers(404);
    const now = this.clock(), address = this.addresses.of(this.addressOf(request), now), body = await this.bodyOf(request);
    if (body === null) return this.counts('unheard'), answers(400);
    const isTold = body.t === 'told', said = isTold ? toldOf(body) : body.t === 'went' ? wentOf(body) : null;
    if (!said) return this.counts('unheard'), answers(400);
    if (!(isTold ? address.tells : address.went).takes(1, now) || !(isTold ? this.tells : this.went).takes(1, now)) return this.counts('unheard'), answers(429);
    const kept = isTold ? await this.heard.told(said) : this.heard.counts(said);
    if (!kept) this.counts('unheard');
    return answers(kept ? 204 : 503);
  }

  async bodyOf(request) {
    const parts = [];
    let long = 0;
    try {
      for await (const part of request) {
        long += part.length;
        if (long > this.limits.heard) return null;
        parts.push(part);
      }
      const body = JSON.parse(Buffer.concat(parts).toString());
      return plain(body) ? body : null;
    } catch {
      return null;
    }
  }

  upgrades(request, socket, head) {
    const no = (code, what) => {
      this.counts(what);
      socket.end(`HTTP/1.1 ${code} ${Words[code]}\r\nconnection: close\r\ncontent-length: 0\r\n\r\n`, () => socket.destroy());
    };
    socket.on('error', () => socket.destroy());
    if (request.url.split('?')[0] !== '/room') return no(404, 'lost');
    if (!this.mayCome(request.headers.origin, request)) return no(403, 'strangers');
    if (this.lines.size >= this.limits.connections) return no(503, 'refusedLines');
    const now = this.clock(), name = this.addressOf(request), at = this.addresses.of(name, now), area = this.areas.of(areaOf(name), now);
    if (at.open >= at_(this.addresses) || area.open >= at_(this.areas) || !this.mayTake('comes', name, now)) return no(429, 'refusedLines');
    this.sockets.handleUpgrade(request, socket, head, (s) => this.comes(s, at, now, area));
  }

  comes(socket, address, now, area) {
    const line = new Line(socket, address, this.limits, now);
    this.lines.add(line);
    address.open++;
    area.open++;
    this.counts('came');
    socket.on('message', (data, binary) => this.takesIn(line, data, binary));
    socket.on('ping', () => this.excess(line, this.clock(), 'pinged'));
    socket.on('pong', () => (line.awaits ? (line.awaits = false) : this.excess(line, this.clock(), 'pinged'), this.isThere(line)));
    socket.on('error', () => this.counts('broken'));
    socket.on('close', (code) => {
      this.lines.delete(line);
      this.owing.delete(line);
      address.open--;
      area.open--;
      clearTimeout(line.timer);
      line.waits.clear();
      line.owed.clear();
      if (line.seat) this.talkIsOver(line.seat);
      if (line.seat) code === 1000 || code === 1001 ? this.parties.goes(line.seat, line, this.clock()) : this.parties.dropped(line.seat, line);
    });
  }

  isThere(line) {
    if (line.done) return;
    line.heard = this.clock();
    if (line.seat) this.parties.hears(line.seat, line.heard);
  }

  ends(line, why) {
    if (line.done) return;
    line.done = true;
    this.counts(why);
    if (line.seat) this.parties.dropped(line.seat, line);
    if (why === 'flood') line.address.comes.has -= this.limits.floodCosts;
    line.socket.close(Ends[why]);
    setTimeout(() => line.socket.terminate(), 2000).unref();
  }

  excess(line, now, what = 'dropped') {
    if (line.done) return;
    this.counts(what);
    if (!line.excess.takes(1, now)) this.ends(line, 'flood');
  }

  takesIn(line, data, binary) {
    try {
      this.hears(line, data, binary);
    } catch {
      this.counts('broke');
      this.ends(line, 'wrong');
    }
  }

  hears(line, data, binary) {
    if (line.done) return;
    this.isThere(line);
    this.counts('heard');
    this.counts('bytes', data.length);
    let word = null;
    try {
      word = binary ? null : JSON.parse(data.toString());
    } catch {
      word = null;
    }
    if (!plain(word)) return this.ends(line, 'wrong');
    const now = line.heard;
    if (word.t === 'is' && line.seat) return this.states(line, word, data.length, now);
    if (!line.asks.takes(1, now)) return this.excess(line, now);
    if (line.opening) return;
    if (word.t === 'hello' && !line.seat) return void this.welcomes(line, word, now).catch(() => (this.counts('broke'), this.ends(line, 'wrong')));
    if (!line.seat) return this.ends(line, 'wrong');
    if (word.t === 'ask') return this.tell(line, '{"t":"beat"}');
    if (word.t === 'bye') return this.leaves(line, now);
    if (word.t === 'away' && isPeer(word.p) && line.seat.party.common) return void (this.parties.wants(line.seat, word.p, now) ? this.stores(line.seat.party, line) : this.excess(line, now));
    if (word.t === 'away' && isPeer(word.p)) return void (this.parties.putsOut(line.seat, word.p) ? (this.counts('sentOut'), this.stores(line.seat.party, line)) : this.excess(line, now));
    if (word.t === 'door' && typeof word.shut === 'boolean') return line.seat.makes ? (this.parties.shuts(line.seat.party, word.shut), this.stores(line.seat.party, line)) : this.excess(line, now);
    if (word.t === 'leave' && isLeft(word.v)) return void (this.parties.keeps(line.seat, word.v, now) ? this.stores(line.seat.party, line) : this.excess(line, now));
    if (word.t === 'think' && Number.isSafeInteger(word.n)) return void this.thinks(line, word, now);
    if (word.t === 'did' && isDid(word.v)) return void (this.parties.did(line.seat, word.v, this.day()) ? this.stores(line.seat.party, line) : this.excess(line, now));
    if (word.t === 'saw' && isSaw(word.v)) return void (this.parties.saw(line.seat, word.v, this.day()) && this.stores(line.seat.party, line));
    if (word.t === 'over') return void this.talkIsOver(line.seat);
    if (word.t === 'errand' && plain(word)) return void this.errands?.hears(line, word)?.catch?.(() => (this.counts('broke'), this.errands.answers(line, word, null)));
    if (word.t === 'keep') return this.keeps(line, word, now);
    if (word.t === 'crew' && isKey(word.key)) return this.enlists(line, word.key);
    if (word.t === 'out' && isRoom(word.r)) {
      line.waits.delete(word.r);
      return this.parties.leaves(line.seat, word.r);
    }
    const presence = word.t === 'in' && isRoom(word.r) ? this.presenceOf(word.s) : null;
    if (presence === null) return this.ends(line, 'wrong');
    line.waits.delete(word.r);
    this.stood(line, word);
    if (!this.parties.enters(line.seat, word.r, presence)) this.excess(line, now);
  }

  async talkIsOver(seat) {
    if (await this.minds?.over?.(seat)) this.stores(seat.party);
  }

  keeps(line, word, now) {
    const own = ownOf(word.own), common = commonOf(word.all);
    if (!own && !common) return this.excess(line, now);
    this.parties.says_(line.seat, cleaned(word.name), own, common);
    this.stores(line.seat.party, line);
  }

  enlists(line, key) {
    const { seat } = line, own = crewOf(seat.party.code, key);
    if (seat.party.outCrew.has(own)) return this.ends(line, 'out');
    this.parties.joinsCrew(seat, own);
    this.tell(line, JSON.stringify({ t: 'world', world: this.worlds?.on ? this.worldFor(seat) : null }));
    this.errands?.tellsOne(seat);
  }

  day() {
    return this.minds ? this.minds.clock() : Date.now();
  }

  async thinks(line, word, now) {
    const answers = (a) => this.tell(line, JSON.stringify({ t: 'thought', n: word.n, a }));
    if (!this.minds?.on || !plain(word.p)) return answers(null);
    const kept = word.p.why === 'words' ? 0 : this.limits.keptForWords, { party } = line.seat, ahead = word.a === 1;
    if (Number.isInteger(word.u) && word.u > 0) this.minds.notAsked(Math.min(word.u, 5));
    if (Number.isInteger(word.h) && word.h > 0) this.minds.hadReady(Math.min(word.h, 5), line.seat);
    const mayAsk = ahead ? line.aheads.takes(1, now) : line.thoughts.filled(now) >= kept + 1 && line.thoughts.takes(1, now);
    if (!mayAsk || !line.address.thoughts.takes(1, now)) return answers(ahead ? null : this.minds.counts(word.p, 'too many'));
    const says = word.s === 1 ? (say, whole) => this.tell(line, JSON.stringify({ t: 'says', n: word.n, say, whole })) : null;
    const { crew } = line.seat;
    answers(await this.minds.thinks({ ...word.p, ...this.errands?.saidOf(line.seat) }, this.whoseOf(line), { says, ahead }));
    if (crew && !ahead) this.stores(party, line);
  }

  whoseOf({ seat, address }) {
    const { party, crew } = seat;
    return { party: party.code, address: areaOf(address.name), seat, common: party.common, person: crew?.id ?? seat.peer, ...(crew ? { crew, isWith: (id) => this.parties.isWith(seat, id), mates: () => this.parties.matesOf(seat), touches: (all) => this.parties.touches(party, all), news: party.world.news } : {}) };
  }

  mayThink(line) {
    const now = this.clock();
    return line.thoughts.takes(1, now) && line.address.thoughts.takes(1, now);
  }

  leaves(line, now) {
    line.done = true;
    this.parties.goes(line.seat, line, now);
    line.socket.close(1000);
  }

  presenceOf(s) {
    if (!plain(s)) return null;
    const text = JSON.stringify(s);
    return Buffer.byteLength(text) <= this.limits.presence ? text : null;
  }

  doorOf(party, { keeper, shut = false, out = [], been = [] }) {
    if (keeper === undefined) return null;
    const { known, sentOut } = this.limits, list = (v, most) => Array.isArray(v) && v.length <= most && v.every(isPeer);
    if (!isKey(keeper) || typeof shut !== 'boolean' || !list(out, sentOut) || !list(been, known)) return undefined;
    return timingSafeEqual(Buffer.from(keeper), Buffer.from(keeperOf(this.secret, party))) ? { shut, out, been } : null;
  }

  async welcomes(line, word, now) {
    const { party, key, rooms, crew = null } = word;
    if (!isKey(key) || (crew !== null && !isKey(crew)) || !isCode(party) || !Array.isArray(rooms) || rooms.length > this.limits.rooms || !rooms.every(isRoom)) return this.ends(line, 'wrong');
    const door = this.doorOf(party, word);
    if (door === undefined) return this.ends(line, 'wrong');
    if (!this.parties.all.has(party) && this.worlds?.has(party)) {
      line.opening = true;
      const fine = await this.wakes(party, now).catch(() => false);
      line.opening = false;
      if (line.done || !this.lines.has(line)) return;
      if (!fine) return this.ends(line, 'later');
    }
    if (!this.parties.all.has(party) && !this.commons?.has(party) && this.parties.mayStillStand(party, now) && !this.mayTake('makes', line.address.name, now)) return this.ends(line, 'later');
    if (!this.parties.all.has(party) && this.commons?.has(party)) this.parties.opens(party, now);
    if (this.fillsAlone(party, key, line)) return this.ends(line, 'full');
    const { seat, why } = this.parties.sits(party, key, line, rooms, now, door, crew);
    if (why === 'gone') line.address.comes.has -= this.limits.missCosts;
    if (why) return this.ends(line, why);
    line.seat = seat;
    this.tell(line, JSON.stringify({ t: 'hi', peer: seat.peer, makes: seat.makes, shut: seat.party.shut, kept: seat.party.kept, minds: !!this.minds?.on, learns: !!this.parties.remembers, did: seat.party.done, ...(({ all, ...rest }) => rest)(keptOf(seat.party)), ...(this.worlds?.on ? { keeps: true, world: this.worldFor(seat) } : {}) }));
    this.errands?.looks(seat.party, true);
  }

  fillsAlone(code, key, { address }) {
    const party = this.parties.all.get(code);
    return !!party?.common && !party.seats.has(peerOf(code, key)) && [...party.seats.values()].filter((s) => s.line?.address === address).length >= this.limits.fromOne;
  }

  shared({ world: { common } }) {
    return common ? { common, now: this.time(), most: this.limits.ofAll } : {};
  }

  worldFor({ party, crew }) {
    const { world } = party, { sea, name, played, made, rafts, hour, common } = world, { mast, folk } = lies(world, this.time()), [gone, ...morning] = common ? (crew?.mine?.dawn ?? [0]) : [world.gone, ...(world.morning ?? [])];
    return { ...this.shared(party), sea, name, made, played, kept: party.stored, rafts, hour, gone, morning: morning.length ? morning : null, mast, folk, ...(crew ? { crew: true, mine: crew.mine, rows: crew.rows, worn: crew.worn, day: crew.day, regard: crew.regard, matters: crew.matters, been: crew.stats.places ?? [], falls: crew.stats.falls ?? 0 } : {}) };
  }

  states(line, word, bytes, now) {
    const presence = isRoom(word.r) && line.seat.rooms.has(word.r) ? this.presenceOf(word.s) : null;
    if (presence === null) return this.excess(line, now);
    this.stood(line, word);
    if (!line.waits.size && this.affords(line, bytes, now)) return this.parties.says(line.seat, word.r, presence);
    if (line.waits.has(word.r)) this.excess(line, now);
    if (line.done) return;
    line.waits.set(word.r, { presence, bytes });
    this.waits(line, now);
  }

  stood(line, { r, s }) {
    if (r === 'lobby') return;
    const { seat } = line, was = seat.where;
    seat.where = whereIn(s);
    this.parties.stands(seat);
    if (!movedOn(was, seat.where)) return;
    for (const o of seat.party.seats.values()) {
      o.gaps = null;
      o.line?.sent.delete(`${r} ${seat.peer}`);
      const owed = o.line?.owed.get(`${r} ${seat.peer}`);
      if (owed) owed.due = 0;
    }
  }

  affords(line, bytes, now) {
    if (line.states.filled(now) < 1 || line.bytes.filled(now) < bytes) return false;
    return line.states.takes(1, now) && line.bytes.takes(bytes, now);
  }

  waits(line, now) {
    if (line.timer || !line.waits.size) return;
    const [[, { bytes }]] = line.waits;
    line.timer = setTimeout(() => this.saysWaiting(line), Math.ceil(Math.max(5, line.states.until(1, now), line.bytes.until(bytes, now))));
  }

  saysWaiting(line) {
    line.timer = null;
    if (line.done) return;
    const now = this.clock();
    for (const [room, { presence, bytes }] of line.waits) {
      if (!this.affords(line, bytes, now)) break;
      line.waits.delete(room);
      this.parties.says(line.seat, room, presence);
    }
    this.waits(line, now);
  }

  tell(line, word, seat = null, room = '') {
    if (!line || line.done) return;
    if (seat) return this.owes(line, seat, room);
    if (line.socket.bufferedAmount > this.limits.drowned) return this.counts('drowned'), line.socket.terminate();
    this.counts('told');
    line.socket.send(word);
  }

  owes(line, seat, room) {
    const name = `${room} ${seat.peer}`;
    if (line.owed.has(name)) return;
    const now = this.clock(), gap = line.seat ? this.parties.gapOf(line.seat, seat, room, now) : 0, was = line.sent.get(name);
    line.owed.set(name, { seat, room, due: gap && was !== undefined ? was + gap : 0 });
    this.owing.add(line);
    this.paysIn(line.seat?.party);
  }

  paysIn(party = null, wait = 0) {
    const { gathers, gathersMany, crowded } = this.limits;
    this.paying ??= setTimeout(() => this.pays(), Math.max(wait, party && party.seats.size > crowded ? gathersMany : gathers));
  }

  pays() {
    this.paying = null;
    const now = this.clock();
    for (const line of this.owing) {
      if (line.socket.bufferedAmount > this.limits.waiting) continue;
      const words = [];
      for (const [name, { seat, room, due }] of line.owed) {
        if (due > now) continue;
        line.owed.delete(name);
        if (!seat.rooms.has(room) || seat.silent) continue;
        line.sent.delete(name);
        line.sent.set(name, now);
        words.push(this.parties.wordOf(seat, room));
      }
      if (line.sent.size > this.limits.known * 2) line.sent.delete(line.sent.keys().next().value);
      if (!line.owed.size) this.owing.delete(line);
      if (words.length) this.tell(line, words.length > 1 ? `[${words.join(',')}]` : words[0]);
    }
    const [one] = this.owing;
    if (one) this.paysIn(one.seat?.party);
  }

  looks() {
    const now = this.clock(), { hello, beat, quiet, dead } = this.limits;
    for (const line of this.lines) {
      const still = now - line.heard;
      if (still >= dead || (!line.seat && now - line.came >= hello)) {
        line.socket.terminate();
        continue;
      }
      if (line.done) continue;
      if (still >= quiet && now - line.asked >= quiet) {
        Object.assign(line, { asked: now, awaits: true });
        line.socket.ping();
      }
      if (now - line.beaten >= beat) {
        line.beaten = now;
        this.tell(line, '{"t":"beat"}');
      }
    }
    this.leavesEmpty();
    if (this.errands) for (const p of this.parties.all.values()) this.errands.looks(p);
    this.parties.looks(now);
    for (const [word, l] of this.lent) if (now >= l.till) this.lent.delete(word);
    this.addresses.forgets(now);
    this.areas.forgets(now);
  }
}

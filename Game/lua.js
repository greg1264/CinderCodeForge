// CinderCode Forge - Copyright (C) 2026 Gform
// SPDX-License-Identifier: GPL-3.0-or-later. Additional terms (keep the credit, mark changes): see NOTICE.md
//
// A small Lua 5.1 for the game "Broken Build": parser with Lua's own messages (checked against lua5.1), an interpreter with
// Lua's own run-time errors, and a plain-words line for each. Same interface as cpp.js: compile() -> errors, run() -> get/set/call.
(function (root) {
'use strict';
const { RunError } = Cpp, { dist } = Cpp.inside;
class LuaError extends Error { constructor(line, msg, plain) { super(msg); this.line = line; this.plain = plain || ''; } }
const KW = new Set(['and', 'break', 'do', 'else', 'elseif', 'end', 'false', 'for', 'function', 'if', 'in', 'local', 'nil', 'not', 'or', 'repeat', 'return', 'then', 'true', 'until', 'while']);
const NAMES = new Set(['self', 'print', 'ipairs', 'pairs', 'math', 'string', 'table', 'type', 'tostring', 'tonumber']);

// ---------------------------------------------------------------- words
class Lexer {
  constructor(src) { this.s = src; this.i = 0; this.line = 1; }
  fail(msg, near, plain, line) { throw new LuaError(line || this.line, msg + " near '" + near + "'", plain); }
  next() {
    const s = this.s;
    for (;;) {
      const c = s[this.i]; if (c === undefined) return { k: 'eof', v: '<eof>', line: this.line };
      if (c === '\n') { this.line++; this.i++; continue; } if (/\s/.test(c)) { this.i++; continue; }
      if (s.startsWith('--', this.i)) { this.i += 2; if (s.startsWith('[[', this.i)) { const e = s.indexOf(']]', this.i); if (e < 0) { this.line += s.slice(this.i).split('\n').length - 1; this.fail('unfinished long comment', '<eof>', 'A --[[ comment needs a closing ]].'); } this.line += s.slice(this.i, e).split('\n').length - 1; this.i = e + 2; } else while (this.i < s.length && s[this.i] !== '\n') this.i++; continue; }
      const line = this.line, a = this.i;
      if (/[A-Za-z_]/.test(c)) { while (/\w/.test(s[this.i] || '')) this.i++; const v = s.slice(a, this.i); return { k: KW.has(v) ? 'kw' : 'name', v, line }; }
      if (/\d/.test(c) || (c === '.' && /\d/.test(s[this.i + 1] || ''))) {
        while (/[\d.]/.test(s[this.i] || '')) this.i++; if (/[eE]/.test(s[this.i] || '')) { this.i++; if (/[+-]/.test(s[this.i] || '')) this.i++; } while (/\w/.test(s[this.i] || '')) this.i++;
        const v = s.slice(a, this.i); if (!/^(0[xX][\da-fA-F]+|(\d+\.?\d*|\.\d+)([eE][+-]?\d+)?)$/.test(v)) this.fail('malformed number', v, /f$/i.test(v) ? 'Lua numbers have no f behind them. Just write ' + v.slice(0, -1) + '.' : 'Something is wrong with this number.');
        return { k: 'num', v, n: Number(v), line };
      }
      if (c === '"' || c === "'") { this.i++; let out = ''; for (;;) { const q = s[this.i]; if (q === undefined) this.fail('unfinished string', '<eof>', 'Text that starts with ' + c + ' must also end with ' + c + '.'); if (q === '\n') this.fail('unfinished string', s.slice(a, this.i), 'Text that starts with ' + c + ' must also end with ' + c + ' on the same line.'); if (q === '\\') { const e = s[this.i + 1]; out += { n: '\n', t: '\t' }[e] || e; if (e === '\n') this.line++; this.i += 2; continue; } this.i++; if (q === c) break; out += q; } return { k: 'str', v: s.slice(a, this.i), s: out, line: this.line }; }
      if (s.startsWith('[[', this.i)) { const e = s.indexOf(']]', this.i); if (e < 0) { this.line += s.slice(this.i).split('\n').length - 1; this.fail('unfinished long string', '<eof>', 'Text that starts with [[ must end with ]].'); } this.i = e + 2; const v = s.slice(a, this.i); this.line += v.split('\n').length - 1; return { k: 'str', v, s: v.slice(2, -2).replace(/^\n/, ''), line: this.line }; }
      const op = ['...', '..', '==', '~=', '<=', '>='].find(o => s.startsWith(o, this.i)) || c; this.i += op.length; return { k: 'op', v: op, line };
    }
  }
}
// ---------------------------------------------------------------- parser, the way Lua 5.1 does it
const PRI = { '+': [6, 6], '-': [6, 6], '*': [7, 7], '/': [7, 7], '%': [7, 7], '^': [10, 9], '..': [5, 4], '~=': [3, 3], '==': [3, 3], '<': [3, 3], '<=': [3, 3], '>': [3, 3], '>=': [3, 3], and: [2, 2], or: [1, 1] };
class Parser {
  constructor(src) { this.x = new Lexer(src); this.t = this.x.next(); this.ahead = null; this.last = 1; this.loops = [0]; }
  next() { this.last = this.t.line; this.t = this.ahead || this.x.next(); this.ahead = null; }
  peek() { if (!this.ahead) this.ahead = this.x.next(); return this.ahead; }
  is(v) { return (this.t.k === 'kw' || this.t.k === 'op') && this.t.v === v; }
  take(v) { if (this.is(v)) { this.next(); return true; } return false; }
  err(msg, plain) { throw new LuaError(this.t.line, msg + " near '" + this.t.v + "'", plain || ''); }
  need(v, plain) { if (!this.take(v)) this.err("'" + v + "' expected", plain); }
  close(what, who, line) {
    if (this.take(what)) return; const extra = "Every '" + who + "' needs its own '" + what + "'.";
    if (line === this.t.line) this.err("'" + what + "' expected", what === ')' || what === '}' || what === ']' ? 'A ' + who + ' was opened and never closed with ' + what + '.' : extra);
    this.err("'" + what + "' expected (to close '" + who + "' at line " + line + ')', what === '}' ? (this.t.v === ':' ? 'In a Lua table it is name = value, with an equals sign, not a colon.' : this.t.v === '==' ? '== compares. In a table it is name = value, with one =.' : 'Something is wrong here, or a comma is missing before it.') : what === ')' ? 'A ( was opened and never closed with ).' : this.t.k === 'eof' || what !== 'end' ? extra + (this.elseIf ? " And 'else if' starts a second if. In one word, elseif, it does not." : '') : "Lua didn't expect '" + this.t.v + "' here.");
  }
  name(plain) { if (this.t.k !== 'name') this.err("'<name>' expected", this.t.k === 'kw' ? "'" + this.t.v + "' is a Lua word, it can't be a name." : plain || 'A name was expected here.'); const v = this.t.v; this.next(); return v; }
  chunk() { const b = this.block(); if (this.t.k !== 'eof') this.err("'<eof>' expected", this.is('end') ? "There is one 'end' too many." : "'" + this.t.v + "' has no 'if' that it belongs to."); return b; }
  ends() { return this.t.k === 'eof' || (this.t.k === 'kw' && ['else', 'elseif', 'end', 'until'].includes(this.t.v)); }
  block() { const b = { k: 'block', s: [] }; let last = false, semi = false; while (!last && !this.ends()) { this.glued = b.s.length && this.t.line === this.last && !semi; const s = this.stat(); last = s.k === 'return' || s.k === 'break'; b.s.push(s); semi = this.take(';'); } return b; }
  stat() {
    const line = this.t.line, t = this.t;
    if (t.k === 'kw') switch (t.v) {
      case 'if': {
        const n = { k: 'if', c: [], line }; do { const w = this.t.v; this.next(); const e = this.expr(); this.then(w); n.c.push([e, this.block()]); } while (this.is('elseif'));
        if (this.take('else')) { if (this.is('if') && this.t.line === this.last) this.elseIf = true; n.e = this.block(); } this.close('end', 'if', line); return n;
      }
      case 'while': { this.next(); const c = this.expr(); this.need('do', "After the condition of a while comes 'do'."); const b = this.loop(); this.close('end', 'while', line); return { k: 'while', c, b, line }; }
      case 'do': { this.next(); const b = this.block(); this.close('end', 'do', line); return b; }
      case 'for': {
        this.next(); const a = this.name('After for comes a name, without ( ).'); if (this.t.v !== '=' && this.t.v !== ',' && !this.is('in')) this.err("'=' or 'in' expected", 'It goes: for i = 1, 8 do   or   for i, item in ipairs(list) do.');
        if (this.take('=')) { const f = this.expr(); this.need(',', 'for i = first, last do: there is a comma between them.'); const l = this.expr(), s = this.take(',') ? this.expr() : null; this.need('do', "The first line of a for ends with 'do'."); const b = this.loop(); this.close('end', 'for', line); return { k: 'for', a, f, l, s, b, line }; }
        const names = [a]; while (this.take(',')) names.push(this.name()); this.need('in'); const e = this.list(); this.need('do', "The first line of a for ends with 'do'."); const b = this.loop(); this.close('end', 'for', line); return { k: 'forin', names, e, b, line };
      }
      case 'repeat': { this.next(); const b = this.loop(); this.close('until', 'repeat', line); return { k: 'repeat', b, c: this.expr(), line }; }
      case 'function': { this.next(); const n1 = this.name("A function's name was expected."); let v = { k: 'name', n: n1, line }, self = false, full = n1; while (this.is('.')) { this.next(); const n = this.name(); v = { k: 'index', o: v, i: { k: 'const', v: n }, line }; full += '.' + n; } if (this.take(':')) { const n = this.name(); v = { k: 'index', o: v, i: { k: 'const', v: n }, line }; full += ':' + n; self = true; } return { k: 'set', v: [v], e: [this.body(self, line, full)], line }; }
      case 'local': { this.next(); if (this.take('function')) { const n = this.name(); return { k: 'localf', n, f: this.body(false, line, n), line }; } const names = []; do names.push(this.name('After local comes a name.')); while (this.take(',')); return { k: 'local', names, e: this.take('=') ? this.list() : [], line }; }
      case 'return': { this.next(); const e = this.ends() || this.is(';') ? [] : this.list(); return { k: 'return', e, line }; }
      case 'break': { this.next(); if (!this.loops[this.loops.length - 1]) this.err('no loop to break', 'break only works inside a loop.'); return { k: 'break', line }; }
    }
    // a call or an assignment
    const e = this.suffixed(); if (e.k === 'call' || e.k === 'method') return { k: 'call', e, line };
    const v = [e], ok = x => x.k === 'name' || x.k === 'index'; const plain = this.whyNot(e);
    if (!ok(e)) this.err('syntax error', plain); while (this.take(',')) { const n = this.suffixed(); if (!ok(n)) this.err('syntax error'); v.push(n); } if (!ok(e)) this.err('syntax error', plain); this.need('=', plain);
    return { k: 'set', v, e: this.list(), line };
  }
  /** Plain words for "= expected": what people type from other languages. */
  whyNot(e) {
    const v = this.t.v, nm = e.k === 'name' ? e.n : e.k === 'index' && e.i.k === 'const' ? (e.o.k === 'name' ? e.o.n + '.' : '') + e.i.v : 'x';
    if (v === '==') return '== compares. To put a value in, use one =.'; if (['+', '-', '*', '/'].includes(v)) return 'Lua has no ' + v + v + ' and no ' + v + '=. Write it out: ' + nm + ' = ' + nm + ' ' + v + ' 1.';
    if (e.k === 'name' && ['Local', 'var', 'let', 'int', 'float', 'auto', 'bool'].includes(e.n)) return e.n === 'Local' ? "Lua cares about capitals: it's 'local'." : "Lua has no types. A new variable starts with 'local'."; if (['Function', 'If', 'Return', 'For', 'While', 'End'].includes(nm)) return "Lua cares about capitals: it's '" + nm.toLowerCase() + "'.";
    if (this.glued) return "Two values stand next to each other on this line. Something is missing between them, like * or + .";
    if (v === '!') return 'Lua writes "not equal" as ~= and "not" as the word not.'; return 'A line in Lua is a call, like ' + 'door:Open()' + ', or puts a value in something with =. This is neither.';
  }
  then(w) { const v = this.t.v; if (!this.take('then')) this.err("'then' expected", v === '=' ? (/^[<>]/.test(this.x.s.slice(this.x.i)) ? "The = comes second: it's " + this.x.s[this.x.i] + '= .' : 'One = puts a value in. To compare use ==, <= or >=.') : v === '!' ? 'Not equal is ~= in Lua.' : v === '&' || v === '|' ? 'Lua uses the words and / or.' : v === '{' ? "Lua has no { } around code. It's: " + w + " ... then ... end." : "After the condition of an " + w + " comes 'then'."); }
  loop() { this.loops.push(this.loops.pop() + 1); const b = this.block(); this.loops.push(this.loops.pop() - 1); return b; }
  body(self, line, name) {
    this.need('(', "After the name of a function comes ( )."); const p = self ? ['self'] : []; let va = false; if (!this.is(')')) do { if (this.take('...')) { va = true; break; } if (this.t.k !== 'name') this.err("<name> or '...' expected", 'The name of a parameter was expected.'); p.push(this.name()); } while (this.take(',')); this.need(')', 'The list of parameters needs its closing ).');
    this.loops.push(0); const b = this.block(); this.close('end', 'function', line); this.loops.pop(); return { k: 'func', p, va, b, line, name };
  }
  list() { const l = [this.expr()]; while (this.take(',')) l.push(this.expr()); return l; }
  prim() {
    const line = this.t.line; if (this.t.k === 'name') { const n = this.t.v; this.next(); return { k: 'name', n, line }; }
    if (this.take('(')) { const e = this.expr(); this.close(')', '(', line); return { k: 'par', e, line }; }
    const v = this.t.v; this.err('unexpected symbol', { then: 'The question between if and then is missing.', do: 'Something is missing before do.', ',': 'A value is missing here, before the comma.', '!': 'Lua writes "not" as the word not, and "not equal" as ~=.', ')': 'A value is missing here.', '=': 'There is one = too many, or the order is wrong.', '>': 'The = comes second: >= .', '<': 'The = comes second: <= .', '{': 'Lua has no { } around code: use then / do ... end.', '&': 'Lua uses the word and.', '|': 'Lua uses the word or.', '+': 'Lua has no ++ and no +=. Write x = x + 1.', '-': 'Lua has no -- to count down (that starts a comment) and no -=. Write x = x - 1.', '<eof>': 'The file stops in the middle of a line.' }[v] || (this.t.k === 'kw' ? "A value was expected, and '" + v + "' is a Lua word." : "Lua didn't expect this here."));
  }
  suffixed() {
    let e = this.prim(); for (;;) {
      const t = this.t, line = t.line;
      if (t.k === 'op' && t.v === '.') { this.next(); e = { k: 'index', o: e, i: { k: 'const', v: this.name('A name was expected after the dot.') }, line }; }
      else if (t.k === 'op' && t.v === '[') { this.next(); const i = this.expr(); this.need(']', 'The [ needs its closing ].'); e = { k: 'index', o: e, i, line }; }
      else if (t.k === 'op' && t.v === ':') { this.next(); const n = this.name(this.t.k === 'kw' ? '' : 'After a colon comes the name of a function. In a table a value is given with =, like health = 100.'); e = { k: 'method', o: e, n, a: this.args(line), line }; }
      else if ((t.k === 'op' && (t.v === '(' || t.v === '{')) || t.k === 'str') e = { k: 'call', f: e, a: this.args(line), line };
      else return e;
    }
  }
  args() {
    const t = this.t; if (t.k === 'str') { this.next(); return [{ k: 'const', v: t.s, line: t.line }]; } if (t.k === 'op' && t.v === '{') return [this.table()];
    if (!(t.k === 'op' && t.v === '(')) this.err('function arguments expected', 'A colon is for calling: name:Function( ). To read a value use a dot.'); const line = t.line; if (line !== this.last) this.err('ambiguous syntax (function call x new statement)');
    this.next(); const a = this.is(')') ? [] : this.list(); this.close(')', '(', line); return a;
  }
  table() {
    const line = this.t.line, n = { k: 'table', a: [], line }; this.need('{');
    while (!this.is('}')) {
      if (this.t.k === 'name') { const p = this.peek(); if (p.k === 'op' && p.v === '=') { const key = this.t.v; this.next(); this.next(); n.a.push([{ k: 'const', v: key }, this.expr()]); } else n.a.push([null, this.expr()]); }
      else if (this.is('[')) { this.next(); const k = this.expr(); this.need(']'); this.need('='); n.a.push([k, this.expr()]); } else n.a.push([null, this.expr()]);
      if (!this.take(',') && !this.take(';')) break;
    }
    this.close('}', '{', line); return n;
  }
  simple() {
    const t = this.t, line = t.line; if (t.k === 'num') { this.next(); return { k: 'const', v: t.n, line }; } if (t.k === 'str') { this.next(); return { k: 'const', v: t.s, line }; }
    if (t.k === 'kw') { if (t.v === 'nil') { this.next(); return { k: 'const', v: undefined, line }; } if (t.v === 'true' || t.v === 'false') { this.next(); return { k: 'const', v: t.v === 'true', line }; } if (t.v === 'function') { this.next(); return this.body(false, line, '?'); } }
    if (t.k === 'op' && t.v === '{') return this.table(); if (t.k === 'op' && t.v === '...') this.err("cannot use '...' outside a vararg function"); return this.suffixed();
  }
  expr(lim = 0) {
    let l; const t = this.t, line = t.line; if (this.is('not') || this.is('-') || this.is('#')) { this.next(); l = { k: 'un', op: t.v, a: this.expr(8), line }; } else l = this.simple();
    for (;;) { const o = this.t, p = (o.k === 'op' || o.k === 'kw') && PRI[o.v]; if (!p || p[0] <= lim) return l; this.next(); l = { k: 'bin', op: o.v, a: l, b: this.expr(p[1]), line: o.line }; }
  }
}
// ---------------------------------------------------------------- values
class Table {
  constructor(js) { this.js = js || null; this.h = new Map(); }
  get(k) { return this.js ? toLua(this.js[k]) : this.h.get(k); }
  set(k, v) { if (this.js) this.js[k] = v; else if (v === undefined) this.h.delete(k); else this.h.set(k, v); }
  len() { let n = 0; while (this.h.get(n + 1) !== undefined) n++; return n; }
}
const toLua = v => v === null ? undefined : typeof v === 'string' ? v.replace(/^\w+::/, '') : Array.isArray(v) ? v.reduce((t, x, i) => { t.set(i + 1, toLua(x)); return t; }, new Table()) : v && typeof v === 'object' && !(v instanceof Table) && !v.lua ? new Table(v) : v;
const type = v => v === undefined ? 'nil' : v instanceof Table ? 'table' : typeof v === 'function' || (v && v.lua) ? 'function' : typeof v;
const str = v => v === undefined ? 'nil' : type(v) === 'table' ? 'table: 0x01' : type(v) === 'function' ? 'function: 0x01' : typeof v === 'number' ? String(parseFloat(v.toPrecision(14))) : String(v);
const RET = 1, BRK = 2;

class Runtime {
  constructor(prog) {
    this.p = prog; this.o = prog.o || {}; this.log = []; this.host = {}; this.base = 1; this.steps = 0; this.G = new Table(); this.fresh = []; this.deep = 0; this.lib(); this.quiet = true;
    this.exec(prog.pre, null, 0); this.known = new Set(); this.gather(this.G, 0); this.quiet = false; this.exec(prog.ast, null, 0);
    this.self = this.G.get(this.o.self) || this.G;
  }
  gather(t, d) { for (const [k, v] of t.h) if (typeof k === 'string') { this.known.add(k); if (v instanceof Table && d < 3 && !v.js) this.gather(v, d + 1); } }
  // ---- what the level and the tests use
  own(n) { const s = this.self; if (s.get(n) !== undefined) return n; const q = n.replace(/^m_(p(?=[A-Z]))?/, ''); return q[0].toLowerCase() + q.slice(1); }
  get(n) { const k = this.own(n), v = this.self.get(k); if (v instanceof Table && !v.js && v.get('x') !== undefined) return { x: v.get('x'), y: v.get('y'), z: v.get('z') }; const en = this.o.enums && this.o.enums[k]; return en && typeof v === 'string' ? en + '::' + v : v; }
  set(n, v) { this.self.set(this.own(n), toLua(v)); return this; }
  count(n) { return this.log.filter(l => l.f === n).length; }
  last(n) { const l = this.log.filter(l => l.f === n).pop(); return l && l.a; }
  clear() { this.log.length = 0; return this; }
  stub(c) { const g = this.G.get(c) || this.G.get(c.replace(/^[CI](?=[A-Z])/, '')), t = new Table(); if (g instanceof Table) for (const [k, v] of g.h) t.h.set(k, v); return t; }
  call(n, ...a) { this.steps = 0; if (n === 'Initialize') n = 'OnInit'; const f = this.self.get(n); if (f === undefined) throw new RunError('missing', n + ' is not there'); return this.invoke(f, [this.self, ...a.map(toLua)], 0)[0]; }
  /** Names the script made up or asked for in vain that look like a real one. */
  hint() { for (const n of this.fresh) { const l = [...this.known].filter(x => x !== n && !this.G.h.has(x)); const m = l.find(x => x.toLowerCase() === n.toLowerCase()) || l.find(x => dist(x, n) <= (n.length > 5 ? 2 : 1)); if (m) return "Lua never complains about a wrong name, it just finds nothing (nil). You wrote '" + n + "'. Did you mean '" + m + "'?"; } return ''; }

  fail(line, msg, plain) { const e = new RunError('lua', msg); e.at = { line, code: '', msg, plain: plain || '' }; e.lua = true; throw e; }
  lib() {
    const G = this.G, T = o => { const t = new Table(); for (const k in o) t.h.set(k, o[k]); return t; }, rt = this, num = (v, i, n, ln) => { if (typeof v !== 'number') { const q = Number(v); if (typeof v === 'string' && v.trim() && !isNaN(q)) return q; rt.fail(ln, "bad argument #" + i + " to '" + n + "' (number expected, got " + (v === undefined ? 'no value' : type(v)) + ')'); } return v; };
    const m1 = (n, f) => (a, ln) => [f(num(a[0], 1, n, ln))], tab = (a, n, ln) => { if (!(a[0] instanceof Table)) rt.fail(ln, "bad argument #1 to '" + n + "' (table expected, got " + (a.length ? type(a[0]) : 'no value') + ')', a[0] === undefined ? 'The list is nil: does it exist under this name? Maybe self. is missing in front.' : ''); return a[0]; };
    // host(name, answer) = a method of the engine (needs self), func(name, answer) = a plain engine function
    const eng = (method) => a => { const [name, def, want] = a; const f = (b, ln, how) => { const o = method ? b[0] : null, r = method ? b.slice(1) : b; if (method && !(o instanceof Table)) rt.fail(ln, "attempt to index local 'self' (" + (o === undefined ? 'a nil value' : 'a ' + type(o) + ' value') + ')', name + " was called with a dot, so it doesn't know which object it belongs to. Use a colon: " + (how || 'object') + ':' + name + '( ).'); if (want && type(r[0]) !== want) rt.fail(ln, "bad argument #1 to '" + name + "' (" + want + ' expected, got ' + (r.length ? type(r[0]) : 'no value') + ')', r[0] === undefined && want === 'string' ? 'Text goes between quotes. Without quotes Lua looks for a variable with that name, and there is none.' : ''); rt.log.push({ f: name, a: r, o }); const h = rt.host[name]; return [toLua(h === undefined ? def : typeof h === 'function' ? h(...r, o) : h)]; }; return [f]; };
    const all = { host: eng(true), func: eng(false),
      print: () => [], type: a => [type(a[0])], tostring: a => [str(a[0])], tonumber: a => { const n = Number(a[0]); return [a[0] === undefined || a[0] === '' || isNaN(n) || typeof a[0] === 'boolean' ? undefined : n]; },
      ipairs: (a, ln) => { const t = tab(a, 'ipairs', ln); return [b => { const i = b[1] + 1, v = t.get(i); return v === undefined ? [undefined] : [i, v]; }, t, 0]; }, pairs: (a, ln) => { const t = tab(a, 'pairs', ln), ks = [...t.h.keys()]; let i = 0; return [() => { while (i < ks.length) { const k = ks[i++]; if (t.h.has(k)) return [k, t.h.get(k)]; } return [undefined]; }, t, undefined]; },
      math: T({ abs: m1('abs', Math.abs), floor: m1('floor', Math.floor), ceil: m1('ceil', Math.ceil), sqrt: m1('sqrt', Math.sqrt), max: (a, ln) => [Math.max(...a.map((v, i) => num(v, i + 1, 'max', ln)))], min: (a, ln) => [Math.min(...a.map((v, i) => num(v, i + 1, 'min', ln)))], random: () => [Math.random()], huge: Infinity, pi: Math.PI }),
      string: T({ upper: a => [str(a[0]).toUpperCase()], lower: a => [str(a[0]).toLowerCase()], len: a => [str(a[0]).length] }), table: T({ insert: (a, ln) => { const t = tab(a, 'insert', ln); t.set(t.len() + 1, a[1]); return []; }, getn: (a, ln) => [tab(a, 'getn', ln).len()], remove: (a, ln) => { const t = tab(a, 'remove', ln), n = t.len(), v = t.get(n); t.set(n, undefined); return [v]; } }) };
    for (const k in all) G.h.set(k, all[k]);
  }
  tick() { if (++this.steps > 20000) throw new RunError('hang', 'The loop never ends: the game hangs.'); }
  // ---- scopes: { v: Map, up, d } d = depth of the function (for "local" / "upvalue")
  find(n, sc) { for (let s = sc; s; s = s.up) if (s.v.has(n)) return s; return null; }
  /** What Lua calls an expression in its messages: local 'x', global 'x', field 'x' ... */
  what(e, sc, d) { if (e.k === 'name') { const s = this.find(e.n, sc); return (s ? (s.d === d ? 'local' : 'upvalue') : 'global') + " '" + e.n + "'"; } if (e.k === 'index' && e.i.k === 'const' && typeof e.i.v === 'string') return "field '" + e.i.v + "'"; return ''; }
  bad(verb, e, v, sc, d, line) {
    const w = this.what(e, sc, d), nm = e.k === 'name' ? e.n : e.k === 'index' && e.i.k === 'const' ? e.i.v : null; let p = '';
    if (v === undefined && nm) { const inSelf = w.startsWith('global') && this.self0 && this.self0.get(nm) !== undefined; p = nm === 'self' ? 'There is no self here. Write the function with a colon: function Name:Function( ).' : inSelf ? "There is no variable '" + nm + "', but the object has one: self." + nm + '.' : "'" + nm + "' is nil: Lua found nothing under this name." + this.near(nm); }
    else if (verb === 'perform arithmetic on' && typeof v === 'string') p = 'This is a text. To glue texts together Lua uses two dots: a .. b.'; else if (verb === 'call' && v instanceof Table) p = 'This is a list, not a function. To go through a list use: for i, item in ipairs(list) do.';
    this.fail(line, 'attempt to ' + verb + ' ' + (w ? w + ' (a ' + type(v) + ' value)' : 'a ' + type(v) + ' value'), p);
  }
  near(n) { const l = [...this.known].filter(x => x !== n); const m = l.find(x => x.toLowerCase() === n.toLowerCase()) || l.find(x => dist(x, n) <= (n.length > 5 ? 2 : 1)); return m ? " Did you mean '" + m + "'?" : ''; }
  invoke(f, a, line, how) {
    if (typeof f === 'function') return f(a, line, how) || []; const s = { v: new Map(), up: f.sc, d: f.d }; f.lua.p.forEach((n, i) => s.v.set(n, a[i])); if (++this.deep > 150) this.fail(f.lua.line, 'stack overflow'); const was = this.self0; if (a[0] instanceof Table && f.lua.p[0] === 'self') this.self0 = a[0]; const r = this.exec(f.lua.b, s, f.d); this.deep--; this.self0 = was; return r && r[0] === RET ? r[1] : [];
  }
  exec(b, up, d) { const sc = { v: new Map(), up, d }; for (const s of b.s) { const r = this.st(s, sc, d); if (r) return r; } }
  many(l, sc, d) { const o = []; l.forEach((e, i) => { if (i === l.length - 1 && (e.k === 'call' || e.k === 'method')) o.push(...this.mv(e, sc, d)); else o.push(this.ev(e, sc, d)); }); return o; }
  st(s, sc, d) {
    this.tick(); const yes = v => v !== undefined && v !== false;
    switch (s.k) {
      case 'block': return this.exec(s, sc, d);
      case 'if': for (const [c, b] of s.c) if (yes(this.ev(c, sc, d))) return this.exec(b, sc, d); return s.e && this.exec(s.e, sc, d);
      case 'while': while (yes(this.ev(s.c, sc, d))) { const r = this.exec(s.b, sc, d); if (r) { if (r[0] === BRK) break; return r; } this.tick(); } return;
      case 'repeat': do { const r = this.exec(s.b, sc, d); if (r) { if (r[0] === BRK) break; return r; } this.tick(); } while (!yes(this.ev(s.c, sc, d))); return;
      case 'for': { const n = (e, w) => { const v = this.ev(e, sc, d), q = typeof v === 'string' && v.trim() ? Number(v) : v; if (typeof q !== 'number' || isNaN(q)) this.fail(s.line, "'for' " + w + ' must be a number'); return q; }; const f = n(s.f, 'initial value'), l = n(s.l, 'limit'), t = s.s ? n(s.s, 'step') : 1; for (let i = f; t > 0 ? i <= l : i >= l; i += t) { const q = { v: new Map([[s.a, i]]), up: sc, d }, r = this.exec(s.b, q, d); if (r) { if (r[0] === BRK) break; return r; } this.tick(); } return; }
      case 'forin': { const [f, t, c0] = this.many(s.e, sc, d); let c = c0; for (;;) { if (type(f) !== 'function') this.fail(s.line, 'attempt to call a ' + type(f) + ' value', f instanceof Table ? 'A list can not go behind in by itself. Put ipairs around it: in ipairs(list) do.' : f === undefined ? 'What stands behind in is nil. A list goes in like this: in ipairs(list) do.' : ''); const v = this.invoke(f, [t, c], s.line); if (v[0] === undefined) return; c = v[0]; const q = { v: new Map(s.names.map((n, i) => [n, v[i]])), up: sc, d }, r = this.exec(s.b, q, d); if (r) { if (r[0] === BRK) return; return r; } this.tick(); } }
      case 'set': { const obj = s.v.map(v => v.k === 'index' ? [this.ev(v.o, sc, d), this.ev(v.i, sc, d)] : null), e = this.many(s.e, sc, d); s.v.forEach((v, i) => { if (v.k === 'name') { const q = this.find(v.n, sc); if (q) q.v.set(v.n, e[i]); else { this.newName(v.n, this.G); this.G.set(v.n, e[i]); } } else { const [o, k] = obj[i]; if (!(o instanceof Table)) this.bad('index', v.o, o, sc, d, v.line); if (k === undefined) this.fail(v.line, 'table index is nil'); this.newName(k, o); o.set(k, e[i]); } }); return; }
      case 'local': { const e = this.many(s.e, sc, d); s.names.forEach((n, i) => sc.v.set(n, e[i])); return; }
      case 'localf': sc.v.set(s.n, undefined); sc.v.set(s.n, { lua: s.f, sc, d: d + 1 }); return;
      case 'return': return [RET, this.many(s.e, sc, d)]; case 'break': return [BRK];
      case 'call': this.mv(s.e, sc, d); return;
    }
  }
  newName(k, o) { if (!this.quiet && typeof k === 'string' && o.get(k) === undefined && !this.known.has(k) && !this.fresh.includes(k)) this.fresh.push(k); }
  mv(e, sc, d) {
    if (e.k === 'method') { const o = this.ev(e.o, sc, d); if (typeof o === 'string') { const f = this.G.get('string').get(e.n); if (f) return this.invoke(f, [o, ...this.many(e.a, sc, d)], e.line); this.fail(e.line, "attempt to call method '" + e.n + "' (a nil value)", 'This is a text, and a text has no ' + e.n + '.'); } if (!(o instanceof Table)) this.bad('index', e.o, o, sc, d, e.line); const f = o.get(e.n), a = this.many(e.a, sc, d); if (type(f) !== 'function') this.fail(e.line, "attempt to call method '" + e.n + "' (a " + type(f) + ' value)', f === undefined ? "There is no function '" + e.n + "' on this object." + this.near(e.n) : e.n + ' is a value, not a function.'); return this.invoke(f, [o, ...a], e.line); }
    if (e.k === 'call') { const f = this.ev(e.f, sc, d), a = this.many(e.a, sc, d); if (type(f) !== 'function') this.bad('call', e.f, f, sc, d, e.line); return this.invoke(f, a, e.line, e.f.k === 'index' ? (e.f.o.k === 'name' ? e.f.o.n : e.f.o.k === 'index' && e.f.o.i.k === 'const' ? (e.f.o.o.k === 'name' ? e.f.o.o.n + '.' : '') + e.f.o.i.v : null) : null); }
    return [this.ev(e, sc, d)];
  }
  ev(e, sc, d) {
    switch (e.k) {
      case 'const': return e.v; case 'par': return this.ev(e.e, sc, d);
      case 'name': { const s = this.find(e.n, sc); if (s) return s.v.get(e.n); const v = this.G.get(e.n); if (v === undefined) this.newName(e.n, this.G); return v; }
      case 'index': { const o = this.ev(e.o, sc, d); if (typeof o === 'string') return this.G.get('string').get(this.ev(e.i, sc, d)); if (!(o instanceof Table)) this.bad('index', e.o, o, sc, d, e.line); const k = this.ev(e.i, sc, d), v = o.get(k); if (v === undefined) this.newName(k, o); return v; }
      case 'call': case 'method': return this.mv(e, sc, d)[0];
      case 'func': return { lua: e, sc, d: d + 1 };
      case 'table': { const t = new Table(); let n = 1; e.a.forEach(([k, v], i) => { if (k) { const q = this.ev(k, sc, d); if (q === undefined) this.fail(e.line, 'table index is nil'); t.set(q, this.ev(v, sc, d)); } else if (i === e.a.length - 1 && (v.k === 'call' || v.k === 'method')) this.mv(v, sc, d).forEach(x => t.set(n++, x)); else t.set(n++, this.ev(v, sc, d)); }); return t; }
      case 'un': { const v = this.ev(e.a, sc, d); if (e.op === 'not') return v === undefined || v === false; if (e.op === '#') { if (typeof v === 'string') return v.length; if (v instanceof Table) return v.len(); this.bad('get length of', e.a, v, sc, d, e.line); } return -this.num(e.a, v, sc, d, e.line); }
      case 'bin': {
        if (e.op === 'and') { const a = this.ev(e.a, sc, d); return a === undefined || a === false ? a : this.ev(e.b, sc, d); } if (e.op === 'or') { const a = this.ev(e.a, sc, d); return a === undefined || a === false ? this.ev(e.b, sc, d) : a; }
        const a = this.ev(e.a, sc, d), b = this.ev(e.b, sc, d); if (e.op === '==') return a === b; if (e.op === '~=') return a !== b;
        if (e.op === '..') { for (const [x, v] of [[e.b, b], [e.a, a]]) if (typeof v !== 'string' && typeof v !== 'number') { const bv = typeof a === 'string' || typeof a === 'number' ? [e.b, b] : [e.a, a]; void x; this.bad('concatenate', bv[0], bv[1], sc, d, e.line); } return str(a) + str(b); }
        if (['<', '>', '<=', '>='].includes(e.op)) { let [p, q] = [type(a), type(b)]; if (p !== q || (p !== 'number' && p !== 'string')) { if (e.op[0] === '>') [p, q] = [q, p]; const nil = a === undefined ? e.a : b === undefined ? e.b : null, w = nil && (nil.k === 'name' ? nil.n : nil.k === 'index' && nil.i.k === 'const' ? nil.i.v : null); this.fail(e.line, p === q ? 'attempt to compare two ' + p + ' values' : 'attempt to compare ' + p + ' with ' + q, w ? "'" + w + "' is nil: Lua found nothing under this name." + (nil.k === 'name' && this.self0 && this.self0.get(w) !== undefined ? ' The object has one: self.' + w + '.' : this.near(w)) : 'You can only compare a number with a number.'); } return e.op === '<' ? a < b : e.op === '>' ? a > b : e.op === '<=' ? a <= b : a >= b; }
        const nb = typeof b === 'number' || (typeof b === 'string' && b.trim() && !isNaN(Number(b))); if (!nb) { const na = typeof a === 'number' || (typeof a === 'string' && a.trim() && !isNaN(Number(a))); if (na) this.num(e.b, b, sc, d, e.line); } const x = this.num(e.a, a, sc, d, e.line), y = this.num(e.b, b, sc, d, e.line);
        return e.op === '+' ? x + y : e.op === '-' ? x - y : e.op === '*' ? x * y : e.op === '/' ? x / y : e.op === '%' ? x - Math.floor(x / y) * y : Math.pow(x, y);
      }
    }
  }
  num(e, v, sc, d, line) { if (typeof v === 'number') return v; if (typeof v === 'string' && v.trim() && !isNaN(Number(v))) return Number(v); this.bad('perform arithmetic on', e, v, sc, d, line); }
}

const cache = new Map();
function compile(src, decls, file, o) {
  const prog = { errors: [], ast: null, o, runs: [] }; if (!cache.has(decls)) cache.set(decls, new Parser(decls || '').chunk()); prog.pre = cache.get(decls);
  try { prog.ast = new Parser(src).chunk(); } catch (e) { if (!(e instanceof LuaError)) throw e; prog.errors.push({ line: e.line, code: '', msg: e.message, plain: e.plain }); return prog; }
  prog.run = () => { const r = new Runtime(prog); prog.runs.push(r); return r; };
  prog.hint = () => { for (const r of prog.runs) { const h = r.hint(); if (h) return h; } return ''; };
  return prog;
}
function paint(line) {
  const out = [], re = /(--.*$)|("(?:[^"\\]|\\.)*"?)|('(?:[^'\\]|\\.)*'?)|(\b\d+(?:\.\d+)?\w*)|([A-Za-z_]\w*)|(\s+)|(.)/g; let m;
  while ((m = re.exec(line))) { const s = m[0]; let k = 'op'; if (m[1]) k = 'com'; else if (m[2] || m[3]) k = 'str'; else if (m[4]) k = 'num'; else if (m[6]) k = 'ws'; else if (m[5]) k = KW.has(s) ? 'key' : NAMES.has(s) ? 'dir' : /^\s*\(/.test(line.slice(re.lastIndex)) ? 'fn' : /^[A-Z]/.test(s) ? 'type' : 'id'; out.push([s, k]); }
  return out;
}
root.Lua = { id: 'lua', compile, paint, Parser, Table };
})(typeof window !== 'undefined' ? window : globalThis);

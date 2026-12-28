// CinderCode Forge - Copyright (C) 2026 Gform
// SPDX-License-Identifier: GPL-3.0-or-later. Additional terms (keep the credit, mark changes): see NOTICE.md
//
// A small C# checker for the game "Broken Build": the part of C# the objectives use, with the compiler's own error numbers
// (checked against Roslyn) and a plain-words line. The finished program runs on the same runner as the C++ one (cpp.js).
(function (root) {
'use strict';
const { Runtime, lookup, dist, ty } = Cpp.inside, { RunError } = Cpp;
class CsError extends Error { constructor(line, code, msg, plain) { super(msg); this.line = line; this.code = code; this.plain = plain || ''; } }

const NUM = ['int', 'float', 'double', 'long', 'uint', 'byte', 'short', 'char'];
const BUILTIN = new Set(['void', 'bool', 'string', 'object', 'decimal', ...NUM]);
const MODS = new Set(['public', 'private', 'protected', 'internal', 'static', 'virtual', 'override', 'abstract', 'sealed', 'readonly', 'const', 'partial', 'event', 'async']);
const KEYWORDS = new Set(['if', 'else', 'for', 'foreach', 'in', 'while', 'do', 'switch', 'case', 'default', 'break', 'continue', 'return', 'class', 'struct', 'interface', 'enum',
  'true', 'false', 'null', 'this', 'base', 'new', 'namespace', 'using', 'ref', 'out', 'is', 'as', 'throw', 'try', 'catch', 'finally', 'lock', 'goto', 'typeof', 'operator', 'delegate', 'params', 'checked', 'unsafe', ...BUILTIN, ...[...MODS].filter(m => m !== 'partial' && m !== 'async')]);
const PUNCT = ['??=', '=>', '->', '::', '++', '--', '==', '!=', '<=', '>=', '&&', '||', '??', '?.', '+=', '-=', '*=', '/=', '%=', '<<', '{', '}', '(', ')', '[', ']', ';', ',', '.', '<', '>', '=', '+', '-', '*', '/', '%', '!', '&', '|', '^', '~', '?', ':'];

function tokenize(src) {
  const out = []; let i = 0, line = 1;
  while (i < src.length) {
    const c = src[i];
    if (c === '\n') { line++; i++; continue; }
    if (/\s/.test(c)) { i++; continue; }
    if (src.startsWith('//', i)) { while (i < src.length && src[i] !== '\n') i++; continue; }
    if (src.startsWith('/*', i)) { const e = src.indexOf('*/', i + 2); if (e < 0) throw new CsError(line, 'CS1035', "End-of-file found, '*/' expected", 'A /* comment needs a closing */.'); line += src.slice(i, e).split('\n').length - 1; i = e + 2; continue; }
    if (/[A-Za-z_]/.test(c)) { let e = i + 1; while (e < src.length && /\w/.test(src[e])) e++; out.push({ k: 'id', v: src.slice(i, e), line, at: i }); i = e; continue; }
    if (/[0-9]/.test(c) || (c === '.' && /[0-9]/.test(src[i + 1] || ''))) {
      const m = /^(\d+\.\d+|\.\d+|\d+)([eE][+-]?\d+)?([fFdDmMuUlL]?)/.exec(src.slice(i)), suf = m[3].toLowerCase();
      out.push({ k: 'num', v: parseFloat(m[1] + (m[2] || '')), ty: suf === 'f' ? 'float' : suf === 'd' || suf === 'm' ? (suf === 'm' ? 'decimal' : 'double') : /[.eE]/.test(m[1] + (m[2] || '')) ? 'double' : 'int', raw: m[0], line, at: i }); i += m[0].length; continue;
    }
    if (c === '"') { let e = i + 1; while (e < src.length && src[e] !== '"' && src[e] !== '\n') e += src[e] === '\\' ? 2 : 1; if (src[e] !== '"') throw new CsError(line, 'CS1010', 'Newline in constant', 'Text that starts with " must also end with " on the same line.'); out.push({ k: 'str', v: src.slice(i + 1, e), line, at: i }); i = e + 1; continue; }
    if (c === "'") {
      let e = i + 1; while (e < src.length && src[e] !== "'" && src[e] !== '\n') e += src[e] === '\\' ? 2 : 1; const body = src.slice(i + 1, e);
      if (src[e] !== "'") throw new CsError(line, body.length > 1 ? 'CS1012' : 'CS1010', body.length > 1 ? 'Too many characters in character literal' : 'Newline in constant', "A ' starts ONE letter and needs a closing '. Text goes between double quotes.");
      if (!body) throw new CsError(line, 'CS1011', 'Empty character literal', "There is nothing between the two '.");
      if (body.length > 1 && body[0] !== '\\') throw new CsError(line, 'CS1012', 'Too many characters in character literal', 'Single quotes are for ONE letter. Text needs double quotes: "' + body + '".');
      out.push({ k: 'chr', v: body, line, at: i }); i = e + 1; continue;
    }
    const p = PUNCT.find(p => src.startsWith(p, i)); if (!p) throw new CsError(line, 'CS1056', "Unexpected character '" + c + "'", 'This character has no meaning in C#' + ('“”‘’'.includes(c) ? ' (curly quotes: type a plain " instead).' : '.'));
    out.push({ k: 'p', v: p, line, at: i }); i += p.length;
  }
  out.push({ k: 'eof', v: '', line, at: src.length }); return out;
}
const show = t => !t ? '?' : t.fnRef ? 'method group' : t.nul ? '<null>' : t.n === 'event' ? 'Action' : t.n + (t.args ? '<' + t.args.map(show).join(', ') + '>' : '') + (t.arr ? '[]' : '');
const isNum = t => t && !t.fnRef && !t.arr && NUM.includes(t.n);
const isInt = t => isNum(t) && !['float', 'double'].includes(t.n);

class Parser {
  constructor(src, known) { this.t = tokenize(src); this.i = 0; this.known = known; }
  get tok() { return this.t[this.i]; }
  peek(n = 1) { return this.t[Math.min(this.i + n, this.t.length - 1)]; }
  is(v) { const t = this.tok; return t.k !== 'str' && t.k !== 'chr' && t.k !== 'eof' && t.v === v; }
  eat(v) { if (this.is(v)) { this.i++; return true; } return false; }
  prev() { return this.t[this.i - 1] || this.tok; }
  name(t) { return t.k === 'eof' ? 'end of file' : t.k === 'num' ? t.raw : t.k === 'str' ? '"' + t.v + '"' : t.v; }
  // C# reports a missing ; ) } where it should have been: right after the last token
  semi() {
    if (this.eat(';')) return; const n = this.tok, w = this.prev();
    if (n.k === 'p' && n.v === ')') throw new CsError(n.line, 'CS1002', '; expected', 'There is a ) with no matching ( before it.');
    throw new CsError(w.line, 'CS1002', '; expected', n.line !== w.line ? 'Every statement ends with ; and this one has none.' : "The compiler thinks the statement is over at '" + this.name(n) + "'. Something is missing or wrong right before it.");
  }
  need(v, why) {
    if (this.eat(v)) return; const w = this.prev(), n = this.tok;
    if (v === ')') throw new CsError(w.line, 'CS1026', ') expected', why || 'A ( was opened and never closed with ).');
    if (v === '}') throw new CsError(w.line, 'CS1513', '} expected', why || 'Every { needs a }.');
    if (v === '{') throw new CsError(w.line, 'CS1514', '{ expected', why || 'A { is missing here.');
    if (v === ';') return this.semi();
    throw new CsError(n.k === 'eof' ? w.line : n.line, 'CS1003', "Syntax error, '" + v + "' expected", why || 'A ' + v + ' is missing here.');
  }
  ident(what) { const n = this.tok; if (n.k !== 'id' || KEYWORDS.has(n.v)) { const kw = n.k === 'id'; throw new CsError(kw ? n.line : this.prev().line, kw ? 'CS1041' : 'CS1001', kw ? "Identifier expected; '" + n.v + "' is a keyword" : 'Identifier expected', 'A name was expected here' + (what ? ' (' + what + ')' : '') + '.'); } this.i++; return n.v; }

  // could a type, followed by a name, start here? (so "Drone d" is a declaration, "a < b" is not)
  declAt(j) {
    const t = this.t[j]; if (!t || t.k !== 'id') return false; if (t.v === 'var') return this.t[j + 1].k === 'id' && !KEYWORDS.has(this.t[j + 1].v);
    if (KEYWORDS.has(t.v) && !BUILTIN.has(t.v)) return false;
    let k = j + 1; if (this.t[k].v === '<') { let d = 0; for (; k < this.t.length; k++) { const v = this.t[k].v; if (v === '<') d++; else if (v === '>') { if (!--d) { k++; break; } } else if (this.t[k].k !== 'id' && v !== ',') return false; } }
    if (this.t[k].v === '[' && this.t[k + 1].v === ']') k += 2; if (this.t[k].v === '?' && this.t[k + 1].k === 'id') k++;
    if (this.t[k].v === '*' && this.t[k + 1].k === 'id') return this.known.classes[t.v] ? 'ptr' : false;
    return this.t[k].k === 'id' && !KEYWORDS.has(this.t[k].v) && (this.t[k].line === t.line || BUILTIN.has(t.v));
  }
  type() {
    const n = this.tok; if (n.k !== 'id' || (KEYWORDS.has(n.v) && !BUILTIN.has(n.v))) throw new CsError(n.k === 'eof' ? this.prev().line : n.line, 'CS1031', 'Type expected', 'A type was expected here (int, float, bool, a class name...).');
    this.i++; const t = ty(n.v); t.line = n.line; if (this.is('<')) { this.i++; t.args = [this.type()]; while (this.eat(',')) t.args.push(this.type()); this.need('>', 'The type between < > needs its closing >.'); }
    if (this.is('[') && this.peek().v === ']') { this.i += 2; t.args = [ty(t.n)]; t.arr = true; } this.eat('?');
    if (this.is('*')) throw new CsError(n.line, 'CS0214', 'Pointers and fixed size buffers may only be used in an unsafe context', 'C# has no * in types: just write ' + n.v + '.');
    return t;
  }
  unit() {
    const out = { decls: [] }; while (this.is('using')) { while (!this.is(';')) { if (this.tok.k === 'eof') this.semi(); this.i++; } this.i++; }
    while (this.tok.k !== 'eof') {
      const mods = this.mods(), t = this.tok;
      if (this.is('}')) throw new CsError(t.line, 'CS1022', 'Type or namespace definition, or end-of-file expected', 'There is one } too many.');
      if (this.is('enum')) out.decls.push(this.enumDecl()); else if (this.is('class') || this.is('struct') || this.is('interface')) out.decls.push(this.classDecl(mods));
      else throw new CsError(t.line, 'CS8803', 'Top-level statements must precede namespace and type declarations.', 'Code in C# lives inside a class.');
    } return out;
  }
  mods() { const m = new Set(); while (this.tok.k === 'id' && (MODS.has(this.tok.v) || (this.tok.v === 'new' && m.size))) { if (this.tok.v === 'partial' && !['class', 'struct', 'interface'].includes(this.peek().v) && !MODS.has(this.peek().v)) break; m.add(this.tok.v); this.i++; } return m; }
  enumDecl() { this.i++; const name = this.ident(), e = this.known.enums[name] = { scoped: true, vals: [] }; this.need('{'); while (!this.is('}')) { e.vals.push(this.ident('a value of the enum')); if (this.eat('=')) this.expr(); if (!this.eat(',')) break; } this.need('}', 'The values of an enum are separated by commas, then comes }.'); this.eat(';'); return { k: 'enum', name }; }
  classDecl(mods) {
    const kind = this.tok.v; this.i++; const name = this.ident('the name of the class'), line = this.prev().line, c = this.known.classes[name] && mods.has('partial') ? this.known.classes[name] : (this.known.classes[name] = { name, m: {}, bases: [], kind });
    const node = { k: 'class', name, c, members: [], line };
    if (this.eat(':')) do { node.bl = this.tok.line; c.bases.push(this.type().n); } while (this.eat(','));
    this.need('{', 'The body of a class starts with {.');
    while (!this.is('}')) { if (this.tok.k === 'eof') this.need('}'); const m = this.member(c); if (m) node.members.push(m); }
    this.need('}'); this.eat(';'); return node;
  }
  member(c) {
    const line = this.tok.line, mods = this.mods(), first = this.tok;
    if (this.is('enum')) { this.enumDecl(); return null; } if (this.is('class') || this.is('struct')) { this.classDecl(mods); return null; }
    if (first.k !== 'id' || (KEYWORDS.has(first.v) && !BUILTIN.has(first.v))) throw new CsError(first.line, 'CS1519', "Invalid token '" + this.name(first) + "' in a member declaration", 'This can not stand here, outside of a method.');
    if (first.v === c.name && this.peek().v === '(') { this.i++; const f = { k: 'fn', name: '.ctor', cls: c.name, t: ty('void'), params: this.params(), line, ctor: true }; f.body = this.block(); f.endLine = this.prev().line; return f; }
    if (this.peek().v === '(' ) throw new CsError(first.line, 'CS1520', 'Method must have a return type', "'" + first.v + "' starts with nothing in front of it. A method starts with what it gives back, like void or bool.");
    if (['=', ';', '++', '--', '+=', '-=', '.'].includes(this.peek().v) && this.peek().k === 'p') throw new CsError(first.line, 'CS1519', "Invalid token '" + this.peek().v + "' in a member declaration", this.peek().v === '=' ? "'" + first.v + "' has no type in front of it. A field starts with its type, like int or float." : 'This can not stand here, outside of a method.');
    const t = this.type(), nt = this.tok; if (nt.k !== 'id' || KEYWORDS.has(nt.v)) throw new CsError(nt.line, nt.k === 'p' && !['(', ';'].includes(nt.v) ? 'CS1519' : 'CS1001', nt.k === 'p' ? "Invalid token '" + nt.v + "' in a member declaration" : 'Identifier expected', 'A name was expected after the type.');
    const name = this.ident();
    if (this.is('(') || this.is('<')) {
      if (this.eat('<')) { this.ident(); this.need('>'); }
      const f = { k: 'fn', name, cls: c.name, t, mods, line, params: this.params() }; const old = c.m[name];
      if (this.is('{')) { f.body = this.block(); f.endLine = this.prev().line; }
      else if (this.eat('=>')) { const e = this.expr(), l = e.line; this.semi(); f.body = { k: 'block', line: l, s: [t.n === 'void' ? { k: 'expr', e, line: l } : { k: 'return', e, line: l }] }; f.endLine = l; }
      else if (this.is(';') && (mods.has('abstract') || c.kind === 'interface' || this.known.decl)) this.i++;
      else if (this.is(';')) throw new CsError(line, 'CS0501', "'" + c.name + '.' + name + "()' must declare a body because it is not marked abstract, extern, or partial", 'A method needs its code between { and }, not a ;.');
      else throw new CsError(this.tok.k === 'eof' ? this.prev().line : this.prev().line, this.tok.k === 'id' ? 'CS1002' : 'CS1514', this.tok.k === 'id' ? '; expected' : '{ expected', "A method's code starts with {.");
      f.prevFn = old; c.m[name] = { fn: f, t }; return f;
    }
    const v = { k: 'var', name, t, line, mods }; if (mods.has('event')) v.t = { n: 'event', p: 0, args: t.args };
    if (this.is('{')) { this.i++; let any = false; for (;;) { this.mods(); if (this.tok.v === 'get' || this.tok.v === 'set') { any = true; this.i++; this.semi(); } else break; } this.need('}'); if (!any) throw new CsError(line, 'CS0548', "'" + c.name + '.' + name + "': property or indexer must have at least one accessor", ''); if (this.eat('=')) { v.init = this.expr(); this.semi(); } c.m[name] = { v, t: v.t }; return v; }
    if (this.eat('=')) v.init = this.expr();
    else if (this.is('==')) throw new CsError(this.tok.line, 'CS1002', '; expected', '== compares two values. To give a variable its start value use one =.');
    else if (this.is(':')) throw new CsError(this.tok.line, 'CS1002', '; expected', 'A start value is given with =, not with :.');
    c.m[name] = { v, t: v.t }; if (mods.has('const')) v.t = Object.assign({}, v.t, { c: true }), c.m[name].t = v.t; this.semi(); return v;
  }
  params() {
    this.need('('); const out = []; while (!this.is(')')) { if (this.tok.k === 'eof' || this.is('{')) this.need(')', 'The list of parameters needs its closing ).'); const by = this.is('ref') || this.is('out') || this.is('in') ? this.t[this.i++].v : null, t = this.type(); if (this.is('&')) throw new CsError(this.tok.line, 'CS1001', 'Identifier expected', 'C# has no & in parameters.'); const p = { t, by, name: this.ident('the name of the parameter') }; if (this.eat('=')) p.def = this.expr(); out.push(p); if (!this.eat(',')) break; }
    this.need(')', 'The list of parameters needs its closing ).'); return out;
  }
  // ---- statements
  block() { const b = { k: 'block', s: [], line: this.tok.line }; this.need('{'); while (!this.is('}')) { if (this.tok.k === 'eof') this.need('}'); b.s.push(this.stmt()); } this.need('}'); return b; }
  cond(w) {
    if (!this.is('(')) throw new CsError(w === 'foreach' || w === 'for' ? this.tok.line : this.prev().line, 'CS1003', "Syntax error, '(' expected", 'After ' + w + ' the condition goes between ( and ).');
    this.i++; const e = this.expr(); this.need(')', 'The ( after ' + w + ' needs its closing ).'); return e;
  }
  body(w) { if (this.is('}') || this.tok.k === 'eof') { const n = this.tok; throw new CsError(n.k === 'eof' ? this.prev().line : n.line, 'CS1525', "Invalid expression term '" + n.v + "'", 'There is nothing after this ' + w + '.'); } const d = this.declAt(this.i), s = this.stmt(); if (s.k === 'local') throw new CsError(s.line, 'CS1023', 'Embedded statement cannot be a declaration or labeled statement', 'A new variable needs { } around it here.'); void d; return s; }
  stmt() {
    const line = this.tok.line; if (this.is('{')) return this.block(); if (this.eat(';')) return { k: 'nop', line };
    if (this.eat('if')) { const c = this.cond('if'), a = this.body('if'); let b = null; if (this.eat('else')) b = this.body('else'); return { k: 'if', c, a, b, line }; }
    if (this.is('else')) throw new CsError(line, 'CS8641', "'else' cannot start a statement.", 'This else has no if in front of it. A ; right after if (...) ends the if.');
    if (this.eat('while')) { const c = this.cond('while'); return { k: 'while', c, a: this.body('while'), line }; }
    if (this.eat('do')) { const a = this.body('do'); this.need('while'); const c = this.cond('while'); this.semi(); return { k: 'do', c, a, line }; }
    if (this.eat('foreach')) {
      this.need('(', 'After foreach comes ( ... ).'); const t = this.type(), name = this.ident('the loop variable');
      if (!this.is('in')) { const n = this.tok; throw new CsError(n.line, 'CS1515', "'in' expected", n.v === ':' ? 'The colon is C++. C# writes: foreach (Type name in list).' : 'It goes: foreach (Type name in list).'); }
      this.i++; const list = this.expr(); this.need(')', 'The ( after foreach needs its closing ).'); return { k: 'range', t, name, list, a: this.body('foreach'), line };
    }
    if (this.eat('for')) return this.forStmt(line);
    if (this.eat('return')) { const e = this.is(';') || this.is('}') ? null : this.expr(); this.semi(); return { k: 'return', e, line }; }
    if (this.eat('break')) { this.semi(); return { k: 'break', line }; } if (this.eat('continue')) { this.semi(); return { k: 'continue', line }; }
    if (this.eat('switch')) {
      const c = this.cond('switch'); this.need('{'); const cases = [];
      while (!this.is('}')) {
        const l = this.tok.line;
        if (this.eat('case')) { const e = this.ternary(); this.need(':', 'case ends with a colon: case 1:'); cases.push({ e, s: [], line: l, label: 'case ' + this.t.slice(this.i - 2, this.i - 1).map(x => this.name(x)).join('') + ':' }); }
        else if (this.is('default') && this.peek().v === ':') { this.i += 2; cases.push({ e: null, s: [], line: l, label: 'default:' }); }
        else { if (this.tok.k === 'eof') this.need('}'); if (!cases.length) throw new CsError(l, 'CS1513', '} expected', 'Inside a switch everything belongs to a case.'); cases[cases.length - 1].s.push(this.stmt()); }
      } this.need('}'); return { k: 'switch', c, cases, line };
    }
    if (this.is('const')) { this.i++; const v = this.local(line); v.t.c = true; return v; }
    const d = this.declAt(this.i); if (d === 'ptr') this.type(); if (d) return this.local(line);
    if (this.is('case') || this.is('catch') || this.is('in')) throw new CsError(line, 'CS1513', '} expected', "'" + this.tok.v + "' can not stand here.");
    const e = this.expr(); this.semi(); return { k: 'expr', e, line };
  }
  local(line) {
    const t = this.type(), name = this.ident('the name of the variable'), v = { k: 'local', t, name, line };
    if (this.eat('=')) v.init = this.expr(); else if (this.is('==')) throw new CsError(this.tok.line, 'CS1002', '; expected', '== compares two values. To give a variable its start value use one =.');
    if (this.is('(')) throw new CsError(this.tok.line, 'CS1002', '; expected', 'C# makes an object with new: ' + t.n + ' ' + name + ' = new ' + t.n + '();');
    this.semi(); return v;
  }
  forStmt(line) {
    this.need('(', 'After for comes ( ... ).'); let init = null;
    if (!this.is(';')) {
      if (this.declAt(this.i)) { const t = this.type(), name = this.ident('the loop variable'); if (this.is(':') || this.is('in')) throw new CsError(this.tok.line, 'CS1002', '; expected', 'To visit a list C# uses foreach (Type name in list).'); init = { k: 'local', t, name, line }; if (this.eat('=')) init.init = this.expr(); if (this.is(',')) throw new CsError(this.tok.line, 'CS1002', '; expected', 'The three parts of a for are separated by ; not by commas: for (start; condition; step).'); }
      else init = { k: 'expr', e: this.expr(), line };
    }
    this.fs(); const c = this.is(';') ? null : this.expr(); this.fs(); const step = this.is(')') ? null : this.expr(); this.need(')', 'The ( after for needs its closing ), after the third part.'); return { k: 'for', init, c, step, a: this.body('for'), line };
  }
  fs() { if (!this.eat(';')) throw new CsError(this.prev().line, 'CS1002', '; expected', 'The three parts of a for are separated by ; not by commas: for (start; condition; step).'); }
  // ---- expressions
  expr() { return this.assign(); }
  args() { const a = []; while (!this.is(')')) { if (this.tok.k === 'eof' || this.is(';') || this.is('{')) this.need(')'); a.push(this.arg()); if (!this.eat(',')) break; if (this.is(')')) throw new CsError(this.tok.line, 'CS1525', "Invalid expression term ')'", 'There is a comma, but nothing after it.'); } this.need(')'); return a; }
  arg() {
    const line = this.tok.line; if (this.is('ref') || this.is('out')) { const by = this.t[this.i++].v; if (by === 'out' && this.declAt(this.i)) { const t = this.type(), name = this.ident(); return { k: 'un', op: '&', by, dt: t, a: { k: 'name', q: [name], line }, line }; } return { k: 'un', op: '&', by, a: this.expr(), line }; }
    return this.expr();
  }
  assign() {
    const l = this.ternary(), t = this.tok;
    if (t.k === 'p' && ['=', '+=', '-=', '*=', '/=', '%='].includes(t.v)) { const nx = this.peek(); if (t.v === '=' && nx.k === 'p' && nx.v === '<' && nx.at === t.at + 1) throw new CsError(t.line, 'CS1525', "Invalid expression term '<'", "The = comes second: it's <= , not =<."); this.i++; return { k: 'assign', op: t.v, l, r: this.assign(), line: t.line }; }
    if (t.k === 'p' && t.v === '=>') throw new CsError(t.line, l.k === 'name' ? 'CS1660' : 'CS1003', l.k === 'name' ? "Cannot convert lambda expression to this type because it is not a delegate type" : "Syntax error, ',' expected", "The = comes second: it's >= , not =>. In C# => is something else.");
    return l;
  }
  ternary() { const c = this.bin(0); if (!this.eat('?')) return c; const a = this.expr(); this.need(':'); return { k: 'tern', c, a, b: this.expr(), line: c.line }; }
  bin(lv) {
    const L = [['??'], ['||'], ['&&'], ['|'], ['^'], ['&'], ['==', '!='], ['<', '>', '<=', '>=', 'is'], ['<<'], ['+', '-'], ['*', '/', '%']]; if (lv === L.length) return this.unary(); let a = this.bin(lv + 1);
    while ((this.tok.k === 'p' || this.is('is')) && L[lv].includes(this.tok.v)) { const o = this.tok; this.i++; if (o.v === 'is') { const not = this.tok.v === 'not' ? (this.i++, true) : false; if (!this.is('null')) throw new CsError(o.line, 'CS0246', "The type or namespace name '" + this.name(this.tok) + "' could not be found", "After 'is' this game only knows null."); this.i++; a = { k: 'bin', op: not ? '!=' : '==', a, b: { k: 'null', line: o.line }, line: o.line }; } else a = { k: 'bin', op: o.v, a, b: this.bin(lv + 1), line: o.line }; }
    return a;
  }
  unary() {
    const t = this.tok; if (t.k === 'p' && ['!', '-', '+', '++', '--', '&', '*', '~'].includes(t.v)) { this.i++; return { k: 'un', op: t.v, a: this.unary(), line: t.line }; }
    if (this.is('(') && BUILTIN.has(this.peek().v) && this.peek(2).v === ')') { this.i++; const to = this.type(); this.i++; return { k: 'cast', to, a: this.unary(), line: t.line }; }
    return this.postfix();
  }
  postfix() {
    let e = this.primary();
    for (;;) {
      const t = this.tok;
      if (this.eat('(')) e = { k: 'call', f: e, a: this.args(), line: t.line };
      else if (this.eat('[')) { const i = this.expr(); this.need(']'); e = { k: 'idx', a: e, i, line: t.line }; }
      else if (this.is('.') || this.is('->') || this.is('::') || this.is('?.')) {
        this.i++; if (t.v === '::') { const m = this.ident(); throw Object.assign(new CsError(t.line, 'CS0432', "Alias '" + (e.q ? e.q[0] : '?') + "' not found", 'The :: is C++. C# uses a dot: ' + (e.q ? e.q[0] : '') + '.' + m), { late: true }); }
        const n = this.tok; if (n.k !== 'id') throw new CsError(this.prev().line, 'CS1001', 'Identifier expected', 'A name was expected after the ' + t.v); const m = this.ident('a member after ' + t.v); e = { k: 'mem', a: e, m, ptr: t.v === '->', nc: t.v === '?.', line: n.line };
        if (this.is('<')) { const j = this.i; let k = j + 1; while (this.t[k].k === 'id' || this.t[k].v === ',') k++; if (this.t[k].v === '>' && this.t[k + 1].v === '(') { this.i++; e.targ = this.type(); this.need('>'); } }
      }
      else if (this.is('++') || this.is('--')) { this.i++; e = { k: 'post', op: t.v, a: e, line: t.line }; }
      else if (this.is('!')) this.i++;                          // "I know this isn't null"
      else return e;
    }
  }
  primary() {
    const t = this.tok, line = t.line; if (t.k === 'num') { this.i++; return { k: 'num', v: t.v, ty: t.ty, raw: t.raw, line }; } if (t.k === 'str') { this.i++; return { k: 'str', v: t.v, line }; } if (t.k === 'chr') { this.i++; return { k: 'num', v: t.v.charCodeAt(0), ty: 'char', line }; }
    if (this.eat('(')) { const e = this.expr(); this.need(')'); return { k: 'par', a: e, line }; }
    if (t.k === 'id') {
      if (t.v === 'true' || t.v === 'false') { this.i++; return { k: 'bool', v: t.v === 'true', line }; } if (t.v === 'null') { this.i++; return { k: 'null', line }; } if (t.v === 'this' || t.v === 'base') { this.i++; return { k: 'this', line }; }
      if (t.v === 'new') { this.i++; if (this.is('(')) { this.i++; return { k: 'ctor', n: null, a: this.args(), line }; } const ty0 = this.type(); if (!this.is('(')) throw new CsError(this.prev().line, 'CS1526', 'A new expression requires an argument list or (), [], or {} after type', 'After new ' + ty0.n + ' comes ( ).'); this.i++; return { k: 'ctor', n: ty0.n, t: ty0, a: this.args(), line }; }
      if (!KEYWORDS.has(t.v)) { this.i++; const e = { k: 'name', q: [t.v], line }; if (this.is('<') && this.peek().k === 'id' && this.peek(2).v === '>' && this.peek(3).v === '(') { this.i++; e.targ = this.type(); this.i++; } return e; }
    }
    const w = this.name(t), eof = t.k === 'eof'; throw new CsError(eof ? this.prev().line : line, 'CS1525', "Invalid expression term '" + (eof ? '' : w) + "'", w === ')' || w === ';' || w === '}' ? 'The line stops too early: a value is missing here.' : "The compiler didn't expect '" + w + "' here.");
  }
}

class Checker {
  constructor(known) { this.k = known; this.errors = []; }
  err(line, code, msg, plain) { if (!this.errors.some(e => e.line === line)) this.errors.push({ line, code, msg, plain: plain || '' }); }
  near(n, list) { const l = list.find(x => x !== n && x.toLowerCase() === n.toLowerCase()); if (l) return " C# cares about capitals: it's '" + l + "'."; const m = list.find(x => x !== n && dist(x, n) <= (n.length > 5 ? 2 : 1)); return m ? " Did you mean '" + m + "'?" : ''; }
  goodType(t) {
    if (!t || t.n === 'event') return; const L = { List: 1, Action: 1 };
    if (!BUILTIN.has(t.n) && !this.k.classes[t.n] && !this.k.enums[t.n] && !(t.args && L[t.n]) && t.n !== 'var' && !t.tp) { const all = [...BUILTIN, ...Object.keys(this.k.classes), ...Object.keys(this.k.enums), 'List']; this.err(t.line || this.line, 'CS0246', "The type or namespace name '" + t.n + "' could not be found (are you missing a using directive or an assembly reference?)", "'" + t.n + "' isn't a type here." + this.near(t.n, all)); t.u = true; }
    if (t.args && !t.arr) t.args.forEach(a => this.goodType(a));
  }
  cls0(node) {
    this.cls = node.name; const c = node.c; for (const m of node.members) { if (m.k === 'var' && node.members.some(x => x !== m && x.name === m.name && x.line < m.line)) this.err(m.line, 'CS0102', "The type '" + node.name + "' already contains a definition for '" + m.name + "'", 'There already is a ' + m.name + ' in this class.'); } for (const b of c.bases) if (!this.k.classes[b]) this.err(node.bl || node.line, 'CS0246', "The type or namespace name '" + b + "' could not be found (are you missing a using directive or an assembly reference?)", "There is no class called " + b + '.');
    for (const m of node.members) {
      this.line = m.line; this.goodType(m.t);
      if (m.k === 'var') { this.sc = [{}]; this.un = new Set(); if (m.init) { this.init = true; const t = this.ex(m.init, m.t); this.init = false; this.fits(m.t, t, m.init, m.init.line); } continue; }
      if (m.mods && m.mods.has('override')) {
        const b = c.bases.map(b => lookup(this.k, b, m.name)).find(x => x && x.fn && x.fn.params.length === m.params.length && x.fn.params.every((p, i) => p.t.n === m.params[i].t.n)), sig = "'" + node.name + '.' + m.name + '(' + m.params.map(p => p.t.n).join(', ') + ")'";
        if (!b) { const all = c.bases.flatMap(b => Object.keys((this.k.classes[b] || { m: {} }).m)); this.err(m.line, 'CS0115', sig + ': no suitable method found to override', 'override means: the base class has a method with exactly this name and these parameters. Check the spelling.' + this.near(m.name, all)); }
        else if (!b.fn.mods || !(b.fn.mods.has('virtual') || b.fn.mods.has('abstract') || b.fn.mods.has('override'))) this.err(m.line, 'CS0506', sig + ': cannot override inherited member because it is not marked virtual, abstract, or override', '');
        else if (b.fn.mods.has('public') !== m.mods.has('public')) this.err(m.line, 'CS0507', sig + ": cannot change access modifiers when overriding 'public' inherited member", 'The method in the base class is public, so yours must say public too.');
        else if (b.fn.t.n !== m.t.n) this.err(m.line, 'CS0508', sig + ": return type must be '" + b.fn.t.n + "' to match overridden member", '');
      }
      this.fn(m);
    }
  }
  fn(f) {
    if (!f.body) return; this.f = f; this.sc = [Object.create(null)]; this.un = new Set(); this.loop = 0; for (const p of f.params) { this.goodType(p.t); this.sc[0][p.name] = p.t; if (p.by === 'out') this.un.add(p.name); }
    this.st(f.body); if (f.t.n !== 'void' && !this.ends(f.body)) this.err(f.line, 'CS0161', "'" + f.cls + '.' + f.name + '(' + f.params.map(p => p.t.n).join(', ') + ")': not all code paths return a value", 'This method promises to give back a ' + show(f.t) + '. On some way through it there is no return.');
  }
  // true when the end of the statement can not be reached
  ends(s) {
    if (!s) return false; switch (s.k) { case 'return': case 'break': case 'continue': return true; case 'block': return s.s.some(x => this.ends(x)); case 'if': return !!s.b && this.ends(s.a) && this.ends(s.b); case 'while': return s.c.k === 'bool' && s.c.v && !this.breaks(s.a); case 'for': return (!s.c || (s.c.k === 'bool' && s.c.v)) && !this.breaks(s.a);
      case 'switch': return s.cases.some(c => !c.e) && s.cases.every((c, i) => c.s.length ? c.s.some(x => x.k !== 'break' && this.ends(x)) && !c.s.some(x => this.breaks(x)) : i < s.cases.length - 1); } return false;
  }
  breaks(s) { if (!s) return false; if (s.k === 'break') return true; if (s.k === 'block') return s.s.some(x => this.breaks(x)); if (s.k === 'if') return this.breaks(s.a) || this.breaks(s.b); return false; }
  push(f) { this.sc.push(Object.create(null)); f(); this.sc.pop(); }
  st(s) {
    this.line = s.line;
    switch (s.k) {
      case 'block': this.push(() => s.s.forEach(x => this.st(x))); break;
      case 'if': { this.truth(s.c); const u = new Set(this.un); this.push(() => this.st(s.a)); const ua = this.un; this.un = new Set(u); if (s.b) this.push(() => this.st(s.b)); this.un = new Set([...(this.ends(s.a) ? [] : ua), ...(s.b && this.ends(s.b) ? [] : this.un)]); break; }
      case 'while': case 'do': { this.truth(s.c); this.loop++; const u = new Set(this.un); this.push(() => this.st(s.a)); if (s.k === 'while') this.un = u; this.loop--; break; }
      case 'for': this.push(() => { if (s.init) this.st(s.init); if (s.c) this.truth(s.c); const u = new Set(this.un); this.loop++; this.push(() => this.st(s.a)); this.loop--; if (s.step) { this.ex(s.step); this.asStmt(s.step); } this.un = u; }); break;
      case 'range': this.push(() => {
        const l = this.ex(s.list); this.goodType(s.t); if (l && !l.u && !l.args) this.err(s.line, 'CS1579', "foreach statement cannot operate on variables of type '" + show(l) + "' because it does not contain a public instance definition for 'GetEnumerator'", 'What stands after in must be a list.');
        const el = l && l.args ? l.args[0] : null; if (el && s.t.n !== 'var' && !s.t.u && !this.same(s.t, el) && !this.derives(el.n, s.t.n)) this.err(s.line, 'CS0030', "Cannot convert type '" + show(el) + "' to '" + show(s.t) + "'", 'The list holds ' + show(el) + ', not ' + show(s.t) + '.');
        this.sc[this.sc.length - 1][s.name] = Object.assign({}, s.t.n === 'var' ? el || { n: '?', u: true } : s.t, { each: true }); this.loop++; const u = new Set(this.un); this.st(s.a); this.un = u; this.loop--;
      }); break;
      case 'switch': { const t = this.ex(s.c); this.loop++; const seen = []; s.cases.forEach((c, i) => { if (c.e) { const e = this.ex(c.e); if (t && e) this.fits(t, e, c.e, c.line); } this.push(() => c.s.forEach(x => this.st(x))); if (c.s.length && !c.s.some(x => this.ends(x))) { const last = i === s.cases.length - 1; this.err(c.line, last ? 'CS8070' : 'CS0163', last ? "Control cannot fall out of switch from final case label ('" + c.label + "')" : "Control cannot fall through from one case label ('" + c.label + "') to another", 'Every case in C# must end, normally with break;'); } void seen; }); this.loop--; break; }
      case 'break': case 'continue': if (!this.loop) this.err(s.line, 'CS0139', 'No enclosing loop out of which to break or continue', s.k + ' only works inside a loop.'); break;
      case 'return': { const f = this.f.t; const t = s.e ? this.ex(s.e, f) : null; if (s.e && f.n === 'void') this.err(s.line, 'CS0127', "Since '" + this.f.cls + '.' + this.f.name + "()' returns void, a return keyword must not be followed by an object expression", 'A void method gives nothing back: use a plain return;'); else if (!s.e && f.n !== 'void') this.err(s.line, 'CS0126', "An object of a type convertible to '" + show(f) + "' is required", 'This method promises to give back a ' + show(f) + ': put the value after return.'); else if (t) this.fits(f, t, s.e, s.line); break; }
      case 'local': {
        const top = this.sc[this.sc.length - 1]; if (s.t.n !== 'var') this.goodType(s.t); if (this.sc.some(x => x[s.name])) this.err(s.line, top[s.name] ? 'CS0128' : 'CS0136', top[s.name] ? "A local variable or function named '" + s.name + "' is already defined in this scope" : "A local or parameter named '" + s.name + "' cannot be declared in this scope because that name is used in an enclosing local scope", 'There already is a variable called ' + s.name + ' here.');
        let t = s.init ? this.ex(s.init, s.t.n === 'var' ? null : s.t) : null;
        if (s.t.n === 'var') { if (!s.init) this.err(s.line, 'CS0818', 'Implicitly-typed variables must be initialized', 'var needs a value, so the compiler can see which type it is.'); else if (t && t.nul) this.err(s.line, 'CS0815', 'Cannot assign <null> to an implicitly-typed variable', ''); else if (t && t.fnRef) t = { n: '?', u: true }; else if (t && t.n === 'void') this.err(s.line, 'CS0815', 'Cannot assign void to an implicitly-typed variable', 'This method gives nothing back.'); s.t = t || { n: '?', u: true }; }
        else if (t) this.fits(s.t, t, s.init, s.init.line);
        if (!s.init) this.un.add(s.name); top[s.name] = s.t; break;
      }
      case 'expr': { this.ex(s.e); this.asStmt(s.e); break; }
    }
  }
  asStmt(e) { if (!['assign', 'call', 'post', 'ctor'].includes(e.k) && !(e.k === 'un' && (e.op === '++' || e.op === '--'))) { this.errors = this.errors.filter(x => x.line !== e.line || x.code === 'CS0103' || x.code === 'CS1061'); this.err(e.line, 'CS0201', 'Only assignment, call, increment, decrement, await, and new object expressions can be used as a statement', e.k === 'bin' && e.op === '==' ? '== only compares two values and then nothing happens. To change a variable use one =.' : e.ty && e.ty.fnRef ? "'" + e.ty.fnRef + "' alone does nothing. Call it with ( )." : 'This line works something out and then throws it away.'); } }
  truth(e) { const t = this.ex(e); if (t) this.fits(ty('bool'), t, e, e.line); }
  same(a, b) { return a.n === b.n && !!a.args === !!b.args && (!a.args || a.args.every((x, i) => b.args[i] && this.same(x, b.args[i]))); }
  derives(a, b) { if (a === b || b === 'object') return true; const c = this.k.classes[a]; return !!c && c.bases.some(x => this.derives(x, b)); }
  isRef(t) { return t.n === 'string' || t.n === 'object' || t.n === 'event' || !!t.args || (this.k.classes[t.n] && this.k.classes[t.n].kind !== 'struct'); }
  /** null when b can go into a, else [code, message, plain] */
  conv(a, b, e) {
    if (!a || !b || a.u || b.u) return null;
    if (b.fnRef) return a.n === 'Action' || a.n === 'event' ? null : ['CS0428', "Cannot convert method group '" + b.fnRef + "' to non-delegate type '" + show(a) + "'. Did you intend to invoke the method?", "'" + b.fnRef + "' is a method: to use its value call it with ( )."];
    if (b.q && !this.isRef(b) && !a.q) return ['CS0266', "Cannot implicitly convert type '" + show(b) + "?' to '" + show(a) + "'. An explicit conversion exists (are you missing a cast?)", 'With ?. the answer can also be null. Compare it: ... == true.'];
    if (b.nul) return this.isRef(a) ? null : ['CS0037', "Cannot convert null to '" + show(a) + "' because it is a non-nullable value type", 'A ' + show(a) + ' always has a value, it can not be null.'];
    if (this.same(a, b)) return null; if (this.isRef(a) && this.derives(b.n, a.n)) return null;
    const lit = e && (e.k === 'num' ? e : e.k === 'un' && e.a.k === 'num' ? e.a : null);
    if (isNum(a) && isNum(b)) {
      const R = { byte: 0, short: 1, char: 1, int: 2, uint: 2, long: 3, float: 4, double: 5 }; if (a.n !== 'char' && R[b.n] < R[a.n]) return null; if (lit && b.n === 'int' && isInt(a) && a.n !== 'char') return null;
      if (b.n === 'double' && a.n === 'float' && lit) return ['CS0664', "Literal of type double cannot be implicitly converted to type 'float'; use an 'F' suffix to create a literal of this type", 'A number with a dot is a double. For a float put an f behind it: ' + (lit.raw || '1.0') + 'f.'];
      return ['CS0266', "Cannot implicitly convert type '" + show(b) + "' to '" + show(a) + "'. An explicit conversion exists (are you missing a cast?)", show(b) + ' holds more than ' + show(a) + ', so C# does not do this by itself.'];
    }
    return ['CS0029', "Cannot implicitly convert type '" + show(b) + "' to '" + show(a) + "'", a.n === 'bool' && e && e.k === 'assign' ? 'One = puts a value in. To compare use ==, <= or >=. C# wants a yes or no here.' : a.n === 'bool' ? 'C# wants a yes or no here (bool), and this is a ' + show(b) + '. Compare it with something.' : 'The two sides have different types: ' + show(a) + ' and ' + show(b) + '.'];
  }
  fits(a, b, e, line) { while (e && e.k === 'par') e = e.a; const r = this.conv(a, b, e); if (r) this.err(line, ...r); }
  find(n) {
    for (let i = this.sc.length - 1; i >= 0; i--) if (this.sc[i][n]) return this.sc[i][n];
    const m = lookup(this.k, this.cls, n); if (!m) return null; const d = m.fn || m.v; if (this.init && d && !(d.mods && (d.mods.has('static') || d.mods.has('const')))) { this.err(this.line, 'CS0236', "A field initializer cannot reference the non-static field, method, or property '" + this.cls + '.' + n + "'", 'A start value can not use another field of the same object. Write the value itself.'); return { n: '?', u: true }; } return m.fn ? { fnRef: n, fn: m.fn, n: 'fn' } : m.t;
  }
  names() { const s = []; this.sc.forEach(x => s.push(...Object.keys(x))); const add = c => { const q = this.k.classes[c]; if (q) { s.push(...Object.keys(q.m)); q.bases.forEach(add); } }; add(this.cls); return s.concat(Object.keys(this.k.classes), Object.keys(this.k.enums)); }
  lval(e, line) {
    while (e.k === 'par') e = e.a; const t = e.ty; if (t && t.u) return true;
    if (t && t.fnRef) { this.err(line, 'CS1656', "Cannot assign to '" + t.fnRef + "' because it is a 'method group'", t.fnRef + ' is a method, not a variable.'); return false; }
    if (t && t.each) { this.err(line, 'CS1656', "Cannot assign to '" + e.q[0] + "' because it is a 'foreach iteration variable'", ''); return false; }
    if (e.en || !['name', 'mem', 'idx'].includes(e.k) || (t && t.c)) { this.err(line, 'CS0131', 'The left-hand side of an assignment must be a variable, property or indexer', t && t.c ? 'const means: this value never changes.' : 'The left side must be a variable.'); return false; } return true;
  }
  ex(e, want) { const t = this.ex0(e, want); e.ty = t; return t; }
  ex0(e, want) {
    const B = ty('bool'), U = { n: '?', u: true };
    switch (e.k) {
      case 'num': return ty(e.ty); case 'bool': return B; case 'str': return ty('string'); case 'null': return { n: 'null', nul: true }; case 'this': return ty(this.cls); case 'par': return this.ex(e.a, want);
      case 'cast': { const t = this.ex(e.a); if (t && !t.u && !(isNum(t) && isNum(e.to)) && t.n !== e.to.n) this.err(e.line, 'CS0030', "Cannot convert type '" + show(t) + "' to '" + show(e.to) + "'", ''); return e.to; }
      case 'ctor': { const at = e.a.map(x => this.ex(x)); void at; if (!e.n) { if (!want) return U; e.n = want.n; return want; } this.goodType(e.t); return e.t.u ? U : e.t; }
      case 'tern': this.truth(e.c); { const a = this.ex(e.a, want); this.ex(e.b, want); return a; }
      case 'name': {
        const n = e.q[0], t = this.find(n); if (t) { if (this.un.has(n) && !this.lhs) { this.err(e.line, 'CS0165', "Use of unassigned local variable '" + n + "'", n + ' has no value yet.'); this.un.delete(n); } return t; }
        if (this.k.enums[n]) return { n, type: 'enum' }; if (this.k.classes[n]) return { n, type: 'class' };
        const en = Object.entries(this.k.enums).find(([, x]) => x.vals.includes(n)); this.err(e.line, 'CS0103', "The name '" + n + "' does not exist in the current context", n === 'nullptr' || n === 'nil' ? 'That word is ' + (n === 'nil' ? 'Lua' : 'C++') + '. C# says null.' : en ? 'You always write the name of the enum in front: ' + en[0] + '.' + n + '.' : "The compiler doesn't know the name '" + n + "'." + this.near(n, this.names())); return U;
      }
      case 'un': {
        if (e.op === '&') { if (!e.by) { this.ex(e.a); this.err(e.line, 'CS0214', 'Pointers and fixed size buffers may only be used in an unsafe context', '& is C++. When a method fills something in for you, C# writes out in front.'); return U; } if (e.dt) { if (e.dt.n !== 'var') this.goodType(e.dt); if (this.sc.some(x => x[e.a.q[0]])) this.err(e.line, 'CS0128', "A local variable or function named '" + e.a.q[0] + "' is already defined in this scope", 'Without the type in front: out ' + e.a.q[0]); if (e.dt.n === 'var' && want) e.dt = Object.assign({}, want); this.sc[this.sc.length - 1][e.a.q[0]] = e.dt; e.a.ty = e.dt; return Object.assign({}, e.dt, { by: e.by }); } if (e.by === 'out') this.lhs = true; const t = this.ex(e.a); this.lhs = false; if (e.by === 'out' && e.a.k === 'name') this.un.delete(e.a.q[0]); if (t && !t.u && (!['name', 'mem', 'idx'].includes(e.a.k) || t.fnRef)) { this.err(e.line, 'CS1510', 'A ref or out value must be an assignable variable', ''); return U; } return t ? Object.assign({}, t, { by: e.by }) : U; }
        const t = this.ex(e.a); if (!t || t.u) return e.op === '!' ? B : U;
        if (e.op === '!') { if (t.n !== 'bool') this.err(e.line, 'CS0023', "Operator '!' cannot be applied to operand of type '" + show(t) + "'", t.fnRef ? 'Call the method with ( ).' : this.isRef(t) ? 'C# has no "not" for objects. Compare with null: x == null.' : '! works on bool only.'); return B; }
        if (e.op === '*') { this.err(e.line, 'CS0193', 'The * or -> operator must be applied to a data pointer', 'C# has no pointers here: leave the * out.'); return U; }
        if (e.op === '++' || e.op === '--') { if (!this.lval2(e.a, e.line)) return U; if (!isNum(t)) this.err(e.line, 'CS0023', "Operator '" + e.op + "' cannot be applied to operand of type '" + show(t) + "'", ''); return t; }
        if (!isNum(t) && t.n !== 'Vec3') { this.err(e.line, 'CS0023', "Operator '" + e.op + "' cannot be applied to operand of type '" + show(t) + "'", ''); return U; } return t;
      }
      case 'post': { const t = this.ex(e.a); if (!t || t.u) return U; if (!this.lval2(e.a, e.line)) return U; if (!isNum(t)) this.err(e.line, 'CS0023', "Operator '" + e.op + "' cannot be applied to operand of type '" + show(t) + "'", ''); return t; }
      case 'idx': { const t = this.ex(e.a); this.ex(e.i); if (!t || t.u) return U; if (t.args) return t.args[0]; this.err(e.line, 'CS0021', "Cannot apply indexing with [] to an expression of type '" + show(t) + "'", '[ ] works on lists only.'); return U; }
      case 'bin': {
        const a = this.ex(e.a), b = this.ex(e.b), cmp = ['==', '!=', '<', '>', '<=', '>=', '&&', '||'].includes(e.op); if (!a || !b || a.u || b.u) return cmp ? B : a && !a.u ? a : b && !b.u ? b : U;
        const bad = () => { this.err(e.line, 'CS0019', "Operator '" + e.op + "' cannot be applied to operands of type '" + show(a) + "' and '" + show(b) + "'", a.fnRef || b.fnRef ? "'" + (a.fnRef || b.fnRef) + "' is a method: call it with ( )." : "You can't use " + e.op + ' between these two kinds of value.'); return cmp ? B : U; };
        if (a.fnRef || b.fnRef || a.type || b.type) return bad();
        if (e.op === '&&' || e.op === '||') return a.n === 'bool' && b.n === 'bool' ? B : bad(); if (e.op === '??') return this.isRef(a) || a.nul ? b : bad();
        if (isNum(a) && isNum(b)) return cmp ? B : ty([a, b].some(x => x.n === 'double') ? 'double' : [a, b].some(x => x.n === 'float') ? 'float' : 'int');
        if (e.op === '==' || e.op === '!=') { if (a.nul && b.nul) return B; if (a.nul || b.nul) { const o = a.nul ? b : a; return this.isRef(o) || isNum(o) || o.n === 'bool' || this.k.enums[o.n] ? B : bad(); } if (a.n === b.n && (a.n !== 'Vec3' && this.k.classes[a.n] ? this.isRef(a) : true)) return B; if (this.isRef(a) && this.isRef(b) && (this.derives(a.n, b.n) || this.derives(b.n, a.n))) return B; return bad(); }
        if (['&', '|', '^'].includes(e.op) && a.n === 'bool' && b.n === 'bool') return B; if (this.k.enums[a.n] && a.n === b.n && cmp) return B;
        if (e.op === '+' && (a.n === 'string' || b.n === 'string')) return ty('string');
        if (a.n === 'Vec3' || b.n === 'Vec3') { if (a.n === b.n && ['+', '-'].includes(e.op)) return a; const n = a.n === 'Vec3' ? b : a; if (e.op === '*' && isNum(n) && n.n !== 'double') return ty('Vec3'); }
        return bad();
      }
      case 'assign': {
        if (e.op === '=') this.lhs = e.l.k === 'name'; const l = this.ex(e.l); this.lhs = false; const r = this.ex(e.r, l); if (e.l.k === 'name') this.un.delete(e.l.q[0]);
        if (l && l.n === 'event') { if (e.op === '+=' || e.op === '-=') { if (r && r.fnRef) { if (r.fn.params.length !== l.args.length || r.fn.params.some((p, i) => p.t.n !== l.args[i].n)) this.err(e.line, 'CS0123', "No overload for '" + r.fnRef + "' matches delegate 'Action<" + l.args.map(show).join(', ') + ">'", 'The method must take ' + l.args.map(show).join(', ') + '.'); e.evt = [e.l.m || (e.l.q && e.l.q[0]) || '?', r.fnRef]; } else if (r && !r.u) { const call = e.r.k === 'call'; this.err(e.line, 'CS0029', "Cannot implicitly convert type '" + show(r) + "' to 'System.Action<" + l.args.map(show).join(', ') + ">'", call ? 'Give the name of the method, without ( ). With ( ) you call it right now.' : ''); } return ty('void'); } this.err(e.line, 'CS0070', "The event '" + (e.l.m || (e.l.q && e.l.q[0]) || '?') + "' can only appear on the left hand side of += or -= (except when used from within the type)", 'You add yourself to an event with += .'); return U; }
        if (l && !l.u && (e.l.k === 'par' || !this.lval(e.l, e.line))) return l;
        if (l && r && !l.u && !r.u) { if (e.op === '=') this.fits(l, r, e.r, e.r.line); else { if (!(isNum(l) && isNum(r)) && !(l.n === 'string' && e.op === '+=') && !(l.n === 'Vec3' && (r.n === 'Vec3' || (e.op === '*=' && isNum(r))))) this.err(e.line, 'CS0019', "Operator '" + e.op + "' cannot be applied to operands of type '" + show(l) + "' and '" + show(r) + "'", r.fnRef ? "'" + r.fnRef + "' is a method: call it with ( )." : ''); else if (isInt(l) && !isInt(r) && isNum(r)) this.err(e.line, 'CS0266', "Cannot implicitly convert type '" + show(r) + "' to '" + show(l) + "'. An explicit conversion exists (are you missing a cast?)", ''); else if (l.n === 'float' && r.n === 'double') this.err(e.line, 'CS0266', "Cannot implicitly convert type 'double' to 'float'. An explicit conversion exists (are you missing a cast?)", 'A number with a dot is a double. For a float put an f behind it.'); } }
        return l;
      }
      case 'mem': {
        const a = this.ex(e.a); if (!a || a.u) return U;
        if (e.ptr) { this.err(e.line, 'CS0193', 'The * or -> operator must be applied to a data pointer', 'The arrow is C++. C# always uses a dot.'); return U; }
        if (a.fnRef) { this.err(e.line, 'CS0119', "'" + a.fnRef + "()' is a method, which is not valid in the given context", 'Call it with ( ) first.'); return U; }
        if (a.type === 'enum') { const v = this.k.enums[a.n].vals; if (!v.includes(e.m)) { this.err(e.line, 'CS0117', "'" + a.n + "' does not contain a definition for '" + e.m + "'", a.n + ' has no value called ' + e.m + '.' + this.near(e.m, v)); return U; } e.en = a.n + '::' + e.m; return ty(a.n); }
        if (a.args) { const V = { Count: ty('int'), Add: { fnRef: 'Add', n: 'fn', fn: { t: ty('void'), params: [{ t: a.args[0] }] } }, Clear: { fnRef: 'Clear', n: 'fn', fn: { t: ty('void'), params: [] } } }; if (a.arr ? e.m === 'Length' : V[e.m]) return a.arr ? ty('int') : V[e.m]; this.err(e.line, 'CS1061', "'" + show(a) + "' does not contain a definition for '" + e.m + "'", 'A List has Count, Add() and Clear().'); return U; }
        const c = this.k.classes[a.n]; if (!c || a.nul) { this.err(e.line, a.nul ? 'CS0023' : 'CS1061', a.nul ? "Operator '.' cannot be applied to operand of type '<null>'" : "'" + show(a) + "' does not contain a definition for '" + e.m + "'", show(a) + ' has nothing called ' + e.m + '.'); return U; }
        const m = lookup(this.k, a.n, e.m); if (!m) { this.err(e.line, a.type ? 'CS0117' : 'CS1061', "'" + a.n + "' does not contain a definition for '" + e.m + "'", a.n + ' has nothing called ' + e.m + '.' + this.near(e.m, Object.keys(c.m))); return U; }
        const d = m.fn || m.v, stat = d.mods && (d.mods.has('static') || d.mods.has('const')); if (a.type && !stat) { this.err(e.line, 'CS0120', "An object reference is required for the non-static field, method, or property '" + a.n + '.' + e.m + "'", 'This needs a real ' + a.n + ', not the class itself.'); return U; } if (!a.type && stat) { this.err(e.line, 'CS0176', "Member '" + a.n + '.' + e.m + "' cannot be accessed with an instance reference; qualify it with a type name instead", ''); return U; }
        if (a.type) e.stat = a.n; return m.fn ? { fnRef: e.m, fn: m.fn, n: 'fn', targ: e.targ } : m.t;
      }
      case 'call': {
        const f = this.ex(e.f), at = e.a.map((x, i) => this.ex(x, f && f.fn && f.fn.params[i] ? f.fn.params[i].t : null)); if (!f || f.u) return U;
        if (!f.fnRef) { this.err(e.line, f.type ? 'CS1955' : e.f.k === 'mem' || e.f.k === 'name' ? 'CS1955' : 'CS0149', "Non-invocable member '" + (e.f.m || (e.f.q && e.f.q[0]) || '') + "' cannot be used like a method.", 'Only methods can be called with ( ).'); return U; }
        const p = f.fn.params, min = p.filter(x => !x.def).length, own = f.fn.cls ? f.fn.cls + '.' : '';
        if (e.a.length < min) { this.err(e.line, 'CS7036', "There is no argument given that corresponds to the required parameter '" + p[e.a.length].name + "' of '" + own + f.fnRef + '(' + p.map(x => show(x.t)).join(', ') + ")'", 'It wants ' + p.length + ': (' + p.map(x => (x.by ? x.by + ' ' : '') + show(x.t) + ' ' + (x.name || '')).join(', ') + ').'); return f.fn.t.tp ? U : f.fn.t; }
        if (e.a.length > p.length) { this.err(e.line, 'CS1501', "No overload for method '" + f.fnRef + "' takes " + e.a.length + ' arguments', 'It wants ' + p.length + (p.length ? ': (' + p.map(x => (x.by ? x.by + ' ' : '') + show(x.t) + ' ' + (x.name || '')).join(', ') + ').' : ': leave the ( ) empty.')); return f.fn.t.tp ? U : f.fn.t; }
        at.forEach((t, i) => {
          if (!t || t.u) return; const by = p[i].by, has = t.by; if (by && by !== 'in' && has !== by) return this.err(e.a[i].line, 'CS1620', 'Argument ' + (i + 1) + " must be passed with the '" + by + "' keyword", "The method fills this one in for you, so it wants '" + by + "' in front."); if (has && has !== by) return this.err(e.a[i].line, 'CS1615', 'Argument ' + (i + 1) + " may not be passed with the '" + has + "' keyword", '');
          const r = this.conv(p[i].t, t, null); if (r) this.err(e.a[i].line, 'CS1503', 'Argument ' + (i + 1) + ": cannot convert from '" + show(t) + "' to '" + show(p[i].t) + "'", t.n === 'double' && p[i].t.n === 'float' ? 'A number with a dot is a double. For a float put an f behind it.' : 'It wants a ' + show(p[i].t) + ', and this is a ' + show(t) + '.');
        });
        if (f.fn.t.tp) { if (!f.targ) { this.err(e.line, 'CS0411', "The type arguments for method '" + own + f.fnRef + "<T>()' cannot be inferred from the usage. Try specifying the type arguments explicitly.", 'The compiler can not know which type you want. Put it between < >: ' + f.fnRef + '<Type>().'); return U; } this.goodType(f.targ); return f.targ.u ? U : Object.assign({}, f.targ, { line: 0 }); }
        return e.f.nc && !this.isRef(f.fn.t) && f.fn.t.n !== 'void' ? Object.assign({}, f.fn.t, { q: true }) : f.fn.t;
      }
    }
    return U;
  }
  lval2(e, line) { const n = this.errors.length; const ok = this.lval(e, line); if (!ok && this.errors.length > n && this.errors[n].code === 'CS0131') { this.errors[n].code = 'CS1059'; this.errors[n].msg = 'The operand of an increment or decrement operator must be a variable, property or indexer'; } return ok; }
}

const VEC = 'public struct Vec3 { public float x; public float y; public float z; public Vec3(float x, float y, float z) { } public float GetLength(); public float GetDistance(Vec3 other); }';
function compile(src, decls) {
  const known = { classes: Object.create(null), enums: Object.create(null), globals: Object.create(null), funcs: Object.create(null), decl: true };
  const pre = new Parser(VEC + (decls || ''), known).unit();
  for (const c of Object.values(known.classes)) for (const m of Object.values(c.m)) if (m.t && m.t.n === 'T') m.t.tp = true;
  const early = new Checker(known); pre.decls.forEach(d => { if (d.k === 'class') early.cls0(d); });   // names in start values
  known.decl = false; const prog = { known, errors: [], unit: null, cs: true };
  const out = e => { if (!(e instanceof CsError)) throw e; prog.errors.push({ line: e.line, code: e.code, msg: e.message, plain: e.plain }); return prog; };
  try { prog.unit = new Parser(src, known).unit(); } catch (e) { return out(e); }
  const ch = new Checker(known); prog.unit.decls.forEach(d => { if (d.k === 'class') ch.cls0(d); }); prog.errors = ch.errors.sort((a, b) => a.line - b.line);
  prog.run = () => new Runtime(prog); return prog;
}
function paint(line, types) {
  const out = [], re = /(\/\/.*$)|("(?:[^"\\]|\\.)*"?)|('(?:[^'\\]|\\.)*'?)|(\b\d+(?:\.\d+)?[fd]?\b)|([A-Za-z_]\w*)|(\s+)|(.)/g; let m;
  while ((m = re.exec(line))) { const s = m[0]; let k = 'op'; if (m[1]) k = 'com'; else if (m[2] || m[3]) k = 'str'; else if (m[4]) k = 'num'; else if (m[6]) k = 'ws'; else if (m[5]) k = KEYWORDS.has(s) || MODS.has(s) || s === 'var' ? 'key' : types && types.has(s) || ['Vec3', 'List', 'Action'].includes(s) ? 'type' : /^\s*(<\w+>)?\s*\(/.test(line.slice(re.lastIndex)) ? 'fn' : 'id'; out.push([s, k]); }
  return out;
}
root.CSharp = { id: 'cs', compile, paint, tokenize, VEC };
})(typeof window !== 'undefined' ? window : globalThis);

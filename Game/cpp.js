// CinderCode Forge - Copyright (C) 2026 Gform
// SPDX-License-Identifier: GPL-3.0-or-later. Additional terms (keep the credit, mark changes): see NOTICE.md
//
// A small C++ checker + runner for the game "Broken Build".
// It reads the part of C++ the objectives use, reports errors the way Visual Studio does (number + message) with a
// plain-words line, and RUNS the code, so any correct way of writing a line is accepted.
//
//   const prog = Cpp.compile(source, declarations);   // prog.errors: [{ line, code, msg, plain }]
//   const rt = prog.run();                            // rt.get / rt.set / rt.call / rt.host / rt.count
(function (root) {
'use strict';

class CppError extends Error {
  constructor(line, code, msg, plain) { super(msg); this.line = line; this.code = code; this.plain = plain || ''; }
}
class RunError extends Error { constructor(kind, msg) { super(msg); this.kind = kind; } }

const BUILTIN = new Set(['void', 'bool', 'int', 'float', 'double', 'char', 'auto', 'unsigned', 'uint32', 'int32', 'size_t', 'string']);
const KEYWORDS = new Set(['if', 'else', 'for', 'while', 'do', 'switch', 'case', 'default', 'break', 'continue', 'return', 'class', 'struct',
  'enum', 'public', 'private', 'protected', 'virtual', 'override', 'final', 'const', 'static', 'constexpr', 'true', 'false', 'nullptr', 'this',
  'new', 'delete', 'namespace', 'using', 'template', 'typename', 'static_cast', ...BUILTIN]);
const PUNCT = ['<<=', '>>=', '->*', '...', '::', '->', '++', '--', '==', '!=', '<=', '>=', '&&', '||', '+=', '-=', '*=', '/=', '%=', '<<', '>>',
  '{', '}', '(', ')', '[', ']', ';', ',', '.', '<', '>', '=', '+', '-', '*', '/', '%', '!', '&', '|', '^', '~', '?', ':'];

function tokenize(src) {
  const out = [];
  let i = 0, line = 1;
  while (i < src.length) {
    const c = src[i];
    if (c === '\n') { line++; i++; continue; }
    if (/\s/.test(c)) { i++; continue; }
    if (src.startsWith('//', i)) { while (i < src.length && src[i] !== '\n') i++; continue; }
    if (src.startsWith('/*', i)) {
      const e = src.indexOf('*/', i + 2);
      if (e < 0) throw new CppError(line, 'C1071', 'unexpected end of file found in comment', 'A /* comment needs a closing */.');
      line += src.slice(i, e).split('\n').length - 1; i = e + 2; continue;
    }
    if (c === '#') {
      let e = src.indexOf('\n', i); if (e < 0) e = src.length;
      const text = src.slice(i, e).trim();
      if (!/^#\s*(pragma\s+once|include\s*(<[^<>"]+>|"[^"]+"))\s*(\/\/.*)?$/.test(text)) {
        if (/^#\s*include\b/.test(text)) throw new CppError(line, 'C2006', "'#include': expected \"FILENAME\" or <FILENAME>", 'The file name goes between < and > or between two quotes.');
        throw new CppError(line, 'C1021', "invalid preprocessor command '" + (text.slice(1).split(/\s/)[0] || '#') + "'", 'Lines that start with # must be spelled exactly, like #include or #pragma once.');
      }
      out.push({ k: 'dir', v: text, line }); i = e; continue;
    }
    if (/[A-Za-z_]/.test(c)) {
      let e = i + 1; while (e < src.length && /\w/.test(src[e])) e++;
      out.push({ k: 'id', v: src.slice(i, e), line, at: i }); i = e; continue;
    }
    if (/[0-9]/.test(c) || (c === '.' && /[0-9]/.test(src[i + 1] || ''))) {
      const m = /^(\d+\.\d*|\.\d+|\d+)([eE][+-]?\d+)?([fFuUlL]*)/.exec(src.slice(i));
      const after = src[i + m[0].length] || '';
      if (/[A-Za-z_]/.test(after)) throw new CppError(line, 'C2059', "syntax error: 'bad suffix on number'", "Something is stuck to the number " + m[0] + '.');
      const isFloat = /[.eE]/.test(m[1] + (m[2] || ''));
      if (!isFloat && /[fF]/.test(m[3])) throw new CppError(line, 'C2059', "syntax error: 'bad suffix on number'", 'A float needs a dot: ' + m[1] + '.0f, not ' + m[0] + '.');
      if (/\./.test(after)) throw new CppError(line, 'C2059', "syntax error: '.'", 'There is one dot too many in this number.');
      out.push({ k: 'num', v: parseFloat(m[1] + (m[2] || '')), ty: isFloat ? (/[fF]/.test(m[3]) ? 'float' : 'double') : 'int', raw: m[0], line, at: i });
      i += m[0].length; continue;
    }
    if (c === '"' || c === "'") {
      let e = i + 1; while (e < src.length && src[e] !== c && src[e] !== '\n') e += src[e] === '\\' ? 2 : 1;
      if (src[e] !== c) throw new CppError(line, c === '"' ? 'C2001' : 'C2001', 'newline in constant', 'Text that starts with ' + c + ' must also end with ' + c + ' on the same line.');
      const body = src.slice(i + 1, e);
      if (c === "'" && body.length > 1 && body[0] !== '\\') throw new CppError(line, 'C2015', 'too many characters in constant', "Single quotes are for ONE letter. Text needs double quotes: \"" + body + '".');
      out.push({ k: c === '"' ? 'str' : 'chr', v: body, line, at: i }); i = e + 1; continue;
    }
    const p = PUNCT.find(p => src.startsWith(p, i));
    if (!p) throw new CppError(line, 'C2018', "unknown character '" + c + "'", 'This character has no meaning in C++' + ('“”‘’'.includes(c) ? ' (curly quotes: type a plain " instead).' : '.'));
    out.push({ k: 'p', v: p, line, at: i }); i += p.length;
  }
  out.push({ k: 'eof', v: 'end of file', line, at: src.length });
  return out;
}

const ty = (n, p = 0, args) => ({ n, p, args });
const show = t => !t ? '?' : (t.c ? 'const ' : '') + t.n + (t.args ? '<' + t.args.map(show).join(', ') + '>' : '') + (t.p ? ' ' + '*'.repeat(t.p) : '');
const isNum = t => t && !t.p && ['int', 'float', 'double', 'char', 'bool', 'unsigned', 'uint32', 'int32', 'size_t'].includes(t.n);
const isInt = t => isNum(t) && !['float', 'double'].includes(t.n);

class Parser {
  constructor(src, known) {
    this.t = tokenize(src); this.i = 0;
    this.known = known;                         // { classes, enums, globals, funcs }
  }
  get tok() { return this.t[this.i]; }
  peek(n = 1) { return this.t[Math.min(this.i + n, this.t.length - 1)]; }
  is(v) { return this.tok.k !== 'str' && this.tok.k !== 'chr' && this.tok.v === v; }
  eat(v) { if (this.is(v)) { this.i++; return true; } return false; }
  name(t) { return t.k === 'eof' ? 'end of file' : t.k === 'num' ? 'constant' : t.k === 'str' ? 'string' : t.v; }
  prev() { return this.t[this.i - 1] || this.tok; }
  semi() {
    if (this.eat(';')) return;
    const n = this.tok, was = this.prev();
    if (n.k === 'p' && n.v === ')') throw new CppError(n.line, 'C2059', "syntax error: ')'", 'There is a ) with no matching ( before it.');
    const id = n.k === 'id' && !KEYWORDS.has(n.v);
    throw new CppError(n.line, id ? 'C2146' : 'C2143', id ? "syntax error: missing ';' before identifier '" + n.v + "'" : "syntax error: missing ';' before '" + this.name(n) + "'",
      n.line !== was.line ? 'Every statement ends with ;  - the line above (line ' + was.line + ') has none.' : "The compiler thinks the statement is over at '" + this.name(n) + "'. Something is missing right before it.");
  }
  need(v, why) {
    if (this.eat(v)) return;
    const n = this.tok;
    if (v === '}' && n.k === 'eof') throw new CppError(n.line, 'C1075', "'{': no matching token found", 'Every { needs a }.');
    throw new CppError(n.line, 'C2143', "syntax error: missing '" + v + "' before '" + this.name(n) + "'", why || "A " + v + ' is missing here.');
  }
  ident(what) {
    const n = this.tok;
    if (n.k !== 'id' || KEYWORDS.has(n.v)) throw new CppError(n.line, 'C2059', "syntax error: '" + this.name(n) + "'", 'A name was expected here' + (what ? ' (' + what + ')' : '') + '.');
    this.i++; return n.v;
  }

  // ---- types
  typeAt(j) {                                   // does a type start at token j?
    const t = this.t[j]; if (!t || t.k !== 'id') return false;
    if (t.v === 'const' || t.v === 'static' || t.v === 'constexpr') return true;
    if (BUILTIN.has(t.v)) return true;
    if (t.v === 'std') return this.t[j + 1].v === '::' && ['vector', 'string', 'array'].includes(this.t[j + 2].v);
    if (this.known.classes[t.v] || this.known.enums[t.v]) return this.t[j + 1].v !== '::' && this.t[j + 1].v !== '(';
    return false;
  }
  type() {
    let c = false, st = false;
    while (this.is('const') || this.is('static') || this.is('constexpr')) { if (this.is('const') || this.is('constexpr')) c = true; else st = true; this.i++; }
    if (this.is('std')) { this.i++; this.need('::'); }
    const n = this.tok;
    if (n.k !== 'id') throw new CppError(n.line, 'C2059', "syntax error: '" + this.name(n) + "'", 'A type was expected here (int, float, bool, a class name...).');
    if (!BUILTIN.has(n.v) && !this.known.classes[n.v] && !this.known.enums[n.v] && n.v !== 'vector' && n.v !== 'array') this.unknownType(n);
    this.i++;
    const t = ty(n.v); t.c = c; t.st = st;
    if (n.v === 'unsigned' && this.is('int')) this.i++;
    if (this.is('<')) { this.i++; t.args = [this.type()]; while (this.eat(',')) t.args.push(this.tok.k === 'num' ? (this.i++, ty('int')) : this.type()); this.closeAngle(); }
    if (this.eat('const')) t.c = true;
    while (this.is('*')) { this.i++; t.p++; if (this.eat('const')) t.pc = true; }
    if (this.eat('&')) t.r = true;
    return t;
  }
  closeAngle() { if (this.is('>>')) { this.tok.v = '>'; return; } this.need('>', 'The type between < > needs its closing >.'); }
  unknownType(n) {
    const low = n.v.toLowerCase(), all = [...BUILTIN, ...Object.keys(this.known.classes), ...Object.keys(this.known.enums)];
    const hit = all.find(a => a.toLowerCase() === low);
    throw new CppError(n.line, 'C4430', "missing type specifier - int assumed ('" + n.v + "')",
      hit ? "C++ cares about capitals: it's '" + hit + "', not '" + n.v + "'." : "'" + n.v + "' isn't a type the compiler knows here.");
  }

  // ---- top level
  unit() {
    const out = { decls: [] };
    while (this.tok.k !== 'eof') {
      if (this.tok.k === 'dir') { this.i++; continue; }
      if (this.eat(';')) continue;
      if (this.is('}')) throw new CppError(this.tok.line, 'C2059', "syntax error: '}'", 'There is one } too many.');
      out.decls.push(this.decl(null));
    }
    return out;
  }
  enumDecl() {
    const line = this.tok.line; this.need('enum'); const scoped = this.eat('class') || this.eat('struct');
    const name = this.ident('the name of the enum'); this.known.enums[name] = { scoped, vals: [] };
    if (this.eat(':')) this.type();
    this.need('{');
    while (!this.is('}')) {
      const v = this.ident('a value of the enum'); this.known.enums[name].vals.push(v);
      if (this.eat('=')) this.assign();
      if (!this.eat(',')) break;
    }
    this.need('}', 'The values of an enum are separated by commas, then comes }.'); this.classSemi('enum');
    return { k: 'enum', name, line };
  }
  classSemi() {
    if (this.eat(';')) return;
    const n = this.tok;
    throw new CppError(n.line, 'C2143', "syntax error: missing ';' before '" + this.name(n) + "'", 'A class, struct or enum ends with };  - the ; after the last } is missing.');
  }
  classDecl() {
    const line = this.tok.line, isStruct = this.is('struct'); this.i++;
    const name = this.ident('the name of the class');
    const c = this.known.classes[name] = { name, m: {}, bases: [], line };
    if (this.eat(';')) return { k: 'fwd', name };
    this.eat('final');
    if (this.eat(':')) {
      do {
        this.eat('public') || this.eat('private') || this.eat('protected'); this.eat('virtual');
        const b = this.tok; const bn = this.ident('the base class');
        if (!this.known.classes[bn]) throw new CppError(b.line, 'C2504', "'" + bn + "': base class undefined", "The compiler doesn't know a class called " + bn + '.');
        c.bases.push(bn);
      } while (this.eat(','));
    }
    this.need('{', 'The body of a class starts with {.');
    const node = { k: 'class', name, c, members: [], line };
    while (!this.is('}')) {
      if (this.tok.k === 'eof') this.need('}');
      if (this.is('public') || this.is('private') || this.is('protected')) {
        const a = this.tok; this.i++;
        if (!this.eat(':')) throw new CppError(this.tok.line, 'C2143', "syntax error: missing ':' before '" + this.name(this.tok) + "'", a.v + ' is followed by a colon: ' + a.v + ':');
        continue;
      }
      if (this.eat(';')) continue;
      node.members.push(this.decl(c));
    }
    this.need('}'); this.classSemi(isStruct);
    return node;
  }
  decl(inClass) {
    if (this.is('class') || this.is('struct')) return this.classDecl();
    if (this.is('enum')) return this.enumDecl();
    const line = this.tok.line;
    this.eat('virtual');
    // constructor / destructor
    if (inClass && (this.is('~') || (this.is(inClass.name) && this.peek().v === '('))) {
      this.eat('~'); this.i++; const params = this.params(); if (this.eat('=')) { this.i++; this.semi(); } else if (this.is('{')) this.block(); else this.semi();
      return { k: 'ctor', params, line };
    }
    if (this.tok.k !== 'id' || (KEYWORDS.has(this.tok.v) && !this.typeAt(this.i)))
      throw new CppError(line, 'C2059', "syntax error: '" + this.name(this.tok) + "'", 'This can not stand here, outside of a function.');
    // name(...) without a return type
    if (!this.typeAt(this.i) && (this.peek().v === '(' || this.peek().v === '=' || this.peek().v === ';'))
      throw new CppError(line, 'C4430', 'missing type specifier - int assumed', "'" + this.tok.v + "' has no type in front of it. " + (this.peek().v === '(' ? 'A function starts with what it gives back, like void or bool.' : 'A variable starts with its type, like int or float.'));
    const t = this.type();
    let cls = null, nameTok = this.tok, name = this.ident('a name after the type');
    if (this.eat('::')) { cls = name; nameTok = this.tok; name = this.ident('the function name after ::'); if (!this.known.classes[cls]) throw new CppError(line, 'C2653', "'" + cls + "': is not a class or namespace name", "There is no class called " + cls + '.'); }
    if (this.is('(')) {
      const params = this.params(); let isConst = false, over = false;
      for (;;) {
        if (this.eat('const')) isConst = true;
        else if (this.eat('override')) over = true;
        else if (this.eat('final')) { /* ok */ }
        else break;
      }
      if (this.tok.k === 'id' && this.tok.line === nameTok.line) {
        const w = this.tok.v;
        throw new CppError(this.tok.line, 'C2146', "syntax error: missing ';' before identifier '" + w + "'", /^over/i.test(w) ? "It's spelled 'override'." : "'" + w + "' can't stand after a function's ( ).");
      }
      const fn = { k: 'fn', name, cls: cls || (inClass && inClass.name), t, params, isConst, over, line };
      if (inClass) {
        if (over && !this.inBase(inClass, name, params)) throw new CppError(line, 'C3668', "'" + inClass.name + '::' + name + "': method with override specifier 'override' did not override any base class methods", 'override means: the base class has a function with exactly this name. Check the spelling.');
        inClass.m[name] = { fn, t };
      } else if (cls) {
        const m = this.lookup(cls, name);
        if (!m || !m.fn) throw new CppError(line, 'C2039', "'" + name + "': is not a member of '" + cls + "'", 'The class ' + cls + ' has no function called ' + name + this.close(name, Object.keys(this.known.classes[cls].m)));
        if (!m.fn.body) fn.declared = m.fn;
      } else this.known.funcs[name] = fn;
      if (this.eat('=')) { this.i++; this.semi(); return fn; }          // = 0, = default
      if (this.is('{')) { fn.body = this.block(); fn.endLine = this.prev().line; if (!inClass && cls) this.known.classes[cls].m[name] = { fn, t }; }
      else {
        if (!this.is(';') && !inClass) this.need('{', "A function's code starts with {.");
        this.semi();
      }
      return fn;
    }
    const v = { k: 'var', name, t, line };
    if (this.eat('[')) { v.size = this.expr(); this.need(']'); v.t = ty(t.n, t.p + 1); v.arr = true; }
    if (this.eat('=')) v.init = this.is('{') ? this.braceList() : this.assign();
    else if (this.is('{')) v.init = this.braceList();
    else if (this.is('==')) throw new CppError(this.tok.line, 'C2143', "syntax error: missing ';' before '=='", '== compares two values. To give a variable its start value use one =.');
    else if (this.is(':')) throw new CppError(this.tok.line, 'C2059', "syntax error: 'constant'", 'A start value is given with =, not with :.');
    if (inClass) inClass.m[name] = { v, t: v.t }; else this.known.globals[name] = { v, t: v.t };
    this.semi();
    return v;
  }
  close(name, list) { const l = list.find(x => x.toLowerCase() === name.toLowerCase()) || list.find(x => dist(x, name) <= 2); return l ? ". Did you mean '" + l + "'?" : '.'; }
  lookup(cls, name) { return lookup(this.known, cls, name); }
  inBase(c, name, params) { return c.bases.some(b => { const m = lookup(this.known, b, name); return m && m.fn && m.fn.params.length === params.length; }); }
  params() {
    this.need('('); const out = [];
    if (this.is('void') && this.peek().v === ')') this.i++;
    while (!this.is(')')) {
      if (this.tok.k === 'eof' || this.is('{')) this.need(')', "The list of parameters needs its closing ).");
      const t = this.type(); const p = { t, name: this.tok.k === 'id' && !KEYWORDS.has(this.tok.v) ? this.ident() : '' };
      if (this.eat('=')) p.def = this.assign();
      out.push(p);
      if (!this.eat(',')) break;
    }
    this.need(')', 'The list of parameters needs its closing ).');
    return out;
  }

  // ---- statements
  block() {
    const b = { k: 'block', s: [], line: this.tok.line }; this.need('{');
    while (!this.is('}')) { if (this.tok.k === 'eof') this.need('}'); b.s.push(this.stmt()); }
    this.need('}'); return b;
  }
  cond(word) {
    if (!this.is('(')) throw new CppError(this.tok.line, 'C2061', "syntax error: identifier '" + this.name(this.tok) + "'", 'After ' + word + ' the condition goes between ( and ).');
    this.i++;
    if (this.is(')')) throw new CppError(this.tok.line, 'C2059', "syntax error: ')'", 'The condition between ( and ) is empty.');
    const e = this.expr();
    if (!this.is(')')) {
      const n = this.tok;
      throw new CppError(n.line, 'C2143', "syntax error: missing ')' before '" + this.name(n) + "'", 'The ( after ' + word + ' needs its closing ).');
    }
    this.i++; return e;
  }
  body(word) {
    if (this.is('}') || this.tok.k === 'eof') throw new CppError(this.tok.line, 'C2059', "syntax error: '" + this.name(this.tok) + "'", 'There is nothing after this ' + word + '.');
    return this.stmt();
  }
  stmt() {
    const line = this.tok.line;
    if (this.is('{')) return this.block();
    if (this.eat(';')) return { k: 'nop', line };
    if (this.eat('if')) {
      const c = this.cond('if'), empty = this.is(';') , a = this.body('if'); let b = null;
      if (this.eat('else')) b = this.body('else');
      return { k: 'if', c, a, b, line, empty };
    }
    if (this.is('else')) throw new CppError(line, 'C2181', 'illegal else without matching if', "This else has no if in front of it. A ; right after if (...) ends the if.");
    if (this.eat('while')) { const c = this.cond('while'); return { k: 'while', c, a: this.body('while'), line }; }
    if (this.eat('do')) { const a = this.stmt(); this.need('while'); const c = this.cond('while'); this.semi(); return { k: 'do', c, a, line }; }
    if (this.eat('for')) return this.forStmt(line);
    if (this.eat('return')) { const e = this.is(';') ? null : this.is('}') ? null : this.expr(); this.semi(); return { k: 'return', e, line }; }
    if (this.eat('break')) { this.semi(); return { k: 'break', line }; }
    if (this.eat('continue')) { this.semi(); return { k: 'continue', line }; }
    if (this.eat('switch')) {
      const c = this.cond('switch'); this.need('{'); const cases = [];
      while (!this.is('}')) {
        const l = this.tok.line;
        if (this.eat('case')) { const e = this.ternary(); if (!this.eat(':')) throw new CppError(this.tok.line, 'C2143', "syntax error: missing ':' before '" + this.name(this.tok) + "'", 'case ends with a colon: case 1:'); cases.push({ e, s: [], line: l }); }
        else if (this.eat('default')) { this.need(':', 'default ends with a colon: default:'); cases.push({ e: null, s: [], line: l }); }
        else { if (!cases.length) throw new CppError(l, 'C2046', "illegal statement: expected 'case'", 'Inside a switch everything belongs to a case.'); if (this.tok.k === 'eof') this.need('}'); cases[cases.length - 1].s.push(this.stmt()); }
      }
      this.need('}'); return { k: 'switch', c, cases, line };
    }
    if (this.typeAt(this.i)) return this.localVar(line);
    // UnknownType name ...
    if (this.tok.k === 'id' && !KEYWORDS.has(this.tok.v) && (this.peek().k === 'id' && !KEYWORDS.has(this.peek().v)) && this.peek().line === line) {
      const low = this.tok.v.toLowerCase(), t = [...BUILTIN, ...Object.keys(this.known.classes)].find(a => a.toLowerCase() === low);
      if (t) this.unknownType(this.tok);
    }
    const e = this.expr(); this.semi();
    return { k: 'expr', e, line };
  }
  localVar(line) {
    const t = this.type(), name = this.ident('the name of the variable'), v = { k: 'local', t, name, line };
    if (this.eat('=')) v.init = this.is('{') ? this.braceList() : this.assign();
    else if (this.is('==')) throw new CppError(this.tok.line, 'C2143', "syntax error: missing ';' before '=='", '== compares two values. To give a variable its start value use one =.');
    else if (this.is('{')) v.init = this.braceList();
    else if (this.eat('(')) { v.init = { k: 'ctor', n: t.n, a: this.args(), line }; }
    this.semi(); return v;
  }
  forStmt(line) {
    if (!this.eat('(')) throw new CppError(this.tok.line, 'C2061', "syntax error: '" + this.name(this.tok) + "'", 'After for comes ( ... ).');
    let init = null;
    if (this.typeAt(this.i)) {
      const t = this.type(), name = this.ident('the loop variable');
      if (this.eat(':')) { const list = this.expr(); this.need(')', 'The ( after for needs its closing ).'); return { k: 'range', t, name, list, a: this.body('for'), line }; }
      if (this.is('in')) throw new CppError(this.tok.line, 'C2143', "syntax error: missing ',' before 'in'", "'in' is C#. C++ uses a colon: for (type name : list).");
      init = { k: 'local', t, name, line };
      if (this.eat('=')) init.init = this.assign();
      this.forSemi('start; condition; step');
    } else if (!this.eat(';')) { init = { k: 'expr', e: this.expr(), line }; this.forSemi(); }
    const c = this.is(';') ? null : this.expr(); this.forSemi();
    const step = this.is(')') ? null : this.expr();
    if (!this.eat(')')) throw new CppError(this.tok.line, 'C2143', "syntax error: missing ')' before '" + this.name(this.tok) + "'", 'The ( after for needs its closing ), after the third part.');
    return { k: 'for', init, c, step, a: this.body('for'), line };
  }
  forSemi() {
    if (this.eat(';')) return; const n = this.tok;
    throw new CppError(n.line, 'C2143', "syntax error: missing ';' before '" + this.name(n) + "'", 'The three parts of a for are separated by ; not by commas: for (start; condition; step).');
  }

  // ---- expressions
  braceList() { const line = this.tok.line; this.need('{'); const a = []; while (!this.is('}')) { a.push(this.assign()); if (!this.eat(',')) break; } this.need('}'); return { k: 'list', a, line }; }
  args() { const a = []; while (!this.is(')')) { if (this.tok.k === 'eof' || this.is(';') || this.is('{')) this.needParen(); a.push(this.assign()); if (!this.eat(',')) break; } this.needParen(); return a; }
  needParen() { if (this.eat(')')) return; const n = this.tok; throw new CppError(n.line, 'C2143', "syntax error: missing ')' before '" + this.name(n) + "'", 'A ( was opened and never closed with ).'); }
  expr() { let e = this.assign(); while (this.is(',')) { this.i++; e = { k: 'comma', a: e, b: this.assign(), line: e.line }; } return e; }
  assign() {
    const l = this.ternary(), t = this.tok;
    if (t.k === 'p' && ['=', '+=', '-=', '*=', '/=', '%='].includes(t.v)) {
      const nx = this.peek();
      if (t.v === '=' && nx.k === 'p' && ['>', '<', '!', '+', '-'].includes(nx.v) && nx.at === t.at + 1 && (nx.v === '>' || nx.v === '<'))
        throw new CppError(t.line, 'C2059', "syntax error: '" + nx.v + "'", "The = comes second: it's " + nx.v + '= , not =' + nx.v + '.');
      this.i++; return { k: 'assign', op: t.v, l, r: this.assign(), line: t.line };
    }
    return l;
  }
  ternary() { const c = this.bin(0); if (!this.eat('?')) return c; const a = this.assign(); this.need(':'); return { k: 'tern', c, a, b: this.assign(), line: c.line }; }
  bin(lv) {
    const L = [['||'], ['&&'], ['|'], ['^'], ['&'], ['==', '!='], ['<', '>', '<=', '>='], ['<<', '>>'], ['+', '-'], ['*', '/', '%']];
    if (lv === L.length) return this.unary();
    let a = this.bin(lv + 1);
    while (this.tok.k === 'p' && L[lv].includes(this.tok.v)) { const o = this.tok; this.i++; a = { k: 'bin', op: o.v, a, b: this.bin(lv + 1), line: o.line }; }
    return a;
  }
  unary() {
    const t = this.tok;
    if (t.k === 'p' && ['!', '-', '+', '++', '--', '*', '&', '~'].includes(t.v)) { this.i++; return { k: 'un', op: t.v, a: this.unary(), line: t.line }; }
    return this.postfix();
  }
  postfix() {
    let e = this.primary();
    for (;;) {
      const t = this.tok;
      if (this.eat('(')) e = { k: 'call', f: e, a: this.args(), line: t.line };
      else if (this.eat('[')) { const i = this.expr(); this.need(']', 'The [ needs its closing ].'); e = { k: 'idx', a: e, i, line: t.line }; }
      else if (this.is('.') || this.is('->')) {
        this.i++; const n = this.tok, m = this.ident('a member after ' + t.v); e = { k: 'mem', a: e, m, arrow: t.v === '->', line: n.line };
        if (this.is('<') && this.typeAt(this.i + 1)) { this.i++; e.targ = this.type(); this.closeAngle(); }
      }
      else if (this.is('++') || this.is('--')) { this.i++; e = { k: 'post', op: t.v, a: e, line: t.line }; }
      else return e;
    }
  }
  primary() {
    const t = this.tok, line = t.line;
    if (t.k === 'num') { this.i++; return { k: 'num', v: t.v, ty: t.ty, line }; }
    if (t.k === 'str') { this.i++; return { k: 'str', v: t.v, line }; }
    if (t.k === 'chr') { this.i++; return { k: 'num', v: t.v.charCodeAt(0), ty: 'char', line }; }
    if (this.eat('(')) { const e = this.expr(); this.needParen(); return { k: 'par', a: e, line }; }
    if (t.k === 'id') {
      if (t.v === 'true' || t.v === 'false') { this.i++; return { k: 'bool', v: t.v === 'true', line }; }
      if (t.v === 'nullptr') { this.i++; return { k: 'null', line }; }
      if (t.v === 'this') { this.i++; return { k: 'this', line }; }
      if (t.v === 'static_cast') { this.i++; this.need('<'); const to = this.type(); this.closeAngle(); this.need('('); const a = this.expr(); this.needParen(); return { k: 'cast', to, a, line }; }
      if (BUILTIN.has(t.v) && this.peek().v === '(') { this.i += 2; const a = this.expr(); this.needParen(); return { k: 'cast', to: ty(t.v), a, line }; }
      if (!KEYWORDS.has(t.v)) {
        this.i++; let q = [t.v];
        while (this.is('::')) { this.i++; q.push(this.ident('a name after ::')); }
        if (q.length === 1 && this.known.classes[t.v] && this.is('(')) { this.i++; return { k: 'ctor', n: t.v, a: this.args(), line }; }
        return { k: 'name', q, line };
      }
    }
    const what = this.name(t);
    throw new CppError(line, 'C2059', "syntax error: '" + what + "'", what === '}' || what === ';' ? 'The line stops too early: a value is missing here.' : "The compiler didn't expect '" + what + "' here.");
  }
}

function dist(a, b) {
  const d = Array.from({ length: a.length + 1 }, (_, i) => [i]);
  for (let j = 1; j <= b.length; j++) d[0][j] = j;
  for (let i = 1; i <= a.length; i++) for (let j = 1; j <= b.length; j++) d[i][j] = Math.min(d[i - 1][j] + 1, d[i][j - 1] + 1, d[i - 1][j - 1] + (a[i - 1] === b[j - 1] ? 0 : 1));
  return d[a.length][b.length];
}
function lookup(k, cls, name) {
  const c = k.classes[cls]; if (!c) return null;
  if (Object.prototype.hasOwnProperty.call(c.m, name)) return c.m[name];
  for (const b of c.bases) { const r = lookup(k, b, name); if (r) return r; }
  return null;
}

// ---- names and types
class Checker {
  constructor(known) { this.k = known; this.errors = []; }
  err(line, code, msg, plain) { if (!this.errors.some(e => e.line === line)) this.errors.push(new CppError(line, code, msg, plain)); }
  fn(f) {
    if (!f.body) return;
    this.cls = f.cls; this.f = f; this.sc = [Object.create(null)];
    for (const p of f.params) if (p.name) this.sc[0][p.name] = p.t;
    this.st(f.body);
    if ((f.t.n !== 'void' || f.t.p) && f.name !== 'main') if (!this.returns(f.body)) this.err(f.endLine || f.line, 'C4716', "'" + (f.cls && !f.free ? f.cls + '::' : '') + f.name + "': must return a value", 'This function promises to give back a ' + show(f.t) + '. It needs a return line.');
  }
  returns(s) {
    if (!s) return false;
    if (s.k === 'return') return true;
    if (s.k === 'block') return s.s.some(x => this.returns(x));
    if (s.k === 'if') return !!s.b && this.returns(s.a) && this.returns(s.b);
    if (s.k === 'switch') return s.cases.some(c => !c.e) && s.cases.every(c => c.s.some(x => this.returns(x)));
    return false;
  }
  push(f) { this.sc.push(Object.create(null)); f(); this.sc.pop(); }
  local(v) {
    const top = this.sc[this.sc.length - 1];
    if (top[v.name]) this.err(v.line, 'C2086', "'" + show(v.t) + ' ' + v.name + "': redefinition", 'There already is a variable called ' + v.name + ' here.');
    let t = v.init ? this.ex(v.init) : null;
    if (v.t.n === 'auto') { const p = v.t.p; v.t = t ? Object.assign({}, t, { p: Math.max(p, t.p || 0) }) : null; }
    else if (t) this.fits(v.t, t, v.init, v.line, 'initializing');
    top[v.name] = v.t || { n: '?', p: 0, u: true };
  }
  st(s) {
    switch (s.k) {
      case 'block': this.push(() => s.s.forEach(x => this.st(x))); break;
      case 'if': this.truth(s.c); this.push(() => this.st(s.a)); if (s.b) this.push(() => this.st(s.b)); break;
      case 'while': case 'do': this.truth(s.c); this.push(() => this.st(s.a)); break;
      case 'for': this.push(() => { if (s.init) this.st(s.init); if (s.c) this.truth(s.c); if (s.step) this.ex(s.step); this.st(s.a); }); break;
      case 'range': this.push(() => {
        const l = this.ex(s.list);
        if (l && !(l.args && l.args.length)) this.err(s.line, 'C2672', "'begin': no matching overloaded function found", 'What stands after the : must be a list, like a std::vector.');
        const el = l && l.args ? l.args[0] : null;
        if (el && s.t.n !== 'auto') this.fits(s.t, el, null, s.line, 'initializing');
        this.sc[this.sc.length - 1][s.name] = s.t.n === 'auto' ? (el || { n: '?', p: 0, u: true }) : s.t; this.st(s.a);
      }); break;
      case 'switch': { const t = this.ex(s.c); s.cases.forEach(c => { if (c.e) { const e = this.ex(c.e); if (t && e) this.fits(t, e, c.e, c.line, '='); } this.push(() => c.s.forEach(x => this.st(x))); }); break; }
      case 'return': {
        const t = s.e ? this.ex(s.e) : null, f = this.f.t, isVoid = f.n === 'void' && !f.p;
        if (s.e && isVoid) this.err(s.line, 'C2562', "'" + this.f.name + "': 'void' function returning a value", 'A void function gives nothing back: use a plain return;');
        else if (!s.e && !isVoid) this.err(s.line, 'C2561', "'" + this.f.name + "': function must return a value", 'This function promises to give back a ' + show(f) + ': put the value after return.');
        else if (t) this.fits(f, t, s.e, s.line, 'return'); break;
      }
      case 'local': this.local(s); break;
      case 'expr': this.ex(s.e); if (s.e.k === 'name') { const t = s.e.ty; if (t && t.fnRef) this.err(s.line, 'C4551', 'function call missing argument list', "'" + s.e.q.join('::') + "' alone does nothing. Call it with ( ): " + s.e.q.join('::') + '();'); } else if (s.e.k === 'mem' && s.e.ty && s.e.ty.fnRef) this.err(s.line, 'C3867', "'" + s.e.m + "': non-standard syntax; use '&' to create a pointer to member", "To call a function you need ( ) after its name: " + s.e.m + '();'); break;
    }
  }
  truth(e) { const t = this.ex(e); if (t && !t.u && !t.p && !isNum(t)) this.err(e.line, 'C2451', "a conditional expression of type '" + show(t) + "' is not valid", t.fnRef ? 'You named a function without calling it: add ( ).' : "This isn't a yes/no value."); }
  fits(to, from, e, line, how) {
    if (!to || !from || to.u || from.u) return;
    if (from.fnRef) return this.err(line, 'C3867', "'" + from.fnRef + "': non-standard syntax; use '&' to create a pointer to member", "That's a function: to use its value call it with ( ).");
    if (to.p && e && (e.k === 'null' || (e.k === 'num' && e.v === 0))) return;
    if (isNum(to) && isNum(from)) return;
    if (from.n === 'cstr') { if (!to.p && to.n === 'string' || (to.n === 'char' && to.p)) return; }
    else if (to.n === from.n && to.p === from.p) return;
    else if (to.p === from.p && to.p <= 1 && this.derives(from.n, to.n)) return;
    else if (to.n === 'bool' && !to.p && from.p) return;
    const names = "cannot convert from '" + show(from.n === 'cstr' ? ty('const char', 1) : from) + "' to '" + show(to) + "'";
    let plain = 'The two sides have different types: ' + show(to) + ' and ' + (from.n === 'cstr' ? 'text' : show(from)) + '.';
    if (to.n === from.n && to.p > from.p) plain = 'A pointer (' + show(to) + ') is wanted: put & in front to give the address.';
    if (to.n === from.n && to.p < from.p) plain = 'The value is a pointer (' + show(from) + '), so the type needs a * too.';
    if (how === 'argument') this.err(line, 'C2664', "cannot convert argument from '" + show(from.n === 'cstr' ? ty('const char', 1) : from) + "' to '" + show(to) + "'", plain);
    else this.err(line, 'C2440', "'" + how + "': " + names, plain);
  }
  derives(a, b) { if (a === b) return true; const c = this.k.classes[a]; return !!c && c.bases.some(x => this.derives(x, b)); }
  find(n) {
    for (let i = this.sc.length - 1; i >= 0; i--) if (this.sc[i][n]) return this.sc[i][n];
    if (this.cls) { const m = lookup(this.k, this.cls, n); if (m) return m.fn ? { fnRef: n, fn: m.fn, n: 'fn', p: 0 } : m.t; }
    if (Object.prototype.hasOwnProperty.call(this.k.globals, n)) return this.k.globals[n].t;
    if (Object.prototype.hasOwnProperty.call(this.k.funcs, n)) return { fnRef: n, fn: this.k.funcs[n], n: 'fn', p: 0 };
    for (const en of Object.values(this.k.enums)) if (!en.scoped && en.vals.includes(n)) return ty('int');
    return null;
  }
  names() {
    const s = []; this.sc.forEach(x => s.push(...Object.keys(x)));
    const add = c => { const q = this.k.classes[c]; if (q) { s.push(...Object.keys(q.m)); q.bases.forEach(add); } }; if (this.cls) add(this.cls);
    return s.concat(Object.keys(this.k.globals), Object.keys(this.k.funcs));
  }
  near(n, list) { const l = list.find(x => x !== n && x.toLowerCase() === n.toLowerCase()); if (l) return " C++ cares about capitals: it's '" + l + "'."; const m = list.find(x => x !== n && dist(x, n) <= (n.length > 5 ? 2 : 1)); return m ? " Did you mean '" + m + "'?" : ''; }
  ex(e) { const t = this.ex0(e); e.ty = t; return t; }
  lval(e) {
    if (e.k === 'par') return this.lval(e.a);
    if (e.k === 'name' || e.k === 'mem' || e.k === 'idx' || (e.k === 'un' && e.op === '*')) { const t = e.ty; if (t && t.c && !t.p && !t.fnRef) { this.err(e.line, 'C3892', "'" + (e.k === 'name' ? e.q.join('::') : e.m || 'value') + "': you cannot assign to a variable that is const", 'const means: this value never changes.'); return false; } return !(t && t.fnRef) && !(e.k === 'name' && e.q.length > 1); }
    return false;
  }
  ex0(e) {
    const B = ty('bool'), U = { n: '?', p: 0, u: true };
    switch (e.k) {
      case 'num': return ty(e.ty);
      case 'bool': return B;
      case 'str': return { n: 'cstr', p: 1 };
      case 'null': return { n: 'nullptr', p: 1, nul: true, u: true };
      case 'this': return this.cls ? ty(this.cls, 1) : U;
      case 'par': return this.ex(e.a);
      case 'comma': this.ex(e.a); return this.ex(e.b);
      case 'cast': this.ex(e.a); return e.to;
      case 'list': e.a.forEach(x => this.ex(x)); return U;
      case 'ctor': e.a.forEach(x => this.ex(x)); return ty(e.n);
      case 'tern': this.truth(e.c); { const a = this.ex(e.a); this.ex(e.b); return a; }
      case 'name': {
        if (e.q.length > 1) {
          const [a, b] = e.q.slice(-2), en = this.k.enums[a];
          if (en) { if (!en.vals.includes(b)) this.err(e.line, 'C2838', "'" + b + "': illegal qualified name in member declaration", a + ' has no value called ' + b + '.' + this.near(b, en.vals)); e.en = a + '::' + b; return ty(a); }
          const c = this.k.classes[a];
          if (!c) { this.err(e.line, 'C2653', "'" + a + "': is not a class or namespace name", 'Nothing here is called ' + a + '.' + this.near(a, [...Object.keys(this.k.enums), ...Object.keys(this.k.classes)])); return U; }
          const m = lookup(this.k, a, b); if (!m) { this.err(e.line, 'C2039', "'" + b + "': is not a member of '" + a + "'", ''); return U; }
          return m.fn ? { fnRef: b, fn: m.fn, n: 'fn', p: 0 } : m.t;
        }
        const n = e.q[0], t = this.find(n); if (t) return t;
        const en = Object.entries(this.k.enums).find(([, x]) => x.scoped && x.vals.includes(n));
        this.err(e.line, 'C2065', "'" + n + "': undeclared identifier", en ? 'With an enum class you write the name of the enum in front: ' + en[0] + '::' + n + '.' : "The compiler doesn't know the name '" + n + "'." + this.near(n, this.names())); return U;
      }
      case 'un': {
        const t = this.ex(e.a);
        if (e.op === '!') { if (t && t.fnRef) this.truth(e.a); return B; }
        if (e.op === '&') { if (!t || t.u) return U; if (!this.addr(e.a)) this.err(e.line, 'C2102', "'&' requires l-value", '& gives the address of a variable; this is not a variable.'); return Object.assign({}, t, { p: t.p + 1 }); }
        if (e.op === '*') { if (t && !t.u && !t.p) { this.err(e.line, 'C2100', "you cannot dereference an operand of type '" + show(t) + "'", '* in front works on pointers only.'); return U; } return t && !t.u ? Object.assign({}, t, { p: t.p - 1 }) : U; }
        if (e.op === '++' || e.op === '--') { if (t && !t.u && !this.lval(e.a)) this.err(e.line, 'C2105', "'" + e.op + "' needs l-value", ''); return t; }
        return t && t.n === 'bool' ? ty('int') : t;
      }
      case 'post': { const t = this.ex(e.a); if (t && !t.u && !this.lval(e.a)) this.err(e.line, 'C2105', "'" + e.op + "' needs l-value", t.fnRef ? 'That is a function, not a variable.' : ''); return t; }
      case 'idx': { const t = this.ex(e.a); this.ex(e.i); if (!t || t.u) return U; if (t.args) return t.args[0]; if (t.p) return Object.assign({}, t, { p: t.p - 1 }); this.err(e.line, 'C2109', 'subscript requires array or pointer type', '[ ] works on lists only.'); return U; }
      case 'bin': {
        const a = this.ex(e.a), b = this.ex(e.b), cmp = ['==', '!=', '<', '>', '<=', '>=', '&&', '||'].includes(e.op);
        if (!a || !b || a.u || b.u) return cmp ? B : (a && !a.u ? a : b && !b.u ? b : U);
        for (const s of [a, b]) if (s.fnRef) { this.err(e.line, 'C3867', "'" + s.fnRef + "': non-standard syntax; use '&' to create a pointer to member", "'" + s.fnRef + "' is a function: call it with ( )."); return cmp ? B : U; }
        if (e.op === '&&' || e.op === '||') return B;
        const bad = () => { this.err(e.line, 'C2676', "binary '" + e.op + "': no operator found for '" + show(a.n === 'cstr' ? ty('const char', 1) : a) + "' and '" + show(b.n === 'cstr' ? ty('const char', 1) : b) + "'", "You can't use " + e.op + ' between these two kinds of value.'); return cmp ? B : U; };
        if (a.p || b.p) { if (cmp && ((a.p && b.p) || (e.b.k === 'num' && e.b.v === 0) || (e.a.k === 'num' && e.a.v === 0))) return B; return bad(); }
        if (isNum(a) && isNum(b)) return cmp ? B : ty([a, b].some(x => x.n === 'double') ? 'double' : [a, b].some(x => x.n === 'float') ? 'float' : 'int');
        if (a.n === 'Vec3' || b.n === 'Vec3') { if (a.n === b.n && ['+', '-'].includes(e.op)) return a; if (a.n === b.n && ['==', '!='].includes(e.op)) return B; if (e.op === '*' && (isNum(a) || isNum(b))) return ty('Vec3'); if (e.op === '/' && isNum(b)) return a; return bad(); }
        if (a.n === b.n && cmp) return B;
        return bad();
      }
      case 'assign': {
        const l = this.ex(e.l), r = this.ex(e.r);
        if (l && !l.u && !this.lval(e.l)) { this.err(e.line, 'C2106', "'" + e.op + "': left operand must be l-value", 'The left side of ' + e.op + ' must be a variable.'); return l; }
        if (l && r && !(l.n === 'Vec3' && isNum(r) && ['*=', '/='].includes(e.op))) this.fits(l, r, e.r, e.line, '=');
        return l;
      }
      case 'mem': {
        const a = this.ex(e.a); if (!a || a.u) return U;
        if (a.fnRef) { this.err(e.line, 'C2228', "left of '." + e.m + "' must have class/struct/union", a.fnRef + ' is a function: call it with ( ) first.'); return U; }
        if (e.arrow && !a.p) { this.err(e.line, 'C2819', "type '" + show(a) + "' does not have an overloaded member 'operator ->'", 'This is not a pointer: use a dot instead of ->.'); return U; }
        if (!e.arrow && a.p) { this.err(e.line, 'C2228', "left of '." + e.m + "' must have class/struct/union", 'It is a pointer (' + show(a) + "): use -> instead of the dot."); return U; }
        if (a.args && (a.n === 'vector' || a.n === 'array')) { const V = { size: 'int', push_back: 'void', clear: 'void', empty: 'bool' }; if (V[e.m]) return { fnRef: e.m, n: 'fn', p: 0, fn: { vec: 1, t: ty(V[e.m]), params: e.m === 'push_back' ? [{ t: a.args[0] }] : [] } }; this.err(e.line, 'C2039', "'" + e.m + "': is not a member of 'std::vector'", 'A vector has size(), empty(), clear() and push_back().' + this.near(e.m, Object.keys(V))); return U; }
        const c = this.k.classes[a.n];
        if (!c) { this.err(e.line, 'C2228', "left of '." + e.m + "' must have class/struct/union", show(a) + ' has no members.'); return U; }
        const m = lookup(this.k, a.n, e.m);
        if (!m) { this.err(e.line, 'C2039', "'" + e.m + "': is not a member of '" + a.n + "'", a.n + ' has nothing called ' + e.m + '.' + this.near(e.m, Object.keys(c.m))); return U; }
        if (m.fn) return { fnRef: e.m, fn: m.fn, n: 'fn', p: 0, targ: e.targ };
        return a.c && !a.p ? Object.assign({}, m.t, { c: true }) : m.t;
      }
      case 'call': {
        const f = this.ex(e.f), at = e.a.map(x => this.ex(x));
        if (e.f.k === 'name' && f && f.u && e.f.q.length === 1) { const er = this.errors.find(x => x.code === 'C2065' && x.line === e.f.line); if (er && er.message.includes("'" + e.f.q[0] + "'")) { er.code = 'C3861'; er.message = "'" + e.f.q[0] + "': identifier not found"; } return U; }
        if (!f || f.u) return U;
        if (!f.fnRef) { this.err(e.line, 'C2064', 'term does not evaluate to a function taking ' + e.a.length + ' arguments', "Only functions can be called with ( )."); return U; }
        const p = f.fn.params, min = p.filter(x => !x.def).length;
        if (e.a.length < min || e.a.length > p.length) { this.err(e.line, 'C2660', "'" + f.fnRef + "': function does not take " + e.a.length + ' arguments', 'It wants ' + (min === p.length ? p.length : min + ' to ' + p.length) + ': (' + p.map(x => show(x.t) + (x.t.r ? '&' : '') + (x.name ? ' ' + x.name : '')).join(', ') + ').'); return f.fn.t; }
        at.forEach((t, i) => { if (t) this.fits(p[i].t, t, e.a[i], e.line, 'argument'); });
        if (f.fn.t.n === 'T' && !f.targ) { this.err(e.line, 'C2783', "'T *" + f.fnRef + "()': could not deduce template argument for 'T'", 'The compiler can not know which type you want. Put it between < >: ' + f.fnRef + '<Type>().'); return U; }
        return f.targ ? Object.assign({}, f.targ, { p: 1 }) : f.fn.t;
      }
    }
    return U;
  }
  addr(e) { return e.k === 'par' ? this.addr(e.a) : ['name', 'mem', 'idx'].includes(e.k); }
}

// ---- run
const RET = Symbol('ret'), BRK = Symbol('brk'), CNT = Symbol('cnt');
const vec = (x = 0, y = 0, z = 0) => ({ __c: 'Vec3', x, y, z });

class Runtime {
  constructor(prog) {
    this.p = prog; this.k = prog.known; this.vars = Object.create(null); this.log = []; this.host = {}; this.types = {}; this.steps = 0;
    const own = new Set(); prog.unit.decls.forEach(d => { if (d.k === 'fn' && d.cls) own.add(d.cls); if (d.k === 'class') own.add(d.name); });
    this.self = { __c: [...own].pop() || '' };
    for (const [n, g] of Object.entries(this.k.globals)) this.declare(n, g);
    const add = c => { const q = this.k.classes[c]; if (!q) return; q.bases.forEach(add); for (const [n, m] of Object.entries(q.m)) if (!m.fn) this.declare(n, m); };
    own.forEach(add);
  }
  declare(n, m) { this.types[n] = m.t; this.vars[n] = m.v && m.v.init ? this.conv(m.t, this.ev(m.v.init, [])) : this.zero(m.t); }
  stub(cls, depth = 0) { const o = { __c: cls }; const q = this.k.classes[cls]; if (q) { const add = c => { const z = this.k.classes[c]; z.bases.forEach(add); for (const [n, m] of Object.entries(z.m)) if (!m.fn) o[n] = m.v && m.v.init ? this.conv(m.t, this.ev(m.v.init, [])) : (m.t.p && depth > 1 ? null : m.t.p ? (this.k.classes[m.t.n] ? this.stub(m.t.n, depth + 1) : null) : this.zero(m.t)); }; add(cls); } return o; }
  zero(t) {
    if (!t) return 0; if (t.p) return this.k.classes[t.n] ? this.stub(t.n) : null;
    if (t.n === 'bool') return false; if (t.n === 'string') return ''; if (t.n === 'Vec3') return vec(); if (t.args) return [];
    if (this.k.enums[t.n]) return t.n + '::' + this.k.enums[t.n].vals[0];
    if (this.k.classes[t.n]) return this.stub(t.n); return 0;
  }
  conv(t, v) { if (Array.isArray(v) && isNum(t) && !t.p) v = v.length ? v[0] : 0; if (!t || t.p) return v === 0 && t && t.p ? null : v; if (isInt(t)) { if (t.n === 'bool') return !!v; return typeof v === 'object' ? v : Math.trunc(Number(v)); } if (isNum(t)) return Number(v); if (t.n === 'Vec3' && v && !t.r) return Array.isArray(v) ? vec(...v) : vec(v.x, v.y, v.z); return v; }
  // the level asks for m_canMove; C# calls the same thing canMove (m_pDoor -> door)
  own(n) { if (n in this.vars) return n; const s = n.replace(/^m_(p(?=[A-Z]))?/, ''), a = s[0].toLowerCase() + s.slice(1); return a in this.vars ? a : n; }
  get(n) { return this.vars[this.own(n)]; }
  set(n, v) { this.vars[this.own(n)] = v; return this; }
  count(n) { return this.log.filter(l => l.f === n).length; }
  last(n) { const l = this.log.filter(l => l.f === n).pop(); return l && l.a; }
  clear() { this.log.length = 0; return this; }
  call(name, ...a) {
    let f = null; for (const d of this.p.unit.decls) { if (d.k === 'fn' && d.name === name && d.body) f = d; if (d.k === 'class') d.members.forEach(m => { if (m.k === 'fn' && m.name === name && m.body) f = m; }); }
    if (!f) throw new RunError('missing', name + ' is not there');
    this.steps = 0; return this.invoke(f, a);
  }
  invoke(f, a) {
    const s = Object.create(null); f.params.forEach((p, i) => { if (p.name) s[p.name] = i < a.length ? a[i] : p.def ? this.ev(p.def, []) : this.zero(p.t); });
    const r = this.st(f.body, [s]); return r && r[0] === RET ? this.conv(f.t, r[1]) : undefined;
  }
  tick() { if (++this.steps > 20000) throw new RunError('hang', 'The loop never ends: the program hangs.'); }
  st(s, sc) {
    this.tick();
    switch (s.k) {
      case 'block': { const n = [...sc, Object.create(null)]; for (const x of s.s) { const r = this.st(x, n); if (r) return r; } return; }
      case 'if': return this.ok(this.ev(s.c, sc)) ? this.st(s.a, [...sc, {}]) : s.b ? this.st(s.b, [...sc, {}]) : undefined;
      case 'while': while (this.ok(this.ev(s.c, sc))) { const r = this.st(s.a, sc); if (r) { if (r[0] === BRK) break; if (r[0] === RET) return r; } this.tick(); } return;
      case 'do': do { const r = this.st(s.a, sc); if (r) { if (r[0] === BRK) break; if (r[0] === RET) return r; } this.tick(); } while (this.ok(this.ev(s.c, sc))); return;
      case 'for': { const n = [...sc, Object.create(null)]; if (s.init) this.st(s.init, n); while (!s.c || this.ok(this.ev(s.c, n))) { const r = this.st(s.a, n); if (r) { if (r[0] === BRK) break; if (r[0] === RET) return r; } if (s.step) this.ev(s.step, n); this.tick(); } return; }
      case 'range': for (const x of [...this.ev(s.list, sc)]) { const r = this.st(s.a, [...sc, { [s.name]: x }]); if (r) { if (r[0] === BRK) break; if (r[0] === RET) return r; } this.tick(); } return;
      case 'switch': { const v = this.ev(s.c, sc); let on = s.cases.findIndex(c => c.e && this.ev(c.e, sc) === v); if (on < 0) on = s.cases.findIndex(c => !c.e); if (on < 0) return; const n = [...sc, Object.create(null)]; for (let i = on; i < s.cases.length; i++) for (const x of s.cases[i].s) { const r = this.st(x, n); if (r) { if (r[0] === BRK) return; return r; } } return; }
      case 'return': return [RET, s.e ? this.ev(s.e, sc) : undefined];
      case 'break': return [BRK]; case 'continue': return [CNT];
      case 'local': sc[sc.length - 1][s.name] = s.init ? this.conv(s.t, this.ev(s.init, sc)) : this.zero(s.t); return;
      case 'expr': this.ev(s.e, sc); return;
    }
  }
  ok(v) { return !!v; }
  nul(e) { if (this.p.cs) throw new RunError('null', 'NullReferenceException: ' + (e.k === 'name' ? e.q.join('.') : e.k === 'mem' ? e.m : 'the object') + ' was null.'); throw new RunError('null', 'Access violation: ' + (e.k === 'name' ? e.q.join('::') : 'the pointer') + ' was nullptr.'); }
  ref(e, sc) {
    if (e.k === 'par') return this.ref(e.a, sc);
    if (e.k === 'name') { const n = e.q[e.q.length - 1]; for (let i = sc.length - 1; i >= 0; i--) if (n in sc[i]) return { o: sc[i], n }; return { o: this.vars, n }; }
    if (e.k === 'mem') { let o = this.ev(e.a, sc); if (!o) this.nul(e.a); return { o: o === this.self ? this.vars : o, n: e.m }; }
    if (e.k === 'idx') { const o = this.ev(e.a, sc), i = this.ev(e.i, sc); if (!o) this.nul(e.a); if (Array.isArray(o) && (i < 0 || i >= o.length)) throw new RunError('range', 'Access violation: index ' + i + ' is outside the list (' + o.length + ' items: 0 to ' + (o.length - 1) + ').'); return { o, n: i }; }
    if (e.k === 'un' && e.op === '*') { const o = this.ev(e.a, sc); if (!o) this.nul(e.a); return { o: { v: o }, n: 'v' }; }
    return { o: { v: this.ev(e, sc) }, n: 'v' };
  }
  ev(e, sc) {
    switch (e.k) {
      case 'num': case 'bool': case 'str': return e.v;
      case 'null': return null;
      case 'this': return this.self;
      case 'par': return this.ev(e.a, sc);
      case 'comma': this.ev(e.a, sc); return this.ev(e.b, sc);
      case 'cast': return this.conv(e.to, this.ev(e.a, sc));
      case 'list': return e.a.map(x => this.ev(x, sc));
      case 'ctor': { const a = e.a.map(x => this.ev(x, sc)); return e.n === 'Vec3' ? vec(...a) : this.stub(e.n); }
      case 'tern': return this.ev(e.c, sc) ? this.ev(e.a, sc) : this.ev(e.b, sc);
      case 'name': {
        if (e.en) return e.en; const n = e.q[e.q.length - 1];
        for (let i = sc.length - 1; i >= 0; i--) if (n in sc[i]) return sc[i][n];
        if (n in this.vars) return this.vars[n]; for (const en of Object.values(this.k.enums)) if (!en.scoped && en.vals.includes(n)) return en.vals.indexOf(n); return 0;
      }
      case 'un': {
        if (e.op === '&') return this.ev(e.a, sc);
        if (e.op === '++' || e.op === '--') { const r = this.ref(e.a, sc); return r.o[r.n] = Number(r.o[r.n]) + (e.op === '++' ? 1 : -1); }
        const v = this.ev(e.a, sc);
        if (e.op === '*') { if (!v) this.nul(e.a); return v; }
        return e.op === '!' ? !v : e.op === '-' ? (v && v.__c === 'Vec3' ? vec(-v.x, -v.y, -v.z) : -v) : e.op === '~' ? ~v : +v;
      }
      case 'post': { const r = this.ref(e.a, sc), o = Number(r.o[r.n]); r.o[r.n] = o + (e.op === '++' ? 1 : -1); return o; }
      case 'idx': { const r = this.ref(e, sc); return r.o[r.n]; }
      case 'mem': { if (e.en) return e.en; if (e.nc && !this.ev(e.a, sc)) return null; const r = this.ref(e, sc); return r.o[r.n]; }
      case 'bin': {
        if (e.op === '&&') return !!this.ev(e.a, sc) && !!this.ev(e.b, sc);
        if (e.op === '||') return !!this.ev(e.a, sc) || !!this.ev(e.b, sc);
        return this.op(e.op, this.ev(e.a, sc), this.ev(e.b, sc), e.ty);
      }
      case 'assign': {
        if (e.evt) { if (e.l.k === 'mem' && !this.ev(e.l.a, sc)) this.nul(e.l.a); this.log.push({ f: e.op + e.evt[0], a: [e.evt[1]] }); return null; }   // C#: event += method
        const v = this.ev(e.r, sc), r = this.ref(e.l, sc);
        return r.o[r.n] = this.conv(e.l.ty, e.op === '=' ? v : this.op(e.op[0], r.o[r.n], v, isInt(e.l.ty) && isInt(e.r.ty) ? e.l.ty : null));
      }
      case 'call': {
        let obj = this.self, name; const f = e.f;
        if (f.k === 'mem') { obj = f.stat ? { __c: f.stat } : this.ev(f.a, sc); name = f.m; if (!obj && f.nc) return null; if (!obj) this.nul(f.a); if (Array.isArray(obj)) { const a = e.a.map(x => this.ev(x, sc)); return name === 'size' ? obj.length : name === 'empty' ? !obj.length : name === 'clear' ? void (obj.length = 0) : void obj.push(a[0]); } }
        else name = f.q[f.q.length - 1];
        const a = e.a.map(x => this.ev(x, sc)), fn = f.ty && f.ty.fn;
        if (obj === this.self || !fn) { const own = fn && fn.body ? fn : this.ownBody(name); if (own) return this.invoke(own, a); }
        this.log.push({ f: name, a, o: obj });
        const h = this.host[name]; if (h !== undefined) return typeof h === 'function' ? h(...a, obj) : h;
        if (obj && obj.__c === 'Vec3') { const p = a[0] || vec(); if (name === 'GetLength') return Math.hypot(obj.x, obj.y, obj.z); if (name === 'GetDistance') return Math.hypot(obj.x - p.x, obj.y - p.y, obj.z - p.z); }
        return fn ? (fn.t.n === 'void' && !fn.t.p ? undefined : f.targ ? this.stub(f.targ.n) : this.zero(fn.t)) : undefined;
      }
    }
  }
  ownBody(n) { for (const d of this.p.unit.decls) { if (d.k === 'fn' && d.name === n && d.body) return d; if (d.k === 'class') for (const m of d.members) if (m.k === 'fn' && m.name === n && m.body) return m; } return null; }
  op(o, a, b, t) {
    if (a && a.__c === 'Vec3' || b && b.__c === 'Vec3') { if (typeof a === 'number') [a, b] = [b, a]; if (typeof b === 'number') { const m = o === '/' ? 1 / b : b; return vec(a.x * m, a.y * m, a.z * m); } if (o === '==') return a.x === b.x && a.y === b.y && a.z === b.z; if (o === '!=') return !(a.x === b.x && a.y === b.y && a.z === b.z); const s = o === '-' ? -1 : 1; return vec(a.x + s * b.x, a.y + s * b.y, a.z + s * b.z); }
    switch (o) {
      case '==': return (a === 0 && b === null) || (b === 0 && a === null) || (typeof a === 'boolean' || typeof b === 'boolean' ? Number(a) === Number(b) : a === b);
      case '!=': return !this.op('==', a, b);
      case '<': return a < b; case '>': return a > b; case '<=': return a <= b; case '>=': return a >= b;
      case '+': return typeof a === 'boolean' ? Number(a) + Number(b) : a + b; case '-': return a - b; case '*': return a * b;
      case '/': if (t && isInt(t)) { if (Number(b) === 0) throw new RunError('div', 'Integer division by zero.'); return Math.trunc(a / b); } return a / b;
      case '%': if (Number(b) === 0) throw new RunError('div', 'Integer division by zero.'); return a % b;
      case '&': return typeof a === 'boolean' && typeof b === 'boolean' ? a && b : a & b; case '|': return typeof a === 'boolean' && typeof b === 'boolean' ? a || b : a | b; case '^': return a ^ b; case '<<': return a << b; case '>>': return a >> b;
    }
  }
}

function freshKnown() {
  const k = { classes: Object.create(null), enums: Object.create(null), globals: Object.create(null), funcs: Object.create(null) };
  const f = ty('float'), v = Object.assign(ty('Vec3'), { c: true, r: true });
  k.classes.Vec3 = { name: 'Vec3', bases: [], m: { x: { t: f }, y: { t: f }, z: { t: f }, GetLength: { t: f, fn: { name: 'GetLength', params: [], t: f } }, GetDistance: { t: f, fn: { name: 'GetDistance', params: [{ t: v, name: 'other' }], t: f } } } };
  return k;
}
function compile(src, decls) {
  const known = freshKnown(); known.classes.T = { name: 'T', m: {}, bases: [] };   // T: a template's type in the declarations
  if (decls) { try { new Parser(decls, known).unit(); } catch (e) { throw new Error('declarations, line ' + e.line + ': ' + e.message); } }
  delete known.classes.T;
  const prog = { known, errors: [], unit: null };
  try { prog.unit = new Parser(src, known).unit(); }
  catch (e) { if (!(e instanceof CppError)) throw e; prog.errors.push({ line: e.line, code: e.code, msg: e.message, plain: e.plain }); return prog; }
  const ch = new Checker(known);
  const walk = (d, cls) => { if (d.k === 'fn') ch.fn(d); else if (d.k === 'class') d.members.forEach(m => walk(m, d.name)); else if (d.k === 'var') { ch.cls = cls || null; ch.sc = [{}]; if (d.init) { const t = ch.ex(d.init); ch.fits(d.t, t, d.init, d.line, 'initializing'); } } };
  prog.unit.decls.forEach(d => walk(d));
  prog.errors = ch.errors.map(e => ({ line: e.line, code: e.code, msg: e.message, plain: e.plain }));
  prog.run = () => new Runtime(prog);
  return prog;
}

// ---- colours for the code view: [text, kind][]
function paint(line, types) {
  const out = []; const re = /(\/\/.*$)|("(?:[^"\\]|\\.)*"?)|('(?:[^'\\]|\\.)*'?)|(^\s*#\s*\w+)|(\b\d+(?:\.\d*)?f?\b)|([A-Za-z_]\w*)|(\s+)|(.)/g; let m;
  while ((m = re.exec(line))) {
    const s = m[0]; let k = 'op';
    if (m[1]) k = 'com'; else if (m[2] || m[3]) k = 'str'; else if (m[4]) k = 'dir'; else if (m[5]) k = 'num'; else if (m[7]) k = 'ws';
    else if (m[6]) k = KEYWORDS.has(s) && s !== 'string' ? 'key' : (types && types.has(s)) || /^(C|I|S|E|T)[A-Z][a-z]\w*$/.test(s) || ['Vec3', 'std', 'vector', 'string'].includes(s) ? 'type' : /^\s*(<[\w:]+>)?\s*\(/.test(line.slice(re.lastIndex)) ? 'fn' : 'id';
    out.push([s, k]);
  }
  return out;
}

root.Cpp = { id: 'cpp', compile, paint, tokenize, vec, CppError, RunError, inside: { Runtime, lookup, dist, ty } };
})(typeof window !== 'undefined' ? window : globalThis);

// CinderCode Forge - Copyright (C) 2026 Gform
// SPDX-License-Identifier: GPL-3.0-or-later. Additional terms (keep the credit, mark changes): see NOTICE.md

using System;
using System.Collections.Generic;

namespace CppSnippetPad
{
    /// <summary>
    /// Reads Lua the way the Lua 5.1 compiler does (the version CRYENGINE runs) and reports the first thing it would refuse,
    /// like "luac -p". A real parser for the 5.1 grammar, not text patterns: what passes here compiles, what fails doesn't.
    /// It can't tell whether a function you call exists, only whether the file is valid Lua.
    /// </summary>
    internal static class LuaSyntax
    {
        public sealed class Error { public int Line; public int Start; public int Length; public string Message; }

        /// <summary>The first syntax error, or null when the file is valid Lua 5.1. Line counts from 1.</summary>
        public static Error Check(string code)
        {
            try { new Parser(code ?? "").Chunk(); return null; }
            catch (LuaError e) { return e.Info; }
        }

        private sealed class LuaError : Exception { public Error Info; }

        private enum T { Eof, Name, Number, String, Op, Keyword }

        private static readonly HashSet<string> Keywords = new(StringComparer.Ordinal)
        {
            "and", "break", "do", "else", "elseif", "end", "false", "for", "function", "if", "in", "local", "nil", "not", "or",
            "repeat", "return", "then", "true", "until", "while",
        };

        // left, right priority (lparser.c)
        private static readonly Dictionary<string, (int l, int r)> Binary = new(StringComparer.Ordinal)
        {
            ["+"] = (6, 6), ["-"] = (6, 6), ["*"] = (7, 7), ["/"] = (7, 7), ["%"] = (7, 7), ["^"] = (10, 9), [".."] = (5, 4),
            ["~="] = (3, 3), ["=="] = (3, 3), ["<"] = (3, 3), ["<="] = (3, 3), [">"] = (3, 3), [">="] = (3, 3), ["and"] = (2, 2), ["or"] = (1, 1),
        };
        private const int UnaryPriority = 8, MaxDepth = 190;   // C Lua stops at 200 nested levels

        private sealed class Parser
        {
            private readonly string s;
            private int p, line = 1;
            private T kind; private string text = ""; private int tokLine = 1, tokStart, lastLine = 1;   // lastLine: line of the token before
            private bool ahead; private T aKind; private string aText; private int aLine, aStart, aEnd;
            private int tokEnd, depth;
            private readonly Stack<(bool vararg, int loops)> funcs = new();
            private bool vararg = true; private int loops;

            public Parser(string code)
            {
                s = code;
                if (s.Length > 0 && s[0] == '\uFEFF') p = 1;
                if (p < s.Length && s[p] == '#') while (p < s.Length && s[p] != '\n') p++;   // "#!..." first line
                Next();
            }

            // ---- errors ----
            private LuaError Fail(string msg, int atLine = 0, int start = -1, int len = 1) =>
                new() { Info = new Error { Line = atLine > 0 ? atLine : tokLine, Start = Math.Min(start >= 0 ? start : tokStart, Math.Max(0, s.Length - 1)), Length = Math.Max(1, len), Message = msg } };
            private LuaError Near(string msg) => Fail(msg + " near " + (kind == T.Eof ? "the end of the file" : "'" + (text.Length > 40 ? text.Substring(0, 40) + "..." : text) + "'") + Hint(), 0, -1, tokEnd - tokStart);

            /// <summary>What was probably meant, for things that are valid in other languages or newer Lua.</summary>
            private string Hint()
            {
                if (kind == T.Op)
                    switch (text)
                    {
                        case "!": return ": Lua writes \"not\" and ~=";
                        case "&": case "|": case "~": return ": Lua 5.1 has no bit operators (and / or for conditions)";
                        case "/": return s.Length > tokStart + 1 && s[tokStart + 1] == '/' || tokStart > 0 && s[tokStart - 1] == '/' ? ": Lua comments are --, and 5.1 has no //" : "";
                        case "=": return tokStart > 0 && "+-*/".IndexOf(s[tokStart - 1]) >= 0 ? ": Lua has no += (write x = x + 1)" : "";
                        case "{": case "}": return ": Lua blocks are then / do ... end, not { }";
                        case "::": return ": goto labels are not in Lua 5.1";
                        case ":": return "";
                    }
                if (kind == T.Name)
                    switch (text) { case "goto": case "continue": return ": not in Lua 5.1"; }
                return "";
            }

            // ---- tokens ----
            private char At(int i) => i < s.Length ? s[i] : '\0';
            private static bool Digit(char c) => c >= '0' && c <= '9';
            private static bool Letter(char c) => c >= 'a' && c <= 'z' || c >= 'A' && c <= 'Z' || c == '_';
            private static bool Hex(char c) => Digit(c) || c >= 'a' && c <= 'f' || c >= 'A' && c <= 'F';

            private void Next()
            {
                lastLine = tokLine;
                if (ahead) { ahead = false; kind = aKind; text = aText; tokLine = aLine; tokStart = aStart; tokEnd = aEnd; return; }
                Read();
            }

            private (T kind, string text) Peek()
            {
                if (!ahead)
                {
                    var (k, t, l, st, en) = (kind, text, tokLine, tokStart, tokEnd);
                    Read();
                    (aKind, aText, aLine, aStart, aEnd) = (kind, text, tokLine, tokStart, tokEnd);
                    (kind, text, tokLine, tokStart, tokEnd) = (k, t, l, st, en);
                    ahead = true;
                }
                return (aKind, aText);
            }

            private void Read()
            {
                while (true)
                {
                    char c = At(p);
                    if (p >= s.Length) { Set(T.Eof, "", p); return; }
                    if (c == '\n') { line++; p++; continue; }
                    if (c is ' ' or '\t' or '\r' or '\f' or '\v') { p++; continue; }
                    if (c == '-' && At(p + 1) == '-')
                    {
                        p += 2;
                        if (At(p) == '[' && LongLevel(p) >= 0) { LongText("comment"); continue; }
                        while (p < s.Length && s[p] != '\n') p++;
                        continue;
                    }
                    int start = p;
                    if (c == '[')
                    {
                        int lvl = LongLevel(p);
                        if (lvl >= 0) { int l0 = line; LongText("text"); Set(T.String, s.Substring(start, p - start), start); tokLine = l0; return; }
                        if (At(p + 1) == '=') throw Fail("this long text starts with [= but has no second [", line, p, 2);
                        p++; Set(T.Op, "[", start); return;
                    }
                    if (c is '"' or '\'') { ReadString(c); return; }
                    if (Digit(c) || c == '.' && Digit(At(p + 1))) { ReadNumber(); return; }
                    if (Letter(c))
                    {
                        while (Letter(At(p)) || Digit(At(p))) p++;
                        string w = s.Substring(start, p - start);
                        Set(Keywords.Contains(w) ? T.Keyword : T.Name, w, start);
                        return;
                    }
                    string op = c switch
                    {
                        '=' when At(p + 1) == '=' => "==",
                        '<' when At(p + 1) == '=' => "<=",
                        '>' when At(p + 1) == '=' => ">=",
                        '~' when At(p + 1) == '=' => "~=",
                        ':' when At(p + 1) == ':' => "::",
                        '.' when At(p + 1) == '.' && At(p + 2) == '.' => "...",
                        '.' when At(p + 1) == '.' => "..",
                        _ => c.ToString(),
                    };
                    p += op.Length;
                    Set(T.Op, op, start);
                    return;
                }
            }

            private void Set(T k, string t, int start) { kind = k; text = t; tokLine = line; tokStart = start; tokEnd = p; }

            /// <summary>[[ = 0, [=[ = 1 ...; -1 when it isn't a long bracket.</summary>
            private int LongLevel(int i)
            {
                int n = 0;
                i++;
                while (At(i) == '=') { n++; i++; }
                return At(i) == '[' ? n : -1;
            }

            private void LongText(string what)
            {
                int start = p, l0 = line, lvl = LongLevel(p);
                p += lvl + 2;
                while (p < s.Length)
                {
                    if (s[p] == '\n') line++;
                    else if (s[p] == ']')
                    {
                        int i = p + 1, n = 0;
                        while (At(i) == '=') { n++; i++; }
                        if (n == lvl && At(i) == ']') { p = i + 1; return; }
                    }
                    else if (lvl == 0 && s[p] == '[' && At(p + 1) == '[') throw Fail("[[ inside [[ ]]: Lua 5.1 doesn't allow it (use [=[ ... ]=])", line, p, 2);
                    p++;
                }
                throw Fail("this long " + what + " is never closed (" + "]" + new string('=', lvl) + "])", l0, start, 2);
            }

            private void ReadString(char q)
            {
                int start = p++, l0 = line;
                while (true)
                {
                    char c = At(p);
                    if (p >= s.Length || c == '\n' || c == '\r') throw Fail("this text is never closed (" + q + ")", l0, start, p - start);
                    if (c == q) { p++; break; }
                    if (c == '\\')
                    {
                        p++;
                        if (p >= s.Length) continue;
                        if (At(p) == '\r' && At(p + 1) == '\n') p++;
                        if (At(p) == '\n') { line++; p++; continue; }
                        if (Digit(At(p)))
                        {
                            int v = 0, n = 0, st = p;
                            while (n < 3 && Digit(At(p))) { v = v * 10 + (At(p) - '0'); p++; n++; }
                            if (v > 255) throw Fail("\\" + v + " is too big: a character code goes up to \\255", line, st - 1, p - st + 1);
                            continue;
                        }
                    }
                    p++;
                }
                Set(T.String, s.Substring(start, p - start), start);
                tokLine = l0 == line ? line : line;   // luac counts a string at the line where it ends
            }

            private void ReadNumber()
            {
                int start = p;
                bool Exp(int i) => (At(i) is 'e' or 'E');
                while (Digit(At(p)) || At(p) == '.') p++;
                if (Exp(p)) { p++; if (At(p) is '+' or '-') p++; }
                while (Letter(At(p)) || Digit(At(p))) p++;
                string n = s.Substring(start, p - start);
                if (!ValidNumber(n)) throw Fail("'" + n + "' is not a number", line, start, n.Length);
                Set(T.Number, n, start);
            }

            private static bool ValidNumber(string n)
            {
                if (n.Length > 2 && n[0] == '0' && n[1] is 'x' or 'X')
                {
                    for (int i = 2; i < n.Length; i++) if (!Hex(n[i])) return false;
                    return n.Length > 2;
                }
                int k = 0, digits = 0;
                while (k < n.Length && Digit(n[k])) { k++; digits++; }
                if (k < n.Length && n[k] == '.') { k++; while (k < n.Length && Digit(n[k])) { k++; digits++; } }
                if (digits == 0) return false;
                if (k < n.Length && n[k] is 'e' or 'E')
                {
                    k++;
                    if (k < n.Length && n[k] is '+' or '-') k++;
                    int d = 0;
                    while (k < n.Length && Digit(n[k])) { k++; d++; }
                    if (d == 0) return false;
                }
                return k == n.Length;
            }

            // ---- grammar ----
            private bool Is(string t) => (kind == T.Op || kind == T.Keyword) && text == t;
            private bool Take(string t) { if (!Is(t)) return false; Next(); return true; }
            private void Need(string t) { if (!Take(t)) throw Near("'" + t + "' expected"); }
            private string NeedName() { if (kind != T.Name) throw Near(kind == T.Keyword ? "a name expected ('" + text + "' is a Lua word)" : "a name expected"); string n = text; Next(); return n; }

            private void Close(string what, string who, int where)
            {
                if (Is(what)) { Next(); return; }
                if (where == tokLine) throw Near("'" + what + "' expected");
                throw Near("'" + what + "' expected to close '" + who + "' on line " + where);
            }

            private void Down() { if (++depth > MaxDepth) throw Fail("the code is nested too deep for Lua"); }

            public void Chunk()
            {
                Block();
                if (kind != T.Eof) throw Near(Is("end") ? "one 'end' too many" : "the end of the file expected");
            }

            private bool BlockEnds => kind == T.Eof || kind == T.Keyword && text is "else" or "elseif" or "end" or "until" && kind == T.Keyword;

            private void Block()
            {
                Down();
                bool last = false;
                while (!last && !BlockEnds)
                {
                    last = Statement();
                    Take(";");
                }
                depth--;
            }

            private bool Statement()
            {
                int l = tokLine;
                if (kind == T.Keyword)
                    switch (text)
                    {
                        case "if":
                            Next(); Expr(); Need("then"); Block();
                            while (Is("elseif")) { Next(); Expr(); Need("then"); Block(); }
                            if (Take("else")) Block();
                            Close("end", "if", l);
                            return false;
                        case "while":
                            Next(); Expr(); Need("do"); Loop(); Close("end", "while", l);
                            return false;
                        case "do":
                            Next(); Block(); Close("end", "do", l);
                            return false;
                        case "for":
                            Next(); NeedName();
                            if (Take("=")) { Expr(); Need(","); Expr(); if (Take(",")) Expr(); }
                            else if (Is(",") || Is("in")) { while (Take(",")) NeedName(); Need("in"); ExprList(); }
                            else throw Near("'=' or 'in' expected");
                            Need("do"); Loop(); Close("end", "for", l);
                            return false;
                        case "repeat":
                            Next(); Loop(); Close("until", "repeat", l); Expr();
                            return false;
                        case "function":
                            Next(); NeedName();
                            while (Take(".")) NeedName();
                            if (Take(":")) NeedName();
                            Body(l);
                            return false;
                        case "local":
                            Next();
                            if (Take("function")) { NeedName(); Body(l); return false; }
                            do NeedName(); while (Take(","));
                            if (Is("<")) throw Near("<const> / <close> are not in Lua 5.1: '=' expected");
                            if (Take("=")) ExprList();
                            return false;
                        case "return":
                            Next();
                            if (!BlockEnds && !Is(";")) ExprList();
                            return true;
                        case "break":
                            Next();
                            if (loops == 0) throw Fail("break with no loop around it", l);
                            return true;
                    }
                // a call or an assignment
                if (kind == T.Name && text is "goto" or "continue" && kind == T.Name && Peek().kind is T.Name or T.Keyword or T.Eof)
                    throw Near("syntax error");
                var e = Suffixed();
                if (Is("=") || Is(","))
                {
                    if (e == Ex.Call || e == Ex.Other) throw Near("syntax error: this can't be given a value");
                    while (Take(",")) { var n = Suffixed(); if (n != Ex.Var) throw Near("syntax error: this can't be given a value"); }
                    Need("=");
                    ExprList();
                }
                else if (e != Ex.Call) throw Near("syntax error: a call or = expected");
                return false;
            }

            private void Loop() { loops++; Block(); loops--; }

            private void Body(int l)
            {
                funcs.Push((vararg, loops));
                (vararg, loops) = (false, 0);
                Need("(");
                if (!Is(")"))
                    do
                    {
                        if (Take("...")) { vararg = true; break; }
                        NeedName();
                    } while (Take(","));
                Need(")");
                Block();
                Close("end", "function", l);
                (vararg, loops) = funcs.Pop();
            }

            private void ExprList() { Expr(); while (Take(",")) Expr(); }

            private enum Ex { Var, Call, Other }

            /// <summary>name / (expr), then any .x [x] :f() () "text" {table}</summary>
            private Ex Suffixed()
            {
                Ex e;
                if (Is("(")) { int l = tokLine; Next(); Expr(); Close(")", "(", l); e = Ex.Other; }
                else if (kind == T.Name) { Next(); e = Ex.Var; }
                else throw Near("unexpected symbol");
                while (true)
                {
                    if (Take(".")) { NeedName(); e = Ex.Var; }
                    else if (Is("[")) { Next(); Expr(); Need("]"); e = Ex.Var; }
                    else if (Take(":")) { NeedName(); Args(); e = Ex.Call; }
                    else if (Is("(") || kind == T.String || Is("{")) { Args(); e = Ex.Call; }
                    else return e;
                }
            }

            private void Args()
            {
                if (kind == T.String) { Next(); return; }
                if (Is("{")) { Table(); return; }
                if (!Is("(")) throw Near("the call's arguments expected");
                int l = tokLine;
                if (l != lastLine) throw Near("ambiguous syntax (a call's ( must be on the same line; or put ; before it)");
                Next();
                if (Take(")")) return;
                ExprList();
                Close(")", "(", l);
            }

            private void Table()
            {
                int l = tokLine;
                Need("{");
                while (!Is("}"))
                {
                    if (Is("[")) { Next(); Expr(); Need("]"); Need("="); Expr(); }
                    else if (kind == T.Name && Peek() is (T.Op, "=")) { Next(); Next(); Expr(); }
                    else Expr();
                    if (!Take(",") && !Take(";")) break;
                }
                Close("}", "{", l);
            }

            private void Expr(int limit = 0)
            {
                Down();
                if (Is("not") || Is("-") || Is("#")) { Next(); Expr(UnaryPriority); }
                else if (kind is T.Number or T.String || Is("nil") || Is("true") || Is("false")) Next();
                else if (Is("..."))
                {
                    if (!vararg) throw Fail("... only works in a function that has ... in its ( )", 0, -1, 3);
                    Next();
                }
                else if (Is("{")) Table();
                else if (Is("function")) { int l = tokLine; Next(); Body(l); }
                else Suffixed();
                while (kind is T.Op or T.Keyword && Binary.TryGetValue(text, out var pr) && pr.l > limit) { Next(); Expr(pr.r); }
                depth--;
            }
        }
    }
}

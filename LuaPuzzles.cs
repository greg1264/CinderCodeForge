// CinderCode Forge - Copyright (C) 2026 Gform
// SPDX-License-Identifier: GPL-3.0-or-later. Additional terms (keep the credit, mark changes): see NOTICE.md

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace CppSnippetPad
{
    /// <summary>
    /// Lua for Code Puzzle: two ready-made puzzles (a class, and a CRYENGINE entity script) and a splitter for the user's own
    /// .lua files. The blocks of a file put back together are the file itself.
    /// </summary>
    public static class LuaPuzzles
    {
        private static ComponentSplitter.Piece P(string title, string tip, string code) =>
            new() { Title = title, Tip = tip, Code = code.Replace("\r\n", "\n").Replace("\n", "\r\n") };

        /// <summary>A class the usual Lua way: table, __index, constructor, methods, and code that uses it.</summary>
        public static List<ComponentSplitter.Piece> PlayerClass() => new()
        {
            P("Class table", "The table that holds the functions. __index = Player makes an object look in here for what it doesn't have itself. It has to exist first.",
                """
                -- Player.lua
                local Player = {}
                Player.__index = Player

                """),
            P("Constructor", "Player.new, with a dot: there is no object yet, so there is no self. It makes a table, ties it to the class with setmetatable, and gives it back.",
                """
                function Player.new(name)
                    local self = setmetatable({}, Player)
                    self.name = name
                    self.health = 100
                    return self
                end

                """),
            P("TakeDamage", "A method, with a colon, so self is the player it is called on. It takes health off and never goes below 0. The constructor above it made self.health.",
                """
                function Player:TakeDamage(amount)
                    self.health = math.max(0, self.health - amount)
                end

                """),
            P("IsAlive", "A method that answers yes or no. It only reads what TakeDamage, right before it, changes.",
                """
                function Player:IsAlive()
                    return self.health > 0
                end

                """),
            P("Try it: make one", "The class is finished. Make a player with the constructor, and hit him.",
                """
                local hero = Player.new("Cinder")
                hero:TakeDamage(30)
                """),
            P("Try it: ask him", "hero exists and has been hit. Print what is left. Two dots glue texts together.",
                """
                print(hero.name .. " has " .. hero.health .. " health")
                """),
            P("Return the class", "The last line of a Lua module gives the class to the file that loads it. Nothing may come after a return.",
                """

                return Player
                """),
        };

        /// <summary>A CRYENGINE entity script. The same script as Library/Lua/Cryengine/SampleEntityScript.md, without the editor helper.</summary>
        public static List<ComponentSplitter.Piece> LiftEntity() => new()
        {
            P("Entity table", "The global table has the name of the file and of the class in entities.xml. Properties are the values the level designer sees.",
                """
                -- Lift.lua
                Lift =
                {
                    Properties =
                    {
                        fHeight = 3,         -- metres it goes up
                        fSpeed = 1.5,        -- metres per second
                        fWait = 2,           -- seconds it waits at the top
                        bEnabled = 1,
                    },
                }

                """),
            P("Timer constant", "A name for the number of the timer. It is local, so only this file sees it, and it stands above every function that uses it.",
                """
                local TIMER_WAIT = 1

                """),
            P("OnInit", "The first event the engine calls. It leaves the work to OnReset, which comes right after it.",
                """
                function Lift:OnInit()
                    self:OnReset()
                end

                """),
            P("OnReset", "Back to the start: stop the timer, put the lift where it began, and remember that place. Activate(0) means no OnUpdate for now.",
                """
                function Lift:OnReset()
                    self:KillTimer(TIMER_WAIT)
                    if self.start then
                        self:SetWorldPos(self.start)     -- back to where it began
                    end
                    local pos = self:GetWorldPos()
                    self.start = { x = pos.x, y = pos.y, z = pos.z }
                    self.offset = 0
                    self.direction = 0
                    self:Activate(0)
                end

                """),
            P("GoUp", "Somebody calls the lift. It sets the direction and switches OnUpdate on with Activate(1). Without that line nothing moves.",
                """
                function Lift:GoUp()
                    if self.Properties.bEnabled == 0 or self.direction ~= 0 then
                        return
                    end
                    self.direction = 1
                    self:Activate(1)
                end

                """),
            P("OnUpdate", "Runs every frame while the lift is active, after GoUp started it. Moves it, and at the top it starts the timer.",
                """
                function Lift:OnUpdate(dt)
                    local height = self.Properties.fHeight
                    self.offset = self.offset + self.direction * self.Properties.fSpeed * dt
                    if self.offset >= height then
                        self.offset = height
                        self.direction = 0
                        self:Activate(0)
                        self:SetTimer(TIMER_WAIT, self.Properties.fWait * 1000)
                    elseif self.offset <= 0 then
                        self.offset = 0
                        self.direction = 0
                        self:Activate(0)
                    end
                    self:SetWorldPos({ x = self.start.x, y = self.start.y, z = self.start.z + self.offset })
                end

                """),
            P("OnTimer", "The timer that OnUpdate started at the top has run out: go down again. The last step of the trip, so the last function.",
                """
                function Lift:OnTimer(timerId)
                    if timerId == TIMER_WAIT then
                        self.direction = -1
                        self:Activate(1)
                    end
                end
                """),
        };

        /// <summary>
        /// Splits a .lua file into blocks at the outer level: every function and every table is one block, the loose lines
        /// between them are one block. A comment goes with what stands under it.
        /// </summary>
        public static List<ComponentSplitter.Piece> Split(string text, string fileName)
        {
            var lines = (text ?? "").Replace("\r\n", "\n").Replace('\r', '\n').TrimEnd('\n', ' ', '\t').Split('\n');
            var pieces = new List<ComponentSplitter.Piece>();
            var scan = new Scanner();
            var block = new List<string>();      // lines of the block being read
            int notes = 0;                       // how many lines at its end are comments or empty: they belong to the next block
            string kind = null;                  // null = loose lines

            void Close()
            {
                if (block.Count == 0) return;
                string code = string.Join("\r\n", block);
                if (code.Trim().Length > 0 || pieces.Count > 0) pieces.Add(Describe(kind, code, pieces.Count == 0, fileName));
                block.Clear(); notes = 0; kind = null;
            }

            for (int i = 0; i < lines.Length; i++)
            {
                string line = lines[i], t = line.Trim();
                bool outer = scan.Depth == 0 && !scan.InLong;
                bool note = outer && (t.Length == 0 || (t.StartsWith("--") && !t.StartsWith("--[")));
                string starts = outer && !note ? StartKind(t, i + 1 < lines.Length ? lines[i + 1].Trim() : "") : null;
                if (starts != null && block.Count > notes)
                {
                    // what came before ends here; its last comments go with this block
                    var keep = block.Skip(block.Count - notes).ToList();
                    int blank = keep.FindLastIndex(k => k.Trim().Length == 0);          // only the comment that touches it
                    int move = keep.Count - (blank + 1);
                    var with = block.Skip(block.Count - move).ToList();
                    block.RemoveRange(block.Count - move, move);
                    Close();
                    block.AddRange(with);
                }
                if (starts != null) kind = starts;
                block.Add(line);
                notes = note ? notes + 1 : 0;
                scan.Line(line);
                bool ended = scan.Depth == 0 && !scan.InLong && kind != null && !note && !(t.EndsWith("=") );
                if (ended)
                {
                    while (i + 1 < lines.Length && lines[i + 1].Trim().Length == 0) block.Add(lines[++i]);   // the empty lines under it
                    Close();
                }
            }
            if (block.Count > 0 && block.All(b => b.Trim().Length == 0 || b.Trim().StartsWith("--")) && pieces.Count > 0)
            {
                pieces[^1].Code += "\r\n" + string.Join("\r\n", block);
                block.Clear();
            }
            Close();

            // more blocks than fit in the window: put the smallest neighbours together
            while (pieces.Count > MaxBlocks)
            {
                int at = Enumerable.Range(0, pieces.Count - 1).OrderBy(i => pieces[i].Code.Length + pieces[i + 1].Code.Length).First();
                var one = pieces[at]; var two = pieces[at + 1];
                string names = one.Title + ", " + two.Title;
                pieces[at] = new() { Title = names.Length > 60 ? one.Title.Split(',')[0] + " to " + two.Title.Split(',')[^1].Trim() : names, Code = one.Code + "\r\n" + two.Code,
                    Tip = "More than one part of the file, kept together. Place it in the order of the file." };
                pieces.RemoveAt(at + 1);
            }
            return pieces;
        }

        private const int MaxBlocks = 12;

        private static readonly Regex FunctionRx = new(@"^(?:local\s+)?function\s+([\w.:]+)");
        private static readonly Regex TableRx = new(@"^(?:local\s+)?([\w.]+)\s*=\s*(\{.*)?$");

        /// <summary>"f:Name" for a function, "t:Name" for a table over more than one line, null for a loose line.</summary>
        private static string StartKind(string t, string next)
        {
            var f = FunctionRx.Match(t);
            if (f.Success) return "f:" + f.Groups[1].Value;
            var m = TableRx.Match(t);
            if (m.Success && ((m.Groups[2].Success && !t.Contains('}')) || (!m.Groups[2].Success && next.StartsWith("{")))) return "t:" + m.Groups[1].Value;
            return null;
        }

        private static ComponentSplitter.Piece Describe(string kind, string code, bool first, string fileName)
        {
            string name = kind?.Substring(2);
            if (kind == null)
            {
                bool ret = Regex.IsMatch(code.TrimEnd(), @"(^|\n)return\b[^\n]*$");
                return new() { Title = first ? "Top of the file" : ret ? "End of the file" : "Loose lines", Code = code,
                    Tip = first ? "What stands above the first function or table of " + fileName + ". Local names have to exist before they are used."
                        : ret ? "Ends with return. Nothing may come after it." : "Lines outside of any function. Lua runs them from top to bottom, so what they use has to stand above them." };
            }
            if (kind[0] == 't') return new() { Title = name + " table", Code = code, Tip = "Makes the table " + name + ". Everything that uses it has to come after it." };
            return new() { Title = name, Code = code, Tip = name.Contains(':') ? "A method, written with a colon, so it has self. Place it in the order of the file."
                : name.Contains('.') ? "A function inside the table " + name.Substring(0, name.LastIndexOf('.')) + ", without self. Place it in the order of the file."
                : "A function on its own. Place it in the order of the file." };
        }

        /// <summary>Counts how deep a line leaves us inside function / if / do / repeat / { }, and skips texts and comments.</summary>
        private sealed class Scanner
        {
            public int Depth;
            public bool InLong;
            private string _close;

            public void Line(string s)
            {
                int i = 0;
                while (i < s.Length)
                {
                    if (InLong)
                    {
                        int e = s.IndexOf(_close, i, StringComparison.Ordinal);
                        if (e < 0) return;
                        i = e + _close.Length; InLong = false; continue;
                    }
                    char c = s[i];
                    bool comment = c == '-' && i + 1 < s.Length && s[i + 1] == '-';
                    var lng = Regex.Match(s.Substring(comment ? i + 2 : i), @"^\[(=*)\[");
                    if (lng.Success) { _close = "]" + lng.Groups[1].Value + "]"; InLong = true; i += (comment ? 2 : 0) + lng.Length; continue; }
                    if (comment) return;
                    if (c == '"' || c == '\'')
                    {
                        i++;
                        while (i < s.Length && s[i] != c) i += s[i] == '\\' ? 2 : 1;
                        i++; continue;
                    }
                    if (char.IsLetter(c) || c == '_')
                    {
                        int a = i;
                        while (i < s.Length && (char.IsLetterOrDigit(s[i]) || s[i] == '_')) i++;
                        switch (s.Substring(a, i - a))
                        {
                            case "function": case "if": case "do": case "repeat": Depth++; break;   // while and for end in "do"
                            case "end": case "until": Depth--; break;
                        }
                        continue;
                    }
                    if (c == '{' || c == '(') Depth++;
                    else if (c == '}' || c == ')') Depth--;
                    i++;
                }
            }
        }
    }
}

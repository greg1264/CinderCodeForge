// CinderCode Forge - Copyright (C) 2026 Gform
// SPDX-License-Identifier: GPL-3.0-or-later. Additional terms (keep the credit, mark changes): see NOTICE.md

using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;

namespace CppSnippetPad
{
    /// <summary>
    /// The agent's diagrams (2.17/2.18). Pure: tested on its own.
    ///  - a ```mermaid block = the chart; the Diagram window draws it (mermaid.js in WebView2, offline);
    ///  - ADVANCED: after the chart, one code block per step whose first line is "// step A: Class::Function (File.cpp:71)";
    ///    the window shows the chart with those nodes marked, and the step's code beside it when a node is clicked.
    /// </summary>
    internal static class Diagrams
    {
        private static readonly Regex MermaidRx = new(@"^[ \t]*```[ \t]*mermaid[^\n]*\n([\s\S]*?)^[ \t]*```[ \t]*$", RegexOptions.Multiline | RegexOptions.IgnoreCase);
        private static readonly Regex AnyBlockRx = new(@"^[ \t]*```[ \t]*([A-Za-z+#]*)[^\n]*\n([\s\S]*?)^[ \t]*```[ \t]*$", RegexOptions.Multiline);
        private static readonly Regex StepLineRx = new(@"^[ \t]*(?://|#)[ \t]*step[ \t]+([A-Za-z0-9_]+)[ \t]*[:\-][ \t]*(.*)$", RegexOptions.IgnoreCase);

        public sealed class Snippet
        {
            public string Id;       // the node id in the chart (A, B, check...)
            public string Title;    // "CStateListenerComponent::ProcessEvent (StateListener.cpp:71)"
            public string Code;     // the lines (without the step line)
            public string Lang;
        }

        /// <summary>Every ```mermaid block's text, in order.</summary>
        public static List<string> Extract(string answer) =>
            MermaidRx.Matches((answer ?? "").Replace("\r\n", "\n")).Select(m => m.Groups[1].Value.TrimEnd()).Where(t => t.Trim().Length > 0).ToList();

        /// <summary>The step code blocks of an advanced diagram ("// step A: ..." first line), in order, one per id (the last wins).</summary>
        public static List<Snippet> Snippets(string answer)
        {
            var list = new List<Snippet>();
            foreach (Match m in AnyBlockRx.Matches((answer ?? "").Replace("\r\n", "\n")))
            {
                if (m.Groups[1].Value.Equals("mermaid", StringComparison.OrdinalIgnoreCase)) continue;
                string code = m.Groups[2].Value;
                var lines = code.Split('\n');
                int first = Array.FindIndex(lines, l => l.Trim().Length > 0);
                if (first < 0) continue;
                var sm = StepLineRx.Match(lines[first]);
                if (!sm.Success) continue;
                var s = new Snippet
                {
                    Id = sm.Groups[1].Value,
                    Title = sm.Groups[2].Value.Trim(),
                    Code = string.Join("\n", lines.Skip(first + 1)).Trim('\n').TrimEnd(),
                    Lang = m.Groups[1].Value,
                };
                list.RemoveAll(x => x.Id == s.Id);
                list.Add(s);
            }
            return list;
        }

        /// <summary>A step snippet of a diagram, not a file or code to check.</summary>
        public static bool IsStepSnippet(string code)
        {
            string first = (code ?? "").Replace("\r\n", "\n").Split('\n').FirstOrDefault(l => l.Trim().Length > 0) ?? "";
            return StepLineRx.IsMatch(first);
        }

        private static readonly HashSet<string> MermaidWords = new(StringComparer.OrdinalIgnoreCase)
        { "flowchart","graph","TD","TB","BT","LR","RL","subgraph","end","style","classDef","class","click","direction","linkStyle",
          "stateDiagram","stateDiagram-v2","state","note","as","left","right","of","over","sequenceDiagram","participant","actor","default" };

        /// <summary>
        /// The node ids a mermaid chart defines (A in A[...], A{...}, A --> B, state names). Labels, quoted text and edge
        /// texts are left out. Rough on purpose: only used to warn about step blocks that point at no node.
        /// </summary>
        public static HashSet<string> NodeIds(string mermaid)
        {
            var ids = new HashSet<string>(StringComparer.Ordinal);
            foreach (var raw in (mermaid ?? "").Replace("\r\n", "\n").Split('\n'))
            {
                string l = raw.Trim();
                if (l.Length == 0 || l.StartsWith("%%")) continue;
                l = Regex.Replace(l, "\"[^\"]*\"", "\"\"");                                   // quoted text
                l = Regex.Replace(l, @"\|[^|]*\|", " ");                                         // |edge text|
                l = Regex.Replace(l, @"(--|==|-\.)\s+[^\n]*?\s+(-->|---|==>|\.->)", " --> ");   // -- edge text -->
                l = Regex.Replace(l, @"(?<=[A-Za-z0-9_])(\[\[|\[\(|\(\(|\(\[|\{\{|\[/|\[\\|[\[\{\(>])[^\]\}\)\n]*[\]\}\)]+", " ");  // shapes + labels
                l = Regex.Replace(l, @":\s.*$", "");                                              // state "A : text"
                l = Regex.Replace(l, @"^state\s+\""\""\s+as\s+", "");
                if (Regex.IsMatch(l, @"^(style|classDef|class|click|linkStyle|note|subgraph|direction)\b", RegexOptions.IgnoreCase)) continue;
                foreach (Match m in Regex.Matches(l, @"(?<![\w-])([A-Za-z_][A-Za-z0-9_]*)(?![\w(])"))
                    if (!MermaidWords.Contains(m.Groups[1].Value)) ids.Add(m.Groups[1].Value);
            }
            return ids;
        }

        /// <summary>
        /// For the agent's final answer: what to fix in an advanced diagram, or null when it's fine.
        /// Step blocks whose id is no node of any chart; an advanced chart with no step blocks.
        /// </summary>
        public static string Problems(string answer, bool advanced)
        {
            var charts = Extract(answer);
            if (charts.Count == 0) return null;
            var snips = Snippets(answer);
            if (advanced && snips.Count == 0)
                return "This is an ADVANCED diagram but there are no step code blocks. After the chart add one ```cpp block per step node: first line " +
                       "// step <id>: <Class::Function> (<File>:<line>), then the real lines you read.";
            if (snips.Count == 0) return null;
            var ids = new HashSet<string>(charts.SelectMany(NodeIds));
            var labels = Labels(charts);
            var lines = new List<string>();
            var placed = Place(charts, snips);
            // the window puts a block with a wrong letter on its real box by itself: only a block with NO box is worth a whole new answer
            if (placed.All(p => p.Target != null)) return null;
            foreach (var p in placed)
            {
                if (p.Target == null)
                    lines.Add("- step block " + p.Snip.Id + " (" + p.Snip.Title + "): there is no box " + p.Snip.Id + " in the chart.");
                else if (p.Target != p.Snip.Id)
                    lines.Add("- step block " + p.Snip.Id + " (" + p.Snip.Title + ") is on box " + p.Snip.Id +
                              (labels.TryGetValue(p.Snip.Id, out var own) ? " \"" + own + "\"" : "") + ", but its code fits box " + p.Target + " \"" + labels[p.Target] + "\".");
            }
            if (lines.Count == 0) return null;
            return "The diagram's step code blocks don't line up with the chart:\n" + string.Join("\n", lines) + "\nThe id in \"// step <id>:\" must be the id of " +
                   "the BOX that code belongs to (boxes: " + string.Join(", ", ids.OrderBy(x => x).Select(x => labels.TryGetValue(x, out var l) ? x + " \"" + l + "\"" : x)) +
                   "). Don't number the blocks A, B, C on their own. Send the whole answer again: the chart and every step block, with matching ids.";
        }

        /// <summary>
        /// Boxes whose label STARTS with a function name ("DamageAnimal: Health 0 -> Die") but that have no step block: the
        /// message that asks for just those blocks, or null. ("skip this frame" names no function: fine without code.)
        /// </summary>
        public static string MissingCode(string answer)
        {
            var charts = Extract(answer);
            var snips = Snippets(answer);
            if (charts.Count == 0 || snips.Count == 0) return null;
            var have = new HashSet<string>(Place(charts, snips).Where(p => p.Target != null).Select(p => p.Target));
            // the longest label: a box may be named twice (SS["SetState"], later SS["SetState: swap state"])
            var missing = Labels(charts).Where(kv => !have.Contains(kv.Key) &&
                              Regex.IsMatch(kv.Value, @"^(?:[A-Za-z_]\w*::)+\w+|^[A-Z]\w*[a-z]\w*[A-Z]\w*(?=\s*(?:[:(?]|<br|$))"))
                          .Select(kv => "- box " + kv.Key + " \"" + kv.Value + "\"").Take(8).ToList();
            if (missing.Count == 0) return null;
            return "Your answer is kept. These boxes name a function but have no code yet:\n" + string.Join("\n", missing) +
                   "\nWrite ONLY their step blocks now, one ```cpp block each: first line // step <id>: <Class::Function> (<File>:<line>), then the real " +
                   "lines (use read_file first if you haven't read them; at most ~15 lines each). No chart, no other text: the app adds them to your answer.";
        }

        /// <summary>The label text of each box: id -> label (first one wins), from every chart. Subgraph titles are not boxes.</summary>
        public static Dictionary<string, string> Labels(IEnumerable<string> charts)
        {
            var d = new Dictionary<string, string>(StringComparer.Ordinal);
            foreach (var c in charts)
                foreach (Match m in Regex.Matches(Regex.Replace(c ?? "", @"^[ \t]*subgraph\b[^\n]*$", "", RegexOptions.Multiline), @"(?<![\w-])([A-Za-z_][A-Za-z0-9_]*)\s*(?:\[\[|\[\(|\(\(|\(\[|\{\{|\[/|\[|\{|\(|>)\s*(?:""([^""]*)""|([^\]\}\)\n]*))"))
                {
                    string id = m.Groups[1].Value, label = (m.Groups[2].Success ? m.Groups[2].Value : m.Groups[3].Value).Trim();
                    if (MermaidWords.Contains(id) || label.Length == 0 || d.ContainsKey(id)) continue;
                    d[id] = label;
                }
            return d;
        }

        private static readonly HashSet<string> LabelStop = new(StringComparer.OrdinalIgnoreCase)
        { "each","next","more","from","with","last","this","that","than","then","into","when","else","true","false","frame","step","call","calls",
          "done","stop","skip","start","none","only","keep","their","there","have","does","make","made","after","before","every" };

        private static List<string> LabelWords(string label) =>
            Regex.Matches(label ?? "", @"[A-Za-z_][A-Za-z0-9_]*").Select(m => m.Value.ToLowerInvariant())
                 .Where(w => w.Length >= 4 && !LabelStop.Contains(w)).Distinct().ToList();

        /// <summary>The identifiers of a step block's code (comments left out), lower case, plus their parts (m_machineFilter -> machine, filter).</summary>
        public static HashSet<string> CodeWords(string code)
        {
            string c = Regex.Replace(code ?? "", @"//[^\n]*|/\*[\s\S]*?\*/", " ");
            var set = new HashSet<string>();
            foreach (Match m in Regex.Matches(c, @"[A-Za-z_][A-Za-z0-9_]*"))
            {
                set.Add(m.Value.ToLowerInvariant());
                foreach (Match part in Regex.Matches(m.Value, @"[A-Z]?[a-z0-9]+|[A-Z]+(?![a-z])"))
                    if (part.Value.Length >= 3) set.Add(part.Value.ToLowerInvariant());
            }
            return set;
        }

        /// <summary>
        /// How well a box label fits a step block: each label word found in the code counts 1 / (number of labels with that word),
        /// so a word only this box has (m_known, ProcessSignal) counts most and one every box has (machine) almost nothing.
        /// The block's title (class, file, function) is not used: every block of one function shares it.
        /// </summary>
        public static double Score(string label, Snippet s, Dictionary<string, int> wordCount = null)
        {
            var code = CodeWords(s.Code);
            // a label word written like code (m_known, ProcessSignal, IObject) names something real: counts double
            var codeLike = new HashSet<string>(Regex.Matches(label ?? "", @"[A-Za-z_][A-Za-z0-9_]*").Select(m => m.Value)
                .Where(w => w.Contains('_') || Regex.IsMatch(w, "[a-z][A-Z]|^[A-Z]{2}[a-z]")).Select(w => w.ToLowerInvariant()));
            return LabelWords(label).Where(code.Contains)
                .Sum(w => (codeLike.Contains(w) ? 2.0 : 1.0) / Math.Max(1, wordCount != null && wordCount.TryGetValue(w, out var n) ? n : 1));
        }

        /// <summary>
        /// The box says it is this block's function: its label has the whole "Class::Function" of the title, or the function name
        /// when no other block is about that function (several blocks of one Check() can't all belong on the box "Check").
        /// </summary>
        private static bool Names(string label, Snippet s, IReadOnlyList<Snippet> all)
        {
            string full = Regex.Replace(s.Title ?? "", @"\(.*$", "").Trim(), fn = FunctionWord(s.Title);
            if (fn.Length == 0) return false;
            bool Has(string name) => Regex.IsMatch(label ?? "", @"(?<![\w:])" + Regex.Escape(name) + @"(?![\w:])");
            if (full.Contains("::") && Has(full)) return true;
            return Regex.IsMatch(label ?? "", @"(?<!\w)" + Regex.Escape(fn) + @"(?!\w)") && all.Count(x => FunctionWord(x.Title) == fn) == 1 || InWords(label, s, all);
        }

        /// <summary>The label says the function in plain words: MakeNoise -> "Gunshot or Make Animal Noise" (every part, in order; two parts or more).</summary>
        private static bool InWords(string label, Snippet s, IReadOnlyList<Snippet> all)
        {
            string fn = FunctionWord(s.Title);
            var parts = Regex.Matches(fn, @"[A-Z]?[a-z0-9]+|[A-Z]+(?![a-z])").Select(m => m.Value).ToList();
            return parts.Count >= 2 && all.Count(x => FunctionWord(x.Title) == fn) == 1 &&
                   Regex.IsMatch(label ?? "", @"\b" + string.Join(@"\b.*\b", parts.Select(Regex.Escape)) + @"\b", RegexOptions.IgnoreCase | RegexOptions.Singleline);
        }

        public sealed class Placed { public Snippet Snip; public string Target; }

        /// <summary>
        /// Which box each step block belongs on: its own id unless that box's label neither names the block's function nor shares a word with the code and one other
        /// box fits best (score 0.75+, 0.5+ when its own id is no box, no tie); null when no box fits at all.
        /// 2.25: only charts that already hold a step block take part (an overview chart beside it has no code); a box that starts
        /// with another block's function ("CanPerceive: ...") is never this block's; a block nothing fits goes to the one free box
        /// that starts with its function ("Think: collect candidates"); a label with the function in plain words counts 1 more.
        /// </summary>
        public static List<Placed> Place(IReadOnlyList<string> charts, IReadOnlyList<Snippet> snips)
        {
            var all = Labels(charts);
            var ids = new HashSet<string>(charts.SelectMany(NodeIds));
            var withCode = charts.Where(c => { var own = NodeIds(c); return snips.Any(s => own.Contains(s.Id)); }).ToList();
            var labels = withCode.Count > 0 ? Labels(withCode) : all;
            var fns = new HashSet<string>(snips.Select(s => FunctionWord(s.Title)).Where(f => f.Length > 0));
            bool Foreign(string label, Snippet s) { string f = LeadFunction(label); return f.Length > 0 && f != FunctionWord(s.Title) && fns.Contains(f); }
            var wordCount = new Dictionary<string, int>();
            foreach (var w in labels.Values.SelectMany(LabelWords)) wordCount[w] = wordCount.TryGetValue(w, out var n) ? n + 1 : 1;
            var list = new List<Placed>();
            var unsure = new List<Placed>();
            foreach (var sn in snips)
            {
                double own = labels.TryGetValue(sn.Id, out var l) && !Foreign(l, sn) ? Score(l, sn, wordCount) : 0;
                var ranked = labels.Where(kv => kv.Key != sn.Id && !Foreign(kv.Value, sn)).Select(kv => (id: kv.Key, score: Score(kv.Value, sn, wordCount) + (InWords(kv.Value, sn, snips) ? 1 : 0)))
                                   .OrderByDescending(x => x.score).ThenBy(x => x.id).ToList();
                string target = ids.Contains(sn.Id) ? sn.Id : null;
                bool moved = false, fits = own > 0 || Names(l, sn, snips);
                if (!fits && ranked.Count > 0)
                {
                    var best = ranked[0];
                    double second = ranked.Count > 1 ? ranked[1].score : 0;
                    if (best.score >= (target == null ? 0.5 : 0.75) && best.score > second) { target = best.id; moved = true; }
                }
                var p = new Placed { Snip = sn, Target = target };
                list.Add(p);
                if (!fits && !moved) unsure.Add(p);
            }
            foreach (var p in unsure)
            {
                string fn = FunctionWord(p.Snip.Title);
                if (fn.Length == 0 || labels.TryGetValue(p.Snip.Id, out var l) && LeadFunction(l) == fn) continue;
                var free = labels.Where(kv => LeadFunction(kv.Value) == fn && !list.Any(x => x.Target == kv.Key)).Select(kv => kv.Key).ToList();
                if (free.Count == 1) p.Target = free[0];
            }
            return list;
        }

        /// <summary>The function a box label starts with: "Think: collect candidates" -> "Think", "CDoor::Open(): ..." -> "Open"; else "".</summary>
        private static string LeadFunction(string label)
        {
            var m = Regex.Match(label ?? "", @"^\s*(?:[A-Za-z_]\w*::)*([A-Za-z_]\w*)\s*(?:\([^)]*\))?\s*:(?!:)");
            return m.Success ? m.Groups[1].Value : "";
        }

        /// <summary>The question asks for a picture of a flow: the agent should answer with Mermaid.</summary>
        public static bool Wanted(string question) =>
            Regex.IsMatch(question ?? "", @"\b(flow ?charts?|flow ?diagrams?|diagrams?|state ?diagrams?|sequence ?diagrams?|draw (it|this|the|a)|chart (it|this|of)|visuali[sz]e|graph of)\b", RegexOptions.IgnoreCase);

        /// <summary>"basic" / "advanced" when the request says which, else null (the agent asks).</summary>
        public static string LevelOf(string text)
        {
            string t = text ?? "";
            if (Regex.IsMatch(t, @"\b(advanced|detailed|in depth|in-depth|with (the )?code|code snippets?|snippets|show (the )?code)\b", RegexOptions.IgnoreCase)) return "advanced";
            if (Regex.IsMatch(t, @"\b(basic|simple|overview|high[- ]level|quick|no code|without code)\b", RegexOptions.IgnoreCase)) return "basic";
            return null;
        }

        /// <summary>The rule the agent gets (system prompt).</summary>
        public const string AgentRule =
            "- DIAGRAMS: when the user asks for a flow chart, diagram, state diagram, sequence diagram or wants the flow drawn, put it in a ```mermaid " +
            "block (Mermaid syntax: flowchart TD / stateDiagram-v2 / sequenceDiagram), never ASCII art. The app draws it as a picture. Keep labels " +
            "short; put text with ( ) [ ] { } : or quotes inside double quotes, e.g. A[\"ProcessEvent(event)\"].\n" +
            "  BASIC diagram: just the chart. ADVANCED diagram: give every step node a short id (A, B, C...) and after the mermaid block add one " +
            "```cpp block per step whose FIRST line is // step <id>: <Class::Function> (<File.cpp>:<line>), then the few REAL lines for that step, " +
            "copied from the files you read (never invented, at most ~15 lines each). <id> is the id of the BOX that code belongs to (the box for the " +
            "m_known rebuild gets the rebuild lines), not a new A, B, C count. The app shows the code next to the chart.\n";

        /// <summary>What the agent is told once the level is known.</summary>
        public static string LevelNote(string level) => level == "advanced"
            ? "DIAGRAM LEVEL: ADVANCED - the chart plus, after it, one ```cpp block per step node: first line // step <id>: <Class::Function> (<File>:<line>), " +
              "then the real lines from the files you read (read them with read_file first). <id> = the id of the box that code belongs to."
            : "DIAGRAM LEVEL: BASIC - just the ```mermaid chart (boxes, decisions, arrows), no code blocks.";

        /// <summary>"CStateListenerComponent::Check (StateListener.cpp:134)" -> "Check" (to find its box by label when the id doesn't match).</summary>
        public static string FunctionWord(string title)
        {
            string t = Regex.Replace(title ?? "", @"\(.*$", "").Trim();
            var m = Regex.Match(t, @"([A-Za-z_][A-Za-z0-9_]*)\s*$");
            return m.Success && m.Groups[1].Value.Length >= 3 && m.Groups[1].Value != "operator" ? m.Groups[1].Value : "";
        }

        /// <summary>Script for the open page: the finished charts (SVG or error text) as a JSON list, without the clicked-box mark.</summary>
        public const string DrawnJs = "[...document.querySelectorAll('.d')].map(d=>{const x=(d.querySelector('svg')||d.querySelector('.err'));if(!x)return '';const c=x.cloneNode(true);c.querySelectorAll('.sel').forEach(n=>n.classList.remove('sel'));return c.outerHTML;}).filter(t=>t)";

        private const string PageCss = """
            html,body{height:100%}
            body{margin:0;overflow:hidden;font-family:Segoe UI,sans-serif;background:var(--bg);color:var(--fg)}
            #wrap{display:flex;height:100vh}
            #left{flex:1;min-width:0;display:flex;flex-direction:column}
            #bar{display:flex;align-items:center;gap:6px;padding:8px 12px;font-size:12px;color:#888}
            #bar button{font:13px Segoe UI,sans-serif;min-width:30px;height:26px;padding:0 9px;border:1px solid var(--line);border-radius:4px;background:var(--head);color:var(--fg);cursor:pointer}
            #bar button:hover{border-color:#3d7bd9}
            #pct{min-width:44px;text-align:center;color:var(--fg)}
            #charts{flex:1;min-height:0;overflow:auto;padding:0 12px 12px;cursor:grab}
            #charts.drag{cursor:grabbing;user-select:none}
            .d{margin:0 auto 28px auto}.d pre{margin:0}
            .d svg{display:block;width:100% !important;max-width:none !important;height:auto !important}
            .err{color:#e07050;white-space:pre-wrap;font-family:Consolas,monospace;font-size:12px}
            #code{width:46%;box-sizing:border-box;padding:12px 12px 0 4px;overflow:auto}
            .snip{border:1px solid var(--line);border-radius:6px;margin:0 0 12px 0;overflow:hidden}
            .snip h4{margin:0;padding:6px 10px;font-size:13px;font-weight:600;background:var(--head);cursor:pointer}
            .snip .id{display:inline-block;min-width:18px;padding:0 5px;margin-right:6px;border-radius:4px;background:#3d7bd9;color:#fff;text-align:center}
            .snip pre{margin:0;padding:8px 10px;font-family:Consolas,monospace;font-size:12.5px;line-height:1.35;white-space:pre-wrap;overflow-wrap:anywhere}
            .snip pre{tab-size:4}.snip pre span{display:block;padding-left:2em;text-indent:-2em}
            .snip.lost h4{cursor:default}.snip.lost h4::after{content:'  (no box in the chart)';font-weight:400;color:#e0a050}
            #lost{color:#e0a050;font-size:12px;margin:0 0 10px 0}.moved{font-weight:400;color:#8a8f98}
            .snip.on{border-color:#3d7bd9;box-shadow:0 0 0 2px #3d7bd955}
            .has-code,.near-code{cursor:pointer}
            .has-code rect,.has-code polygon,.has-code circle,.has-code path.basic{stroke:#3d7bd9 !important;stroke-width:2px !important}
            .near-code rect,.near-code polygon,.near-code circle,.near-code path.basic{stroke:#3d7bd9 !important;stroke-width:1.5px !important;stroke-dasharray:5 4 !important}
            .sel rect,.sel polygon,.sel circle,.sel path.basic{stroke:#f0b040 !important;stroke-width:3px !important}
            .hint{font-size:12px;color:#888;margin:0 0 10px 0}
            """;

        // ids / targets / fns (one entry per code card) are written in front of this.
        private const string PageJs = """
            const $ = id => document.getElementById(id), pane = $('charts');

            // ---- zoom: each chart's wrapper gets a width, so the SVG stays sharp and the pane keeps its scroll bars ----
            let zoom = 1, fit = 'width';
            const wraps = () => [...document.querySelectorAll('.d')].filter(d => d.querySelector('svg'));
            const size = d => d.querySelector('svg').viewBox.baseVal;
            function apply(z) {
              zoom = Math.min(5, Math.max(0.1, z));
              for (const d of wraps()) d.style.width = size(d).width * zoom + 'px';
              $('pct').textContent = Math.round(zoom * 100) + '%';
            }
            function zoomAt(z, x, y) {   // keeps the chart point under x, y (window coordinates) where it is
              fit = '';
              const p = pane.getBoundingClientRect(), all = wraps();
              if (!all.length) return;
              if (x === undefined) { x = p.left + p.width / 2; y = p.top + p.height / 2; }
              const far = d => { const r = d.getBoundingClientRect(); return Math.max(r.top - y, y - r.bottom, 0); };
              const d = all.reduce((a, b) => far(b) < far(a) ? b : a), a = d.getBoundingClientRect();
              const fx = (x - a.left) / a.width, fy = (y - a.top) / a.height;
              apply(z);
              const b = d.getBoundingClientRect();
              pane.scrollLeft += b.left + fx * b.width - x;
              pane.scrollTop += b.top + fy * b.height - y;
            }
            function fitTo(how) {
              fit = how;
              const all = wraps();
              if (!all.length) return;
              const w = pane.clientWidth - 26, h = pane.clientHeight - 14;
              let z = w / Math.max(...all.map(d => size(d).width));
              if (how === 'all') z = Math.min(z, (h - 28 * all.length) / all.reduce((n, d) => n + size(d).height, 0));
              apply(Math.min(1, z));
              pane.scrollTop = pane.scrollLeft = 0;
            }
            $('in').onclick = () => zoomAt(zoom * 1.25);
            $('out').onclick = () => zoomAt(zoom / 1.25);
            $('one').onclick = () => zoomAt(1);
            $('fitw').onclick = () => fitTo('width');
            $('fita').onclick = () => fitTo('all');
            window.addEventListener('wheel', e => {
              if (!e.ctrlKey) return;
              e.preventDefault();
              if (pane.contains(e.target)) zoomAt(zoom * Math.exp(-Math.max(-120, Math.min(120, e.deltaY)) * 0.0015), e.clientX, e.clientY);
            }, { passive: false });
            window.addEventListener('keydown', e => {
              if (e.key === '+' || e.key === '=') zoomAt(zoom * 1.25);
              else if (e.key === '-') zoomAt(zoom / 1.25);
              else if (e.key === '0') fitTo('width');
              else return;
              e.preventDefault();
            });
            window.addEventListener('resize', () => { if (fit) fitTo(fit); });

            // ---- drag the chart to move it (a drag is not a click on a box) ----
            let from = null, dragged = false;
            pane.addEventListener('pointerdown', e => {
              dragged = false;
              const r = pane.getBoundingClientRect();
              if (e.button !== 0 || e.pointerType === 'touch' || e.clientX > r.left + pane.clientWidth || e.clientY > r.top + pane.clientHeight) return;
              from = { x: e.clientX, y: e.clientY, l: pane.scrollLeft, t: pane.scrollTop };
            });
            window.addEventListener('pointermove', e => {
              if (!from) return;
              if (!(e.buttons & 1)) { from = null; pane.classList.remove('drag'); return; }
              const dx = e.clientX - from.x, dy = e.clientY - from.y;
              if (!dragged && Math.hypot(dx, dy) < 5) return;
              dragged = true;
              pane.classList.add('drag');
              pane.scrollLeft = from.l - dx;
              pane.scrollTop = from.t - dy;
            });
            window.addEventListener('pointerup', () => { from = null; pane.classList.remove('drag'); });
            pane.addEventListener('click', e => { if (dragged) { e.stopPropagation(); dragged = false; } }, true);

            // ---- boxes <-> code cards ----
            const clean = id => id.replace(/[^A-Za-z0-9_]/g, '');
            function nodeFor(id) {
              const rx = new RegExp('(^|-)(flowchart|state)-' + clean(id) + '-\\d+$');
              for (const n of document.querySelectorAll('g.node,g[data-id]')) if (n.getAttribute('data-id') === id || rx.test(n.id)) return n;
              return null;
            }
            function byLabel(fn, used) {
              if (!fn) return null;
              const rx = new RegExp('(^|[^A-Za-z0-9_])' + fn + '([^A-Za-z0-9_]|$)');
              for (const n of document.querySelectorAll('g.node')) if (!used.has(n) && rx.test(n.textContent || '')) return n;
              return null;
            }
            function select(node, list) {
              document.querySelectorAll('.snip.on').forEach(x => x.classList.remove('on'));
              document.querySelectorAll('.sel').forEach(x => x.classList.remove('sel'));
              node.classList.add('sel');
              const found = list.map(id => $('s-' + id)).filter(x => x);
              found.forEach(x => x.classList.add('on'));
              return found[0];
            }
            function goTo(node) {   // brings a box to the middle of the chart pane
              const n = node.getBoundingClientRect(), p = pane.getBoundingClientRect();
              pane.scrollBy({ left: n.left + n.width / 2 - p.left - p.width / 2, top: n.top + n.height / 2 - p.top - p.height / 2, behavior: 'smooth' });
            }
            function linkBox(node, list, cls) {
              node.classList.add(cls);
              node.addEventListener('click', () => { const s = select(node, list); if (s) s.scrollIntoView({ behavior: 'smooth', block: 'nearest' }); });
            }
            // A box with no code of its own ("skip this frame") gets the cards of the nearest boxes whose arrows lead to it;
            // one where the flow starts (nothing leads to it) gets the cards of the nearest boxes it leads to.
            function linkRest(cards) {
              const nodes = new Map();
              for (const n of document.querySelectorAll('g.node')) {
                const m = /(?:^|-)flowchart-(.+)-\d+$/.exec(n.id);
                if (m) nodes.set(n, m[1]);
              }
              for (const svg of document.querySelectorAll('.d svg')) {
                const mine = [...nodes].filter(([n]) => svg.contains(n)), before = new Map(), after = new Map();
                const edges = new Set([...svg.querySelectorAll('path[data-id^="L_"]')].map(p => p.getAttribute('data-id').replace(/_\d+$/, '')));
                for (const [a, ia] of mine) for (const [b, ib] of mine)
                  if (a !== b && edges.has('L_' + ia + '_' + ib)) { before.set(b, [...(before.get(b) || []), a]); after.set(a, [...(after.get(a) || []), b]); }
                const nearest = (n, next) => {
                  const seen = new Set([n]);
                  let level = [n], hit = [];
                  while (level.length && !hit.length) {
                    level = [...new Set(level.flatMap(x => next.get(x) || []))].filter(x => !seen.has(x));
                    level.forEach(x => seen.add(x));
                    hit = level.filter(x => cards.has(x));
                  }
                  return hit;
                };
                for (const [n] of mine) {
                  if (cards.has(n)) continue;
                  let hit = nearest(n, before);
                  if (!hit.length) hit = nearest(n, after);
                  if (hit.length) linkBox(n, hit.flatMap(x => cards.get(x)), 'near-code');
                }
              }
            }

            (async () => {
              const errs = [];
              for (const el of document.querySelectorAll('pre.mermaid')) {
                try { await mermaid.run({ nodes: [el] }); }
                catch (e) {
                  const text = String(e && e.message ? e.message : e);
                  errs.push(el.id + ': ' + text);
                  const div = document.createElement('div');
                  div.className = 'err';
                  div.textContent = text;
                  el.replaceWith(div);
                }
              }
              fitTo('width');
              let marked = 0;
              const lost = [], used = new Set(), cards = new Map();
              ids.forEach((id, i) => {
                const n = (targets[i] ? nodeFor(targets[i]) : null) || byLabel(fns[i], used), card = $('s-' + id);
                if (!n) { lost.push(id); if (card) card.classList.add('lost'); return; }
                used.add(n);
                if (!cards.has(n)) { cards.set(n, []); linkBox(n, cards.get(n), 'has-code'); }
                cards.get(n).push(id);
                marked++;
                if (card) card.querySelector('h4').addEventListener('click', () => { select(n, [id]); goTo(n); });
              });
              if (cards.size) linkRest(cards);
              if (lost.length) $('lost').textContent = 'No box in the chart for: ' + lost.join(', ');
              if (window.chrome && window.chrome.webview) window.chrome.webview.postMessage(errs.length ? 'errors:' + errs.join('\n') : 'ok:' + marked + '/' + ids.length + (lost.length ? ' lost:' + lost.join(',') : ''));
            })();
            """;

        /// <summary>
        /// The page that draws the diagrams (mermaid.min.js sits next to it): zoom bar + chart (Ctrl+wheel zooms, drag moves).
        /// With snippets: code cards beside the chart, linked both ways (box -> card, card title -> box).
        /// drawn (Save HTML): each chart's finished SVG. The page then needs no mermaid.js: one small file that works in any browser.
        /// </summary>
        public static string Page(IReadOnlyList<string> diagrams, IReadOnlyList<Snippet> snippets, bool dark, IReadOnlyList<string> drawn = null, string title = "Diagram")
        {
            snippets ??= Array.Empty<Snippet>();
            var placed = Place(diagrams, snippets);
            string H(string t) => WebUtility.HtmlEncode(t);
            string J(IEnumerable<string> list) => System.Text.Json.JsonSerializer.Serialize(list.ToArray());
            var sb = new StringBuilder();
            sb.Append("<!DOCTYPE html><html><head><meta charset=\"utf-8\"><meta name=\"viewport\" content=\"width=device-width\"><title>").Append(H(title)).Append("</title><style>:root{")
              .Append(dark ? "--bg:#1e1f22;--fg:#ddd;--line:#3a3d44;--head:#2b2d33" : "--bg:#fff;--fg:#222;--line:#ccc;--head:#eee").Append("}\n")
              .Append(PageCss)
              .Append("</style></head><body><div id=\"wrap\"><div id=\"left\"><div id=\"bar\">")
              .Append("<button id=\"out\" title=\"Zoom out (-)\">&minus;</button><span id=\"pct\">100%</span><button id=\"in\" title=\"Zoom in (+)\">+</button>")
              .Append("<button id=\"one\" title=\"Real size\">100%</button><button id=\"fitw\" title=\"Fit the width (0)\">Fit width</button><button id=\"fita\" title=\"See the whole chart\">Fit all</button>")
              .Append("<span>Ctrl + wheel zooms, drag moves</span></div><div id=\"charts\">");
            if (drawn != null)
                foreach (var svg in drawn) sb.Append("<div class=\"d\">").Append(svg).Append("</div>\n");
            for (int i = 0; drawn == null && i < diagrams.Count; i++)
                sb.Append("<div class=\"d\"><pre class=\"mermaid\" id=\"m").Append(i).Append("\">").Append(H(diagrams[i])).Append("</pre></div>");
            sb.Append("</div></div>");
            if (snippets.Count > 0)
            {
                sb.Append("<div id=\"code\"><div class=\"hint\">Click a blue box for its code, or a code title for its box. Dashed box: no code of its own, shows the step next to it.</div><div id=\"lost\"></div>");
                foreach (var pl in placed)
                {
                    var s = pl.Snip;
                    bool moved = pl.Target != null && pl.Target != s.Id;
                    sb.Append("<div class=\"snip\" id=\"s-").Append(H(s.Id)).Append("\"><h4><span class=\"id\">").Append(H(moved ? pl.Target : s.Id)).Append("</span>").Append(H(s.Title))
                      .Append(moved ? "<span class=\"moved\">  (the agent put it on " + H(s.Id) + ")</span>" : "").Append("</h4><pre>")
                      .Append(string.Concat(s.Code.Split('\n').Select(l => "<span>" + (l.Length == 0 ? " " : H(l)) + "</span>"))).Append("</pre></div>");
                }
                sb.Append("</div>");
            }
            sb.Append("</div>").Append(drawn == null ? "<script src=\"mermaid.min.js\"></script>" : "").Append("<script>\n")
              .Append("const ids=").Append(J(snippets.Select(s => s.Id))).Append(", targets=").Append(J(placed.Select(x => x.Target ?? "")))
              .Append(", fns=").Append(J(snippets.Select(s => FunctionWord(s.Title)))).Append(";\n")
              .Append(drawn == null ? "mermaid.initialize({startOnLoad:false,securityLevel:'strict',theme:'" + (dark ? "dark" : "default") + "'});\n" : "")
              .Append(PageJs)
              .Append("\n</script></body></html>");
            return sb.ToString();
        }
    }
}

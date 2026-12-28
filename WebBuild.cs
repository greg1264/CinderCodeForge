// CinderCode Forge - Copyright (C) 2026 Gform
// SPDX-License-Identifier: GPL-3.0-or-later. Additional terms (keep the credit, mark changes): see NOTICE.md

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace CppSnippetPad
{
    /// <summary>
    /// Build &amp; fix for web pages (2.47), the part without a window: which file is the page, which files are missing, what the page test
    /// types and clicks, and how the browser's own error reports (DevTools protocol) become error lines for the agent.
    /// WebPageForm opens the page and runs it.
    /// </summary>
    internal static class WebBuild
    {
        public const string Host = "cindercode.page";
        public static readonly string[] Exts = { ".html", ".htm", ".js", ".mjs", ".css" };
        public static bool IsWeb(string name) => Exts.Contains(Path.GetExtension(name ?? "").ToLowerInvariant());
        private static bool IsHtml(string name) => Path.GetExtension(name ?? "").ToLowerInvariant() is ".html" or ".htm";

        /// <summary>The page to open: index.html, else the only / first .html file. Null when there is none.</summary>
        public static string Page(IEnumerable<string> names)
        {
            var html = names.Where(IsHtml).Select(n => n.Replace('\\', '/')).OrderBy(n => n.Count(c => c == '/')).ToList();
            return html.FirstOrDefault(n => EngineBuild.FileName(n).Equals("index.html", StringComparison.OrdinalIgnoreCase)) ?? html.FirstOrDefault();
        }

        /// <summary>A folder name for a new page: its title ("Blocky Melee — 5 Level Side Scroller" -> "Blocky Melee").</summary>
        public static string Title(string html)
        {
            string t = WebUtility.HtmlDecode(Regex.Match(html ?? "", @"<title[^>]*>([^<]*)</title>", RegexOptions.IgnoreCase).Groups[1].Value);
            t = Regex.Replace(Regex.Split(t, @"\s[-–—|:·]\s|[:|]")[0], @"[^\w \-]", "").Trim();
            if (t.Length > 40) t = t.Substring(0, 40).Trim();
            return t.Length == 0 ? "WebPage" : t;
        }

        // ---------------------------------------------------------
        //  files a page or script asks for
        // ---------------------------------------------------------
        private static readonly Regex HtmlRef = new(@"<(?:script|img|audio|video|source|iframe)\b[^>]*?\bsrc\s*=\s*[""']([^""']+)[""']|<link\b[^>]*?\bhref\s*=\s*[""']([^""']+)[""']", RegexOptions.IgnoreCase);
        private static readonly Regex ImportRef = new(@"^[ \t]*(?:import|export)\b[^;'""]*?(?:\bfrom\s*)?[""'](\.{0,2}/[^""']+)[""']|\bimport\(\s*[""'](\.{0,2}/[^""']+)[""']", RegexOptions.Multiline);

        /// <summary>Local files that are asked for but are not there: "js/enemy.js (asked for by js/main.js)". has: files on disk already, or null.</summary>
        public static List<string> Missing(IReadOnlyCollection<(string name, string code)> files, Func<string, bool> has = null)
        {
            var there = files.Select(f => Clean(f.name)).ToHashSet(StringComparer.OrdinalIgnoreCase);
            var list = new List<string>();
            foreach (var (name, code) in files.Where(f => IsWeb(f.name)))
            {
                string text = Regex.Replace(code ?? "", @"<!--.*?-->|/\*.*?\*/", "", RegexOptions.Singleline);
                var refs = IsHtml(name) ? HtmlRef.Matches(text).Select(m => m.Groups[1].Success ? m.Groups[1].Value : m.Groups[2].Value) : Enumerable.Empty<string>();
                if (!name.EndsWith(".css", StringComparison.OrdinalIgnoreCase)) refs = refs.Concat(ImportRef.Matches(text).Select(m => m.Groups[1].Success ? m.Groups[1].Value : m.Groups[2].Value));
                foreach (string r in refs.ToList())
                {
                    if (Regex.IsMatch(r, @"^(?:[a-z][a-z0-9+.\-]*:|//|#)|\$\{", RegexOptions.IgnoreCase)) continue;       // https:, data:, blob:, //cdn, `${x}`
                    string path = Resolve(Clean(name), r.Split('?', '#')[0]);
                    if (path == null || path.Length == 0 || there.Contains(path) || has?.Invoke(path) == true) continue;
                    string line = path + " (asked for by " + name + ")";
                    if (!list.Contains(line)) list.Add(line);
                }
            }
            return list;
        }

        private static string Clean(string n) => Regex.Replace((n ?? "").Replace('\\', '/'), @"^(?:\./)+", "").TrimStart('/');

        /// <summary>"../lib/a.js" as seen from "js/main.js" -> "lib/a.js". Null when it leaves the folder.</summary>
        private static string Resolve(string from, string to)
        {
            var parts = to.StartsWith("/") ? new List<string>() : from.Split('/').SkipLast(1).ToList();
            foreach (var p in to.Split('/'))
            {
                if (p.Length == 0 || p == ".") continue;
                if (p != "..") parts.Add(Uri.UnescapeDataString(p));
                else if (parts.Count == 0) return null;
                else parts.RemoveAt(parts.Count - 1);
            }
            return string.Join("/", parts);
        }

        private static readonly Regex BlockRx = new(@"^[ \t]*```[^\n]*\n(.*?)^[ \t]*```", RegexOptions.Multiline | RegexOptions.Singleline);

        /// <summary>The named files of an answer still in text form (for the agent's WRITE state).</summary>
        public static List<(string name, string code)> FilesIn(string answer) =>
            BlockRx.Matches((answer ?? "").Replace("\r\n", "\n")).Select(m => (name: ReviewTools.NameOf(m.Groups[1].Value) ?? (m.Groups[1].Value.Contains("<html", StringComparison.OrdinalIgnoreCase) ? "index.html" : null), code: m.Groups[1].Value)).Where(f => f.name != null).ToList();

        /// <summary>
        /// The page made here that the agent just worked on: the last program folder it read a file of that has a page and one of the
        /// answer's files. Null: the answer is a new page.
        /// </summary>
        public static (string folder, string page)? Existing(IEnumerable<string> reads, string projectsFolder, IReadOnlyCollection<string> answerNames)
        {
            string root = (projectsFolder ?? "").Replace('\\', '/').TrimEnd('/') + "/";
            foreach (var read in reads.Reverse())
            {
                string r = read.Replace('\\', '/'), rel = r.StartsWith("csharp:", StringComparison.OrdinalIgnoreCase) ? r.Substring(7)
                         : root.Length > 1 && r.StartsWith(root, StringComparison.OrdinalIgnoreCase) ? r.Substring(root.Length) : null;
                string top = rel?.TrimStart('/').Split('/')[0];
                if (string.IsNullOrEmpty(top) || top is "." or ".." || !rel.TrimStart('/').Contains('/')) continue;
                string folder = Path.Combine(projectsFolder, top);
                string page = PageIn(folder);
                if (page != null && answerNames.Any(n => File.Exists(Path.Combine(folder, DotnetBuild.PathIn(folder, n))))) return (folder, page);
            }
            return null;
        }

        /// <summary>The page of a folder (relative), or null.</summary>
        public static string PageIn(string folder)
        {
            try
            {
                if (!Directory.Exists(folder)) return null;
                return Page(Directory.EnumerateFiles(folder, "*.htm*", new EnumerationOptions { RecurseSubdirectories = true, MaxRecursionDepth = 3, IgnoreInaccessible = true })
                    .Select(f => Path.GetRelativePath(folder, f).Replace('\\', '/')).Where(f => !Regex.IsMatch(f, @"(^|/)(node_modules|bin|obj|\.git|\.vs)/", RegexOptions.IgnoreCase)));
            }
            catch { return null; }
        }

        // ---------------------------------------------------------
        //  what the page test does with the page
        // ---------------------------------------------------------
        /// <summary>One DevTools call and how long to wait after it.</summary>
        public sealed record Step(string Method, string Json, int WaitMs);

        /// <summary>Keys and clicks for a few seconds, so mistakes in the parts that only run while you play show up too.</summary>
        public static List<Step> Play(int width, int height)
        {
            var list = new List<Step>();
            void Mouse(string type, double x, double y, string button, int wait) =>
                list.Add(new Step("Input.dispatchMouseEvent", JsonSerializer.Serialize(new Dictionary<string, object> { ["type"] = type, ["x"] = Math.Round(x), ["y"] = Math.Round(y), ["button"] = button, ["clickCount"] = type == "mouseMoved" ? 0 : 1 }), wait));
            void Click(double x, double y, string button = "left") { Mouse("mouseMoved", x, y, "none", 30); Mouse("mousePressed", x, y, button, 60); Mouse("mouseReleased", x, y, button, 200); }
            void Key(string code, string key, int vk, int hold)
            {
                var d = new Dictionary<string, object> { ["type"] = key.Length == 1 ? "keyDown" : "rawKeyDown", ["code"] = code, ["key"] = key, ["windowsVirtualKeyCode"] = vk };
                if (key.Length == 1) d["text"] = key;
                list.Add(new Step("Input.dispatchKeyEvent", JsonSerializer.Serialize(d), hold));
                list.Add(new Step("Input.dispatchKeyEvent", JsonSerializer.Serialize(new Dictionary<string, object> { ["type"] = "keyUp", ["code"] = code, ["key"] = key, ["windowsVirtualKeyCode"] = vk }), 60));
            }
            Click(width / 2.0, height / 2.0);           // a start button is usually in the middle
            Key("Enter", "Enter", 13, 60);
            Key("ArrowRight", "ArrowRight", 39, 700);
            Key("Space", " ", 32, 80);
            Click(width * 0.7, height * 0.5);
            Click(width * 0.7, height * 0.5, "right");
            Key("KeyD", "d", 68, 900);
            Key("KeyW", "w", 87, 80);
            Key("KeyJ", "j", 74, 60);
            Key("KeyK", "k", 75, 60);
            Key("KeyE", "e", 69, 60);
            Click(width * 0.3, height * 0.5);
            Key("ArrowLeft", "ArrowLeft", 37, 300);
            return list;
        }

        /// <summary>"yes" when something can be seen on the page.</summary>
        public const string ShowsSomething = "(()=>{const b=document.body;return b&&(b.innerText.trim().length>0||b.querySelector('canvas,img,svg,button,input,video,textarea,select'))?'yes':'no'})()";

        // ---------------------------------------------------------
        //  the browser's error reports
        // ---------------------------------------------------------
        public static readonly string[] Events = { "Runtime.exceptionThrown", "Runtime.consoleAPICalled", "Log.entryAdded", "Network.loadingFailed", "Network.requestWillBeSent" };

        /// <summary>Collects the reports of one run.</summary>
        public sealed class Report
        {
            public readonly List<EngineBuild.BuildError> Errors = new();
            /// <summary>The internet (or the server a library comes from) couldn't be reached: not a mistake in the code.</summary>
            public string Offline;
            private readonly Dictionary<string, int> _times = new(StringComparer.Ordinal);
            private readonly Dictionary<string, string> _urls = new(StringComparer.Ordinal);

            public void Add(string evt, string json)
            {
                try
                {
                    using var doc = JsonDocument.Parse(json);
                    var r = doc.RootElement;
                    switch (evt)
                    {
                        case "Runtime.exceptionThrown": Thrown(r.GetProperty("exceptionDetails")); break;
                        case "Runtime.consoleAPICalled": if (Str(r, "type") is "error" or "assert") Console(r); break;
                        case "Log.entryAdded": Log(r.GetProperty("entry")); break;
                        case "Network.requestWillBeSent": if (Str(r, "requestId") is string id && r.TryGetProperty("request", out var q)) _urls[id] = Str(q, "url"); break;
                        case "Network.loadingFailed": Failed(r); break;
                    }
                }
                catch (Exception ex) when (ex is JsonException or KeyNotFoundException or InvalidOperationException) { }
            }

            /// <summary>One error line; the same one again (every frame) is only counted.</summary>
            public void Put(string file, int line, string code, string message)
            {
                message = Regex.Replace(message ?? "", @"\s+", " ").Trim();
                if (message.Length > 500) message = message.Substring(0, 500) + "...";
                string key = file + "|" + line + "|" + Regex.Replace(message, @"\d+", "#");
                _times[key] = _times.TryGetValue(key, out int n) ? n + 1 : 1;
                if (n > 0 || Errors.Count >= 40) return;
                Errors.Add(new EngineBuild.BuildError { File = file, Line = line, Code = code, Message = message, Raw = message });
            }

            private void Thrown(JsonElement d)
            {
                string text = d.TryGetProperty("exception", out var ex) ? Str(ex, "description")?.Split('\n')[0] ?? (ex.TryGetProperty("value", out var v) ? v.ToString() : null) : null;
                text ??= Str(d, "text");
                if ((Str(d, "text") ?? "").Contains("in promise")) text += " (in a promise nobody catches)";
                var frames = Frames(d);
                // the innermost place in the user's own files; a library's line says nothing
                var at = frames.FirstOrDefault(f => f.file != null);
                if (at.file == null && Local(Str(d, "url")) is string own) at = (own, Int(d, "lineNumber") + 1, null);
                string way = string.Join(" <- ", frames.Where(f => f.file != null && !string.IsNullOrEmpty(f.function)).Take(4).Select(f => f.function + " (" + f.file + ":" + f.line + ")"));
                Put(at.file, at.line, "JS", text + (way.Length > 0 ? "   [" + way + "]" : ""));
            }

            private void Console(JsonElement r)
            {
                var parts = r.GetProperty("args").EnumerateArray().Select(a => Str(a, "description")?.Split('\n')[0] ?? (a.TryGetProperty("value", out var v) ? v.ToString() : "")).Where(s => s.Length > 0).ToList();
                var at = Frames(r).FirstOrDefault(f => f.file != null);
                Put(at.file, at.line, "console", string.Join(" ", parts));
            }

            private void Log(JsonElement e)
            {
                if (Str(e, "level") != "error") return;
                string text = Str(e, "text") ?? "", url = Str(e, "url") ?? "";
                if (url.EndsWith("/favicon.ico", StringComparison.OrdinalIgnoreCase)) return;
                if (IsOffline(text)) { Offline ??= HostOf(url); return; }
                if (Str(e, "source") == "javascript") return;                                    // the same as exceptionThrown
                var status = Regex.Match(text, @"status of (\d+)");
                if (status.Success || text.Contains("Failed to load resource"))
                {
                    string local = Local(url);
                    Put(null, 0, status.Success ? status.Groups[1].Value : "load", local != null ? local + " is asked for, but there is no such file" : url + " can't be loaded" + (status.Success ? " (status " + status.Groups[1].Value + ")" : ""));
                    return;
                }
                Put(Local(url), Local(url) == null ? 0 : Int(e, "lineNumber") + 1, "page", text);
            }

            private void Failed(JsonElement r)
            {
                string why = Str(r, "errorText") ?? "";
                string url = Str(r, "requestId") is string id && _urls.TryGetValue(id, out var u) ? u ?? "" : "";
                if (IsOffline(why) && Local(url) == null) Offline ??= HostOf(url);
            }

            private static bool IsOffline(string s) => Regex.IsMatch(s ?? "", @"ERR_(INTERNET_DISCONNECTED|NAME_NOT_RESOLVED|ADDRESS_UNREACHABLE|CONNECTION_(TIMED_OUT|REFUSED|RESET|CLOSED|FAILED)|TIMED_OUT|NETWORK_CHANGED|PROXY_CONNECTION_FAILED|TUNNEL_CONNECTION_FAILED)");
            private static string HostOf(string url) => Uri.TryCreate(url, UriKind.Absolute, out var u) ? u.Host : "the internet";

            private static List<(string file, int line, string function)> Frames(JsonElement d)
            {
                var list = new List<(string, int, string)>();
                if (d.TryGetProperty("stackTrace", out var st) && st.TryGetProperty("callFrames", out var cf))
                    foreach (var f in cf.EnumerateArray()) list.Add((Local(Str(f, "url")), Int(f, "lineNumber") + 1, Str(f, "functionName")));
                return list;
            }

            private static string Str(JsonElement e, string n) => e.ValueKind == JsonValueKind.Object && e.TryGetProperty(n, out var v) && v.ValueKind == JsonValueKind.String ? v.GetString() : null;
            private static int Int(JsonElement e, string n) => e.TryGetProperty(n, out var v) && v.ValueKind == JsonValueKind.Number ? v.GetInt32() : 0;
        }

        /// <summary>https://cindercode.page/js/main.js -> js/main.js; null for a file that isn't the user's.</summary>
        public static string Local(string url) =>
            Uri.TryCreate(url ?? "", UriKind.Absolute, out var u) && u.Host.Equals(Host, StringComparison.OrdinalIgnoreCase) ? Uri.UnescapeDataString(u.AbsolutePath).TrimStart('/') : null;

        // ---------------------------------------------------------
        //  what a script defines (work folder: a function that is gone was lost while retyping)
        // ---------------------------------------------------------
        private static readonly Regex NamesRx = new(
            @"^[ \t]*(?:export[ \t]+)?(?:default[ \t]+)?(?:async[ \t]+)?(?:function\*?|class)[ \t]+([A-Za-z_$][\w$]*)" +
            @"|^[ \t]*(?:export[ \t]+)?(?:const|let|var)[ \t]+([A-Za-z_$][\w$]*)[ \t]*=[ \t]*(?:async[ \t]*)?(?:function\b|\([^()\n]*\)[ \t]*=>|[\w$]+[ \t]*=>)" +
            @"|^[ \t]+(?:static[ \t]+|async[ \t]+|get[ \t]+|set[ \t]+)*(?!(?:if|for|while|switch|catch|with|function|return)\b)([A-Za-z_$][\w$]*)[ \t]*\([^;\n]*\)[ \t]*\{", RegexOptions.Multiline);
        public static IEnumerable<string> Names(string code) => NamesRx.Matches(code ?? "").Select(m => m.Groups.Cast<Group>().Skip(1).First(g => g.Success).Value);
    }
}

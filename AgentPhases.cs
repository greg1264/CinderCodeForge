// CinderCode Forge - Copyright (C) 2026 Gform
// SPDX-License-Identifier: GPL-3.0-or-later. Additional terms (keep the credit, mark changes): see NOTICE.md

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace CppSnippetPad
{
    /// <summary>
    /// The agent's state machine (2.16). CinderCode, not the model, decides when the agent moves on:
    ///
    ///   1 UNDERSTAND  the agent writes a TASK CARD (task, kind, name, what could be read two ways). It may ask the user;
    ///                 if the reply is still vague it asks once more (at most 2 questions). After a question, or when it
    ///                 says it is unsure, CinderCode shows the card and waits for the user's yes (or a correction).
    ///   2 RESEARCH    tools. An editor plugin / game component can't move on until the agent has READ (read_file) the
    ///                 matching sample and at least one similar file of the user's own code.
    ///   3 WRITE       whole files, each in its own ``` block.
    ///   (then MainForm: Review twice, Self-check, Build &amp; fix)
    ///
    /// Pure logic: AgentRunner calls OnAskUser / OnToolDone / OnFinalText; the user is asked through the delegate.
    /// </summary>
    internal sealed class AgentPhases
    {
        public enum Phase { Understand, Research, Write, Done }
        public enum TaskKind { Unknown, EditorPlugin, GameComponent, CSharp, Lua, Web, Edit, Question, Other }

        public Phase Current { get; private set; } = Phase.Understand;
        /// <summary>The user's request (for the diagram level question).</summary>
        public string Task;
        /// <summary>"basic" / "advanced" for a diagram request, once known.</summary>
        public string DiagramLevel { get; private set; }
        public TaskKind Kind { get; private set; } = TaskKind.Unknown;
        /// <summary>The language the system prompt was written for (CodeLang.Of the request).</summary>
        public Lang SystemLanguage = Lang.Cpp;
        /// <summary>The task's language: the card's KIND decides (a "C# program" card for a request that never said C#).</summary>
        public Lang Language => Kind switch
        {
            TaskKind.CSharp => Lang.CSharp,
            TaskKind.Lua => Lang.Lua,
            TaskKind.Web => Lang.Web,
            TaskKind.EditorPlugin or TaskKind.GameComponent => Lang.Cpp,
            _ => SystemLanguage,
        };
        /// <summary>The GitHub tools are switched on: what the agent says it hasn't checked must be looked up there.</summary>
        public bool GitHub;
        public string Card { get; private set; }
        public string TaskLine { get; private set; }
        public int Questions { get; private set; }          // ask_user calls while understanding
        public const int MaxQuestions = 2;
        private int _cardNudges, _confirmAsks, _researchPushes, _writeNudges, _readyNudges, _questionSteps;

        /// <summary>Research steps a question gets before it must answer.</summary>
        public const int QuestionSteps = 8;

        /// <summary>
        /// Called at the start of every agent step. True when a question has used up its research steps: the runner then
        /// makes the model answer with no more tools.
        /// </summary>
        public bool AnswerNow()
        {
            if (Current != Phase.Research || Kind != TaskKind.Question) return false;
            return ++_questionSteps > QuestionSteps;
        }
        /// <summary>Steps for looking up what it listed as UNCHECKED. Then it writes with what it has seen (2026-12-24: 40 look-ups for one pin ID).</summary>
        public const int UncheckedSteps = 6;
        private int _uncheckedSteps;
        /// <summary>The research is closed: tool calls get NoMoreLookups as their result.</summary>
        public bool LookupsClosed { get; private set; }
        /// <summary>Steps of looking things up for a change to a component whose code is there already (2026-12-25: 27 steps, nearly all for one engine detail).</summary>
        public const int ComponentSteps = 10;
        private int _componentSteps;
        private bool FixesComponent => InWorkFolder && WorkFolder.Component != null && Kind != TaskKind.Question;
        public const string NoMoreLookups = "ERROR: no more look-ups, the research is over. Write the files now, with what you have seen. If you couldn't confirm a call, use one you did see instead.";

        /// <summary>
        /// Called at the start of every agent step. When the look-up of the UNCHECKED things has used its steps: the message that
        /// moves the agent on to WRITE. Else null.
        /// </summary>
        public Step LookupsOver()
        {
            if (Current == Phase.Research && FixesComponent && ++_componentSteps > ComponentSteps)
                return WriteNow("That's enough looking up (" + ComponentSteps + " steps). ", "(" + ComponentSteps + " look-up steps used: writing now)");
            if (Current != Phase.Research || _uncheckedPushes == 0 || Kind == TaskKind.Question) return null;
            return ++_uncheckedSteps > UncheckedSteps
                ? WriteNow("That's enough looking up (" + UncheckedSteps + " steps). ", "(" + UncheckedSteps + " look-up steps used: writing now)") : null;
        }

        /// <summary>
        /// The run's steps (or its room) are used up while the agent is still researching something it has to write: it writes now.
        /// Null when there is nothing to write (a question) or it is writing already.
        /// </summary>
        public Step OutOfSteps() =>
            Current is Phase.Understand or Phase.Research && (NeedsFiles || Kind == TaskKind.Edit) ? WriteNow("You have used all your steps. ", "(it was still looking things up: writing now)") : null;

        private bool NeedsFiles => Kind is TaskKind.EditorPlugin or TaskKind.GameComponent or TaskKind.CSharp or TaskKind.Lua or TaskKind.Web;

        private Step WriteNow(string why, string note)
        {
            Current = Phase.Write;
            LookupsClosed = true;
            return new Step
            {
                Message = why + "Stop looking things up, no more tools. State 3 WRITE: write the answer now. Every file complete, first line to last: " + CodeLang.BlockRule(Language) + ". " +
                          "What you couldn't confirm: use something you did see instead, and say so in one line after the code." + GameCMakeNote + ComponentNote,
                Note = note + "\n── state 3: WRITE ──",
            };
        }

        /// <summary>A component that is being changed: the play-through comes before the files, and only the changed files are sent.</summary>
        private string ComponentNote => !FixesComponent ? "" :
            (WorkFolder.PlayAll ? " If you haven't written the play-through yet: write it first (one plain line per situation, with the values, right or WRONG), then fix every WRONG one." : "") +
            " Send only the files that change, each one once; the others stay as they are.";

        /// <summary>A game component's lines in the game's CMakeLists.txt are the app's work.</summary>
        private string GameCMakeNote => Kind == TaskKind.GameComponent ? " Only the component's own files, no CMakeLists.txt: the app adds the lines to it." : "";

        /// <summary>
        /// For a NEW game component: the closest one the user has built already, with its code (request, new name -> GameComponents.ForNew). It goes with the research
        /// message, so the agent can't miss it (2026-12-26: its search found Weapon Attachment's file and it never opened it).
        /// </summary>
        public Func<string, string, GameComponents.Example> FindClosest;
        /// <summary>That component's name, once its code was given.</summary>
        public string Closest { get; private set; }
        /// <summary>The same with its code, for the first review: it compares the new component with it.</summary>
        public GameComponents.Example Example { get; private set; }
        private string _newName;

        private readonly List<string> _reads = new();
        /// <summary>The files the agent really read, in order (label:path or full path, with /).</summary>
        public IReadOnlyList<string> Reads => _reads;
        private int _examples, _publicSearches, _uncheckedPushes, _askedPushes;

        /// <summary>The part of the system prompt that explains the states.</summary>
        public const string SystemNote =
            "\nHOW A TASK RUNS (the app moves you from state to state; follow the state you are in):\n" +
            "1 UNDERSTAND: before any research, answer with a TASK CARD, exactly these 4 lines and nothing else (no tool calls in that message, " +
            "no answer yet: the app checks the card with the user first):\n" +
            "TASK: <ONE short line, at most 25 words: what will exist / be true when you are done. Notes go in UNSURE, not here>\n" +
            "KIND: editor plugin | game component | C# program | Lua script | web page (HTML / JavaScript) | edit existing file | question | other\n" +
            "NAME: <the plugin / component / file name, or ->\n" +
            "UNSURE: <what in the request could be read two ways, as choices \"A) ... B) ...\", or: nothing>\n" +
            "You may use guide / knowledge / search_code / find_files to understand words in the request. If the request can be read " +
            "two ways, ask with ask_user (give choices: \"A) ... or B) ...?\"). If the user's answer is STILL vague (it could still mean two " +
            "different things), ask ONE more, more specific question. At most 2 questions. Example: \"track a Schematyc state machine\" can " +
            "mean WATCH the entity's existing Schematyc state machine (a listener) or BUILD a new state machine: ask which.\n" +
            "2 RESEARCH: the app tells you when. Use the tools. For an editor plugin or a game component you must READ (read_file) the " +
            "matching sample from code_library AND at least one similar file of the user's own code before you may write (for a component the app may give you the closest one with the task).\n" +
            "For a C# program, a Lua script or a web page: look up a tested example (code_library, knowledge) before you may write.\n" +
            "When research is done, answer with these 2 lines and nothing else:\n" +
            "READY TO WRITE\n" +
            "UNCHECKED: <each call, type, macro or file format you will use but did NOT see in a tool result and are not certain of; or: nothing>\n" +
            "Be honest there: the app has you look those up in public code (github_search) before you write, instead of guessing.\n" +
            "3 WRITE: the app tells you when. Whole files, each in its own ``` block with its file-name line.\n" +
            "A QUESTION (KIND: question) has no WRITE state: look up what you need, then answer it directly (never \"READY TO WRITE\").\n";

        // ---------------------------------------------------------
        //  ask_user and tools
        // ---------------------------------------------------------
        /// <summary>
        /// Called before ask_user runs. Returns null to let the question through, or the tool result to give instead
        /// (after 2 questions while understanding, the agent must decide).
        /// </summary>
        public string OnAskUser(string question)
        {
            if (Current != Phase.Understand) return null;
            if (Questions >= MaxQuestions)
                return "No more questions (2 asked). Decide the most likely reading of the user's answers, write it in the TASK CARD, " +
                       "and put what you are still unsure of in UNSURE: the user will confirm the card.";
            Questions++;
            return null;
        }

        /// <summary>Called after each tool call: remembers which files were really read.</summary>
        public void OnToolDone(string name, string args, string result)
        {
            if (name == "github_search") _publicSearches++;   // also one that failed: it was tried
            if ((result ?? "").StartsWith("ERROR", StringComparison.Ordinal)) return;
            if (name is "code_library" or "knowledge") _examples++;
            if (name != "read_file") return;
            string path = Arg(args, "path");
            if (!string.IsNullOrWhiteSpace(path)) _reads.Add(path.Replace('\\', '/'));
        }

        private static string Arg(string json, string name)
        {
            try
            {
                using var doc = JsonDocument.Parse(string.IsNullOrWhiteSpace(json) ? "{}" : json);
                return doc.RootElement.TryGetProperty(name, out var v) && v.ValueKind == JsonValueKind.String ? v.GetString() : null;
            }
            catch { return null; }
        }

        // ---------------------------------------------------------
        //  the model ended a turn with no tool calls
        // ---------------------------------------------------------
        /// <summary>What happens after a turn with text and no tool calls.</summary>
        public sealed class Step
        {
            public string Message;   // a user message to add, then the agent goes on; null = this text is the final answer
            public string Note;      // shown in the window (state changes)
        }

        /// <summary>
        /// The model ended a turn with this text and no tool calls. Returns what to tell it next, or Message == null when the
        /// text is the final answer. askUser shows a question to the user and returns the reply (null: no answer).
        /// </summary>
        public async Task<Step> OnFinalText(string said, Func<string, Task<string>> askUser)
        {
            said ??= "";
            Step step;
            switch (Current)
            {
                case Phase.Understand: step = await Understand(said, askUser); break;
                case Phase.Research: step = Research(said); break;
                case Phase.Write: step = Write(said); break;
                default: step = new Step(); break;
            }
            // the final answer: diagram step blocks must point at real nodes (one push)
            if (step.Message == null && Current == Phase.Done && _diagramPushes < 1)
            {
                // boxes named after a function but with no code: only those blocks are written, the app adds them to the answer
                string more = DiagramLevel == "advanced" ? Diagrams.MissingCode(said) : null;
                string p = Diagrams.Problems(said, DiagramLevel == "advanced");
                if (p == null && more != null)
                {
                    _diagramPushes++;
                    _held = said;
                    return new Step { Message = more, Note = (step.Note != null ? step.Note + "\n" : "") + "(diagram: some boxes have no code yet, asking for just those)" };
                }
                if (p != null)
                {
                    _diagramPushes++;
                    return new Step { Message = p, Note = (step.Note != null ? step.Note + "\n" : "") + "(diagram: step ids don't match the chart, asking for a fix)" };
                }
            }
            return step;
        }
        private int _diagramPushes;
        private string _held;   // a finished answer that only misses some step blocks

        /// <summary>
        /// The whole answer for what the model just wrote: after a request for the missing step blocks, the answer it already gave
        /// plus the new blocks. A new chart in it means it wrote everything again: that one counts.
        /// </summary>
        public string Whole(string said)
        {
            if (_kept != null) return _kept + "\n\n" + said;      // a web page: the files sent before, then the missing ones
            if (_held == null) return said;
            if (Diagrams.Extract(said).Count > 0 && Diagrams.Snippets(said).Count >= Diagrams.Snippets(_held).Count) return said;
            var have = Diagrams.Snippets(_held).Select(s => s.Id).ToHashSet();
            var fresh = Diagrams.Snippets(said).Where(s => !have.Contains(s.Id)).ToList();
            return _held.TrimEnd() + string.Concat(fresh.Select(s => "\n\n```cpp\n// step " + s.Id + ": " + s.Title + "\n" + s.Code + "\n```"));
        }

        /// <summary>
        /// The model wrote its task card and called tools in the same turn: the card comes first (the calls are dropped), so the
        /// user is asked BEFORE the research, not after it.
        /// </summary>
        public bool CardComesFirst(string said) => Current == Phase.Understand && ParseCard(said) != null;

        /// <summary>A diagram question that was already answered in full together with its card.</summary>
        private bool AnsweredAlready(string said) =>
            Kind == TaskKind.Question && _reads.Count > 0 && Diagrams.Extract(said).Count > 0 &&
            (DiagramLevel == "basic" || DiagramLevel == "advanced" && Diagrams.Snippets(said).Count > 0);

        private async Task<Step> Understand(string said, Func<string, Task<string>> askUser)
        {
            var card = ParseCard(said);
            if (card == null)
            {
                if (_cardNudges++ < 2)
                    return new Step { Message = "You are in state 1 UNDERSTAND. Answer with the TASK CARD first (TASK / KIND / NAME / UNSURE lines), no code yet." };
                // no card after two tries: go on with the request as it is
                return GoResearch("(the agent wrote no task card)");
            }
            Card = card.Value.text;
            TaskLine = card.Value.task;
            Kind = KindOf(card.Value.kind);
            _newName = IsNothing(card.Value.name) ? "" : card.Value.name;

            // a diagram without a level: basic (chart only) or advanced (chart + the code of each step)?
            if (DiagramLevel == null && Diagrams.Wanted(Task))
            {
                DiagramLevel = Diagrams.LevelOf(Task);
                if (DiagramLevel == null && askUser != null)
                {
                    string r = (await askUser("Diagram: basic (boxes and arrows only) or advanced (each step with its code beside the chart)? (basic / advanced)"))?.Trim() ?? "";
                    DiagramLevel = Diagrams.LevelOf(r) ?? (Regex.IsMatch(r, @"^\s*a\b|adv", RegexOptions.IgnoreCase) ? "advanced" : "basic");
                }
                DiagramLevel ??= "basic";
            }

            bool unsure = !IsNothing(card.Value.unsure);
            bool choices = HasChoices(card.Value.unsure);
            if ((Questions > 0 || unsure) && askUser != null && _confirmAsks < 2)
            {
                _confirmAsks++;
                var options = Choices(card.Value.unsure);
                string letters = options.Count < 2 ? "A or B"
                    : string.Join(", ", options.Take(options.Count - 1).Select(o => o.letter)) + " or " + options[^1].letter;
                string q = "I read the task as:\n  " + card.Value.task +
                           (IsNothing(card.Value.name) ? "" : "\n  Name: " + card.Value.name) +
                           "\n  Kind: " + card.Value.kind +
                           (unsure ? "\n  Not sure about: " + card.Value.unsure : "") +
                           (choices ? "\nWhich one: " + letters + "? (or say what's different)" : "\nRight? (yes, or say what's different)");
                string reply = (await askUser(q))?.Trim();
                // a card with choices needs a choice: a bare "yes" doesn't say which
                if (choices && IsYes(reply))
                    reply = (await askUser("Please pick one: " + letters + " (or say what's different)"))?.Trim();
                if (string.IsNullOrEmpty(reply))
                    return GoResearch(card.Value.task + " (no answer from the user: going with this reading)");
                if (choices && IsYes(reply))
                    return GoResearch(card.Value.task + " (the user said yes without picking: take the most likely choice and say which)");
                string picked = choices ? Picked(reply, options) : null;   // "b": that settles it, no second card
                if (picked != null && AsksForMore(picked))
                {
                    // "A) you saw something wrong (tell me: ...)": the letter alone doesn't say what
                    string more = (await askUser("What is it? One line is enough, in your own words. (Or: nothing special, check all of it.)"))?.Trim();
                    return GoResearch(card.Value.task + "\nTHE USER CHOSE: " + picked + (string.IsNullOrEmpty(more) ? "\n(he didn't say more: check all of it)" : "\nAND SAYS: " + more));
                }
                if (picked != null) return GoResearch(card.Value.task + "\nTHE USER CHOSE: " + picked + "\n(only that, not the other choices)");
                if (!IsYes(reply))
                    return new Step
                    {
                        Message = "The user's answer to your task card: \"" + reply + "\".\n" +
                                  (Questions < MaxQuestions
                                      ? "If it is still vague (it could still mean two different things), ask ONE more, specific question with ask_user " +
                                        "(give choices). Otherwise write the corrected TASK CARD."
                                      : "Write the corrected TASK CARD (no more questions)."),
                        Note = "(task card corrected by you)",
                    };
            }
            if (AnsweredAlready(said))
            {
                Current = Phase.Done;   // nothing left to ask: don't make it write the same answer again
                return new Step();
            }
            return GoResearch(card.Value.task);
        }

        /// <summary>A choice that wants words from the user, not only its letter.</summary>
        public static bool AsksForMore(string option) => Regex.IsMatch(option ?? "", @"\b(tell me|let me know|describe|say (?:what|which|where|when)|(?:please )?(?:name|give) (?:it|them|the)\b|what (?:exactly|did you|do you))", RegexOptions.IgnoreCase);

        private Step GoResearch(string task)
        {
            Current = Phase.Research;
            GameComponents.Example near = null;
            if (Kind == TaskKind.GameComponent && !InWorkFolder && FindClosest != null)
                try { near = FindClosest(Task, _newName); } catch { /* then it looks for one itself */ }
            Closest = near?.Code == null ? null : near.Name;
            Example = Closest == null ? null : near;
            string need = FixesComponent && WorkFolder.PlayAll
                ? "The code of " + WorkFolder.Component + " is in the task already: no sample and no other component to read first. The user named no symptom, so play ALL of it through now, by hand, with real numbers:\n" +
                  ReviewTools.PlayList(true) + "\nWrite it down: one plain line per situation (what happens -> the values -> right, or WRONG). \"It matches the sample\" proves nothing. Every WRONG line gets fixed; " +
                  "a mistake without such a line doesn't exist. Look up only what a line really needs, at most " + ComponentSteps + " steps in all: what an engine event or function is called is in the code already."
                : FixesComponent
                ? "The code of " + WorkFolder.Component + " is in the task already: no sample and no other component to read first. Find the cause in it. Look up only what the change needs " +
                  "(an engine call you aren't sure of, another component it works with), at most " + ComponentSteps + " steps."
                : Kind == TaskKind.EditorPlugin
                ? "Before you may write, READ with read_file: the sample editor plugin (code_library(\"sample editor plugin\"), then read_file its library: path, all of it) " +
                  "and at least one of the user's own editor plugins (engine:Code/Sandbox/Plugins/EditorSimple...)."
                : Kind == TaskKind.GameComponent
                ? "Before you may write, READ with read_file: the sample component (code_library(\"sample component\"), then read_file its library: path)" +
                  (Closest != null ? ". The user's own component that is closest is below, with its code." :
                   " and at least one of the user's own components that does something similar (game:Components/...; search_code first).")
                : Kind == TaskKind.Question
                ? "Look up what you need (at most " + QuestionSteps + " steps), then ANSWER the question directly. No READY TO WRITE for a question."
                : Kind is TaskKind.CSharp or TaskKind.Lua or TaskKind.Web ? CodeLang.ResearchNeed(Language)
                : "Look up what you need with the tools.";
            bool asked = GitHubCode.WantsSearch(Task);
            if (asked && GitHub) need += " The user asked you to look on GitHub: call github_search (language \"" + CodeLang.Name(Language) + "\") before you answer, and say what it found.";
            // the card said C# / Lua but the request didn't: the system prompt has the C++ rules, so the right ones go here
            string rules = Language != SystemLanguage ? CodeLang.Rules(Language) : "";
            if (rules.Length > 0) need += "\nTHIS TASK IS " + CodeLang.Name(Language) + ", not C++. Rules for it:\n" + rules + "File blocks: " + CodeLang.BlockRule(Language) + ".\n";
            if (near?.Same != null)
                need += "\nThere is a component with this name in the game already (" + near.Same + "), from an earlier try or another job. Don't take it as the example.";
            string example = Closest == null ? "" :
                "\n\nTHE CLOSEST THING THE USER HAS BUILT ALREADY, it is in his game:\n" + near.Code +
                "Read it before anything else, the comments too: they say what went wrong before and why it is done like this. Where your component does the same job (finding things, retries, math, " +
                "what is remembered, cleaning up), do it the same way. Leave out what belongs only to " + Closest + ". Your component stands on its own: don't call it, don't copy its GUIDs. " +
                "If it does something else after all, say so in one line and search_code for a closer one.";
            return new Step
            {
                Message = "TASK CONFIRMED: " + task + (DiagramLevel != null ? "\n" + Diagrams.LevelNote(DiagramLevel) : "") +
                          "\nState 2 RESEARCH: " + need + (Kind == TaskKind.Question ? "" : " When you have what you need, say READY TO WRITE and the UNCHECKED line (no code yet).") + example,
                Note = "── state 2: RESEARCH ──" + (Closest != null ? "\n(closest thing you have built: " + Closest + ". " + near.Shown + (near.Shown == 1 ? " function of it goes" : " functions of it go") + " with the task)" : "") +
                       (near?.Same != null ? "\n(you have a component with this name already: " + near.Same + ")" : "") + (asked && !GitHub ? "\n(you asked for GitHub, but it is switched off: AI > Model > Agent may look in public GitHub repos)" : ""),
            };
        }

        private Step Research(string said)
        {
            // the user told it to search GitHub: an answer from memory doesn't count
            if (GitHub && _publicSearches == 0 && GitHubCode.WantsSearch(Task) && _askedPushes++ < 2)
                return new Step
                {
                    Message = "The user asked you to search GitHub and you haven't. Call github_search now (language \"" + CodeLang.Name(Language) + "\", the exact code to look for, not a question). Don't answer from memory.",
                    Note = "(you asked for GitHub and it hasn't searched yet: sending it there)",
                };
            // a question answered with just "READY TO WRITE": that's not an answer
            if (Kind == TaskKind.Question && LooksLikeReady(said) && said.Trim().Length < 60 && _readyNudges++ < 1)
                return new Step { Message = "This is a question: don't say READY TO WRITE, write the answer itself now." };
            var missing = MissingReads();
            if (missing.Count > 0 && _researchPushes < 2)
            {
                _researchPushes++;
                return new Step
                {
                    Message = "Not yet: before writing you must " + (Kind is TaskKind.CSharp or TaskKind.Lua or TaskKind.Web ? "look up " : "READ with read_file ") + string.Join(" and ", missing) + ". Do that, then say READY TO WRITE.",
                    Note = "(research not done: " + string.Join("; ", missing) + ")",
                };
            }
            // what it isn't sure of is looked up in public code, not guessed (C++, C# and Lua alike)
            string unsure = Unchecked(said);
            if (unsure != null && GitHub && _uncheckedPushes < 1 && _publicSearches < 10 && !HasFiles(said))
            {
                _uncheckedPushes++;
                return new Step
                {
                    Message = "You are not certain of: " + unsure + "\nDon't guess. Look each one up now: first in the user's own code (search_code, class_api) if it could be there, " +
                              "then with github_search (language \"" + CodeLang.Name(Language) + "\", the exact call as you would write it) in at least two public repos. " +
                              "What you still can't confirm: use something you did see instead. You have " + UncheckedSteps + " steps for this. Then say READY TO WRITE.",
                    Note = "(not sure of: " + (unsure.Length > 160 ? unsure.Substring(0, 160) + "..." : unsure) + " - looking it up in public code first)",
                };
            }
            // it may have written the files already: that's the answer
            if (HasFiles(said) || Kind == TaskKind.Question || (Kind == TaskKind.Other || Kind == TaskKind.Unknown) && !LooksLikeReady(said))
            {
                Current = Phase.Done;
                return new Step { Note = missing.Count > 0 ? "(writing without: " + string.Join("; ", missing) + ")" : null };
            }
            Current = Phase.Write;
            return new Step
            {
                Message = "State 3 WRITE: write the answer now. Every file complete, first line to last: " + CodeLang.BlockRule(Language) + ". " +
                          (FixesComponent ? "Change only what the WRONG lines and the task need." : "Use what you read: copy the sample's structure and the user's own style." + (Closest != null ? " What " + Closest + " solves already, do it that way." : "")) + GameCMakeNote + ComponentNote,
                Note = "── state 3: WRITE ──" + (missing.Count > 0 ? " (without: " + string.Join("; ", missing) + ")" : ""),
            };
        }

        private Step Write(string said)
        {
            bool needsFiles = Kind is TaskKind.EditorPlugin or TaskKind.GameComponent or TaskKind.CSharp or TaskKind.Lua or TaskKind.Web || Kind == TaskKind.Edit && InWorkFolder;
            if (needsFiles && !HasFiles(said) && !Edits.HasEdits(said) && _writeNudges++ < 1)
                return new Step { Message = "That has no files. Write every file now, complete: " + CodeLang.BlockRule(Language) + "." };
            // a new C# program can't be built without its project file
            if (Kind == TaskKind.CSharp && !InWorkFolder && _reads.All(r => !r.EndsWith(".csproj", StringComparison.OrdinalIgnoreCase) && !r.StartsWith("csharp:", StringComparison.OrdinalIgnoreCase)) &&
                !Regex.IsMatch(said, @"<Project\b") && _writeNudges++ < 1)
                return new Step
                {
                    Message = "The .csproj is missing: without it the program can't be built. Send the whole answer again, every .cs file AND the project file (" + CodeLang.BlockRule(Lang.CSharp) + ").",
                    Note = "(no .csproj: asking for it)",
                };
            // a new page that asks for files the answer doesn't have (js/enemy.js) can't run
            if (Language == Lang.Web && Kind != TaskKind.Question && !InWorkFolder && !_reads.Any(r => WebBuild.IsWeb(r) && !r.StartsWith("library:", StringComparison.OrdinalIgnoreCase)) && _missingPushes < 2)
            {
                var files = WebBuild.FilesIn(_kept == null ? said : _kept + "\n\n" + said);
                var missing = WebBuild.Missing(files);
                if (files.Count > 0 && WebBuild.Page(files.Select(f => f.name)) == null) missing.Insert(0, "index.html (the page itself)");
                if (missing.Count > 0)
                {
                    _missingPushes++;
                    _kept = _kept == null ? said : _kept + "\n\n" + said;      // the files that are there stay; only the missing ones come now
                    return new Step
                    {
                        Message = "Files are missing, so the page can't run:\n- " + string.Join("\n- ", missing) + "\nThe files you sent are kept. Send ONLY the missing ones now, complete: " + CodeLang.BlockRule(Lang.Web) +
                                  ". They must export exactly what your other files import. (A picture or sound file can't be made: then send the file that asks for it again, without it.)",
                        Note = "(files missing: " + string.Join(", ", missing.Select(m => m.Split(" (")[0])) + ": asking for them)",
                    };
                }
            }
            Current = Phase.Done;
            return new Step();
        }

        private int _missingPushes;
        private string _kept;

        /// <summary>This run works on files in the work folder (the user named it now, or the agent read from it).</summary>
        private bool InWorkFolder => WorkFolder.Active && (WorkFolder.NamedNow || _reads.Any(r => r.StartsWith("work:", StringComparison.OrdinalIgnoreCase) || WorkFolder.Contains(r)));

        /// <summary>The reads still missing before an editor plugin / component may be written.</summary>
        public List<string> MissingReads()
        {
            var missing = new List<string>();
            if (InWorkFolder) return missing;   // the user's own files are the example
            if (Kind == TaskKind.EditorPlugin)
            {
                if (!_reads.Any(r => r.StartsWith("library:", StringComparison.OrdinalIgnoreCase) && r.IndexOf("SampleEditorPlugin", StringComparison.OrdinalIgnoreCase) >= 0))
                    missing.Add("the sample editor plugin (library:Cryengine/EditorPlugins/SampleEditorPlugin.md)");
                if (!_reads.Any(r => r.StartsWith("engine:", StringComparison.OrdinalIgnoreCase) && r.IndexOf("Sandbox/Plugins/", StringComparison.OrdinalIgnoreCase) >= 0))
                    missing.Add("one of your own editor plugins (engine:Code/Sandbox/Plugins/EditorSimple...)");
            }
            else if (Kind == TaskKind.GameComponent)
            {
                if (!_reads.Any(r => r.StartsWith("library:", StringComparison.OrdinalIgnoreCase) && r.IndexOf("Components/Sample", StringComparison.OrdinalIgnoreCase) >= 0))
                    missing.Add("the sample component (library:Cryengine/Components/SampleRotator.md)");
                if (Closest == null && !_reads.Any(r => r.StartsWith("game:", StringComparison.OrdinalIgnoreCase)))
                    missing.Add("one of your own components that does something similar (game:Components/...)");
            }
            else if ((Kind is TaskKind.CSharp or TaskKind.Lua or TaskKind.Web) && _examples == 0 && _reads.Count == 0)
                missing.Add("a tested " + CodeLang.Name(Language) + " example (code_library(\"" + CodeLang.Name(Language) + " ...\") or knowledge(\"" + CodeLang.Name(Language) + " ...\"))");
            return missing;
        }

        // ---------------------------------------------------------
        //  helpers (public for tests)
        // ---------------------------------------------------------
        private static readonly Regex CardLine = new(@"^[ \t>*_-]*\**(TASK|KIND|NAME|UNSURE)\**[ \t]*:[ \t]*\**[ \t]*(.*?)[ \t*]*$",
            RegexOptions.Multiline | RegexOptions.IgnoreCase);

        public static (string task, string kind, string name, string unsure, string text)? ParseCard(string said)
        {
            var d = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            foreach (Match m in CardLine.Matches(said ?? ""))
                if (!d.ContainsKey(m.Groups[1].Value)) d[m.Groups[1].Value] = m.Groups[2].Value.Trim();
            if (!d.TryGetValue("TASK", out var task) || task.Length == 0) return null;
            d.TryGetValue("KIND", out var kind);
            d.TryGetValue("NAME", out var name);
            d.TryGetValue("UNSURE", out var unsure);
            string text = "TASK: " + task + "\nKIND: " + (kind ?? "?") + "\nNAME: " + (name ?? "-") + "\nUNSURE: " + (unsure ?? "nothing");
            return (task, kind ?? "", name ?? "", unsure ?? "nothing", text);
        }

        public static TaskKind KindOf(string kind)
        {
            string k = (kind ?? "").ToLowerInvariant();
            k = Regex.Replace(k, @"\(.*$", "").Trim();   // "question (diagram of an existing component)" is a question
            if (k.Contains("edit") && k.Contains("existing")) return TaskKind.Edit;
            if (Regex.IsMatch(k, @"c\s?#|csharp|winforms|\.net\b")) return TaskKind.CSharp;
            if (Regex.IsMatch(k, @"\blua\b")) return TaskKind.Lua;
            if (Regex.IsMatch(k, @"\bweb|\bhtml|javascript|\bjs\b|three\.?js|\bbrowser\b")) return TaskKind.Web;
            if (k.Contains("plugin")) return TaskKind.EditorPlugin;
            if (k.Contains("component")) return TaskKind.GameComponent;
            if (k.Contains("edit")) return TaskKind.Edit;
            if (k.Contains("question")) return TaskKind.Question;
            return k.Length == 0 ? TaskKind.Unknown : TaskKind.Other;
        }

        /// <summary>The UNSURE line offers choices: "A) ... B) ..." / "(A) ... (B) ...".</summary>
        public static bool HasChoices(string s) =>
            Regex.IsMatch(s ?? "", @"(^|[\s(])\(?A\)") && Regex.IsMatch(s ?? "", @"(^|[\s(])\(?B\)");

        /// <summary>The choices of an UNSURE line: letter + text.</summary>
        public static List<(string letter, string text)> Choices(string s) =>
            Regex.Matches(s ?? "", @"(?:^|(?<=[\s(]))\(?([A-H])\)\s*(.*?)(?=(?:\s+(?:or\s+)?\(?[A-H]\)\s)|$)", RegexOptions.Singleline)
                 .Select(m => (m.Groups[1].Value, m.Groups[2].Value.Trim().TrimEnd(',', ';'))).ToList();

        /// <summary>"b", "B)", "option b", "a and c", "both" -> the text of those choices; null when the reply says anything else.</summary>
        public static string Picked(string reply, List<(string letter, string text)> options)
        {
            string r = Regex.Replace((reply ?? "").Trim().ToUpperInvariant(), @"[\s.!)(]+", " ").Trim();
            r = Regex.Replace(r, @"^(OPTION|CHOICE|JUST|ONLY) | (PLEASE|THANKS)$", "").Trim();
            List<string> want;
            if (options.Count == 2 && r is "BOTH" or "A AND B" or "A+B") want = new List<string> { "A", "B" };
            else if (Regex.IsMatch(r, @"^[A-H](( ?(,|&|\+|AND) ?| )[A-H])*$")) want = Regex.Matches(r, @"\b[A-H]\b").Select(m => m.Value).Distinct().ToList();
            else return null;
            var hit = options.Where(o => want.Contains(o.letter)).ToList();
            return hit.Count == want.Count && hit.Count > 0 ? string.Join(" AND ", hit.Select(o => o.letter + ") " + o.text)) : null;
        }

        public static bool IsNothing(string s)
        {
            string t = Regex.Replace((s ?? "").Trim().ToLowerInvariant(), @"[\s.!*_`]+", " ").Trim();
            return t.Length == 0 || t == "-" || t == "nothing" || t == "none" || t == "no" || t == "n/a" || t.StartsWith("nothing ");
        }

        public static bool IsYes(string reply)
        {
            string r = (reply ?? "").Trim().ToLowerInvariant();
            return r.Length <= 40 && Regex.IsMatch(r, @"^(y|yes|yeah|yep|yup|right|correct|ok|okay|sure|exactly|that'?s right|that'?s it|go|go ahead|do it|perfect|good)\b[\s.!,]*(please|thanks|thank you)?[\s.!]*$");
        }

        private static bool HasFiles(string said) =>
            Regex.IsMatch(said ?? "", @"```[^\n]*\n[ \t]*(?://|#|--|<!--|/\*)[ \t]*(?:file[ \t]*(?:name)?[ \t]*:[ \t]*)?[\w\-./\\]+\.(?:h|hpp|cpp|c|inl|txt|cs|csproj|lua|xml|json|js|mjs|html?|css)\b", RegexOptions.IgnoreCase);

        /// <summary>What the agent listed on its UNCHECKED line; null when there is no such line or it says nothing.</summary>
        public static string Unchecked(string said)
        {
            var m = Regex.Match(said ?? "", @"^[ \t>*_-]*\**UNCHECKED\**[ \t]*:[ \t]*\**[ \t]*(.*(?:\n[ \t]*[-*][ \t]+.+)*)", RegexOptions.Multiline | RegexOptions.IgnoreCase);
            if (!m.Success) return null;
            string t = Regex.Replace(m.Groups[1].Value, @"\s*\n[ \t]*[-*][ \t]+", "; ").Trim(' ', ';', '*', '\t', '\r');
            return IsNothing(t) ? null : t;
        }

        private static bool LooksLikeReady(string said) => Regex.IsMatch(said ?? "", @"\bREADY\s+TO\s+WRITE\b", RegexOptions.IgnoreCase);
    }
}

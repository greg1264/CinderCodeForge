// CinderCode Forge - Copyright (C) 2026 Gform
// SPDX-License-Identifier: GPL-3.0-or-later. Additional terms (keep the credit, mark changes): see NOTICE.md

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;

namespace CppSnippetPad
{
    /// <summary>
    /// The Agent: Qwen4 works on a task in steps. Each step it can call tools (search the user's code, read part of a file,
    /// look up a class, read the guide...); the app runs them and sends the results back, until the model answers
    /// without calling a tool, or the step limit is reached. Read only for now: it can't change files.
    /// Callbacks are called from a background thread: the AI tab posts them to the window.
    /// </summary>
    internal sealed class AgentRunner
    {
        public int MaxSteps = 25;
        /// <summary>The state machine (understand, research, write). Null: the agent answers when it likes (fix runs).</summary>
        public AgentPhases Phases;
        /// <summary>The task's language when there are no phases (fix runs).</summary>
        public Lang Language = Lang.Cpp;

        public Action<int> StepStarted;                    // step number (a new model turn)
        public Action<string> Thinking;                    // thinking piece
        public Action<string> Answer;                      // answer piece (text the model writes, also between tool calls)
        public Action<int, string, string> ToolStarted;    // step, tool name, short argument text
        public Action<int, string, string> ToolDone;       // step, tool name, full result (first line = summary)
        public Action<string> Note;                        // app notes (room running out, step limit...)
        public Func<string, CancellationToken, Task<string>> AskUser;

        /// <summary>
        /// Dual mode: a second model checks each step in the background (step, what the model wrote, its calls with results).
        /// Returns the findings that survived the app's checks, as one-line notes. Null = no monitor.
        /// </summary>
        public Func<int, string, List<(string name, string args, string result)>, CancellationToken, Task<List<string>>> ReviewStep;
        /// <summary>
        /// This run has to look on GitHub before it answers (Build &amp; fix: a compiler error is still there after a fix). An answer without a
        /// github_search is sent back once; it may then keep that answer with "NO CHANGE".
        /// </summary>
        public bool MustSearch;

        /// <summary>Looks at the final answer: what is wrong with it (sent back once), or null. CombineAnswers puts the first answer and the files sent again together.</summary>
        public Func<string, string> CheckAnswer;
        /// <summary>
        /// The most look-ups this run may make (0 = no limit). Reviews have one (2.56): on 2026-12-27 a review spent all its 16 steps on 31 look-ups, nearly all "does this name
        /// exist", which the app had checked already, and had no steps left to read the code.
        /// </summary>
        public int MaxLookups;
        public Func<string, string, string> CombineAnswers;

        /// <summary>Monitor notes as they are passed to the model (for the window and the log).</summary>
        public Action<int, List<string>> ReviewDelivered;
        public int ReviewWaitSeconds = 150;     // how long the final answer waits for checks still running

        /// <summary>The model's text from the last step (the final answer when it finished normally).</summary>
        public string FinalAnswer { get; private set; } = "";
        public bool HitLimit { get; private set; }
        public int StepsUsed { get; private set; }
        /// <summary>The answer was cut off at the length limit and goes on: the number of the part being written now.</summary>
        public Action<int> NextPart;
        private const int TurnTokens = 16384;     // one turn: thinking + answer together

        private sealed class ToolMessage
        {
            public Dictionary<string, object> Msg;
            public int Step;
            public bool Shortened;
        }

        /// <summary>pictures: data URLs sent with the task as images (needs the server's Picture input), or null.</summary>
        public async Task RunAsync(LlamaServer server, LlamaServer.Sampling sampling, string system, string task,
                                   string effort, CancellationToken ct, IReadOnlyList<string> pictures = null)
        {
            int ctx = (int)Math.Max(8192, server.ContextSize);
            var tools = AgentTools.Definitions();
            var messages = server.FirstMessages(system, task, pictures);   // no system message for DeepSeek-R1 distills
            var toolMsgs = new List<ToolMessage>();
            var reviews = new List<(int step, Task<List<string>> task)>();   // monitor checks still to pass on
            var reviewCancels = new List<CancellationTokenSource>();             // so dropped / leftover checks stop at once
            bool reviewRoundDone = false;      // the one extra round for notes that came in after the final answer
            bool noThinking = false;            // the next turn: the last one spent all its room on thinking
            int longThoughts = 0;
            int emptyTurns = 0;                 // turns that ended with no answer text and no tool call (asked again, at most 2)
            string answerBeforeReview = null;  // that answer, kept when the model says NO CHANGE
            bool reviewBroken = false;
            int lastPrompt = (system.Length + task.Length) / 3 + 2500 + (pictures?.Count ?? 0) * 1000;   // tool list ~2000, a picture ~1000
            bool forceAnswer = false;
            bool lookedAtHome = GitHubCode.AskedFor(Phases?.Task ?? task);   // public GitHub code comes after a look in the user's own code
            int githubCalls = 0;
            if (MustSearch) lookedAtHome = true;
            string answerBeforeSearch = null;   // the answer sent back because of MustSearch
            string answerBeforeCheck = null;    // the answer CheckAnswer sent back
            int maxSteps = MaxSteps;
            int noHits = 0;            // searches that found nothing
            int lookups = 0, closedTurns = 0;      // against MaxLookups; turns with only refused calls
            bool askHeld = false;      // a technical question to the user was held back once, for a look on GitHub first

            try
            {
            for (int step = 1; ; step++)
            {
                ct.ThrowIfCancellationRequested();
                StepsUsed = step;
                // still researching when the steps run out: a few more turns, only to write (2026-12-24: its last word was "READY TO WRITE", with no code)
                if (!forceAnswer && Phases != null && (step > maxSteps ? Phases.OutOfSteps() : Phases.LookupsOver()) is { } write)
                {
                    if (step > maxSteps)
                    {
                        maxSteps = step + 4;
                        Note?.Invoke("(step limit of " + MaxSteps + " reached)\n");
                    }
                    Note?.Invoke(write.Note + "\n");
                    messages.Add(new Dictionary<string, object> { ["role"] = "user", ["content"] = write.Message });
                    lastPrompt += write.Message.Length / 3 + 20;
                }
                bool lastChance = forceAnswer || step > maxSteps;
                if (step > maxSteps && !forceAnswer)
                {
                    Note?.Invoke("(step limit of " + MaxSteps + " reached: asking for the answer now)\n");
                    messages.Add(new Dictionary<string, object> { ["role"] = "user", ["content"] =
                        "You have used all your steps. Stop looking things up and give your answer now, with what you found. " +
                        "Say clearly what you could not check." });
                }

                // room: shorten old tool results when the conversation gets big, then ask for the answer
                if (lastPrompt > ctx * 0.65) ShortenOld(toolMsgs, step);
                // a question that has used its research steps answers now, with no more tools
                if (!lastChance && Phases != null && Phases.AnswerNow())
                {
                    forceAnswer = lastChance = true;
                    Note?.Invoke("\n(question: research steps used, answering now)\n");
                    messages.Add(new Dictionary<string, object> { ["role"] = "user", ["content"] =
                        "That's enough research for this question. Answer it now with what you found (no more tools)." });
                }
                if (!lastChance && lastPrompt > ctx * 0.85)
                {
                    forceAnswer = lastChance = true;
                    Note?.Invoke("(the context is almost full: asking for the answer now)\n");
                    messages.Add(new Dictionary<string, object> { ["role"] = "user", ["content"] = Phases?.OutOfSteps() is { } full ? full.Message.Replace("You have used all your steps.", "The context is almost full.") :
                        "The context is almost full. Stop looking things up and give your answer now, with what you found. " +
                        "Say clearly what you could not check." });
                }

                // monitor notes that are ready go in before this step (the model checks them itself)
                if (!lastChance) DeliverReviews(reviews, messages, false, ref reviewBroken);

                int room = ctx - lastPrompt - 256;
                int maxTokens = Math.Clamp(room, 512, TurnTokens);
                StepStarted?.Invoke(step);

                var state = new LlamaServer.AgentState();
                var content = new StringBuilder();
                var thoughts = new StringBuilder();
                var show = new LineHold(t => Answer?.Invoke(t));      // code goes to the window in whole lines, so a cut line never shows
                await foreach (var (reasoning, text) in server.AgentStreamAsync(messages, lastChance ? null : tools, sampling, maxTokens, state, ct, effort, noThinking))
                {
                    if (reasoning.Length > 0) { thoughts.Append(reasoning); Thinking?.Invoke(reasoning); }
                    if (text.Length > 0) { content.Append(text); show.Add(text); }
                }
                noThinking = false;
                ct.ThrowIfCancellationRequested();
                if (state.PromptTokens > 0) lastPrompt = state.PromptTokens + state.CompletionTokens;
                else lastPrompt += (content.Length + state.ToolCalls.Sum(c => c.Arguments.Length)) / 3 + 50;

                string said = content.ToString();
                if (state.ToolCalls.Count == 0 && !state.HitLength) said = CodeEnds.AddFences(said);     // files without their ``` lines
                FinalAnswer = Phases?.Whole(said) ?? said;
                if (!state.HitLength) show.Flush();
                else
                {
                    int used = state.PromptTokens > 0 ? state.PromptTokens : lastPrompt;      // the thinking doesn't go into the next request
                    if (said.Trim().Length == 0 || state.ToolCalls.Count > 0)
                    {
                        // nothing usable yet: the thinking (or half a tool call) took all the room
                        state.ToolCalls.Clear();
                        if (++longThoughts > 2 || ctx - used < 3000)
                        {
                            HitLimit = true;
                            Note?.Invoke("\n(the length limit was reached while still thinking, so there is no answer. A larger Context in the llama-server window, or a smaller task, helps)\n");
                            return;
                        }
                        Note?.Invoke("\n(all the room of this turn went into thinking: asking for the answer without more thinking)\n");
                        string tail = thoughts.ToString();
                        if (tail.Length > 6000) tail = "..." + tail.Substring(tail.Length - 6000);
                        string push = "You used all the room of this turn for thinking, before you wrote your answer. Don't think it over again. This is how your thinking ended:\n<notes>\n" + tail.Trim() +
                                      "\n</notes>\nNow do the next thing right away: " + (lastChance ? "write your answer, every file complete." : "call the tool you need, or write your answer, every file complete.");
                        messages.Add(new Dictionary<string, object> { ["role"] = "user", ["content"] = push });
                        lastPrompt = used + push.Length / 3 + 20;
                        noThinking = true;
                        continue;
                    }

                    // the answer itself was cut: it goes on in the next part, and the parts are put together here
                    var parts = new AnswerParts(said);
                    bool cut = true;
                    for (int part = 2; cut && part <= AnswerParts.MaxParts; part++)
                    {
                        string ask = parts.Ask();
                        int need = used + (parts.Text.Length + ask.Length) / 3 + 50;
                        if (ctx - need < 6000) { ShortenOld(toolMsgs, step + 3); need = used = Math.Min(used, messages.Sum(MessageLength) / 3 + 2500) + (parts.Text.Length + ask.Length) / 3 + 50; }
                        int left = Math.Min(TurnTokens, ctx - need - 256);
                        if (left < 1000) { Note?.Invoke("\n(the context is full)\n"); break; }
                        NextPart?.Invoke(part);
                        int had = parts.Text.Length;
                        // tools stay in the request: without them the server would have to read the whole conversation again
                        var next = new LlamaServer.AgentState();
                        var with = new List<object>(messages)
                        {
                            new Dictionary<string, object> { ["role"] = "assistant", ["content"] = parts.Text },
                            new Dictionary<string, object> { ["role"] = "user", ["content"] = ask },
                        };
                        parts.StartPart();
                        show = new LineHold(t => Answer?.Invoke(t), parts.InBlock);
                        await foreach (var (reasoning, text) in server.AgentStreamAsync(with, lastChance ? null : tools, sampling, left, next, ct, effort, noThinking: true))
                        {
                            if (reasoning.Length > 0) Thinking?.Invoke(reasoning);
                            if (text.Length > 0) show.Add(parts.Add(text));
                        }
                        ct.ThrowIfCancellationRequested();
                        cut = next.HitLength;
                        show.Add(parts.EndPart(cut));
                        if (!cut) show.Flush();
                        if (next.PromptTokens > 0) used = next.PromptTokens - (had + ask.Length) / 3;      // what the conversation without this answer takes
                        if (cut && parts.Text.Length <= had) break;                                         // no whole line more: it doesn't get on
                    }
                    said = cut ? parts.Text : CodeEnds.AddFences(parts.Text);
                    FinalAnswer = Phases?.Whole(said) ?? said;
                    lastPrompt = used + said.Length / 3 + 50;
                    if (cut)
                    {
                        HitLimit = true;
                        Note?.Invoke("\n(the answer was cut off at the length limit)\n");
                        return;
                    }
                }
                var calls = state.ToolCalls.Where(c => !string.IsNullOrWhiteSpace(c.Name)).ToList();
                int namelessCalls = state.ToolCalls.Count - calls.Count;
                if (calls.Count > 0 && !lastChance && Phases != null && Phases.CardComesFirst(said) && calls.All(c => c.Name != "ask_user"))
                {
                    Note?.Invoke("\n(task card first, the look-ups come after it)\n");
                    calls.Clear();
                }
                if (calls.Count == 0 && said.Trim().Length == 0 && answerBeforeReview == null && emptyTurns < 2)
                {
                    // the turn ended with only thinking (or a broken tool call): that is not an answer, ask again
                    // (seen 2026-12-22: after ask_user "Let me write the 7 files" -> empty turn -> run ended with no code)
                    emptyTurns++;
                    Note?.Invoke("\n(the model ended its turn with no answer" + (namelessCalls > 0 ? " and a tool call with no name" : "") +
                                 ": asking it again)\n");
                    messages.Add(new Dictionary<string, object> { ["role"] = "user", ["content"] =
                        "Your last turn had no answer text" + (namelessCalls > 0 ? " and a tool call with no tool name" : "") +
                        " (only thinking). Don't stop there: " +
                        (lastChance ? "write your full answer now" : "call a tool if you still need one, otherwise write your full answer now") +
                        ", every file complete in its own code block, outside your thinking." });
                    lastPrompt += 80;
                    continue;
                }
                if (answerBeforeReview != null && (calls.Count == 0 || lastChance))
                {
                    // after the extra round: "NO CHANGE" keeps the answer it gave before the notes
                    if (said.TrimStart().StartsWith("NO CHANGE", StringComparison.OrdinalIgnoreCase) || said.Trim().Length == 0)
                        FinalAnswer = answerBeforeReview;
                    answerBeforeReview = null;
                }
                if (calls.Count == 0 && !lastChance && !reviewRoundDone && ReviewStep != null && reviews.Count > 0 && said.Trim().Length > 0)
                {
                    // final answer: wait for the checks still running; notes that turn up get ONE more round
                    Note?.Invoke("\n(monitor: waiting for the last step checks...)\n");
                    var pending = reviews.Select(r => (Task)r.task).ToArray();
                    await Task.WhenAny(Task.WhenAll(pending), Task.Delay(TimeSpan.FromSeconds(ReviewWaitSeconds), ct));
                    ct.ThrowIfCancellationRequested();
                    messages.Add(new Dictionary<string, object> { ["role"] = "assistant", ["content"] = said });
                    int before = messages.Count;
                    DeliverReviews(reviews, messages, true, ref reviewBroken);
                    reviews.Clear();   // checks still running after the wait are dropped...
                    CancelAll(reviewCancels);   // ...and stopped, so the final code check doesn't queue behind them
                    if (messages.Count > before)
                    {
                        reviewRoundDone = true;
                        answerBeforeReview = said;
                        lastPrompt += said.Length / 3 + 400;
                        continue;      // the model looks at the notes (it may use tools again)
                    }
                    messages.RemoveAt(messages.Count - 1);
                }
                if (calls.Count == 0 && !lastChance && MustSearch && GitHubCode.Enabled && githubCalls == 0 && answerBeforeSearch == null && said.Trim().Length > 0)
                {
                    answerBeforeSearch = said;
                    string push = "You didn't look on GitHub, and your last fix didn't solve these errors. Call github_search now with the public API name in the error " +
                                  "(language \"" + CodeLang.Name(Phases?.Language ?? Language) + "\"; never the user's own names) and compare how real code uses it. Then send the corrected files whole, " +
                                  "or just NO CHANGE if what you sent is right. If the errors are only about the user's own names or a typing mistake, GitHub can't help: say NO CHANGE.";
                    Note?.Invoke("\n(the same errors again: looking on GitHub before this fix is used)\n");
                    messages.Add(new Dictionary<string, object> { ["role"] = "assistant", ["content"] = said });
                    messages.Add(new Dictionary<string, object> { ["role"] = "user", ["content"] = push });
                    lastPrompt += (said.Length + push.Length) / 3 + 20;
                    continue;
                }
                if (answerBeforeSearch != null && (calls.Count == 0 || lastChance) &&
                    (said.Trim().Length == 0 || said.TrimStart().StartsWith("NO CHANGE", StringComparison.OrdinalIgnoreCase) || !said.Contains("```")))
                    FinalAnswer = answerBeforeSearch;   // it kept its fix (or only talked): the files it sent before the search count
                // state machine: a turn with text and no tool calls may only be a step (task card, READY TO WRITE): the app decides
                if (calls.Count == 0 && !lastChance && Phases != null && Phases.Current != AgentPhases.Phase.Done && said.Trim().Length > 0)
                {
                    var next = await Phases.OnFinalText(said, AskUser == null ? null : q => AskUser(q, ct));
                    if (next.Note != null) Note?.Invoke("\n" + next.Note + "\n");
                    if (next.Message != null)
                    {
                        messages.Add(new Dictionary<string, object> { ["role"] = "assistant", ["content"] = said });
                        messages.Add(new Dictionary<string, object> { ["role"] = "user", ["content"] = next.Message });
                        lastPrompt += (said.Length + next.Message.Length) / 3 + 20;
                        continue;
                    }
                }
                if (answerBeforeCheck != null && (calls.Count == 0 || lastChance))
                    FinalAnswer = said.Contains("```") && CombineAnswers != null ? CombineAnswers(answerBeforeCheck, said) : answerBeforeCheck;
                else if (calls.Count == 0 && !lastChance && CheckAnswer != null && !string.IsNullOrWhiteSpace(FinalAnswer) && CheckAnswer(FinalAnswer) is string wrong)
                {
                    answerBeforeCheck = FinalAnswer;
                    var unreal = Regex.Matches(wrong, @"^- .*?: (\w+)\(\) doesn't exist", RegexOptions.Multiline).Select(m => m.Groups[1].Value).ToList();
                    if (unreal.Count > 0) Note?.Invoke("\n(functions that don't exist in your engine or game: " + string.Join(", ", unreal) + ". Back to the agent once)\n");
                    if (unreal.Count == 0 || wrong.StartsWith("Before your files", StringComparison.Ordinal)) Note?.Invoke("\n(not saved like this: files with something missing go back to the agent once)\n");
                    messages.Add(new Dictionary<string, object> { ["role"] = "assistant", ["content"] = said });
                    messages.Add(new Dictionary<string, object> { ["role"] = "user", ["content"] = wrong });
                    lastPrompt += (said.Length + wrong.Length) / 3 + 20;
                    continue;
                }
                if (calls.Count == 0 || lastChance)
                {
                    if (string.IsNullOrWhiteSpace(FinalAnswer))
                        Note?.Invoke("\n(the model gave no answer text - look in the thinking panel: it may have written the files there)\n");
                    return;   // answered (or no more tools allowed)
                }

                // the model's turn, with its tool calls, goes back into the conversation
                var assistant = new Dictionary<string, object>
                {
                    ["role"] = "assistant",
                    ["content"] = said,
                    ["tool_calls"] = calls.Select(c => (object)new Dictionary<string, object>
                    {
                        ["id"] = c.Id,
                        ["type"] = "function",
                        ["function"] = new Dictionary<string, object> { ["name"] = c.Name, ["arguments"] = ValidJson(c.Arguments.ToString()) },
                    }).ToList(),
                };
                messages.Add(assistant);

                var stepCalls = new List<(string name, string args, string result)>();
                bool allRefused = true;
                foreach (var call in calls)
                {
                    ct.ThrowIfCancellationRequested();
                    string args = call.Arguments.ToString();
                    ToolStarted?.Invoke(step, call.Name, ShortArgs(args));
                    string result;
                    if (Phases is { LookupsClosed: true }) result = AgentPhases.NoMoreLookups;      // the tools stay in the request (the server's prompt cache), but they are closed
                    else if (MaxLookups > 0 && call.Name != "ask_user" && ++lookups > MaxLookups)
                        result = "ERROR: no more look-ups in this step (" + MaxLookups + " used). Go on with the code and what you found, and write your answer now. What you couldn't check: one line in your words.";
                    else if (call.Name == "ask_user")
                    {
                        string q = ArgOf(args, "question") ?? args;
                        string refused = null;
                        if (GitHubCode.Enabled && githubCalls == 0 && !askHeld && GitHubCode.Technical(q))
                        {
                            // the user's rule (2026-12-23): search GitHub on its own before asking him a technical question
                            askHeld = true;
                            lookedAtHome = true;
                            refused = "NOT SHOWN TO THE USER YET. Try to answer it yourself first:\n" +
                                      "- How something is called, written or normally done: github_search it now (language \"" + CodeLang.Name(Phases?.Language ?? Language) +
                                      "\", only public API names, never the user's own names), then go on with what you find.\n" +
                                      "- Where one of the user's own files is: search_code / find_files in every folder you can see (csharp: has the C# programs made here). GitHub can't know that.\n" +
                                      "Ask the user only what nobody else can tell you: what he wants, or a file you really can't find. If that is what this is, call ask_user again, with a short question.";
                            Note?.Invoke("(before asking you: looking for the answer itself, on GitHub too)\n");
                        }
                        refused ??= Phases?.OnAskUser(q);   // at most 2 questions while understanding
                        if (refused != null) result = refused;
                        else
                        {
                            string reply = AskUser != null ? await AskUser(q, ct) : null;
                            result = string.IsNullOrWhiteSpace(reply) ? "The user didn't answer. Carry on with your best guess and say what you assumed."
                                                                      : "The user answered: " + reply.Trim();
                        }
                    }
                    else if (GitHubCode.IsTool(call.Name) && GitHubCode.Enabled && !lookedAtHome)
                        result = "ERROR: look in the user's own code first (search_code, class_api, guide, knowledge or code_library). " +
                                 "If that doesn't tell you, call " + call.Name + " again.";
                    else if (GitHubCode.IsTool(call.Name) && ++githubCalls > GitHubCode.MaxCallsPerRun)
                        result = "ERROR: no more GitHub look-ups in this task (" + GitHubCode.MaxCallsPerRun + " used). Go on with what you found, and say what you couldn't check.";
                    else
                    {
                        GitHubCode.TaskLanguage = Phases?.Language ?? Language;
                        result = await Task.Run(() => AgentTools.Run(call.Name, args, ct), ct);
                        if (!GitHubCode.IsTool(call.Name) && !result.StartsWith("ERROR", StringComparison.Ordinal)) lookedAtHome = true;
                    }
                    if (MaxLookups == 0 || lookups <= MaxLookups || call.Name == "ask_user") allRefused = false;
                    if (MaxLookups > 0 && lookups == MaxLookups && call.Name != "ask_user") result += "\n(That was the last look-up of this step. Now the code itself, then your answer.)";
                    ToolDone?.Invoke(step, call.Name, result);
                    // guessing names (2026-12-25: 13 searches for EEID_RESET and the like, a name that doesn't exist)
                    if (Regex.IsMatch(result, @"^0 (hits|files)\b") && ++noHits % 4 == 0)
                        result += "\n(" + noHits + " searches found nothing so far. Don't guess more names for the same thing: go by the code you have, and say in one line what you couldn't check.)";
                    Phases?.OnToolDone(call.Name, args, result);
                    var msg = new Dictionary<string, object>
                    {
                        ["role"] = "tool",
                        ["tool_call_id"] = call.Id,
                        ["name"] = call.Name,
                        ["content"] = result,
                    };
                    messages.Add(msg);
                    toolMsgs.Add(new ToolMessage { Msg = msg, Step = step });
                    lastPrompt += result.Length / 3 + 20;
                    stepCalls.Add((call.Name, args, result));
                }

                if (allRefused && ++closedTurns >= 2 && !lastChance)
                {   // it keeps asking: the next turn has no tools
                    forceAnswer = true;
                    Note?.Invoke("(look-ups used up: asking for the answer now)\n");
                    messages.Add(new Dictionary<string, object> { ["role"] = "user", ["content"] = "There are no look-ups left. Write your answer now, with what you have." });
                }

                // dual mode: the monitor checks this step in the background while the model goes on
                if (ReviewStep != null && !reviewBroken)
                {
                    int s0 = step;
                    string said0 = said;
                    var cts = CancellationTokenSource.CreateLinkedTokenSource(ct);
                    reviewCancels.Add(cts);
                    var rt = cts.Token;
                    reviews.Add((s0, Task.Run(() => ReviewStep(s0, said0, stepCalls, rt), rt)));
                }
            }
            }
            finally { CancelAll(reviewCancels); }   // the run is over: no check keeps the CPU busy
        }

        private static int MessageLength(object m) =>
            m is Dictionary<string, object> d ? (d.TryGetValue("content", out var c) && c is string s ? s.Length : 3000) + (d.ContainsKey("tool_calls") ? 300 : 0) : 0;

        /// <summary>Passes text on to the window: words as they come, but inside a ``` block only whole lines.</summary>
        private sealed class LineHold
        {
            private readonly Action<string> _to;
            private readonly StringBuilder _line = new();
            private bool _code;
            private int _sent;       // how much of this line is out already
            public LineHold(Action<string> to, bool inCode = false) { _to = to; _code = inCode; }

            public void Add(string text)
            {
                if (string.IsNullOrEmpty(text)) return;
                var go = new StringBuilder();
                foreach (char c in text)
                {
                    _line.Append(c);
                    if (c != '\n') continue;
                    go.Append(_line.ToString(_sent, _line.Length - _sent));
                    if (_line.ToString().TrimStart().StartsWith("```", StringComparison.Ordinal)) _code = !_code;
                    _line.Clear(); _sent = 0;
                }
                if (!_code && _line.Length > _sent && !"```".StartsWith(_line.ToString().Trim(), StringComparison.Ordinal))
                { go.Append(_line.ToString(_sent, _line.Length - _sent)); _sent = _line.Length; }
                if (go.Length > 0) _to(go.ToString());
            }

            public void Flush() { if (_line.Length > _sent) _to(_line.ToString(_sent, _line.Length - _sent)); _line.Clear(); _sent = 0; }
        }

        private static void CancelAll(List<CancellationTokenSource> list)
        {
            foreach (var c in list) { try { c.Cancel(); } catch { } }
            list.Clear();
        }

        private readonly HashSet<string> _passedOn = new(StringComparer.Ordinal);

        /// <summary>Passes finished monitor checks to the model. final: the model has answered, so it is told how to reply.</summary>
        private void DeliverReviews(List<(int step, Task<List<string>> task)> reviews, List<object> messages, bool final, ref bool broken)
        {
            var notes = new List<(int step, string note)>();
            for (int i = reviews.Count - 1; i >= 0; i--)
            {
                var (st, t) = reviews[i];
                if (!t.IsCompleted) continue;
                reviews.RemoveAt(i);
                if (t.IsFaulted)
                {
                    if (!broken) Note?.Invoke("\n(monitor stopped: " + (t.Exception?.GetBaseException().Message ?? "error") + ")\n");
                    broken = true;
                    continue;
                }
                if (t.IsCanceled || t.Result == null) continue;
                var fresh = t.Result.Where(n => _passedOn.Add(n)).ToList();   // the same point from two steps is passed on once
                foreach (var n in fresh) notes.Add((st, n));
                if (fresh.Count > 0) ReviewDelivered?.Invoke(st, fresh);
            }
            if (notes.Count == 0) return;
            var sb = new StringBuilder();
            sb.Append("A second, smaller checker model looked at your earlier steps and flagged these (each quote was found in what you wrote):\n");
            foreach (var (st, n) in notes.OrderBy(x => x.step)) sb.Append("- step ").Append(st).Append(": ").Append(n).Append('\n');
            sb.Append("It is often wrong. Check each one against the real files (use your tools if needed). If one is right, correct your work. If it is wrong, ignore it.");
            if (final)
                sb.Append("\nYou already gave your answer. If a note is right, give your COMPLETE corrected answer again (every file in full). " +
                          "If none is right, reply with exactly: NO CHANGE");
            messages.Add(new Dictionary<string, object> { ["role"] = "user", ["content"] = sb.ToString() });
        }

        /// <summary>Old tool results (not the last two steps) are cut to their first lines to make room.</summary>
        private void ShortenOld(List<ToolMessage> list, int step)
        {
            int cut = 0;
            foreach (var t in list.Where(t => !t.Shortened && t.Step < step - 2))
            {
                string s = t.Msg["content"] as string ?? "";
                if (s.Length <= 400) { t.Shortened = true; continue; }
                t.Msg["content"] = s.Substring(0, 400) + "\n[shortened to save room: call the tool again if you need this part]";
                t.Shortened = true;
                cut++;
            }
            if (cut > 0) Note?.Invoke("(made room: shortened " + cut + " old tool result" + (cut == 1 ? "" : "s") + ")\n");
        }

        /// <summary>Tool arguments as JSON text the server accepts again (broken JSON becomes {}).</summary>
        private static string ValidJson(string s)
        {
            if (string.IsNullOrWhiteSpace(s)) return "{}";
            try { using var _ = System.Text.Json.JsonDocument.Parse(s); return s; }
            catch { return "{}"; }
        }

        private static string ArgOf(string json, string key)
        {
            try
            {
                using var doc = System.Text.Json.JsonDocument.Parse(json);
                if (doc.RootElement.TryGetProperty(key, out var v) && v.ValueKind == System.Text.Json.JsonValueKind.String) return v.GetString();
            }
            catch { }
            return null;
        }

        /// <summary>The arguments as one short line for the step list: the values only.</summary>
        private static string ShortArgs(string json)
        {
            string s;
            try
            {
                using var doc = System.Text.Json.JsonDocument.Parse(json);
                s = string.Join(", ", doc.RootElement.EnumerateObject().Select(p =>
                    p.Value.ValueKind == System.Text.Json.JsonValueKind.String ? "\"" + p.Value.GetString() + "\"" : p.Name + "=" + p.Value));
            }
            catch { s = json ?? ""; }
            s = s.Replace("\r", " ").Replace("\n", " ");
            return s.Length > 120 ? s.Substring(0, 120) + "..." : s;
        }
    }
}

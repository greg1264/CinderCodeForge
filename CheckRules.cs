// CinderCode Forge - Copyright (C) 2026 Gform
// SPDX-License-Identifier: GPL-3.0-or-later. Additional terms (keep the credit, mark changes): see NOTICE.md

using System.Text.RegularExpressions;

namespace CppSnippetPad
{
    /// <summary>
    /// Your own CRYENGINE check rules, in a plain text file you can edit (AI > Edit check rules...):
    ///   %AppData%\CppSnippetPad\cryengine-checks.md
    /// Each rule is a "## Title" with a few lines under it:
    ///   kind:   error | warning          (errors go back to the AI in the self-check, warnings are only shown)
    ///   where:  any | header | cpp | component | per-frame | register
    ///   when:   regex  (optional: the rule only applies if this is found in that place)
    ///   need:   regex  (must be found in that place, else the rule fires)
    ///   forbid: regex  (must NOT be found; fires at each place it is)
    ///   say:    the message (also what the AI is told when it has to fix it)
    /// CryChecker runs these after its built-in checks. The file is re-read when you save it.
    /// </summary>
    public static class CheckRules
    {
        public sealed class Rule
        {
            public string Title = "";
            public ProblemKind Kind = ProblemKind.Warning;
            public string Where = "any";
            public Regex When, Need, Forbid;
            public string Say = "";
        }

        public static string FilePath => Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "CppSnippetPad", "cryengine-checks.md");

        private const string Version = "<!-- checks v9 -->";
        private static List<Rule> _rules = new();
        private static DateTime _loadedStamp = DateTime.MinValue;
        public static string LoadErrors { get; private set; } = "";

        /// <summary>Makes the file the first time (and upgrades the built-in part when a newer app has more rules).</summary>
        public static void EnsureFile()
        {
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(FilePath));
                if (!File.Exists(FilePath)) { File.WriteAllText(FilePath, Default); return; }
                string cur = File.ReadAllText(FilePath);
                if (cur.Contains(Version)) return;
                // older built-in rules: keep a copy, write the new ones, keep the user's own rules below the marker line
                File.Copy(FilePath, FilePath + ".bak", true);
                int mine = cur.IndexOf(MineMarker, StringComparison.Ordinal);
                string own = mine >= 0 ? cur.Substring(mine + MineMarker.Length) : "";
                File.WriteAllText(FilePath, Default + own);
            }
            catch { /* checks are extra */ }
        }

        public static List<Rule> Rules
        {
            get
            {
                try
                {
                    EnsureFile();
                    var stamp = File.GetLastWriteTimeUtc(FilePath);
                    if (stamp != _loadedStamp) { _rules = Parse(File.ReadAllText(FilePath)); _loadedStamp = stamp; }
                }
                catch { }
                return _rules;
            }
        }

        private static List<Rule> Parse(string text)
        {
            var list = new List<Rule>();
            var errs = new List<string>();
            Rule r = null;
            foreach (var raw in text.Replace("\r\n", "\n").Split('\n'))
            {
                string line = raw.TrimEnd();
                if (line.StartsWith("## "))
                {
                    if (r != null) list.Add(r);
                    r = new Rule { Title = line.Substring(3).Trim() };
                    continue;
                }
                if (r == null) continue;
                var m = Regex.Match(line, @"^\s*(kind|where|when|need|forbid|say)\s*:\s?(.*)$", RegexOptions.IgnoreCase);
                if (!m.Success) continue;
                string key = m.Groups[1].Value.ToLowerInvariant(), val = m.Groups[2].Value.Trim();
                try
                {
                    switch (key)
                    {
                        case "kind": r.Kind = val.StartsWith("err", StringComparison.OrdinalIgnoreCase) ? ProblemKind.Error : ProblemKind.Warning; break;
                        case "where": r.Where = val.ToLowerInvariant(); break;
                        case "when": r.When = new Regex(val, RegexOptions.Multiline); break;
                        case "need": r.Need = new Regex(val, RegexOptions.Multiline); break;
                        case "forbid": r.Forbid = new Regex(val, RegexOptions.Multiline); break;
                        case "say": r.Say = val; break;
                    }
                }
                catch (ArgumentException ex) { errs.Add(r.Title + ": " + ex.Message); }
            }
            if (r != null) list.Add(r);
            LoadErrors = string.Join("\n", errs);
            return list.Where(x => x.Need != null || x.Forbid != null).ToList();
        }

        private const string MineMarker = "<!-- your own rules below this line are kept when the app upgrades the ones above -->";

        public const string Default = Version + @"
# CRYENGINE check rules
Checked after every AI answer (self-check) and live in the Problems panel, when CRYENGINE mode is on.
Add your own rules at the bottom. Regex tips: \b = word edge, \s* = any spaces, \( = a real (.

where:  any = whole file, header = .h files, cpp = .cpp files,
        component = inside a class that derives from IEntityComponent,
        per-frame = inside ProcessEvent(...) { ... },
        register = inside the static RegisterXxx(Schematyc::IEnvRegistrar&) function

## Per-frame code checks game mode first
kind: warning
where: per-frame
when: EEvent::Update
need: IsGameOrSimulation\s*\(|\bInGame\s*\(
say: Update events also come in the EDITOR: start the update code with if (!gEnv->IsGameOrSimulation()) return; (or svfire's XxxDetail::InGame() helper) (guide 4b.6)

## No logging every frame
kind: warning
where: per-frame
when: EEvent::Update|\beFE_Update\b
forbid: \bCry(?:Log|LogAlways|Warning)\s*\(
say: Logging inside ProcessEvent runs every frame and floods the log. Log once (keep a bool), or only when something changes.

## Aux geometry can be null
kind: warning
where: any
forbid: GetIRenderAuxGeom\s*\(\s*\)\s*->
say: GetIRenderAuxGeom() can return null (game mode changes): store it in a pointer and check it first.

## Console variables: SetFromString
kind: warning
where: any
forbid: ->\s*Set\s*\(\s*-?[\d.]+f?\s*\)
say: Writing a cvar with Set(number) asserts on the wrong type: use SetFromString(""1.5"") (guide 4b.11).

## Signals: check the Schematyc object
kind: error
where: any
when: GetSchematycObject\s*\(\s*\)\s*->\s*ProcessSignal
need: if\s*\(\s*(?:auto\s*\*?\s*\w+\s*=\s*)?m_pEntity->GetSchematycObject\s*\(\s*\)
say: GetSchematycObject() can be null: if (auto* pObject = m_pEntity->GetSchematycObject()) pObject->ProcessSignal(...); (guide 4b.8)

## Spawned entities: keep the EntityId
kind: warning
where: component
when: SpawnEntity\s*\(
forbid: \bIEntity\s*\*\s*m_p\w+
say: Keep spawned helpers as EntityId (not IEntity* members) and remove them on Reset and in OnShutDown() (guide 4b.9).

## Impulse point is a world position
kind: error
where: any
forbid: \.point\s*=\s*Vec3\s*\(\s*(?:ZERO|0(?:\.0*)?f?\s*(?:,\s*0(?:\.0*)?f?\s*){0,2})\)
say: pe_action_impulse.point is a WORLD position: Vec3(ZERO) pushes from the world origin and makes things spin. Leave point unset to push at the centre of mass.

## Lift / push without mass
kind: warning
where: per-frame
when: pe_action_impulse
need: \bmass\b
say: The same impulse moves light things far and heavy things barely: scale by mass (pe_status_dynamics dyn; dyn.mass) so the setting works like an acceleration.

## No helper functions in an anonymous namespace
kind: warning
where: cpp
when: \A(?![\s\S]*(?:REGISTER_VIEWPANE_FACTORY|REGISTER_PLUGIN|CDockableWidget|#include\s*<Q|\bQ[A-Z]\w+\s*[*&(]))
forbid: \bnamespace\s*\{
say: Components are built in one uber file: put helpers in a NAMED namespace (MyComponentDetail) so two components' helpers can't collide (guide 4b.13).

## QString from a PathUtil path
kind: error
where: any
forbid: \bQString::fromStdString\s*\(\s*PathUtil::
say: PathUtil functions return CRYENGINE's string (EditorCommon/PathUtils.h), not std::string: write QString(PathUtil::GetGameProjectAssetsPath().c_str()) like the other editor plugins.

## QTableWidget: item() is null in an empty cell
kind: error
where: cpp
forbid: \bif\s*\(\s*(?:QTableWidgetItem|auto)\s*\*\s*(\w+)\s*=\s*[\w.>-]+->item\s*\([^;{}]*\)\s*\)\s*\{?\s*\1\s*->\s*set\w+\s*\(
say: QTableWidget::item(row, col) is nullptr for a cell nothing was put in yet, so the text is lost in an empty cell: when it's null, create the cell with setItem(row, col, new QTableWidgetItem(...)), then set the text (Knowledge: QtTableWidgetEmptyCells).

## Qt: slots / signals / emit are macros, not names
kind: error
where: any
forbid: (?m)(?<=^(?:[^""\n]|""[^""\n]*"")*)(?:(?<![\w:])(?:const\s+)?[A-Za-z_][\w:]*(?:<[^;(){}""]*>)?\s*[*&]*\s+(?:slots|signals|emit)\s*[;=({\[,)]|\b(?:slots|signals)\s*(?:\.|->|\[))
say: Qt #defines slots, signals and emit (QtCore/qobjectdefs.h: #define slots Q_SLOTS, #define emit), so a variable or function with one of these names vanishes and the line does not compile (QVector<SSlot> slots; becomes QVector<SSlot> ;). Rename it, e.g. slotList / signalNames (Knowledge: QtKeywordNames).

## Qt: a QMutable...Iterator needs a non-const container
kind: error
where: any
forbid: (?s)\bconst\s+Q(?:Map|Hash|MultiMap|MultiHash|List|Vector|Set|LinkedList|StringList)\b(?:\s*<[^;{}()&]*?>)?\s*&\s*(\w+)\b[\s\S]{0,4000}?\bQMutable\w*Iterator\b\s*(?:<[^;{}]*?>)?\s*\w+\s*[({]\s*\1\s*[)}]
say: The container is const (a const QMap& / const QList& parameter), but QMutableMapIterator / QMutableListIterator only take a non-const one, so this does not compile. Only reading it? Use QMapIterator / QListIterator (or a range-for). Need to change it? Pass it as non-const (Knowledge: QtContainerIterators).

## Qt: begin() / end() give an iterator, not a container
kind: error
where: any
forbid: \bQ(?:Map|Hash|MultiMap|MultiHash|List|Vector|Set|LinkedList|StringList)\b(?:\s*<[^;{}]*?>)?\s+(\w+)\s*=\s*[\w.\->()\[\]]*?(?:\.|->)\s*c?(?:begin|end|constBegin|constEnd)\s*\(\s*\)
say: begin() / end() return an ITERATOR, not a QList / QMap, so this assignment does not compile. Write auto it = list.begin(); (or QList<T>::iterator it), or loop with a range-for: for (QListWidgetItem* p : list) (Knowledge: QtContainerIterators).

## Flow Graph: no const char* from GetPortString
kind: error
where: any
forbid: \bconst\s+char\s*\*\s*\w+\s*=\s*GetPortString\s*\([^;]*\)\s*\.\s*c_str\s*\(\s*\)
say: GetPortString returns a temporary COPY: the const char* points at freed memory after this line (random text later). Keep it as a string: const string s = GetPortString(pActInfo, port); use s.c_str() only where it is used.

## const char* compared with """"
kind: error
where: any
forbid: \bconst\s+char\s*\*\s*(\w+)\b[\s\S]*?\b\1\s*[!=]=\s*""""
say: Comparing a const char* with """" compares ADDRESSES, not text, so it is almost always ""not equal"". Use a string and !s.empty() (or a null check plus *p != '\0').

## Flow Graph node needs GetConfiguration
kind: error
where: any
when: \bCFlowBaseNode\s*<
need: \bGetConfiguration\s*\(\s*SFlowNodeConfig\s*&
say: Every Flow Graph node needs virtual void GetConfiguration(SFlowNodeConfig& config) override (ports + description, guide Flow Graph STEP 2). It is pure virtual: without it the node class can't be created and the build fails.

## Instanced Flow Graph node needs Clone
kind: error
where: any
when: \bCFlowBaseNode\s*<\s*eNCT_Instanced\s*>
need: \bIFlowNodePtr\s+Clone\s*\(
say: An eNCT_Instanced node must have virtual IFlowNodePtr Clone(SActivationInfo* pActInfo) override { return new CFlowNode_Name(pActInfo); } (guide Flow Graph STEP 1.3). Without it the build fails.

" + MineMarker + @"

";
    }
}

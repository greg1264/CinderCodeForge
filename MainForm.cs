// CinderCode Forge - Copyright (C) 2026 Gform
// SPDX-License-Identifier: GPL-3.0-or-later. Additional terms (keep the credit, mark changes): see NOTICE.md

using System.Drawing;
using ScintillaNET;
using WeifenLuo.WinFormsUI.Docking;

namespace CppSnippetPad
{
    public class MainForm : Form
    {
        // ---- controls ----
        private readonly MenuStrip _menu = new();
        private ToolStripMenuItem _resetChatItem;
        private readonly StatusStrip _status = new();
        private readonly ToolStripStatusLabel _posLabel = new();
        private readonly ToolStripStatusLabel _saveLabel = new() { ForeColor = Color.Green, Margin = new Padding(20, 3, 0, 2) };
        private readonly ToolStripStatusLabel _fileLabel = new() { Spring = true, TextAlign = ContentAlignment.MiddleRight };

        // docking: the editor tabs sit in the middle, the panels snap left/right/top/bottom/center (drag them)
        private readonly DockPanel _dock = new();
        private readonly ToolPanel _snippetPanel = new("Snippets", "snippets");
        private readonly ToolPanel _problemsPanel = new("Problems", "problems");
        private readonly ToolPanel _aiPanel = new("AI helper", "ai");
        private readonly List<EditorDoc> _docs = new();
        private EditorDoc _activeDoc;
        private int _untitledCount;
        private bool _appClosing;
        private bool _layoutReady;
        private readonly List<string> _pendingOpen = new();   // files asked for before the window was ready
        private static string LayoutFile => Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "CppSnippetPad", "layout.xml");

        private readonly ComboBox _categoryBox = new() { DropDownStyle = ComboBoxStyle.DropDownList };
        private readonly ComboBox _snippetBox = new() { DropDownStyle = ComboBoxStyle.DropDownList };
        private readonly RichTextBox _infoBox = new();
        private readonly Button _insertBtn = new ForgeButton { Text = "Insert", Kind = ForgeButton.Look3.Main };
        private readonly Button _wizardBtn = new ForgeButton { Text = "Fill blanks…" };
        private readonly TextBox _searchBox = new() { PlaceholderText = "type a word: loop, list, text, pointer..." };
        private readonly CheckBox _autoExplainBox = new ForgeCheck { Text = "Explain the word under the cursor", Checked = true, AutoSize = true };

        // code checker (Problems panel)
        private readonly Label _problemHeader = new();
        private readonly ListView _problemList = new();
        private readonly System.Windows.Forms.Timer _checkTimer = new() { Interval = 700 };
        private List<Problem> _problems = new();
        private bool _checkerOn = true;
        private int _lastCaretLine = -1;
        private const int IndError = 8, IndWarn = 9, IndTip = 10;

        // AI helper (AI helper panel)
        private readonly AiEngine _ai = new();
        private readonly StatusPill _aiStatus = new();
        private readonly CheckBox _aiGpuBox = new ForgeCheck { Text = "Use GPU", Checked = true, AutoSize = true };
        private readonly Button _aiLoadBtn = new ForgeButton { Text = "Load model file…", AutoSize = true };
        private readonly Button _aiDownloadBtn = new ForgeButton { Text = "Download", AutoSize = true };
        private readonly Button _aiServerBtn = new ForgeButton { Text = "llama-server…", AutoSize = true };   // Qwen4: the background server's window
        private LlamaServerForm _serverForm;
        private readonly ComboBox _aiModelBox = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 260 };
        private readonly Label _aiLayersLabel = new() { Text = "GPU layers:", AutoSize = true };
        private readonly NumericUpDown _aiLayersBox = new() { Minimum = 0, Maximum = 99, Width = 48 };
        private readonly Label _aiThreadsLabel = new() { Text = "Threads:", AutoSize = true };
        private readonly NumericUpDown _aiThreadsBox = new() { Minimum = 1, Maximum = 64, Width = 48 };
        private readonly Label _aiLimitLabel = new() { Text = "Limit GB:", AutoSize = true };
        private readonly NumericUpDown _aiLimitBox = new() { Minimum = 1, Maximum = 128, DecimalPlaces = 1, Increment = 0.1m, Width = 50 };
        private bool _showThinking = true;            // AI menu: show the grey thinking of "thinks first" models
        private int _thinkWords;                      // words of thinking in this round (status line + thinking panel title)
        private bool _thinkFinished;                  // this round's answer has started (thinking panel says "Thought for N words")
        private string _thinkRound = "answer";        // "answer", "self-check fix", "edit fix"
        // thinking panel: a short scrolling box above the answer (select / copy), never mixed into the answer
        private readonly RichTextBox _thinkBox = new();
        private readonly FoldTitle _thinkLabel = new();
        private string _fixLabel = "";                // "Review 1 of 2": shown on the thinking card in a fix round
        private AiPanelView _aiView;                  // how the panel is put together (AiPanelView.cs)
        private readonly System.Text.StringBuilder _thinkPending = new();
        private System.Windows.Forms.Timer _thinkFlushTimer;
        private bool _aiLogErrorShown;
        private bool _showIndexReady = true;      // say once when the engine/game code index is ready
        private bool _showFileIndexReady;         // AI > Folders > Rebuild code index: say when each folder's file index is done
        private readonly ToolTip _aiTip = new();
        private bool _aiModelUiLoading;
        private readonly RichTextBox _aiOutput = new();
        private readonly TextBox _aiInput = new();
        private readonly Button _aiAskBtn = new ForgeButton { Kind = ForgeButton.Look3.Main, Text = "Ask", Width = 88, Height = 32 };
        private readonly Button _aiStopBtn = new ForgeButton { Kind = ForgeButton.Look3.Danger, Text = "Stop", Width = 70, Enabled = false };
        private readonly Button _aiResetBtn = new ForgeButton { Text = "Reset", Width = 70 };
        // server progress from its log (ServerProgress): Cindering... 74% while it reads the question in
        private bool _cindering;
        private DateTime _cinderStarted, _cinderLastLine;
        private double _cinderProgress, _cinderServerSeconds;
        private double _genTps;
        private int _agentStep;                 // the agent's current step (0 = not running), shown before "Cindering"
        private System.Windows.Forms.Timer _cinderTimer;
        private bool _quickNext;                                  // Shift+Enter: this one question gets a quick answer (no agent steps)
        private int _boxFrom;                                     // AI box text from here on hasn't had its code blocks boxed yet
        private Font _aiFontCode;
        private TaskCompletionSource<string> _agentReplyWait;   // the agent asked you something (ask_user): your next Enter answers it
        private bool _agentNeedNewline;                           // the agent's last text didn't end its line (step lines start on a new one)
        private readonly Button _aiAttachBtn = new ForgeButton { Text = "Attach...", AutoSize = true, MinimumSize = new Size(74, 0) };
        private readonly List<string> _aiAttached = new();   // files sent as EXISTING with every question until removed
        private List<(string Name, string Path)> _aiEditable = new();   // EXISTING files sent with the last question (the EDIT FILE skill may change these)
        private List<string> _aiAutoFound = new();   // files sent because the question named them (found in the game Components folder)
        private List<string> _cmakeMissing = new();  // sent .h/.cpp not in CMakeLists.txt yet ("check cmakelists"): offered after the answer
        private string _cmakeNote = "";              // what the app found, told to the AI so it doesn't guess
        private string _checkNote = "";              // the app's checker on the sent files, told to the AI
        private string _typoNote = "";               // "by "gravliftcomponent" I mean my GravityLiftComponent.h/.cpp", told to the AI
        private readonly FlowLayoutPanel _aiAttachRow = new() { AutoSize = true, WrapContents = true, Dock = DockStyle.Fill, Margin = new Padding(0) };
        private readonly Button _aiInsertBtn = new ForgeButton { Text = "Insert", AutoSize = true, Enabled = false };
        private readonly CheckBox _aiCryModeBox = new ForgeCheck { Text = "CRYENGINE", Checked = true, AutoSize = true };
        private readonly CheckBox _aiSendCodeBox = new ForgeCheck { Text = "Send my code with the question", Checked = true, AutoSize = true };
        private readonly CheckBox _aiSelfCheckBox = new ForgeCheck { Text = "Self-check", Checked = true, AutoSize = true };
        private readonly CheckBox _aiBuildBox = new ForgeCheck { Text = "Build && fix", AutoSize = true, Checked = EngineBuild.Enabled };
        private readonly CheckBox _aiReviewBox = new ForgeCheck { Text = "Review twice", AutoSize = true, Checked = ReviewTools.Enabled };
        private readonly CheckBox _aiSendTabsBox = new ForgeCheck { Text = "Send all open tabs", Checked = true, AutoSize = true };
        private readonly CheckBox _aiDeepReasoningBox = new ForgeCheck { Text = "Deep reasoning", AutoSize = true, Checked = false };
        private CancellationTokenSource _aiCts;
        private bool _aiBusy;
        private string _lastAnswer = "";
        private string _lastQuestion = "";
        private string _lastTeachCategory;
        private string _lastGuideSent = "";

        // what "Apply to editor" replaces (set when the question is asked)
        private readonly Button _aiApplyBtn = new ForgeButton { Kind = ForgeButton.Look3.Main, Text = "Apply", AutoSize = true, Enabled = false };
        private readonly Button _aiSplitBtn = new ForgeButton { Text = "Save .h + .cpp", AutoSize = true, Enabled = false };
        private readonly Button _aiSaveAllBtn = new ForgeButton { Text = "Save files", AutoSize = true, Enabled = false };
        private readonly Button _aiLibAddBtn = new ForgeButton { Text = "Add to library", AutoSize = true, Enabled = false };
        private static string _lastSaveAllFolder;
        private string _lastAnswerFolderName;   // from the last answer that had a "FOLDER: X" line
        private readonly CheckBox _aiSkipPreviewBox = new ForgeCheck { Text = "Skip preview", AutoSize = true };
        private int _aiTargetStart = -1, _aiTargetLength;
        private string _aiTargetOriginal;
        private bool _aiTargetWholeFile;
        private EditorDoc _aiTargetDoc;   // the tab the question was about

        // explain-at-cursor
        private int _lastHelpStart = -1;
        private string _lastHelpWord;

        // ---- the editor tab you're working in ----
        private Scintilla _editor => _activeDoc?.Editor;
        private string _currentFile => _activeDoc?.FilePath;   // null = untitled
        private bool _dirty => _activeDoc?.Dirty ?? false;

        public MainForm()
        {
            Text = "CinderCode Forge  v" + AppVersion;
            CryRules.GuidFiles = FilesWithGuids;         // a component that is there already keeps its GUIDs
            CryRules.AnswerSource = () => _lastAnswer;   // GUID keeping sees a changed declaration anywhere in the answer
            try { Icon = System.Drawing.Icon.ExtractAssociatedIcon(Application.ExecutablePath); } catch { }
            Size = new Size(1300, 800);
            StartPosition = FormStartPosition.CenterScreen;
            Font = new Font("Segoe UI", 9f);
            BackColor = CinderTheme.Window;
            ForeColor = Color.FromArgb(230, 232, 235);
            var chrome = new FlatMenuColors();
            _menu.Renderer = new ToolStripProfessionalRenderer(chrome) { RoundedEdges = false };
            _menu.BackColor = Look.Card;
            _menu.ForeColor = Color.FromArgb(230, 232, 235);
            _menu.Padding = new Padding(2, 2, 2, 2);
            _status.Renderer = new ToolStripProfessionalRenderer(chrome) { RoundedEdges = false };
            _status.BackColor = CinderTheme.Window;
            _status.ForeColor = Color.FromArgb(200, 204, 210);
            _status.SizingGrip = false;

            // the theme must be set before any panel is shown
            _dock.Dock = DockStyle.Fill;
            _dock.DocumentStyle = DocumentStyle.DockingWindow;
            _dock.Theme = new CinderTheme();
            _dock.ShowDocumentIcon = false;
            _dock.DockLeftPortion = 380;      // > 1 = pixels
            _dock.DockRightPortion = 380;
            _dock.DockBottomPortion = 280;
            _dock.DockTopPortion = 280;
            _dock.ActiveDocumentChanged += (s, e) => ActiveDocChanged();

            BuildMenu();
            BuildLeftPanel();
            BuildProblemsPanel();

            _status.Items.Add(_posLabel);
            _status.Items.Add(_saveLabel);
            _status.Items.Add(_fileLabel);

            Controls.Add(_dock);
            Controls.Add(_status);
            Controls.Add(_menu);
            MainMenuStrip = _menu;

            Load += (s, e) =>
            {
                LoadLayout();
                _layoutReady = true;
                NewDocument();
                foreach (var p in _pendingOpen) OpenFile(p);
                _pendingOpen.Clear();
                // read the engine + game headers in the background; checks re-run when it's ready
                ApiIndex.Ready += () => OnUi(new Action(() =>
                {
                    RunChecker();
                    if (_showIndexReady) { _showIndexReady = false; AiWrite("Code index ready: " + ApiIndex.Status + "\n\n", Color.Gray, false); }
                }));
                _ = ApiIndex.Current;
                // the agent's folders get a word index (FileIndex.cs) so search_code only reads files that have the words
                FileIndexes.Ready += (label, idx, seconds) => OnUi(new Action(() =>
                {
                    if (!_showFileIndexReady && seconds < 3) return;   // quiet small refreshes
                    AiWrite("File index " + label + " (" + idx.Root + "): " + idx.TextFiles.Length.ToString("N0") + " text files, " +
                            idx.AllFiles.Length.ToString("N0") + " files in all (" + idx.LastReadCount.ToString("N0") + " read) in " +
                            seconds.ToString("0.0") + " s\n", Color.Gray, false);
                }));
                FileIndexes.StartAll();
                UpdateAiStatus();
            };
            FormClosing += (s, e) =>
            {
                // every tab with unsaved changes asks (Cancel stops closing)
                foreach (var d in _docs.ToList())
                {
                    if (!d.Dirty) continue;
                    d.Activate();
                    if (!ConfirmDiscard(d)) { e.Cancel = true; return; }
                }
                _appClosing = true;
                SaveLayout();
            };
            FormClosed += (s, e) => { _aiCts?.Cancel(); _ai.Dispose(); };
        }

        // =========================================================
        //  Panels (snap anywhere) + editor tabs
        // =========================================================
        /// <summary>
        /// Where the panels were last time (layout.xml), else as designed: Snippets folded at the left, AI helper + Problems on the right.
        /// The first start of 2.41 puts the panels there once (View has both layouts).
        /// </summary>
        private void LoadLayout()
        {
            string moved = Path.Combine(Path.GetDirectoryName(LayoutFile), "layout-2.41.txt");
            if (!File.Exists(moved))
            {
                try { Directory.CreateDirectory(Path.GetDirectoryName(moved)); File.WriteAllText(moved, "done"); } catch { }
                if (File.Exists(LayoutFile))
                    AiWrite("The panels are where the new design has them. View > Layout: panels at the bottom puts them back.\n\n", Color.Gray, false);
                ShowDesigned();
                return;
            }
            if (File.Exists(LayoutFile))
            {
                try { _dock.LoadFromXml(LayoutFile, PanelFromLayout); }
                catch { /* broken layout file: missing panels get the default spot below */ }
            }
            if (_snippetPanel.DockPanel == null) _snippetPanel.Show(_dock, DockState.DockLeftAutoHide);
            if (_problemsPanel.DockPanel == null) _problemsPanel.Show(_dock, DockState.DockRight);
            if (_aiPanel.DockPanel == null)
            {
                if (_problemsPanel.Pane != null && _problemsPanel.DockState == DockState.DockRight) _aiPanel.Show(_problemsPanel.Pane, null);
                else _aiPanel.Show(_dock, DockState.DockRight);
            }
        }

        /// <summary>The panels as in the design: Snippets a tab at the left edge, AI helper on the right with Problems behind it.</summary>
        private void ShowDesigned()
        {
            _dock.DockRightPortion = Math.Clamp(ClientSize.Width * 37 / 100, 420, 640);
            _snippetPanel.Show(_dock, DockState.DockLeftAutoHide);
            _problemsPanel.Show(_dock, DockState.DockRight);
            _aiPanel.Show(_problemsPanel.Pane, null);
        }

        private IDockContent PanelFromLayout(string persistString) => persistString switch
        {
            "panel:snippets" => _snippetPanel,
            "panel:problems" => _problemsPanel,
            "panel:ai" => _aiPanel,
            _ => null,     // editor tabs are not restored
        };

        private void SaveLayout()
        {
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(LayoutFile));
                _dock.SaveAsXml(LayoutFile);
            }
            catch { /* layout is only a convenience */ }
        }

        /// <summary>View > Layout: the panels as designed (AI helper on the right), or where they were before 2.41 (all at the bottom).</summary>
        private void ResetLayout(bool bottom = false)
        {
            try { if (File.Exists(LayoutFile)) File.Delete(LayoutFile); } catch { }
            if (!bottom) { ShowDesigned(); return; }
            _dock.DockLeftPortion = 380;
            _dock.DockBottomPortion = 280;
            _snippetPanel.Show(_dock, DockState.DockLeft);
            _problemsPanel.Show(_dock, DockState.DockBottom);
            _aiPanel.Show(_problemsPanel.Pane, null);
        }

        /// <summary>A new, empty editor tab. File > New always does this.</summary>
        private EditorDoc NewDocument()
        {
            var doc = new EditorDoc(++_untitledCount);
            SetupEditor(doc.Editor);
            doc.Editor.SavePointLeft += (s, e) =>
            {
                doc.Dirty = true;
                doc.UpdateTab();
                if (doc == _activeDoc) { UpdateTitle(); ShowSaveStatus("", Color.Green); }
            };
            doc.Editor.SavePointReached += (s, e) =>
            {
                doc.Dirty = false;
                doc.UpdateTab();
                if (doc == _activeDoc) UpdateTitle();
            };
            doc.FormClosing += (s, e) => { if (!_appClosing && !ConfirmDiscard(doc)) e.Cancel = true; };
            doc.FormClosed += (s, e) => DocClosed(doc);
            doc.TabPageContextMenuStrip = BuildTabMenu(doc);

            _docs.Add(doc);
            doc.Show(_dock, DockState.Document);
            SwitchTo(doc);
            return doc;
        }

        private ContextMenuStrip BuildTabMenu(EditorDoc doc)
        {
            var m = new ContextMenuStrip();
            m.Items.Add("Close", null, (s, e) => doc.Close());
            m.Items.Add("Close all other tabs", null, (s, e) =>
            {
                foreach (var d in _docs.Where(x => x != doc).ToList())
                {
                    d.Close();
                    if (_docs.Contains(d)) break;   // Cancel on "save changes?" stops here
                }
            });
            m.Items.Add(new ToolStripSeparator());
            var copyPath = new ToolStripMenuItem("Copy full path", null, (s, e) => { if (doc.FilePath != null) Clipboard.SetText(doc.FilePath); });
            var openFolder = new ToolStripMenuItem("Open containing folder", null, (s, e) =>
            {
                if (doc.FilePath == null) return;
                try { System.Diagnostics.Process.Start("explorer.exe", "/select,\"" + doc.FilePath + "\""); } catch { }
            });
            m.Items.Add(copyPath);
            m.Items.Add(openFolder);
            m.Opening += (s, e) => { copyPath.Enabled = openFolder.Enabled = doc.FilePath != null; };
            return m;
        }

        /// <summary>Make this tab the one the menus, checker and AI work on.</summary>
        private void SwitchTo(EditorDoc doc)
        {
            if (doc == null || doc.IsDisposed) return;
            _activeDoc = doc;
            _lastCaretLine = -1;
            _lastHelpStart = -1;
            UpdateTitle();
            UpdatePosLabel();
            RunChecker();
        }

        private void ActiveDocChanged()
        {
            if (_dock.ActiveDocument is EditorDoc d && d != _activeDoc && _docs.Contains(d))
                SwitchTo(d);
        }

        private void DocClosed(EditorDoc doc)
        {
            _docs.Remove(doc);
            if (_appClosing) return;
            if (_aiTargetDoc == doc)
            {
                ClearTarget();
                _aiApplyBtn.Enabled = false;
            }
            if (_activeDoc == doc)
            {
                _activeDoc = null;
                if (_docs.Count > 0) SwitchTo(_docs[_docs.Count - 1]);
            }
            if (_docs.Count == 0)
            {
                // always keep one tab open
                BeginInvoke(new Action(() => { if (_docs.Count == 0 && !IsDisposed && !_appClosing) NewDocument(); }));
                UpdateTitle();
                RunChecker();
            }
        }

        private EditorDoc FindDoc(string path) =>
            _docs.FirstOrDefault(d => d.FilePath != null && string.Equals(Path.GetFullPath(d.FilePath), Path.GetFullPath(path), StringComparison.OrdinalIgnoreCase));

        /// <summary>Ctrl+Tab / Ctrl+Shift+Tab: next / previous editor tab.</summary>
        protected override bool ProcessCmdKey(ref System.Windows.Forms.Message msg, Keys keyData)
        {
            if ((keyData == (Keys.Control | Keys.Tab) || keyData == (Keys.Control | Keys.Shift | Keys.Tab)) && _docs.Count > 1 && _activeDoc != null)
            {
                int i = _docs.IndexOf(_activeDoc);
                int step = (keyData & Keys.Shift) != 0 ? -1 : 1;
                _docs[(i + step + _docs.Count) % _docs.Count].Activate();
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        // =========================================================
        //  Menu
        // =========================================================
        private void BuildMenu()
        {
            ToolStripMenuItem Cmd(string text, EventHandler click, Keys keys = Keys.None)
            {
                var item = new ToolStripMenuItem(text, null, click);
                if (keys != Keys.None) item.ShortcutKeys = keys;
                return item;
            }
            ToolStripMenuItem Group(string text, params ToolStripItem[] items)
            {
                var menu = new ToolStripMenuItem(text);
                menu.DropDownItems.AddRange(items);
                menu.DropDown.ShowItemToolTips = true;
                return menu;
            }

            ToolStripMenuItem Shown(string text, EventHandler click, string keys)
            {
                var item = Cmd(text, click);
                item.ShortcutKeyDisplayString = keys;
                return item;
            }

            var file = new ToolStripMenuItem("&File");
            file.DropDownItems.Add(Cmd("&New tab", (s, e) => NewDocument(), Keys.Control | Keys.N));
            file.DropDownItems.Add(Cmd("&Open...", (s, e) => OpenDialog(), Keys.Control | Keys.O));
            file.DropDownItems.Add(new ToolStripSeparator());
            file.DropDownItems.Add(Cmd("&Save", (s, e) => Save(), Keys.Control | Keys.S));
            file.DropDownItems.Add(Cmd("Save &as...", (s, e) => SaveAs(), Keys.Control | Keys.Shift | Keys.S));
            file.DropDownItems.Add(Cmd("Save all &tabs", (s, e) => SaveAllTabs()));
            file.DropDownItems.Add(Cmd("&Close tab", (s, e) => _activeDoc?.Close(), Keys.Control | Keys.W));
            file.DropDownItems.Add(new ToolStripSeparator());
            file.DropDownItems.Add(Cmd("Save as .&h + .cpp...", (s, e) => SaveSplit(new List<string> { _editor.Text })));
            file.DropDownItems.Add(Cmd("Add files to C&MakeLists.txt...", (s, e) => PickFilesForCMake()));
            file.DropDownItems.Add(new ToolStripSeparator());
            file.DropDownItems.Add(Cmd("E&xit", (s, e) => Close()));

            var edit = new ToolStripMenuItem("&Edit");
            edit.DropDownItems.Add(Cmd("&Undo", (s, e) => _editor.Undo(), Keys.Control | Keys.Z));
            edit.DropDownItems.Add(Cmd("&Redo", (s, e) => _editor.Redo(), Keys.Control | Keys.Y));
            edit.DropDownItems.Add(new ToolStripSeparator());
            // the editor already handles these keys; only show them on the menu
            edit.DropDownItems.Add(Shown("Cu&t", (s, e) => _editor?.Cut(), "Ctrl+X"));
            edit.DropDownItems.Add(Shown("&Copy", (s, e) => _editor?.Copy(), "Ctrl+C"));
            edit.DropDownItems.Add(Shown("&Paste", (s, e) => _editor?.Paste(), "Ctrl+V"));
            edit.DropDownItems.Add(Shown("Select &all", (s, e) => _editor?.SelectAll(), "Ctrl+A"));
            edit.DropDownItems.Add(new ToolStripSeparator());
            edit.DropDownItems.Add(Cmd("&Insert snippet", (s, e) => InsertSnippet(), Keys.Control | Keys.I));
            edit.DropDownItems.Add(Cmd("&Fill in the blanks...", (s, e) => OpenWizard(), Keys.Control | Keys.Shift | Keys.I));
            edit.DropDownItems.Add(Cmd("&Find snippet", (s, e) => { _searchBox.Focus(); _searchBox.SelectAll(); }, Keys.Control | Keys.F));

            var showThink = new ToolStripMenuItem("Show &thinking panel") { Checked = _showThinking, CheckOnClick = true };
            showThink.CheckedChanged += (s, e) => { _showThinking = showThink.Checked; ApplyThinkingPanel(); };
            showThink.ToolTipText = "The thinking of Qwen3.6 / Qwen4, in its own box above the answer. It is never used as the answer.";
            var logItem = new ToolStripMenuItem("&Log answers to file") { Checked = AiLog.Enabled, CheckOnClick = true };
            logItem.CheckedChanged += (s, e) => AiLog.Enabled = logItem.Checked;
            logItem.ToolTipText = "Each question's thinking and answer go into a dated file in\n" + AiLog.Folder +
                                  "\n(for working out why an answer went wrong). Files older than " + AiLog.KeepDays + " days are deleted.";
            var fullItem = new ToolStripMenuItem("Log full &prompt") { Checked = AiLog.FullPrompt, CheckOnClick = true };
            fullItem.CheckedChanged += (s, e) => AiLog.FullPrompt = fullItem.Checked;
            fullItem.ToolTipText = "Also log what was sent to the model: your question, your code, the guide and library parts.\n" +
                                   "Big files, and your code is in them. Off by default.";
            var wordHelp = new ToolStripMenuItem("Send word &meanings") { Checked = Webster.HelpTheModel, CheckOnClick = true };
            wordHelp.CheckedChanged += (s, e) => Webster.HelpTheModel = wordHelp.Checked;
            wordHelp.ToolTipText = "Look up a few unusual words in the question and send the short meanings with it.";

            var gitHubItem = new ToolStripMenuItem("Agent may look in public &GitHub repos") { Checked = GitHubCode.Enabled, CheckOnClick = true };
            gitHubItem.CheckedChanged += (s, e) => GitHubCode.Enabled = gitHubItem.Checked;
            gitHubItem.ToolTipText = "When your own code, the guide and the library don't tell it, the agent can search public code (grep.app) and read files on GitHub.\n" +
                                     "Only the search words and the repo path go out: each one is shown as a step. No account needed. Off = fully offline.";

            var cfgItems = new[] { "Debug", "Profile", "Release" }.Select(c =>
            {
                var it = new ToolStripMenuItem(c) { Checked = EngineBuild.Config.Equals(c, StringComparison.OrdinalIgnoreCase) };
                it.Click += (s, e) => { EngineBuild.Config = c; _aiStatus.Text = "Build configuration: " + c; };
                return it;
            }).ToArray();
            var cfgMenu = new ToolStripMenuItem("&Configuration", null, cfgItems);
            var roundsMenu = new ToolStripMenuItem("&Fix rounds", null, new[] { 2, 3, 4, 6, 8 }.Select(n =>
            {
                var it = new ToolStripMenuItem(n.ToString()) { Checked = EngineBuild.MaxRounds == n };
                it.Click += (s, e) => { EngineBuild.MaxRounds = n; _aiStatus.Text = "Build & fix: up to " + n + " fix rounds"; };
                return it;
            }).ToArray());
            var buildMenu = Group("&Build",
                Cmd("Build && fix the last answer &now", async (s, e) => await BuildLastNow()),
                cfgMenu,
                roundsMenu,
                Cmd("Open a &web page made here...", (s, e) => OpenWebPage()),
                Cmd("C&# and web projects folder...", (s, e) =>
                {
                    using var dlg = new FolderBrowserDialog { Description = "Where Build & fix makes new C# programs and web pages (each in its own folder). Now: " + DotnetBuild.ProjectsFolder, UseDescriptionForTitle = true };
                    if (Directory.Exists(DotnetBuild.ProjectsFolder)) dlg.SelectedPath = DotnetBuild.ProjectsFolder;
                    if (dlg.ShowDialog(this) == DialogResult.OK) { DotnetBuild.ProjectsFolder = dlg.SelectedPath; _aiStatus.Text = "Projects folder: " + dlg.SelectedPath; }
                }),
                Cmd("Open the build &backups folder", (s, e) => { try { Directory.CreateDirectory(EngineBuild.BackupRoot); System.Diagnostics.Process.Start("explorer.exe", EngineBuild.BackupRoot); } catch { } }));
            buildMenu.DropDownOpening += (s, e) =>
            {
                foreach (ToolStripMenuItem it in cfgMenu.DropDownItems) it.Checked = EngineBuild.Config.Equals(it.Text, StringComparison.OrdinalIgnoreCase);
                foreach (ToolStripMenuItem it in roundsMenu.DropDownItems) it.Checked = EngineBuild.MaxRounds.ToString() == it.Text;
            };
            var model = Group("&Model",
                Cmd("llama-server (&Qwen4)...", (s, e) => ShowServerWindow()),
                new ToolStripSeparator(),
                new ToolStripSeparator(),
                showThink,
                wordHelp,
                gitHubItem,
                new ToolStripSeparator(),
                logItem,
                fullItem,
                Cmd("Open l&og folder", (s, e) => OpenLogFolder()));

            model.DropDownOpening += (s, e) =>
            {
            };

            var starter = Cmd("&Update starter library", (s, e) => InstallStarterLibrary(askFirst: false));
            starter.ToolTipText = "Add or update the built-in C++ and CRYENGINE component examples.";
            var lib = Group("Code &library",
                Cmd("&Pick folder...", (s, e) => PickLibraryFolder()),
                Cmd("&Open folder", (s, e) => OpenLibraryFolder()),
                new ToolStripSeparator(),
                Cmd("Add &last answer...", (s, e) => AddAnswerToLibrary()),
                Cmd("Add open &files...", (s, e) => AddTabsToLibrary()),
                new ToolStripSeparator(),
                starter,
                Cmd("&Rebuild index", (s, e) =>
                {
                    int n = CodeLibrary.WriteIndex();
                    MessageBox.Show(this, CodeLibrary.Folder == null ? CodeLibrary.Info() : $"index.md written: {n} entries.", "Code library");
                }));
            lib.DropDownOpening += (s, e) => lib.ToolTipText = CodeLibrary.Info();

            var knowledge = Group("&Knowledge",
                Cmd("&Pick folder...", (s, e) => PickKnowledgeFolder()),
                Cmd("&Use the app's own folder", (s, e) =>
                {
                    KnowledgeBase.Folder = "";      // nothing picked = the one next to the .exe
                    MessageBox.Show(this, KnowledgeBase.Info(), "Knowledge");
                }),
                Cmd("&Open folder", (s, e) => OpenKnowledgeFolder()),
                Cmd("&Rebuild the index.md files", (s, e) =>
                {
                    try { MessageBox.Show(this, KnowledgeBase.WriteIndexFiles() + " index.md files written in " + KnowledgeBase.Folder, "Knowledge"); }
                    catch (Exception ex) { MessageBox.Show(this, "Couldn't write them: " + ex.Message, "Knowledge"); }
                }));
            knowledge.DropDownOpening += (s, e) => knowledge.ToolTipText = KnowledgeBase.Info();

            var guide = Group("&Guide",
                Cmd("&Teach a rule...", (s, e) => TeachRule(), Keys.Control | Keys.Shift | Keys.G),
                Cmd("Edit &check rules...", (s, e) =>
                {
                    CheckRules.EnsureFile();
                    OpenFile(CheckRules.FilePath);
                    if (CheckRules.LoadErrors.Length > 0)
                        AiWrite("Check rules with a broken regex (skipped):\n" + CheckRules.LoadErrors + "\n\n", Color.Red, false);
                }),
                Cmd("Open &guide folder", (s, e) => EditCryRules()),
                Cmd("Show what the AI &reads...", (s, e) => ShowGuideSent()),
                new ToolStripSeparator(),
                Cmd("Reset guide to &default", (s, e) =>
                {
                    if (MessageBox.Show(this, "Replace your CRYENGINE guide files with the built-in defaults?", "AI helper",
                            MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
                    if (MessageBox.Show(this, "This also deletes every learned rule. Are you sure?", "AI helper",
                            MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                        CryRules.ResetToDefault();
                }));

            var folders = Group("Fol&ders",
                Cmd("Engine &Code folder...", (s, e) => PickEngineFolder()),
                Cmd("&Rebuild code index", (s, e) =>
                {
                    ApiIndex.Rebuild();
                    _showFileIndexReady = true;
                    FileIndexes.RebuildAll();
                    ShowAiTab();
                    AiWrite("Rebuilding the code index (engine headers: " + (ApiIndex.EngineCodeFolder ?? "not set") + ") and the file index of every agent folder:\n" +
                            string.Join("\n", AgentTools.Roots().Select(r => "  " + r.Label + " = " + r.Path)) + "\n", Color.Gray, false);
                }),
                Cmd("Code &copy folders (quick answers)...", async (s, e) => await EditEngineRefFolders()),
                new ToolStripSeparator(),
                Cmd("&Project folders (real + save)...", (s, e) => EditSavePlaces()),
                Cmd("Save answer &files...", (s, e) => SaveAnswerFiles()),
                new ToolStripSeparator(),
                Cmd("&Work folder (the agent changes files there)...", (s, e) => PickWorkFolder()),
                Cmd("Stop using the work folder", (s, e) => StopWorkFolder()),
                Cmd("&Undo the agent's last save", (s, e) => UndoWorkSave()));
            folders.DropDownItems[0].ToolTipText = "The engine Code folder (CryEngine\\CryCommon and CryPlugins).";
            folders.DropDownItems[2].ToolTipText = "Folders of real game code the AI may look through.";
            folders.DropDownItems[4].ToolTipText = "Where \"save\" puts new files.";

            _resetChatItem = Cmd("&Reset chat", (s, e) => ResetChat());
            var ai = new ToolStripMenuItem("&AI");
            ai.DropDownItems.Add(Cmd("&Explain selection", (s, e) => AiExplainSelection(), Keys.Control | Keys.E));
            ai.DropDownItems.Add(Cmd("&Fix selection", (s, e) => AiFixSelection(), Keys.Control | Keys.Shift | Keys.E));
            ai.DropDownItems.Add(Cmd("Explain this &problem", (s, e) => AiExplainProblem()));
            ai.DropDownItems.Add(Cmd("&Ask...", (s, e) => ShowAiTab(focusInput: true), Keys.Control | Keys.Shift | Keys.A));
            ai.DropDownItems.Add(Cmd("Look up &word", async (s, e) => await LookUpWordAtCursor(), Keys.Control | Keys.Shift | Keys.D));
            ai.DropDownItems.Add(new ToolStripSeparator());
            ai.DropDownItems.Add(Cmd("&Stop", (s, e) => _aiCts?.Cancel()));
            ai.DropDownItems.Add(_resetChatItem);
            ai.DropDownItems.Add(new ToolStripSeparator());
            ai.DropDownItems.Add(model);
            ai.DropDownItems.Add(buildMenu);
            ai.DropDownItems.Add(lib);
            ai.DropDownItems.Add(knowledge);
            ai.DropDownItems.Add(guide);
            ai.DropDownItems.Add(folders);
            ai.DropDownItems.Add(new ToolStripSeparator());
            ai.DropDownItems.Add(Cmd("Image generation (Qwen-Image-2.1)...", (s, e) => new ImageForm().Show(this)));

            var view = new ToolStripMenuItem("&View");
            view.DropDownItems.Add(Cmd("Zoom &in", (s, e) => _editor.ZoomIn(), Keys.Control | Keys.Oemplus));
            view.DropDownItems.Add(Cmd("Zoom &out", (s, e) => _editor.ZoomOut(), Keys.Control | Keys.OemMinus));
            view.DropDownItems.Add(Cmd("&Reset zoom", (s, e) => _editor.Zoom = 0, Keys.Control | Keys.D0));
            view.DropDownItems.Add(new ToolStripSeparator());
            var checkerItem = new ToolStripMenuItem("Code &checker") { Checked = true, CheckOnClick = true };
            checkerItem.CheckedChanged += (s, e) =>
            {
                _checkerOn = checkerItem.Checked;
                RunChecker();
            };
            view.DropDownItems.Add(checkerItem);
            var darkItem = new ToolStripMenuItem("&Dark editor") { Checked = EditorLook.Dark, CheckOnClick = true };
            darkItem.CheckedChanged += (s, e) =>
            {
                EditorLook.Dark = darkItem.Checked;
                foreach (var d in _docs)
                {
                    EditorLook.Apply(d.Editor);
                    Look.DarkScrollBars(d.Editor, EditorLook.Dark);
                    ConfigureLanguage(d.Editor, d.FilePath ?? d.SuggestedName);
                }
            };
            view.DropDownItems.Add(darkItem);
            view.DropDownItems.Add(Cmd("Check code &now", (s, e) => RunChecker(), Keys.F7));
            view.DropDownItems.Add(new ToolStripSeparator());
            view.DropDownItems.Add(Cmd("&Snippets", (s, e) => ShowPanel(_snippetPanel)));
            view.DropDownItems.Add(Cmd("&Diagram of the last answer", async (s, e) => await DrawAnswerDiagrams(quiet: false)));
            view.DropDownItems.Add(Cmd("&Problems", (s, e) => ShowPanel(_problemsPanel)));
            view.DropDownItems.Add(Cmd("&AI helper", (s, e) => ShowPanel(_aiPanel)));
            view.DropDownItems.Add(new ToolStripSeparator());
            view.DropDownItems.Add(Cmd("&Layout: AI helper on the right", (s, e) => ResetLayout()));
            view.DropDownItems.Add(Cmd("Layout: panels at the &bottom", (s, e) => ResetLayout(bottom: true)));

            var puzzles = new ToolStripMenuItem("Code &Puzzles");
            puzzles.DropDownItems.Add(Cmd("&Broken Build (3D game: C++, C#, Lua)...", async (s, e) => await PlayGame()));
            puzzles.DropDownItems.Add(new ToolStripSeparator());
            puzzles.DropDownItems.Add(Cmd("&Gravity Lift Puzzle...", (s, e) => new CodePuzzleForm(this, hardMode: false).ShowDialog(this)));
            puzzles.DropDownItems.Add(Cmd("Gravity Lift Puzzle (&hard)...", (s, e) => new CodePuzzleForm(this, hardMode: true).ShowDialog(this)));
            puzzles.DropDownItems.Add(new ToolStripSeparator());
            puzzles.DropDownItems.Add(Cmd("C# &Class Puzzle...", (s, e) => CSharpClassPuzzle(hardMode: false)));
            puzzles.DropDownItems.Add(Cmd("C# Class Puzzle (&hard)...", (s, e) => CSharpClassPuzzle(hardMode: true)));
            puzzles.DropDownItems.Add(Cmd("Puzzle from C# &file...", (s, e) => PuzzleFromCSharp(hardMode: false)));
            puzzles.DropDownItems.Add(Cmd("Puzzle from C# file (&hard)...", (s, e) => PuzzleFromCSharp(hardMode: true)));
            puzzles.DropDownItems.Add(new ToolStripSeparator());
            puzzles.DropDownItems.Add(Cmd("&Lua Class Puzzle...", (s, e) => LuaPuzzle("Lua Class Puzzle", "Player.lua", LuaPuzzles.PlayerClass(), hardMode: false)));
            puzzles.DropDownItems.Add(Cmd("Lua Class Puzzle (hard)...", (s, e) => LuaPuzzle("Lua Class Puzzle", "Player.lua", LuaPuzzles.PlayerClass(), hardMode: true)));
            puzzles.DropDownItems.Add(Cmd("Lua Lift Puzzle (CRYENGINE &entity)...", (s, e) => LuaPuzzle("Lua Lift Puzzle", "Lift.lua", LuaPuzzles.LiftEntity(), hardMode: false)));
            puzzles.DropDownItems.Add(Cmd("Lua Lift Puzzle (hard)...", (s, e) => LuaPuzzle("Lua Lift Puzzle", "Lift.lua", LuaPuzzles.LiftEntity(), hardMode: true)));
            puzzles.DropDownItems.Add(Cmd("Puzzle from L&ua file...", (s, e) => PuzzleFromLua(hardMode: false)));
            puzzles.DropDownItems.Add(Cmd("Puzzle from Lua file (hard)...", (s, e) => PuzzleFromLua(hardMode: true)));
            puzzles.DropDownItems.Add(new ToolStripSeparator());
            puzzles.DropDownItems.Add(Cmd("Puzzle from &files...", (s, e) => PuzzleFromFiles(hardMode: false)));
            puzzles.DropDownItems.Add(Cmd("Puzzle from files (&hard)...", (s, e) => PuzzleFromFiles(hardMode: true)));

            _menu.Items.Add(file);
            _menu.Items.Add(edit);
            _menu.Items.Add(view);
            _menu.Items.Add(ai);
            _menu.Items.Add(puzzles);

            var help = new ToolStripMenuItem("&Help");
            help.DropDownItems.Add(Cmd("&About CinderCode Forge...", (s, e) => { using var about = new AboutForm(); about.ShowDialog(this); }));
            _menu.Items.Add(help);

            foreach (ToolStripItem item in _menu.Items)
            {
                item.ForeColor = Color.FromArgb(220, 224, 228);
                if (item is ToolStripMenuItem mi)
                    PaintMenu(mi);
            }
        }

        private void PuzzleFromFiles(bool hardMode)
        {
            using var hDlg = new OpenFileDialog
            {
                Title = "Component header",
                Filter = "C++ header (*.h)|*.h|All files|*.*",
                FileName = "Component.h",
            };
            if (hDlg.ShowDialog(this) != DialogResult.OK) return;
            using var cDlg = new OpenFileDialog
            {
                Title = "Component source",
                Filter = "C++ source (*.cpp)|*.cpp|All files|*.*",
                FileName = System.IO.Path.GetFileNameWithoutExtension(hDlg.FileName) + ".cpp",
                InitialDirectory = System.IO.Path.GetDirectoryName(hDlg.FileName),
            };
            if (cDlg.ShowDialog(this) != DialogResult.OK) return;

            string hText, cText;
            try
            {
                hText = System.IO.File.ReadAllText(hDlg.FileName);
                cText = System.IO.File.ReadAllText(cDlg.FileName);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "Could not read the files:\n" + ex.Message, "Code Puzzle", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string hName = System.IO.Path.GetFileName(hDlg.FileName);
            string cName = System.IO.Path.GetFileName(cDlg.FileName);
            var hPieces = ComponentSplitter.SplitHeader(hText, hName);
            var cPieces = ComponentSplitter.SplitSource(cText, cName);
            if (hPieces.Count < 2 || cPieces.Count < 2)
            {
                MessageBox.Show(this, "Could not split those files into enough blocks.", "Code Puzzle", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            string title = System.IO.Path.GetFileNameWithoutExtension(hName) + " Puzzle";
            using var form = new CodePuzzleForm(this, title, hName, hPieces, cName, cPieces, hardMode);
            form.ShowDialog(this);
        }

        private void CSharpClassPuzzle(bool hardMode)
        {
            var pieces = new List<ComponentSplitter.Piece>
            {
                new() { Title = "Usings", Tip = "The using directives at the top.", Code = "using System;\r\nusing System.Collections.Generic;\r\n\r\n" },
                new() { Title = "Class start", Tip = "The class declaration and opening brace.", Code = "public class Player\r\n{\r\n" },
                new() { Title = "Properties", Tip = "Auto-properties for Name and Health.", Code = "    public string Name { get; set; } = \"Player\";\r\n    public int Health { get; private set; } = 100;\r\n\r\n" },
                new() { Title = "Constructor", Tip = "Constructor that sets the name.", Code = "    public Player(string name)\r\n    {\r\n        Name = name;\r\n    }\r\n\r\n" },
                new() { Title = "TakeDamage", Tip = "Method that reduces health.", Code = "    public void TakeDamage(int amount)\r\n    {\r\n        Health = Math.Max(0, Health - amount);\r\n    }\r\n\r\n" },
                new() { Title = "IsAlive", Tip = "Property that checks if health is above zero.", Code = "    public bool IsAlive => Health > 0;\r\n" },
                new() { Title = "Class end", Tip = "Closing brace of the class.", Code = "}\r\n" },
            };
            // Use the source slot; header is a dummy so the form still works
            var dummy = new List<ComponentSplitter.Piece>
            {
                new() { Title = "Dummy", Tip = "Not used for C#.", Code = "// C# puzzle uses the source tab only\r\n" }
            };
            using var form = new CodePuzzleForm(this, "C# Class Puzzle", "Player.cs", dummy, "Player.cs", pieces, hardMode);
            form.ShowDialog(this);
        }

        private void LuaPuzzle(string title, string fileName, List<ComponentSplitter.Piece> pieces, bool hardMode)
        {
            // one file: it goes in the source tab, the header is a dummy (like C#)
            var dummy = new List<ComponentSplitter.Piece> { new() { Title = "Dummy", Tip = "Not used for Lua.", Code = "" } };
            using var form = new CodePuzzleForm(this, title, fileName, dummy, fileName, pieces, hardMode);
            form.ShowDialog(this);
        }

        private void PuzzleFromLua(bool hardMode)
        {
            using var dlg = new OpenFileDialog { Title = "Lua script", Filter = "Lua files (*.lua)|*.lua|All files|*.*" };
            if (dlg.ShowDialog(this) != DialogResult.OK) return;

            string text;
            try { text = System.IO.File.ReadAllText(dlg.FileName); }
            catch (Exception ex)
            {
                MessageBox.Show(this, "Could not read the file:\n" + ex.Message, "Code Puzzle", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string name = System.IO.Path.GetFileName(dlg.FileName);
            if (!name.EndsWith(".lua", StringComparison.OrdinalIgnoreCase)) name += ".lua";
            var pieces = LuaPuzzles.Split(text, name);
            if (pieces.Count < 2)
            {
                MessageBox.Show(this, "Could not split that file into enough blocks.", "Code Puzzle", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            LuaPuzzle(System.IO.Path.GetFileNameWithoutExtension(name) + " Puzzle", name, pieces, hardMode);
        }

        private void PuzzleFromCSharp(bool hardMode)
        {
            using var dlg = new OpenFileDialog
            {
                Title = "C# source",
                Filter = "C# files (*.cs)|*.cs|All files|*.*",
                FileName = "Program.cs",
            };
            if (dlg.ShowDialog(this) != DialogResult.OK) return;

            string text;
            try { text = System.IO.File.ReadAllText(dlg.FileName); }
            catch (Exception ex)
            {
                MessageBox.Show(this, "Could not read the file:\n" + ex.Message, "Code Puzzle", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string name = System.IO.Path.GetFileName(dlg.FileName);
            var pieces = ComponentSplitter.SplitCSharp(text, name);
            if (pieces.Count < 2)
            {
                MessageBox.Show(this, "Could not split that file into enough blocks.", "Code Puzzle", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // dummy header so the form still works; all real blocks go in the source tab
            var dummy = new List<ComponentSplitter.Piece>
            {
                new() { Title = "File", Tip = "C# puzzle uses the source tab.", Code = "// " + name + "\r\n" }
            };
            string title = System.IO.Path.GetFileNameWithoutExtension(name) + " Puzzle";
            using var form = new CodePuzzleForm(this, title, name, dummy, name, pieces, hardMode);
            form.ShowDialog(this);
        }



        private static void PaintMenu(ToolStripMenuItem item)
        {
            item.ForeColor = Color.FromArgb(220, 224, 228);
            foreach (ToolStripItem child in item.DropDownItems)
            {
                child.ForeColor = Color.FromArgb(220, 224, 228);
                if (child is ToolStripMenuItem sub) PaintMenu(sub);
            }
        }

        // =========================================================
        //  Left helper panel
        // =========================================================
        private void BuildLeftPanel()
        {
            var layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 9,
                Padding = new Padding(8),
                BackColor = Look.Card,
            };
            for (int r = 0; r < 7; r++) layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));   // info box
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));       // buttons

            var searchLabel = new Label { Text = "Search", AutoSize = true, Margin = new Padding(3, 6, 3, 4), ForeColor = Look.Muted, Font = new Font("Segoe UI", 10f, FontStyle.Bold) };
            var catLabel = new Label { Text = "Category", AutoSize = true, Margin = new Padding(3, 14, 3, 4), ForeColor = Look.Muted, Font = new Font("Segoe UI", 10f, FontStyle.Bold) };
            var snipLabel = new Label { Text = "Snippet", AutoSize = true, Margin = new Padding(3, 14, 3, 4), ForeColor = Look.Muted, Font = new Font("Segoe UI", 10f, FontStyle.Bold) };

            _searchBox.Dock = DockStyle.Fill;
            _searchBox.BackColor = Look.Field;
            _searchBox.ForeColor = Look.Text;
            _searchBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            _searchBox.TextChanged += (s, e) => RefreshSnippetList();
            _searchBox.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Escape) { _searchBox.Text = ""; e.SuppressKeyPress = true; }
                else if (e.KeyCode == Keys.Down && _snippetBox.Items.Count > 0) { _snippetBox.Focus(); e.SuppressKeyPress = true; }
            };
            _autoExplainBox.Margin = new Padding(3, 6, 3, 3);

            foreach (var box in new[] { _categoryBox, _snippetBox })
            {
                box.Dock = DockStyle.Fill;
                box.FlatStyle = FlatStyle.Flat;
                box.BackColor = Look.Field;
                box.ForeColor = Look.Text;
            }

            _infoBox.Dock = DockStyle.Fill;
            _infoBox.ReadOnly = true;
            _infoBox.BackColor = Look.Field;
            _infoBox.ForeColor = Look.Text;
            _infoBox.BorderStyle = System.Windows.Forms.BorderStyle.None;
            _infoBox.HandleCreated += (s, e) => Look.DarkScrollBars(_infoBox, true);
            _infoBox.Font = new Font("Segoe UI", 10f);
            _infoBox.WordWrap = true;

            _insertBtn.Dock = DockStyle.Fill;
            _insertBtn.Height = 34;
            _insertBtn.Click += (s, e) => InsertSnippet();
            _wizardBtn.Dock = DockStyle.Fill;
            _wizardBtn.Height = 34;
            _wizardBtn.Click += (s, e) => OpenWizard();

            var buttonRow = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, AutoSize = true, Margin = new Padding(0) };
            buttonRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            buttonRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            buttonRow.Controls.Add(_wizardBtn, 0, 0);
            buttonRow.Controls.Add(_insertBtn, 1, 0);

            layout.Controls.Add(searchLabel, 0, 0);
            layout.Controls.Add(_searchBox, 0, 1);
            layout.Controls.Add(catLabel, 0, 2);
            layout.Controls.Add(_categoryBox, 0, 3);
            layout.Controls.Add(snipLabel, 0, 4);
            layout.Controls.Add(_snippetBox, 0, 5);
            layout.Controls.Add(_autoExplainBox, 0, 6);
            layout.Controls.Add(_infoBox, 0, 7);
            layout.Controls.Add(buttonRow, 0, 8);

            _snippetPanel.Controls.Add(layout);

            foreach (var c in SnippetLibrary.Categories)
                _categoryBox.Items.Add(c);

            _categoryBox.SelectedIndexChanged += (s, e) => RefreshSnippetList();
            _snippetBox.SelectedIndexChanged += (s, e) => ShowSnippet(_snippetBox.SelectedItem as Snippet);

            if (_categoryBox.Items.Count > 0) _categoryBox.SelectedIndex = 0;
        }

        private void ShowSnippet(Snippet sn)
        {
            _infoBox.Clear();
            if (sn == null) return;

            var bold = new Font("Segoe UI", 12f, FontStyle.Bold);
            var head = new Font("Segoe UI", 9f, FontStyle.Bold);
            var body = new Font("Segoe UI", 10f);
            var code = new Font("Consolas", 10f);

            void Add(string text, Font f, Color c)
            {
                _infoBox.SelectionStart = _infoBox.TextLength;
                _infoBox.SelectionFont = f;
                _infoBox.SelectionColor = c;
                _infoBox.AppendText(text);
            }

            Add(sn.Name + "\n\n", bold, Color.FromArgb(140, 180, 255));
            Add("WHAT IT IS\n", head, Color.Gray);
            Add(sn.Explain + "\n\n", body, Look.Text);
            Add("SYNTAX\n", head, Color.Gray);
            Add(sn.Syntax + "\n\n", code, EditorLook.Keyword);
            Add("EXAMPLE\n", head, Color.Gray);
            Add(sn.Example, code, EditorLook.Type);

            _infoBox.SelectionStart = 0;
            _infoBox.ScrollToCaret();
        }

        /// <summary>Fill the keyword dropdown: search results if the search box has text, otherwise the chosen category.</summary>
        private void RefreshSnippetList()
        {
            string term = _searchBox.Text.Trim();
            bool searching = term.Length > 0;

            var items = searching
                ? SnippetLibrary.Search(term)
                : SnippetLibrary.InCategory(_categoryBox.SelectedItem as string);

            _snippetBox.BeginUpdate();
            _snippetBox.Items.Clear();
            foreach (var sn in items) _snippetBox.Items.Add(sn);
            _snippetBox.EndUpdate();

            _categoryBox.Enabled = !searching;

            if (_snippetBox.Items.Count > 0)
                _snippetBox.SelectedIndex = 0;
            else
            {
                ShowSnippet(null);
                if (searching)
                    _infoBox.Text = "No snippets match \"" + term + "\".\n\nTry a shorter word, e.g. loop, list, text, number, pointer.";
            }
        }

        /// <summary>Show a snippet in the panel, switching category / leaving search if needed.</summary>
        private void SelectSnippet(Snippet sn)
        {
            if (sn == null) return;
            if (_searchBox.Text.Length > 0)
            {
                if (_snippetBox.Items.Contains(sn)) { _snippetBox.SelectedItem = sn; return; }
                _searchBox.Text = "";   // back to category mode
            }
            if (!Equals(_categoryBox.SelectedItem, sn.Category))
                _categoryBox.SelectedItem = sn.Category;
            _snippetBox.SelectedItem = sn;
        }

        private void InsertSnippet()
        {
            if (_snippetBox.SelectedItem is not Snippet sn) return;
            InsertCode(sn.Example);
        }

        private void OpenWizard()
        {
            if (_snippetBox.SelectedItem is not Snippet sn) return;
            using var dlg = new SnippetWizardForm(sn);
            if (dlg.ShowDialog(this) == DialogResult.OK)
                InsertCode(dlg.ResultCode);
        }

        private void InsertCode(string code)
        {
            int pos = _editor.CurrentPosition;
            _editor.InsertText(pos, code);
            _editor.GotoPosition(pos + code.Length);
            _editor.Focus();
        }

        /// <summary>Code Puzzle: open two tabs and put the finished .h and .cpp in them.</summary>
        public void OpenPuzzleTabs(string headerCode, string cppCode, string hName = "GravityLiftComponent.h", string cppName = "GravityLiftComponent.cpp")
        {
            void Fill(string name, string text)
            {
                EditorDoc doc;
                if (_activeDoc != null && _activeDoc.IsBlank)
                    doc = _activeDoc;
                else
                    doc = NewDocument();
                doc.Editor.Text = text ?? "";
                doc.Editor.EmptyUndoBuffer();
                doc.SuggestedName = name;
                ConfigureLanguage(doc.Editor, name);     // C# and Lua get their own colours
                doc.Dirty = true;
                doc.UpdateTab();
                SwitchTo(doc);
            }
            if (!string.IsNullOrEmpty(hName)) Fill(hName, headerCode);
            if (!string.IsNullOrEmpty(cppName)) Fill(cppName, cppCode);
        }

        // =========================================================
        //  Editor (Scintilla = the Notepad++ engine)
        // =========================================================

        /// <summary>Set Scintilla lexer and keywords for the file type (.cs = C#, everything else = C++).</summary>
        private void ConfigureLanguage(Scintilla ed, string path)
        {
            bool csharp = path != null && path.EndsWith(".cs", StringComparison.OrdinalIgnoreCase);
            if (path != null && path.EndsWith(".lua", StringComparison.OrdinalIgnoreCase))
            {
                // the Lua lexer uses the same style numbers as the C++ one, except 8 ([[long text]]) and 13 (second word list)
                ed.LexerName = "lua";
                ed.Styles[8].ForeColor = ed.Styles[Style.Cpp.String].ForeColor;
                ed.Styles[13].ForeColor = ed.Styles[Style.Cpp.Word2].ForeColor;
                ed.SetKeywords(0, "and break do else elseif end false for function if in local nil not or repeat return then true until while");
                ed.SetKeywords(1, "_G _VERSION assert collectgarbage dofile error getfenv getmetatable ipairs load loadfile loadstring next pairs pcall print " +
                    "rawequal rawget rawset require select self setfenv setmetatable tonumber tostring type unpack xpcall math string table os io coroutine debug " +
                    "System Script Physics Particle");
            }
            else if (csharp)
            {
                ed.LexerName = "cpp";   // Scintilla's cpp lexer also colours C#
                ed.SetKeywords(0,
                    "abstract as base bool break byte case catch char checked class const continue decimal default " +
                    "delegate do double else enum event explicit extern false finally fixed float for foreach goto " +
                    "if implicit in int interface internal is lock long namespace new null object operator out " +
                    "override params private protected public readonly ref return sbyte sealed short sizeof " +
                    "stackalloc static string struct switch this throw true try typeof uint ulong unchecked unsafe " +
                    "ushort using virtual void volatile while async await var");
                ed.SetKeywords(1,
                    "List Dictionary HashSet Queue Stack Task Task<> IEnumerable IList IDictionary " +
                    "StringBuilder Console Math DateTime TimeSpan Guid Exception ArgumentException " +
                    "InvalidOperationException NotImplementedException");
            }
            else if (path != null && (path.EndsWith(".js", StringComparison.OrdinalIgnoreCase) || path.EndsWith(".mjs", StringComparison.OrdinalIgnoreCase)))
            {
                ed.LexerName = "cpp";   // the same lexer colours JavaScript
                ed.Styles[20].ForeColor = ed.Styles[Style.Cpp.String].ForeColor;      // `text ${x}`
                ed.Styles[14].ForeColor = ed.Styles[Style.Cpp.String].ForeColor;      // /regex/
                ed.SetKeywords(0, "async await break case catch class const continue debugger default delete do else export extends false finally for from function get if import in " +
                    "instanceof let new null of return set static super switch this throw true try typeof undefined var void while with yield");
                ed.SetKeywords(1, "Array Boolean Date Error JSON Map Math Number Object Promise Proxy RegExp Set String Symbol WeakMap console document window localStorage navigator " +
                    "performance requestAnimationFrame cancelAnimationFrame addEventListener removeEventListener setTimeout setInterval clearTimeout clearInterval fetch THREE");
            }
            else if (path != null && (path.EndsWith(".html", StringComparison.OrdinalIgnoreCase) || path.EndsWith(".htm", StringComparison.OrdinalIgnoreCase) || path.EndsWith(".css", StringComparison.OrdinalIgnoreCase)))
            {
                // these lexers have style numbers of their own: take the C++ colours by meaning
                Color word = ed.Styles[Style.Cpp.Word].ForeColor, type = ed.Styles[Style.Cpp.Word2].ForeColor, text = ed.Styles[Style.Cpp.String].ForeColor,
                      note = ed.Styles[Style.Cpp.Comment].ForeColor, number = ed.Styles[Style.Cpp.Number].ForeColor, plain = ed.Styles[Style.Default].ForeColor;
                void Paint(Color c, params int[] styles) { foreach (int n in styles) { ed.Styles[n].ForeColor = c; ed.Styles[n].Bold = false; } }
                if (path.EndsWith(".css", StringComparison.OrdinalIgnoreCase))
                {
                    ed.LexerName = "css";
                    Paint(plain, 0, 5, 8, 11); Paint(word, 1, 6, 7, 12, 15); Paint(type, 2, 3, 4, 10, 16, 17, 18); Paint(text, 13, 14); Paint(note, 9);
                }
                else
                {
                    ed.LexerName = "hypertext";
                    Paint(plain, 0, 8, 10, 41, 46, 50); Paint(word, 1, 2, 11, 21, 47); Paint(type, 3, 4); Paint(text, 6, 7, 48, 49, 51, 52); Paint(number, 5, 45); Paint(note, 9, 42, 43, 44);
                    ed.SetKeywords(1, "async await break case catch class const continue default delete do else export extends false finally for from function if import in instanceof let new null of " +
                        "return static super switch this throw true try typeof undefined var void while yield");
                }
            }
            else
            {
                // keep the existing C++ setup (already done in SetupEditor)
                ed.LexerName = "cpp";
            }
        }

        private void SetupEditor(Scintilla ed)
        {
            ed.Dock = DockStyle.Fill;
            ed.BorderStyle = ScintillaNET.BorderStyle.None;
            ed.HandleCreated += (s, e) => Look.DarkScrollBars(ed, EditorLook.Dark);

            EditorLook.Apply(ed);          // fonts and colours (PadLook.cs)
            EditorLook.ColourNames(ed);

            // C++ words
            ed.LexerName = "cpp";
            // keyword set 0 = language keywords, set 1 = types/std stuff
            ed.SetKeywords(0,
                "alignas alignof and asm auto bool break case catch char char16_t char32_t class const constexpr " +
                "const_cast continue decltype default delete do double dynamic_cast else enum explicit export extern " +
                "false float for friend goto if inline int long mutable namespace new noexcept not nullptr operator or " +
                "override final private protected public register reinterpret_cast return short signed sizeof static " +
                "static_assert static_cast struct switch template this thread_local throw true try typedef typeid " +
                "typename union unsigned using virtual void volatile wchar_t while");
            ed.SetKeywords(1,
                "std string vector array map unordered_map set list deque pair tuple unique_ptr shared_ptr weak_ptr " +
                "make_unique make_shared size_t int8_t int16_t int32_t int64_t uint8_t uint16_t uint32_t uint64_t " +
                "cout cin endl move function optional");

            // line numbers (margin 0)
            ed.Margins[0].Type = MarginType.Number;
            ed.Margins[0].Width = 50;

            // current line highlight
            ed.CaretLineVisible = true;

            // tabs as 4 spaces, auto-indent
            ed.TabWidth = 4;
            ed.UseTabs = false;
            ed.IndentationGuides = IndentView.LookBoth;
            ed.CharAdded += Editor_CharAdded;

            // brace matching
            ed.UpdateUI += Editor_UpdateUI;

            // code checker squiggles + hover tips
            ed.Indicators[IndError].Style = IndicatorStyle.Squiggle;
            ed.Indicators[IndError].ForeColor = Color.Red;
            ed.Indicators[IndWarn].Style = IndicatorStyle.Squiggle;
            ed.Indicators[IndWarn].ForeColor = Color.FromArgb(230, 140, 0);
            ed.Indicators[IndTip].Style = IndicatorStyle.Dots;
            ed.Indicators[IndTip].ForeColor = Color.FromArgb(0, 150, 0);
            ed.MouseDwellTime = 400;
            ed.DwellStart += Editor_DwellStart;
            ed.DwellEnd += (s, e) => ed.CallTipCancel();
            ed.TextChanged += (s, e) => { if (s == _editor) RestartCheckTimer(); };
            // (dirty tracking is per tab: see NewDocument)
        }

        // keep the indent of the previous line when pressing Enter, add one after '{'
        private void Editor_CharAdded(object sender, CharAddedEventArgs e)
        {
            if (e.Char != '\n') return;
            var ed = (Scintilla)sender;
            int line = ed.CurrentLine;
            if (line == 0) return;

            var prev = ed.Lines[line - 1];
            int indent = prev.Indentation;
            if (prev.Text.TrimEnd().EndsWith("{")) indent += ed.TabWidth;

            ed.Lines[line].Indentation = indent;
            ed.GotoPosition(ed.Lines[line].IndentPosition);
        }

        private void Editor_UpdateUI(object sender, UpdateUIEventArgs e)
        {
            if (sender != _editor) return;   // a tab that isn't the one you're working in

            // status bar
            int line = _editor.CurrentLine;
            UpdatePosLabel();

            // brace match
            int caret = _editor.CurrentPosition;
            int bracePos = -1;
            if (caret > 0 && IsBrace(_editor.GetCharAt(caret - 1))) bracePos = caret - 1;
            else if (IsBrace(_editor.GetCharAt(caret))) bracePos = caret;

            if (bracePos >= 0)
            {
                int match = _editor.BraceMatch(bracePos);
                if (match == Scintilla.InvalidPosition) _editor.BraceBadLight(bracePos);
                else _editor.BraceHighlight(bracePos, match);
            }
            else
            {
                _editor.BraceHighlight(Scintilla.InvalidPosition, Scintilla.InvalidPosition);
            }

            // moved to another line -> re-check (the line you're typing on is skipped for "missing ;")
            if (line != _lastCaretLine)
            {
                _lastCaretLine = line;
                RestartCheckTimer();
            }

            UpdateCursorHelp();
        }

        /// <summary>CryChecker on the open tab, with its partner .h/.cpp (from its tab, or from disk) as extra context.</summary>
        private List<Problem> CryProblemsForActiveTab()
        {
            var files = new List<CryChecker.SourceFile>
            {
                new() { Name = _currentFile != null ? Path.GetFileName(_currentFile) : null, Code = _editor.Text },
            };
            if (_currentFile != null)
            {
                foreach (var ext in new[] { ".h", ".hpp", ".cpp" })
                {
                    string other = Path.ChangeExtension(_currentFile, ext);
                    if (string.Equals(other, _currentFile, StringComparison.OrdinalIgnoreCase)) continue;
                    var tab = FindDoc(other);
                    string code = tab != null ? tab.Editor.Text
                                : File.Exists(other) && new FileInfo(other).Length < 300_000 ? File.ReadAllText(other) : null;
                    if (code != null) { files.Add(new() { Name = Path.GetFileName(other), Code = code }); break; }
                }
            }
            var list = CryChecker.Check(files).Where(f => f.File == 0).Select(f => f.Problem).ToList();
            // project rules (Enabled, a Set node per property) are not compiler errors: on a file in a tab they are warnings
            foreach (var p in list)
                if (p.Kind == ProblemKind.Error && CryChecker.IsProjectRule(p.Message)) p.Kind = ProblemKind.Warning;
            return list;
        }

        private void UpdatePosLabel()
        {
            if (_editor == null) { _posLabel.Text = ""; return; }
            int line = _editor.CurrentLine;
            int col = _editor.GetColumn(_editor.CurrentPosition);
            _posLabel.Text = $"Ln {line + 1}, Col {col + 1}";
        }

        // =========================================================
        //  Explain the word under the cursor
        // =========================================================
        private void UpdateCursorHelp()
        {
            if (!_autoExplainBox.Checked || _editor == null) return;

            int pos = _editor.CurrentPosition;
            int start = _editor.WordStartPosition(pos, true);
            int end = _editor.WordEndPosition(pos, true);
            if (end <= start) return;

            string word = _editor.GetTextRange(start, end - start);
            if (start == _lastHelpStart && word == _lastHelpWord) return;   // same word as last time
            _lastHelpStart = start;
            _lastHelpWord = word;

            // ignore words inside comments and strings
            int style = _editor.GetStyleAt(start);
            if (style == Style.Cpp.Comment || style == Style.Cpp.CommentLine || style == Style.Cpp.CommentDoc ||
                style == Style.Cpp.CommentLineDoc || style == Style.Cpp.String || style == Style.Cpp.Character)
                return;

            var sn = SnippetLibrary.FindForWord(word, _editor.Lines[_editor.CurrentLine].Text);
            if (sn != null && !ReferenceEquals(sn, _snippetBox.SelectedItem))
                SelectSnippet(sn);
        }

        // =========================================================
        //  Code checker
        // =========================================================
        private void BuildProblemsPanel()
        {
            _problemHeader.Dock = DockStyle.Top;
            _problemHeader.Height = 22;
            _problemHeader.Padding = new Padding(4, 4, 0, 0);
            _problemHeader.Font = new Font(Font, FontStyle.Regular);
            _problemHeader.ForeColor = Look.Muted;
            _problemHeader.BackColor = Look.Card;
            _problemHeader.Text = "Problems";

            _problemList.Dock = DockStyle.Fill;
            _problemList.BackColor = Look.Back;
            _problemList.ForeColor = Look.Text;
            _problemList.BorderStyle = System.Windows.Forms.BorderStyle.None;
            _problemList.HandleCreated += (s, e) => Look.DarkScrollBars(_problemList, true);
            // the column titles are light in Windows: drawn here, the rows are drawn as always
            _problemList.OwnerDraw = true;
            _problemList.DrawItem += (s, e) => e.DrawDefault = true;
            _problemList.DrawSubItem += (s, e) => e.DrawDefault = true;
            _problemList.DrawColumnHeader += (s, e) =>
            {
                using (var b = new SolidBrush(Look.Card)) e.Graphics.FillRectangle(b, e.Bounds);
                using (var pen = new Pen(Look.Line)) e.Graphics.DrawLine(pen, e.Bounds.Left, e.Bounds.Bottom - 1, e.Bounds.Right, e.Bounds.Bottom - 1);
                TextRenderer.DrawText(e.Graphics, e.Header.Text, _problemList.Font, Rectangle.Inflate(e.Bounds, -4, 0), Look.Muted, Look.OneLine);
            };
            _problemList.View = System.Windows.Forms.View.Details;
            _problemList.FullRowSelect = true;
            _problemList.HideSelection = false;
            _problemList.MultiSelect = false;
            _problemList.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.Nonclickable;
            _problemList.Columns.Add("Line", 55);
            _problemList.Columns.Add("Type", 75);
            _problemList.Columns.Add("Problem", 900);
            _problemList.DoubleClick += (s, e) => GotoSelectedProblem();
            _problemList.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter) { GotoSelectedProblem(); e.Handled = true; }
            };

            var problemMenu = new ContextMenuStrip();
            problemMenu.Items.Add("Ask AI about this problem", null, (s, e) => AiExplainProblem());
            problemMenu.Items.Add("Go to line", null, (s, e) => GotoSelectedProblem());
            _problemList.ContextMenuStrip = problemMenu;

            _problemsPanel.Controls.Add(_problemList);
            _problemsPanel.Controls.Add(_problemHeader);
            BuildAiTab();

            _checkTimer.Tick += (s, e) => RunChecker();
        }

        private void RestartCheckTimer()
        {
            _checkTimer.Stop();
            if (_checkerOn) _checkTimer.Start();
        }

        private void RunChecker()
        {
            _checkTimer.Stop();
            if (_editor == null)
            {
                _problems = new List<Problem>();
                _problemList.Items.Clear();
                return;
            }

            foreach (int ind in new[] { IndError, IndWarn, IndTip })
            {
                _editor.IndicatorCurrent = ind;
                _editor.IndicatorClearRange(0, _editor.TextLength);
            }
            _problemList.Items.Clear();

            // text files (like the check rules .md) aren't C++: nothing to check
            bool cmake = _currentFile != null && CMakeChecker.IsCMakeFile(_currentFile);
            bool notCode = !cmake && _currentFile != null && System.Text.RegularExpressions.Regex.IsMatch(_currentFile, @"\.(md|txt|json|xml|ini|cfg|log)$", System.Text.RegularExpressions.RegexOptions.IgnoreCase);
            if (!_checkerOn || notCode)
            {
                _problems = new List<Problem>();
                return;
            }

            if (cmake)
            {
                // CMakeLists.txt: its own checks (brackets, cut-off file, key lines, listed files on disk). Positions need \n line ends.
                string raw = _editor.Text;
                _problems = raw.Contains("\r\n") ? new List<Problem>() : CMakeChecker.Check(raw, Path.GetDirectoryName(_currentFile));
                if (raw.Contains("\r\n"))
                {
                    // the checker counts with \n; move each problem to the right place in the CRLF text
                    var lineStarts = new List<int> { 0 };
                    for (int i = 0; i < raw.Length; i++) if (raw[i] == '\n') lineStarts.Add(i + 1);
                    foreach (var p in CMakeChecker.Check(raw, Path.GetDirectoryName(_currentFile)))
                    {
                        p.Start = p.Line < lineStarts.Count ? lineStarts[p.Line] : 0;
                        _problems.Add(p);
                    }
                }
            }
            else if (_currentFile != null && _currentFile.EndsWith(".lua", StringComparison.OrdinalIgnoreCase))
            {
                // Lua: a real 5.1 syntax check (the C++ checks would be wrong for every line)
                var e = LuaSyntax.Check(_editor.Text);
                _problems = new List<Problem>();
                if (e != null) _problems.Add(new Problem { Line = e.Line - 1, Start = e.Start, Length = e.Length, Kind = ProblemKind.Error, Message = e.Message });
            }
            else if (WebBuild.IsWeb(_currentFile ?? "")) _problems = new List<Problem>();      // the C++ checks would be wrong for every line; the page test checks it for real
            else
            _problems = CodeChecker.Check(_editor.Text, _editor.CurrentLine);
            // CRYENGINE rules too (with the partner .h/.cpp, so functions are matched with their registration)
            if (!cmake && _aiCryModeBox.Checked && System.Text.RegularExpressions.Regex.IsMatch(_editor.Text, @"IEntityComponent|Schematyc|SCHEMATYC_|gEnv|CRY_|Cry::"))
            {
                try { _problems.AddRange(CryProblemsForActiveTab()); }
                catch { /* the engine checks are extra: never break typing */ }
                _problems = _problems.OrderBy(p => p.Line).ToList();
            }
            int textLen = _editor.TextLength;

            _problemList.BeginUpdate();
            foreach (var p in _problems)
            {
                if (p.Start < textLen)
                {
                    _editor.IndicatorCurrent = p.Kind == ProblemKind.Error ? IndError : p.Kind == ProblemKind.Warning ? IndWarn : IndTip;
                    _editor.IndicatorFillRange(p.Start, Math.Min(p.Length, textLen - p.Start));
                }

                var item = new ListViewItem((p.Line + 1).ToString()) { Tag = p };
                item.SubItems.Add(p.Kind.ToString());
                item.SubItems.Add(p.Message);
                item.ForeColor = p.Kind == ProblemKind.Error ? Look.Red
                               : p.Kind == ProblemKind.Warning ? Color.FromArgb(230, 165, 70)
                               : Look.Green;
                _problemList.Items.Add(item);
            }
            _problemList.EndUpdate();

            _problemHeader.Text = _problems.Count == 0
                ? "Problems — none found"
                : $"Problems ({_problems.Count}) — double-click one to jump to it, or hover the squiggle in the code";
        }

        private void GotoSelectedProblem()
        {
            if (_problemList.SelectedItems.Count == 0) return;
            if (_problemList.SelectedItems[0].Tag is not Problem p) return;
            if (_editor == null || p.Start > _editor.TextLength) return;
            _editor.GotoPosition(p.Start);
            _editor.Focus();
        }

        private void Editor_DwellStart(object sender, DwellEventArgs e)
        {
            if (e.Position < 0 || sender != _editor) return;
            var p = _problems.FirstOrDefault(x => e.Position >= x.Start && e.Position <= x.Start + x.Length);
            if (p != null)
                _editor.CallTipShow(e.Position, p.Kind + ": " + p.Message);
        }

        private static bool IsBrace(int c) => c is '(' or ')' or '[' or ']' or '{' or '}';

        // =========================================================
        //  AI helper (local model on your GPU)
        // =========================================================
        private void BuildAiTab()
        {
            // this method says what the controls do; where they sit is in AiPanelView.cs
            _aiLoadBtn.Click += (s, e) => PickModelFile();
            _aiDownloadBtn.Click += async (s, e) => await DownloadModel();
            _aiServerBtn.Click += (s, e) => ShowServerWindow();
            _aiTip.SetToolTip(_aiServerBtn, "Qwen4 runs in llama.cpp's own llama-server in the background.\n" +
                "Start / stop it, download the newest llama.cpp, set the thinking level and see its log.\n" +
                "Same window as AI > Model > llama-server (Qwen4).");
            _aiTip.SetToolTip(_aiLoadBtn, "Load a model file you already have.");
            foreach (var m in AiEngine.Models) _aiModelBox.Items.Add(m);
            _aiModelUiLoading = true;
            _aiModelBox.SelectedItem = AiEngine.SelectedModel;
            SetupGpuNumberBox(AiEngine.SelectedModel);
            _aiThreadsBox.Maximum = AiEngine.MaxCpuThreads;
            _aiThreadsBox.Value = AiEngine.CpuThreads;
            _aiModelUiLoading = false;
            _aiModelBox.SelectedIndexChanged += (s, e) => AiModelChanged();
            _ai.ThinkingSink = t => OnUi(new Action(() => AiThinkingPiece(t)));
            _aiLayersBox.ValueChanged += (s, e) => AiLayersChanged();
            _aiThreadsBox.ValueChanged += (s, e) => AiThreadsChanged();
            _aiTip.SetToolTip(_aiThreadsBox, "CPU cores used for the part of the model in system RAM.\n" +
                "4 is usually as fast as 6 (RAM speed is the limit) and leaves 2 cores for Windows.");
            _aiLimitBox.Value = (decimal)Math.Clamp(AiEngine.GpuLimitGb, 1, 128);
            _aiLimitBox.ValueChanged += (s, e) =>
            {
                if (_aiModelUiLoading) return;
                AiEngine.GpuLimitGb = (double)_aiLimitBox.Value;
                if (_ai.IsLoaded) _ai.Unload();   // reloads with the new limit on the next question
                UpdateAiStatus();
            };
            _aiTip.SetToolTip(_aiLimitBox, "Most graphics-card memory the AI may use (8 GB card: 7.5).\n" +
                "Big 'GPU + RAM' models never put more experts on the card than fit under this,\n" +
                "so nothing spills into slow shared memory (that was making the driver crash).");
            _aiReviewBox.CheckedChanged += (s, e) => ReviewTools.Enabled = _aiReviewBox.Checked;
            _aiTip.SetToolTip(_aiReviewBox, "After an agent answer with code: the agent reviews its own files against the task, the guide, the knowledge\n" +
                "and the checker results (with its tools), and fixes what it finds. For C++ the second review plays the code through\n" +
                "with real numbers: signals, math, order of calls. Then Self-check, then Build & fix.");
            _aiBuildBox.CheckedChanged += (s, e) => EngineBuild.Enabled = _aiBuildBox.Checked;
            _aiTip.SetToolTip(_aiBuildBox, "After an agent answer (asks first, backs up what it replaces):\n" +
                "- an editor plugin (CMakeLists.txt with CryEditorPlugin): written to the engine's Code\\Sandbox\\Plugins\\<name>, target <name>\n" +
                "- a game component: written to the game project's Code\\Components, added to its CMakeLists.txt, target Game\n" +
                "- a C# program (.csproj): written to a new folder in your C# projects folder (AI > Build), built with dotnet build\n" +
                "then built with the real CMake + MSBuild (from solutions\\win64\\CMakeCache.txt), and the REAL compiler errors\n" +
                "go to the AI to fix, then it builds again (AI > Build).");
            _aiTip.SetToolTip(_aiCryModeBox, "CRYENGINE checks and the CRYENGINE guide. Turn off for plain C++.");
            _aiCryModeBox.CheckedChanged += (s, e) => RunChecker();
            _aiTip.SetToolTip(_aiDeepReasoningBox, "Quick answers (Shift+Enter) only: sends more from the Knowledge folder with the question (slower).\nAuto-on when the question or previous answer looks unsure.\n" +
                "The agent (Enter) doesn't use this box: it looks things up itself, on GitHub too.\n" +
                "");
            _aiTip.SetToolTip(_aiSelfCheckBox, "After each answer the app checks the code for simple mistakes ({ } ( ) not closed,\n" +
                "class without }; , text never closed). If it finds any, it asks the AI once to fix just those.");
            var outMenu = new ContextMenuStrip();
            outMenu.ShowImageMargin = false;
            outMenu.Items.Add("Copy", null, (s, e) => CopyAiSelection());
            // Ctrl+C / Ctrl+Insert copy too, without the code-box borders
            _aiOutput.KeyDown += (s, e) =>
            {
                if ((e.Control && e.KeyCode == Keys.C) || (e.Control && e.KeyCode == Keys.Insert))
                {
                    e.SuppressKeyPress = true;
                    e.Handled = true;
                    CopyAiSelection();
                }
            };
            outMenu.Items.Add("Teach a rule from this text...", null, (s, e) => TeachRule());
            _aiOutput.ContextMenuStrip = outMenu;

            _aiInsertBtn.Click += (s, e) => InsertCodeFromAnswer();
            _aiSplitBtn.Click += (s, e) => SaveSplit(FillAnswerBlocks());
            _aiSaveAllBtn.Click += (s, e) => SaveAnswerFiles();
            _aiLibAddBtn.Click += (s, e) => AddAnswerToLibrary();
            _aiApplyBtn.Click += (s, e) => ApplyAnswerToEditor();
            _aiTip.SetToolTip(_aiApplyBtn, "Replace the code this question was about with the answer.");
            _aiTip.SetToolTip(_aiInsertBtn, "Insert the first code block from the answer at the cursor.");
            _aiTip.SetToolTip(_aiSplitBtn, "Save the answer as a .h and a .cpp.");
            _aiTip.SetToolTip(_aiSaveAllBtn, "Save every file in the answer into a folder.");
            _aiTip.SetToolTip(_aiLibAddBtn, "Save code from the last answer as a code library entry (with a note and a history line),\n" +
                "so the AI gets it as a working example next time.");
            _aiTip.SetToolTip(_aiSkipPreviewBox, "Apply and save without the preview window. Whole-file answers still ask.");
            _aiInput.Font = new Font("Segoe UI", 10f);
            _aiInput.PlaceholderText = "Ask one thing — Enter to send";
            _aiInput.KeyDown += (s, e) =>
            {
                // Enter = the agent (Qwen4 looks things up first); Shift+Enter = a quick answer in one go
                if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; _quickNext = e.Shift; AiAskTyped(); _quickNext = false; }
            };
            _aiAskBtn.Click += (s, e) => AiAskTyped();
            _aiTip.SetToolTip(_aiAskBtn, "With Qwen4 every question runs as the agent: it searches your code folders (AI > Folders),\n" +
                "reads only the parts of files it needs, looks up real classes, the guide and your code library, then answers.\n" +
                "Shift+Enter = a quick answer in one go (no lookups). The in-app models always answer in one go.\n" +
                "Read only for now: new code comes in the answer, Insert / Save work as usual. Context 64K recommended.");
            _aiStopBtn.Click += (s, e) => _aiCts?.Cancel();
            _aiResetBtn.Click += (s, e) => ResetChat();
            _aiTip.SetToolTip(_aiResetBtn, "Reset chat: clear the AI tab and forget the last answer (same as AI > Reset chat).");
            // the server's log tells what it's doing: shown in the status line (Cindering... 74%)
            _ai.Server.LogLine += line =>
            {
                var u = ServerProgress.Parse(line);
                if (u != null) OnUi(new Action(() => OnServerProgress(u)));
            };
            _aiAttachBtn.Click += (s, e) => PickAttachments();
            _aiTip.SetToolTip(_aiAttachBtn, "Attach files from disk. They are sent as your EXISTING files with every question\n" +
                "(the AI keeps their names, structure and GUIDs) until you remove them. You can also drop files on the question box.\n" +
                "Pictures (.png .jpg .bmp .gif .webp .tif) are sent as images, so the AI can look at them\n" +
                "(Qwen4 with Picture input on, in AI > llama-server (Qwen4)...).");
            _aiInput.AllowDrop = true;
            _aiInput.DragEnter += (s, e) => { if (e.Data != null && e.Data.GetDataPresent(DataFormats.FileDrop)) e.Effect = DragDropEffects.Copy; };
            _aiInput.DragDrop += (s, e) => { if (e.Data?.GetData(DataFormats.FileDrop) is string[] dropped) AttachFiles(dropped); };

            _aiTip.SetToolTip(_aiSendTabsBox, "Also send the code of every other open editor tab (with your unsaved edits).\n" +
                "Saved files go as EXISTING (names, structure and GUIDs kept), untitled tabs as NEW code.");

            _aiOutput.ReadOnly = true;
            _aiOutput.Font = new Font("Segoe UI", 10f);

            // thinking panel above the answer: about 4 lines, drag the splitter to make it taller
            _thinkLabel.Text = "Thinking";
            _thinkBox.ReadOnly = true;
            _thinkBox.Font = new Font("Segoe UI", 9f);
            _thinkBox.ScrollBars = RichTextBoxScrollBars.Vertical;
            _thinkBox.DetectUrls = false;
            var thinkMenu = new ContextMenuStrip { ShowImageMargin = false };
            thinkMenu.Items.Add("Copy", null, (s, e) => { if (_thinkBox.SelectionLength > 0) Clipboard.SetText(_thinkBox.SelectedText); });
            thinkMenu.Items.Add("Copy all", null, (s, e) => { if (_thinkBox.TextLength > 0) Clipboard.SetText(_thinkBox.Text); });
            thinkMenu.Items.Add("Open log folder", null, (s, e) => OpenLogFolder());
            _thinkBox.ContextMenuStrip = thinkMenu;
            _aiTip.SetToolTip(_thinkLabel, "The AI's thinking (never used as the answer). Right-click the text to copy it.\n" +
                "Click the title to fold it, drag the line next to it to make it bigger. AI > Model > Show thinking panel hides it.");

            _aiView = new AiPanelView(new AiPanelView.Parts
            {
                Model = _aiModelBox,
                Status = _aiStatus,
                ThinkTitle = _thinkLabel,
                ThinkBox = _thinkBox,
                Chat = _aiOutput,
                Input = _aiInput,
                AskButtons = new Control[] { _aiAttachBtn, _aiAskBtn, _aiStopBtn, _aiResetBtn },
                AnswerButtons = new Control[] { _aiApplyBtn, _aiInsertBtn, _aiSplitBtn, _aiSaveAllBtn, _aiLibAddBtn, _aiSkipPreviewBox },
                QuestionChecks = new Control[] { _aiSendCodeBox, _aiSendTabsBox },
                Attached = _aiAttachRow,
                Settings = new (string, Control[], (Control, string)[])[]
                {
                    ("Model", new Control[] { _aiServerBtn, _aiLoadBtn, _aiDownloadBtn }, null),
                    ("Graphics card and processor", new Control[] { _aiGpuBox, _aiLayersLabel, _aiLayersBox, _aiLimitLabel, _aiLimitBox, _aiThreadsLabel, _aiThreadsBox }, null),
                    ("After each answer", null, new (Control, string)[]
                    {
                        (_aiCryModeBox, "CRYENGINE checks and the CRYENGINE guide. Turn it off for plain C++."),
                        (_aiSelfCheckBox, "The app checks the code for simple mistakes and asks the AI once to fix them."),
                        (_aiReviewBox, "The agent reviews its own files against the task, the guide and the knowledge, and fixes what it finds."),
                        (_aiBuildBox, "Builds the code for real and gives the compiler errors back to the AI. It asks before it writes anything."),
                    }),
                    ("Quick answers (Shift+Enter)", null, new (Control, string)[]
                    {
                        (_aiDeepReasoningBox, "Sends more from the Knowledge folder with the question. The agent (Enter) looks things up itself and doesn't use this."),
                    }),
                },
            }, new Font("Segoe UI", 9f));
            _aiView.Split.Panel1Collapsed = !_showThinking;
            _aiStatus.TextChanged += (s, e) => _aiView.StatusChanged();
            _aiStatus.MouseEnter += (s, e) => _aiTip.SetToolTip(_aiStatus, _aiStatus.Text + "\nClick for the Settings tab.");
            foreach (var box in new[] { _aiCryModeBox, _aiSelfCheckBox, _aiReviewBox, _aiBuildBox }) box.CheckedChanged += (s, e) => ShowWhatIsOn();
            ShowWhatIsOn();
            _aiPanel.BackColor = Look.Back;
            _aiPanel.Controls.Add(_aiView);

            if (_resetChatItem != null)
                _resetChatItem.ToolTipText = "Clear the AI tab and forget the last answer (its code, edits and targets).\n" +
                    "Attached files, the loaded model and your settings stay.";

            AiWrite("Tip: select some code and press Ctrl+E to have it explained, Ctrl+Shift+E to have it fixed, " +
                    "or type a question below. Everything runs on your own PC.\n\n", Color.Gray, false);
        }

        private void UpdateAiStatus()
        {
            var model = AiEngine.SelectedModel;
            string saved = AiEngine.SavedModelPath;
            _aiServerBtn.Visible = model.UsesServer;
            if (_ai.IsLoaded)
            {
                string where = !_ai.OnGpu ? "CPU only"
                    : _ai.SplitByExperts && _ai.GpuExperts < 0 ? "card filled automatically, the rest in RAM"
                    : _ai.SplitByExperts ? $"GPU + {_ai.GpuExperts} expert layers on GPU, other experts in RAM"
                    : _ai.GpuLayers >= 99 ? "GPU"
                    : $"GPU {_ai.GpuLayers} layers + RAM";
                if (_ai.UsingServer) where = "llama-server" + (_ai.Server.RunningBuild > 0 ? " b" + _ai.Server.RunningBuild : "") + ", " + where;
                _aiStatus.Text = "Ready (" + where + ")";
            }
            else if (model.UsesServer && (string.IsNullOrEmpty(LlamaServer.ExePath) || !File.Exists(LlamaServer.ExePath)))
                _aiStatus.Text = "Needs llama-server: click here, then llama-server\u2026";
            else if (!string.IsNullOrEmpty(saved) && File.Exists(saved))
                _aiStatus.Text = "Loads on first question";
            else
                _aiStatus.Text = "No file yet: click here to download or load the model";
            _aiDownloadBtn.Text = "Download model (" + model.SizeText + ")";
            _aiDownloadBtn.Visible = !_ai.IsLoaded && (string.IsNullOrEmpty(saved) || !File.Exists(saved));
        }

        /// <summary>Picked a different model in the dropdown: unload the old one, the new one loads on the next question.</summary>
        private void AiModelChanged()
        {
            if (_aiModelUiLoading || _aiModelBox.SelectedItem is not AiEngine.ModelInfo m) return;
            if (_aiBusy) { _aiModelUiLoading = true; _aiModelBox.SelectedItem = AiEngine.SelectedModel; _aiModelUiLoading = false; return; }
            AiEngine.SelectedModel = m;
            _ai.Unload();
            _aiModelUiLoading = true;
            SetupGpuNumberBox(m);
            _aiModelUiLoading = false;
            UpdateAiStatus();
            AiWrite("Switched to " + m.Name.Trim() + ". It loads on your next question.\n\n", Color.Gray, false);
        }

        /// <summary>
        /// The GPU number box means different things per model:
        /// normal model = "GPU layers" (99 = all), MoE model = "Experts on GPU" (layers whose experts also go on the GPU).
        /// </summary>
        /// <summary>Qwen4 with "Fill the graphics card automatically": llama.cpp decides, the Experts on GPU and GPU limit boxes aren't used.</summary>
        private static bool ServerAutoFit() => AiEngine.SelectedModel.UsesServer && LlamaServer.AutoFit;

        private void SetupGpuNumberBox(AiEngine.ModelInfo m)
        {
            bool auto = m.UsesServer && LlamaServer.AutoFit;
            _aiLayersBox.Enabled = !_aiBusy && !auto;
            _aiLimitBox.Enabled = !_aiBusy && !auto;
            if (auto)
            {
                _aiLayersLabel.Text = "Experts (auto):";
                _aiLayersBox.Maximum = m.LayerCount;
                _aiTip.SetToolTip(_aiLayersBox, "llama.cpp fills the graphics card automatically, the rest goes in RAM.\n" +
                    "Turn auto-fill off under AI > Model > llama-server (Qwen4) to set this number yourself.");
            }
            else if (m.IsMoE)
            {
                _aiLayersLabel.Text = "Experts on GPU:";
                _aiLayersBox.Maximum = m.LayerCount;
                _aiTip.SetToolTip(_aiLayersBox, "Every layer runs on the graphics card except the big 'expert' weights.\n" +
                    "This is how many layers also keep their experts on the card (0 = all experts in RAM).\n" +
                    "Out of memory when loading: lower it by 2. Loads fine: try raising it by 2 for more speed.");
            }
            else
            {
                _aiLayersLabel.Text = "GPU layers:";
                _aiLayersBox.Maximum = 99;
                _aiTip.SetToolTip(_aiLayersBox, "How many layers of the model go on the graphics card (99 = all).\n" +
                    "The rest runs from system RAM on the CPU.\nCrashes or 'out of memory' when loading: lower it. Slow but working: try raising it a little.");
            }
            _aiLayersBox.Value = Math.Clamp(AiEngine.GetGpuNumber(m), (int)_aiLayersBox.Minimum, (int)_aiLayersBox.Maximum);
        }

        /// <summary>Changed the GPU number: remember it, reload on the next question.</summary>
        private void AiLayersChanged()
        {
            if (_aiModelUiLoading) return;
            AiEngine.SetGpuNumber(AiEngine.SelectedModel, (int)_aiLayersBox.Value);
            if (_ai.IsLoaded) _ai.Unload();
            UpdateAiStatus();
        }

        /// <summary>Changed CPU threads: remember it, reload on the next question.</summary>
        private void AiThreadsChanged()
        {
            if (_aiModelUiLoading) return;
            AiEngine.CpuThreads = (int)_aiThreadsBox.Value;
            if (_ai.IsLoaded) _ai.Unload();
            UpdateAiStatus();
        }

        /// <summary>AI > Code index: engine Code folder (…\CRYENGINE_Source-5.7.1\Code). Its CryCommon + DefaultEntities headers are read.</summary>
        private void PickEngineFolder()
        {
            using var dlg = new FolderBrowserDialog
            {
                Description = "Pick your ENGINE folder (D:\\CRYENGINE_Source-5.7.1...) or its Code folder.",
                UseDescriptionForTitle = true,
            };
            string cur = ApiIndex.EngineCodeFolder;
            if (cur != null) dlg.SelectedPath = cur;
            if (dlg.ShowDialog(this) != DialogResult.OK) return;
            string picked = dlg.SelectedPath;
            // the engine's top folder is fine too: its Code folder is used (the class list reads Code\CryEngine\CryCommon)
            if (!Directory.Exists(Path.Combine(picked, "CryEngine", "CryCommon")) &&
                Directory.Exists(Path.Combine(picked, "Code", "CryEngine", "CryCommon")))
                picked = Path.Combine(picked, "Code");
            if (!Directory.Exists(Path.Combine(picked, "CryEngine", "CryCommon")))
            {
                MessageBox.Show(this, "That folder has no Code\\CryEngine\\CryCommon inside. Pick the engine folder (or its Code folder).", "Code index",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            ApiIndex.EngineCodeFolder = picked;
            _showIndexReady = true;
            ApiIndex.Rebuild();
            FileIndexes.StartAll();
            ShowAiTab();
            AiWrite("Reading the engine headers in " + picked + " (a few seconds)...\n", Color.Gray, false);
        }

        /// <summary>A piece of the answer itself (after any thinking). Only the answer goes in the answer box.</summary>
        private void AiAnswerPiece(string piece)
        {
            if (_thinkWords > 0 && !_thinkFinished)
            {
                _thinkFinished = true;
                _aiStatus.Text = StepPrefix() + "Answering..." + SpeedText();
                _thinkLabel.Text = "Thought for " + _thinkWords + " words" + ThinkRoundSuffix();
            }
            AiLog.Answer(piece);
            if (_cindering) { StopCindering(); _aiStatus.Text = StepPrefix() + "Answering..." + SpeedText(); }
            AiWriteRaw(piece, Color.FromArgb(220, 224, 228), false);
        }

        /// <summary>A piece of a "thinks first" model's reasoning: into the thinking panel (and the log), never the answer.</summary>
        private void AiThinkingPiece(string text)
        {
            AiLog.Thinking(text);
            _thinkWords += text.Split(new[] { ' ', '\n' }, StringSplitOptions.RemoveEmptyEntries).Length;
            if (!_thinkFinished)
            {
                StopCindering();
                _aiStatus.Text = StepPrefix() + "Thinking... (" + _thinkWords + " words)" + SpeedText();
                _thinkLabel.Text = "Thinking" + ThinkRoundSuffix() + "... (" + _thinkWords + " words)";
            }
            ThinkWrite(text);   // always kept in the box, so showing the panel later still has it
        }

        /// <summary>
        /// Starts one round of the AI answering: writes its label in the answer box ("AI: ", "AI (fixing): "),
        /// starts a new round in the log, and clears the thinking panel (a fix round adds a divider instead).
        /// </summary>
        private void BeginAiRound(string label, string round)
        {
            BoxCodeBlocks();                    // whatever came before is finished: box its code
            AiFlush();
            _boxFrom = _aiOutput.TextLength;    // this round's text starts here
            AiWriteRaw(label, Color.FromArgb(120, 200, 140), true);
            _thinkWords = 0;
            _thinkFinished = false;
            _thinkRound = round;
            AiLog.Round(round);
            if (round == "answer") ThinkClear();
            else ThinkWrite((_thinkBox.TextLength + _thinkPending.Length > 0 ? "\n\n" : "") + "----- " + round + " -----\n");
            _thinkLabel.Text = "Thinking" + ThinkRoundSuffix();
        }

        private string ThinkRoundSuffix() => _thinkRound == "answer" ? "" : " (" + _thinkRound + ")";

        /// <summary>AI > Model > Show thinking panel.</summary>
        private void ApplyThinkingPanel()
        {
            if (_aiView == null) return;
            _aiView.Split.Panel1Collapsed = !_showThinking;
            _aiView.Fit();
        }

        /// <summary>The line next to the model: the work folder and what runs after an answer.</summary>
        private void ShowWhatIsOn()
        {
            if (_aiView == null) return;
            var on = new List<string>();
            if (_aiCryModeBox.Checked) on.Add("CRYENGINE");
            if (_aiSelfCheckBox.Checked) on.Add("Self-check");
            if (_aiReviewBox.Checked) on.Add("Review");
            if (_aiBuildBox.Checked) on.Add("Build & fix");
            _aiView.ShowOn((WorkFolder.Component != null ? "Component: " + WorkFolder.Component + "  \u2022  " : WorkFolder.Active ? "Folder: " + Path.GetFileName(WorkFolder.Folder) + "  \u2022  " : "") + (on.Count > 0 ? "On: " + string.Join(", ", on) : "Checks are off"));
        }

        /// <summary>The state card for a question of the agent, with a button for each answer it can be given in one word.</summary>
        private void ShowAsk(string question)
        {
            var buttons = new List<(string, string, Action)>();
            void Add(string text, string answer) => buttons.Add((text, null, () => AnswerAgent(answer)));
            var options = AgentPhases.Choices(question);
            string q = (question ?? "").Trim(), last = q.Split('\n').LastOrDefault(l => l.Contains('?')) ?? q;
            string ending = System.Text.RegularExpressions.Regex.Split(last.Trim(), @"(?<=[.!?])\s+").LastOrDefault(x => x.Contains('?')) ?? last;   // its last sentence that asks something
            if (options.Count >= 2 && options.Count <= 6)
                foreach (var (letter, text) in options) Add(text.Length is > 0 and <= 28 ? letter + ") " + text.TrimEnd('?', '.', ' ') : letter, letter);
            else if (System.Text.RegularExpressions.Regex.Match(q, @"\b(?:pick|which) one: ([A-H](?:(?:, | or |, or )[A-H])+)", System.Text.RegularExpressions.RegexOptions.IgnoreCase) is { Success: true } pick)
                foreach (System.Text.RegularExpressions.Match l in System.Text.RegularExpressions.Regex.Matches(pick.Groups[1].Value, @"\b[A-H]\b")) Add(l.Value, l.Value);
            else if (System.Text.RegularExpressions.Regex.IsMatch(last, @"\bright\s*\?|\(\s*yes\b", System.Text.RegularExpressions.RegexOptions.IgnoreCase)) Add("Yes", "yes");
            else if (System.Text.RegularExpressions.Regex.IsMatch(ending.Trim(), @"^(shall|should|do|does|is|are|can|may|would|want|ok)\b[^?]*\?$", System.Text.RegularExpressions.RegexOptions.IgnoreCase) &&
                     !System.Text.RegularExpressions.Regex.IsMatch(ending, @"\bor\b", System.Text.RegularExpressions.RegexOptions.IgnoreCase)) { Add("Yes", "yes"); Add("No", "no"); }
            _aiView.Tabs.Pick(0);
            _aiView.State.Set("The agent asks", q, buttons.ToArray());
        }

        /// <summary>A button on the state card: the same as typing that answer (what you were typing stays).</summary>
        private void AnswerAgent(string answer)
        {
            if (_agentReplyWait == null) { _aiView.State.Clear(); return; }
            string typed = _aiInput.Text;
            _aiInput.Text = answer;
            AgentReplyTyped();
            _aiInput.Text = typed;
        }

        /// <summary>Which state the agent is in, for the title of the thinking card.</summary>
        private static string StateName(AgentPhases phases) => phases?.Current switch
        {
            AgentPhases.Phase.Understand => "State 1: understand the task",
            AgentPhases.Phase.Research => "State 2: research",
            AgentPhases.Phase.Write => "State 3: write",
            _ => "",
        };

        private void ThinkClear()
        {
            _thinkFlushTimer?.Stop();
            _thinkPending.Clear();
            if (!_thinkBox.IsDisposed) _thinkBox.Clear();
        }

        // thinking box: same smooth writing as the answer box (collected, written ~10 times a second,
        // follows the text only when you're at the bottom, so you can scroll up and read or select)
        private void ThinkWrite(string text)
        {
            if (string.IsNullOrEmpty(text)) return;
            _thinkPending.Append(text);
            if (_thinkFlushTimer == null)
            {
                _thinkFlushTimer = new System.Windows.Forms.Timer { Interval = 100 };
                _thinkFlushTimer.Tick += (s, e) => ThinkFlush();
            }
            if (!_thinkFlushTimer.Enabled) _thinkFlushTimer.Start();
        }

        private void ThinkFlush()
        {
            _thinkFlushTimer?.Stop();
            if (_thinkPending.Length == 0 || _thinkBox.IsDisposed) { _thinkPending.Clear(); return; }
            string add = _thinkPending.ToString();
            _thinkPending.Clear();
            if (!_thinkBox.IsHandleCreated) { _thinkBox.Text += add; return; }   // panel hidden: just keep the text

            bool follow = AtBottom(_thinkBox);
            var scroll = new NativeAi.POINT();
            NativeAi.SendMessage(_thinkBox.Handle, NativeAi.EM_GETSCROLLPOS, IntPtr.Zero, ref scroll);
            int selStart = _thinkBox.SelectionStart, selLen = _thinkBox.SelectionLength;   // keep what you selected
            NativeAi.SendMessage(_thinkBox.Handle, NativeAi.WM_SETREDRAW, IntPtr.Zero, IntPtr.Zero);
            try
            {
                _thinkBox.SelectionStart = _thinkBox.TextLength;
                _thinkBox.SelectionLength = 0;
                _thinkBox.AppendText(add);
                _thinkBox.Select(Math.Min(selStart, _thinkBox.TextLength), selLen);
            }
            finally
            {
                NativeAi.SendMessage(_thinkBox.Handle, NativeAi.WM_SETREDRAW, (IntPtr)1, IntPtr.Zero);
            }
            if (follow) scroll = BottomScrollPos(_thinkBox);
            NativeAi.SendMessage(_thinkBox.Handle, NativeAi.EM_SETSCROLLPOS, IntPtr.Zero, ref scroll);
            _thinkBox.Invalidate();
        }

        /// <summary>True when the box is scrolled to (or near) the bottom, or has no scroll bar yet.</summary>
        private static bool AtBottom(RichTextBox box)
        {
            var si = new NativeAi.SCROLLINFO { cbSize = (uint)System.Runtime.InteropServices.Marshal.SizeOf<NativeAi.SCROLLINFO>(), fMask = NativeAi.SIF_ALL };
            if (!NativeAi.GetScrollInfo(box.Handle, NativeAi.SB_VERT, ref si)) return true;
            if (si.nPage == 0 || si.nMax <= (int)si.nPage) return true;
            return si.nPos + (int)si.nPage >= si.nMax - 20;   // a few pixels of slack
        }

        /// <summary>The scroll position that puts the last line at the bottom edge (no blank space under it).</summary>
        private static NativeAi.POINT BottomScrollPos(RichTextBox box)
        {
            var si = new NativeAi.SCROLLINFO { cbSize = (uint)System.Runtime.InteropServices.Marshal.SizeOf<NativeAi.SCROLLINFO>(), fMask = NativeAi.SIF_ALL };
            if (NativeAi.GetScrollInfo(box.Handle, NativeAi.SB_VERT, ref si) && si.nPage > 0)
                return new NativeAi.POINT { X = 0, Y = Math.Max(0, si.nMax - (int)si.nPage + 1) };
            return new NativeAi.POINT();
        }

        // ---- server progress in the status line (from llama-server's log, see ServerProgress) ----
        private string StepPrefix() => _agentStep > 0 ? "Step " + _agentStep + " · " : "";
        private string SpeedText() => _genTps > 0.5 ? " · " + _genTps.ToString("0") + " t/s" : "";

        private void OnServerProgress(ServerProgress.Update u)
        {
            switch (u.Phase)
            {
                case ServerProgress.Phase.CinderStart:
                    // a question (or the agent's next step) arrived: the server reads it in first, the slow part
                    _cindering = true;
                    _cinderStarted = _cinderLastLine = DateTime.Now;
                    _cinderProgress = 0;
                    _cinderServerSeconds = 0;
                    _genTps = 0;
                    if (_cinderTimer == null)
                    {
                        _cinderTimer = new System.Windows.Forms.Timer { Interval = 1000 };
                        _cinderTimer.Tick += (s, e) => ShowCinder();
                    }
                    _cinderTimer.Start();
                    ShowCinder();
                    break;
                case ServerProgress.Phase.Cindering:
                    if (!_cindering) { _cindering = true; _cinderStarted = DateTime.Now.AddSeconds(-u.Seconds); _cinderTimer?.Start(); }
                    _cinderProgress = u.Progress;
                    _cinderServerSeconds = u.Seconds;
                    _cinderLastLine = DateTime.Now;
                    ShowCinder();
                    break;
                case ServerProgress.Phase.Generating:
                    _genTps = u.TokensPerSecond;
                    StopCindering();
                    if (!_aiBusy) _aiStatus.Text = "llama-server is answering another app's question" + SpeedText();
                    break;
                case ServerProgress.Phase.Released:
                case ServerProgress.Phase.Stopped:
                case ServerProgress.Phase.Ready:
                    StopCindering();
                    if (!_aiBusy) UpdateAiStatus();
                    break;
            }
        }

        /// <summary>"Cindering... 74% · 1:26 · about 30 s left" (step number first while the agent runs).</summary>
        private void ShowCinder()
        {
            if (!_cindering) { _cinderTimer?.Stop(); return; }
            double sinceLine = (DateTime.Now - _cinderLastLine).TotalSeconds;
            double elapsed = (DateTime.Now - _cinderStarted).TotalSeconds;
            string text = StepPrefix() + "Cindering...";
            if (_cinderProgress > 0) text += " " + (int)Math.Round(_cinderProgress * 100) + "%";
            text += " · " + ServerProgress.Clock(elapsed);
            if (_cinderProgress > 0.02 && _cinderProgress < 1.0 && _cinderServerSeconds > 0)
            {
                // the server's own estimate at its last progress line, counted down since then
                double left = _cinderServerSeconds * (1.0 - _cinderProgress) / _cinderProgress - sinceLine;
                text += " · " + (left < 5 ? "almost done" : left < 90 ? "about " + (int)Math.Round(left / 5.0) * 5 + " s left" : "about " + (int)Math.Round(left / 60.0) + " min left");
            }
            if (!_aiBusy) text += "  (another app's question)";
            _aiStatus.Text = text;
        }

        private void StopCindering()
        {
            _cindering = false;
            _cinderTimer?.Stop();
        }

        // ---- code blocks drawn as boxes in the AI box ----
        private static readonly Color CodeBoxBack = Color.FromArgb(22, 24, 28);
        private static readonly Color CodeBoxBorder = Color.FromArgb(95, 105, 120);
        private static readonly Color CodeBoxText = Color.FromArgb(220, 224, 228);
        private const int CodeBoxMaxWidth = 110;

        private sealed class CodeBlockSpan
        {
            public int Start, Length;   // the ``` lines included
            public string Lang = "";
            public List<string> Lines = new();
        }

        /// <summary>
        /// Draws every finished ```code``` block written since _boxFrom as a box (┌─ cpp ─┐ │ code │ └──┘) in Consolas on a dark band.
        /// Only the look in the AI box changes: Insert / Save / Apply use the answer text, and Copy strips the borders.
        /// A block that isn't closed yet (still streaming) is left for the next call.
        /// </summary>
        private void BoxCodeBlocks()
        {
            AiFlush();
            if (_aiOutput.IsDisposed || !_aiOutput.IsHandleCreated) return;
            int from = Math.Clamp(_boxFrom, 0, _aiOutput.TextLength);
            string text = _aiOutput.Text;
            if (from >= text.Length || text.IndexOf("```", from, StringComparison.Ordinal) < 0) { _boxFrom = text.Length; return; }

            // find the blocks: a line starting with ``` opens, the next line starting with ``` closes
            var blocks = new List<CodeBlockSpan>();
            int lastClosedEnd = from;
            int pos = from;
            CodeBlockSpan open = null;
            while (pos < text.Length)
            {
                int nl = text.IndexOf('\n', pos);
                int lineEnd = nl < 0 ? text.Length : nl;
                string line = text.Substring(pos, lineEnd - pos);
                bool fence = line.TrimStart().StartsWith("```", StringComparison.Ordinal);
                if (open == null)
                {
                    if (fence) open = new CodeBlockSpan { Start = pos, Lang = line.Trim().Substring(3).Trim() };
                }
                else if (fence)
                {
                    open.Length = lineEnd - open.Start;   // up to the end of the closing ``` line
                    blocks.Add(open);
                    lastClosedEnd = lineEnd;
                    open = null;
                }
                else
                    open.Lines.Add(line.Replace("\t", "    ").TrimEnd('\r'));
                if (nl < 0) break;
                pos = nl + 1;
            }
            if (blocks.Count == 0) { if (open == null) _boxFrom = text.Length; return; }

            _aiFontCode ??= new Font("Consolas", 9.5f);
            bool follow = AiAtBottom();
            var scroll = new NativeAi.POINT();
            NativeAi.SendMessage(_aiOutput.Handle, NativeAi.EM_GETSCROLLPOS, IntPtr.Zero, ref scroll);
            NativeAi.SendMessage(_aiOutput.Handle, NativeAi.WM_SETREDRAW, IntPtr.Zero, IntPtr.Zero);
            bool wasReadOnly = _aiOutput.ReadOnly;
            int growth = 0;
            try
            {
                _aiOutput.ReadOnly = false;
                for (int b = blocks.Count - 1; b >= 0; b--)   // from the end, so earlier positions stay right
                {
                    var blk = blocks[b];
                    int width = Math.Max(24, Math.Min(CodeBoxMaxWidth, Math.Max(blk.Lines.Count == 0 ? 0 : blk.Lines.Max(l => l.Length), blk.Lang.Length + 4)));
                    string label = blk.Lang.Length > 0 ? "\u2500 " + blk.Lang + " " : "";
                    var sb = new System.Text.StringBuilder();
                    sb.Append('\u250C').Append(label).Append('\u2500', Math.Max(0, width + 2 - label.Length)).Append('\u2510').Append('\n');
                    foreach (var l in blk.Lines)
                        sb.Append("\u2502 ").Append(l.PadRight(width)).Append(" \u2502").Append('\n');
                    sb.Append('\u2514').Append('\u2500', width + 2).Append('\u2518');
                    string boxText = sb.ToString();

                    _aiOutput.Select(blk.Start, blk.Length);
                    _aiOutput.SelectedText = boxText;
                    growth += boxText.Length - blk.Length;

                    // the whole box: code font, dark band, light text
                    _aiOutput.Select(blk.Start, boxText.Length);
                    _aiOutput.SelectionFont = _aiFontCode;
                    _aiOutput.SelectionColor = CodeBoxText;
                    _aiOutput.SelectionBackColor = CodeBoxBack;
                    // the borders in a dimmer colour: top and bottom lines, and the two edges of each code line
                    int lineStart = blk.Start;
                    var boxLines = boxText.Split('\n');
                    for (int i = 0; i < boxLines.Length; i++)
                    {
                        int len = boxLines[i].Length;
                        if (i == 0 || i == boxLines.Length - 1)
                        {
                            _aiOutput.Select(lineStart, len);
                            _aiOutput.SelectionColor = CodeBoxBorder;
                        }
                        else if (len >= 4)
                        {
                            _aiOutput.Select(lineStart, 2);
                            _aiOutput.SelectionColor = CodeBoxBorder;
                            _aiOutput.Select(lineStart + len - 2, 2);
                            _aiOutput.SelectionColor = CodeBoxBorder;
                        }
                        lineStart += len + 1;
                    }
                }
            }
            finally
            {
                _aiOutput.ReadOnly = wasReadOnly;
                _aiOutput.Select(_aiOutput.TextLength, 0);
                NativeAi.SendMessage(_aiOutput.Handle, NativeAi.WM_SETREDRAW, (IntPtr)1, IntPtr.Zero);
            }
            if (follow) scroll = BottomScrollPos(_aiOutput);
            NativeAi.SendMessage(_aiOutput.Handle, NativeAi.EM_SETSCROLLPOS, IntPtr.Zero, ref scroll);
            _aiOutput.Invalidate();
            // an unclosed block (still coming) starts after the last closed one: look again from there next time
            _boxFrom = open != null ? lastClosedEnd + growth : _aiOutput.TextLength;
        }

        /// <summary>Text copied from the AI box, without the code-box borders (so pasted code compiles).</summary>
        private static string StripCodeBoxes(string text)
        {
            if (string.IsNullOrEmpty(text) || text.IndexOf('\u2502') < 0 && text.IndexOf('\u250C') < 0 && text.IndexOf('\u2514') < 0) return text;
            var outLines = new List<string>();
            foreach (var raw in text.Replace("\r\n", "\n").Split('\n'))
            {
                string l = raw;
                if (l.StartsWith("\u250C") && l.TrimEnd().EndsWith("\u2510")) continue;   // top border
                if (l.StartsWith("\u2514") && l.TrimEnd().EndsWith("\u2518")) continue;   // bottom border
                if (l.StartsWith("\u2502 ")) l = l.Substring(2);
                else if (l.StartsWith("\u2502")) l = l.Substring(1);
                string t = l.TrimEnd();
                if (t.EndsWith("\u2502")) l = t.Substring(0, t.Length - 1);
                outLines.Add(l.TrimEnd());
            }
            return string.Join(Environment.NewLine, outLines);
        }

        private void CopyAiSelection()
        {
            if (_aiOutput.SelectionLength == 0) return;
            try { Clipboard.SetText(StripCodeBoxes(_aiOutput.SelectedText)); } catch { /* clipboard busy */ }
        }

        // ---- AI log (AI > Model > Log answers to file) ----
        private string AiLogHeader()
        {
            var m = AiEngine.SelectedModel;
            string s = "Model: " + (m?.Name ?? "?");
            if (_ai.UsingServer)
                s += "  |  llama-server" + (_ai.Server.RunningBuild > 0 ? " b" + _ai.Server.RunningBuild : "") +
                     "  |  thinking " + LlamaServer.ReasoningEffort + (LlamaServer.UseMtp && AiEngine.SelectedModel.HasMtp ? "  |  MTP on" : "") +
                     (LlamaServer.PictureInput ? "  |  picture input on" : "");
            else
                s += "  |  in the app (LLamaSharp)";
            s += "\nCRYENGINE mode " + (_aiCryModeBox.Checked ? "on" : "off") + ", self-check " + (_aiSelfCheckBox.Checked ? "on" : "off") +
                 (_aiAttached.Count > 0 ? ", attached: " + string.Join(", ", _aiAttached.Select(Path.GetFileName)) : "");
            return s;
        }

        private void FinishAiLog(bool finished, CancellationToken token, bool? hitLimit = null)
        {
            BoxCodeBlocks();   // the question is done: box the code in its answer
            if (!AiLog.Active) return;
            string status = token.IsCancellationRequested ? "stopped"
                          : !finished ? "no answer (see the app notes)"
                          : (hitLimit ?? _ai.LastAnswerHitLimit) ? "answered, but cut off at the length limit"
                          : "answered";
            string err = AiLog.Finish(status);
            if (err != null && !_aiLogErrorShown)
            {
                _aiLogErrorShown = true;
                AiWriteRaw("(couldn't write the AI log: " + err + ")\n", Color.Gray, false);
            }
        }

        private void OpenLogFolder()
        {
            try
            {
                Directory.CreateDirectory(AiLog.Folder);
                System.Diagnostics.Process.Start("explorer.exe", "\"" + AiLog.Folder + "\"");
            }
            catch (Exception ex) { MessageBox.Show(this, "Couldn't open " + AiLog.Folder + ":\n" + ex.Message, "AI log"); }
        }

        private void ShowAiTab(bool focusInput = false)
        {
            _aiView?.Tabs.Pick(0);   // not the Settings tab: something is written in the chat
            if (_aiPanel.DockPanel == null || _aiPanel.IsHidden)
                _aiPanel.Show(_dock);
            else if (_aiPanel.Pane != null && _aiPanel.Pane.ActiveContent != _aiPanel)
                _aiPanel.Pane.ActiveContent = _aiPanel;   // bring its tab to the front without taking the keyboard
            if (focusInput) { _aiPanel.Activate(); _aiInput.Focus(); _aiInput.SelectAll(); }
        }

        /// <summary>View menu: show a panel again (after its X hid it) and bring it to the front.</summary>
        private void ShowPanel(ToolPanel panel)
        {
            if (panel.DockPanel == null) panel.Show(_dock, DockState.DockBottom);
            else panel.Show(_dock);
            panel.Activate();
        }

        // ---- AI answer box: smooth writing ----
        // The answer streams in word by word. Writing each word on its own made the box redraw and jump
        // to the bottom dozens of times a second (jitter), and pulled you down when you scrolled up to read.
        // Now: words are collected and written ~15 times a second with drawing paused, and the box only
        // follows the answer when you're already at the bottom.
        private readonly List<(string text, Color color, bool bold)> _aiPending = new();
        private System.Windows.Forms.Timer _aiFlushTimer;
        private Font _aiFontRegular, _aiFontBold;

        /// <summary>App text in the AI box (notes, self-check, errors): also goes into the log while a question is logged.</summary>
        private void AiWrite(string text, Color color, bool bold)
        {
            if (string.IsNullOrEmpty(text)) return;
            AiLog.Note(text);
            AiWriteRaw(text, color, bold);
        }

        /// <summary>Writes into the AI box without logging (answer pieces are logged as ANSWER, not as notes).</summary>
        private void AiWriteRaw(string text, Color color, bool bold)
        {
            if (string.IsNullOrEmpty(text)) return;
            color = Look.Readable(color);
            int last = _aiPending.Count - 1;
            if (last >= 0 && _aiPending[last].color == color && _aiPending[last].bold == bold)
                _aiPending[last] = (_aiPending[last].text + text, color, bold);   // same look: just join
            else
                _aiPending.Add((text, color, bold));

            if (_aiFlushTimer == null)
            {
                _aiFlushTimer = new System.Windows.Forms.Timer { Interval = 66 };
                _aiFlushTimer.Tick += (s, e) => AiFlush();
            }
            if (!_aiFlushTimer.Enabled) _aiFlushTimer.Start();
        }

        /// <summary>Writes the collected text into the box in one go.</summary>
        private void AiFlush()
        {
            _aiFlushTimer?.Stop();
            if (_aiPending.Count == 0 || _aiOutput.IsDisposed) { _aiPending.Clear(); return; }
            if (!_aiOutput.IsHandleCreated) return;   // try again on the next write

            _aiFontRegular ??= new Font(_aiOutput.Font, FontStyle.Regular);
            _aiFontBold ??= new Font(_aiOutput.Font, FontStyle.Bold);

            bool follow = AiAtBottom();
            var scroll = new NativeAi.POINT();
            NativeAi.SendMessage(_aiOutput.Handle, NativeAi.EM_GETSCROLLPOS, IntPtr.Zero, ref scroll);
            int selStart = _aiOutput.SelectionStart, selLen = _aiOutput.SelectionLength;   // keep what you selected

            NativeAi.SendMessage(_aiOutput.Handle, NativeAi.WM_SETREDRAW, IntPtr.Zero, IntPtr.Zero);
            try
            {
                foreach (var p in _aiPending)
                {
                    _aiOutput.SelectionStart = _aiOutput.TextLength;
                    _aiOutput.SelectionLength = 0;
                    _aiOutput.SelectionColor = p.color;
                    _aiOutput.SelectionFont = p.bold ? _aiFontBold : _aiFontRegular;
                    _aiOutput.AppendText(p.text);   // (the same call the old code used: works on the read-only box)
                }
                _aiPending.Clear();
                // put the caret back where it was (no ScrollToCaret: with drawing paused it scrolled past the end = blank cushion)
                _aiOutput.Select(Math.Min(selStart, _aiOutput.TextLength), selLen);
            }
            finally
            {
                NativeAi.SendMessage(_aiOutput.Handle, NativeAi.WM_SETREDRAW, (IntPtr)1, IntPtr.Zero);
            }

            // scroll AFTER drawing is back on, so the scroll range is up to date
            if (follow)
            {
                var si = new NativeAi.SCROLLINFO { cbSize = (uint)System.Runtime.InteropServices.Marshal.SizeOf<NativeAi.SCROLLINFO>(), fMask = NativeAi.SIF_ALL };
                if (NativeAi.GetScrollInfo(_aiOutput.Handle, NativeAi.SB_VERT, ref si) && si.nPage > 0)
                    scroll = new NativeAi.POINT { X = 0, Y = Math.Max(0, si.nMax - (int)si.nPage + 1) };   // last line at the bottom edge, no further
                else
                    scroll = new NativeAi.POINT();
            }
            NativeAi.SendMessage(_aiOutput.Handle, NativeAi.EM_SETSCROLLPOS, IntPtr.Zero, ref scroll);
            _aiOutput.Invalidate();
        }

        /// <summary>True when the answer box is scrolled to (or near) the bottom, or has no scroll bar yet.</summary>
        private bool AiAtBottom() => AtBottom(_aiOutput);

        private void SetAiBusy(bool busy)
        {
            _aiBusy = busy;
            _aiAskBtn.Enabled = !busy;
            _aiStopBtn.Enabled = busy;
            _aiResetBtn.Enabled = !busy;
            _aiLoadBtn.Enabled = !busy;
            _aiDownloadBtn.Enabled = !busy;
            _aiGpuBox.Enabled = !busy;
            _aiModelBox.Enabled = !busy;
            _aiLayersBox.Enabled = !busy && !ServerAutoFit();
            _aiThreadsBox.Enabled = !busy;
            _aiLimitBox.Enabled = !busy && !ServerAutoFit();
            if (_resetChatItem != null) _resetChatItem.Enabled = !busy;
        }

        /// <summary>
        /// Reset chat: empty the AI tab and forget the last answer (so Insert / Apply / Save / Add to library have nothing
        /// left to act on). Each question is sent on its own anyway, so the AI itself remembers nothing. Attachments stay.
        /// </summary>
        private void ResetChat()
        {
            if (_aiBusy) return;
            _aiFlushTimer?.Stop();
            _aiPending.Clear();
            _aiOutput.Clear();
            _boxFrom = 0;
            _agentStep = 0;
            StopCindering();
            ThinkClear();
            _thinkLabel.Text = "Thinking";
            _lastAnswer = "";
            _lastQuestion = "";
            _workAnswer = false;
            WorkFolder.Set(null);
            WorkFolder.SetReadOnly(null);
            _aiView.State.Clear();
            _thinkLabel.Extra = "";
            ShowWhatIsOn();
            _aiEditable = new List<(string Name, string Path)>();
            _aiAutoFound = new List<string>();
            _cmakeMissing.Clear();
            _checkNote = _typoNote = _cmakeNote = "";
            ClearTarget();
            _aiInsertBtn.Enabled = false;
            _aiApplyBtn.Enabled = false;
            _aiSplitBtn.Enabled = false;
            _aiSaveAllBtn.Enabled = false;
            _aiLibAddBtn.Enabled = false;
            _aiStatus.Text = "Chat cleared" + (_aiAttached.Count > 0 ? " (" + _aiAttached.Count + " attached file" + (_aiAttached.Count == 1 ? "" : "s") + " still attached)" : "");
        }

        private void PickModelFile()
        {
            using var dlg = new OpenFileDialog { Filter = "GGUF model (*.gguf)|*.gguf", Title = "Choose a .gguf model file" };
            string saved = AiEngine.SavedModelPath;
            if (!string.IsNullOrEmpty(saved) && File.Exists(saved)) dlg.InitialDirectory = Path.GetDirectoryName(saved);
            if (dlg.ShowDialog(this) != DialogResult.OK) return;
            string picked = dlg.FileName;
            // split model (…-00002-of-00002.gguf): the server wants part 1 and finds the others itself
            var part = System.Text.RegularExpressions.Regex.Match(Path.GetFileName(picked), @"-(\d{5})-of-(\d{5})\.gguf$", System.Text.RegularExpressions.RegexOptions.IgnoreCase);
            if (part.Success && part.Groups[1].Value != "00001")
            {
                string first = Path.Combine(Path.GetDirectoryName(picked), Path.GetFileName(picked).Substring(0, part.Index) + "-00001-of-" + part.Groups[2].Value + ".gguf");
                if (File.Exists(first))
                {
                    AiWrite("That is part " + part.Groups[1].Value.TrimStart('0') + " of a split model: using part 1 (" + Path.GetFileName(first) + "), the rest is found from it.\n\n", Color.Gray, false);
                    picked = first;
                }
            }
            AiEngine.SavedModelPath = picked;
            _ai.Unload();
            UpdateAiStatus();
            _ = EnsureModelLoaded();
        }

        private async Task DownloadModel()
        {
            var model = AiEngine.SelectedModel;
            using var dlg = new SaveFileDialog
            {
                Title = "Where should the AI model (" + model.SizeText + ") be saved?",
                Filter = "GGUF model (*.gguf)|*.gguf",
                FileName = model.File,
                InitialDirectory = Directory.Exists(AiEngine.DefaultModelFolder) ? AiEngine.DefaultModelFolder : Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
            };
            if (dlg.ShowDialog(this) != DialogResult.OK) return;
            string target = dlg.FileName;
            var extraUrls = model.ExtraUrls ?? Array.Empty<string>();
            // split models must keep their own names (…-00001-of-00002.gguf), or part 2 isn't found
            if (extraUrls.Length > 0) target = Path.Combine(Path.GetDirectoryName(target), model.File);
            try
            {
                var m = System.Text.RegularExpressions.Regex.Match(model.SizeText, @"[\d.]+");
                double needGb = m.Success ? double.Parse(m.Value, System.Globalization.CultureInfo.InvariantCulture) : 0;
                double freeGb = new DriveInfo(Path.GetPathRoot(target)).AvailableFreeSpace / 1073741824.0;
                if (needGb > 0 && freeGb < needGb + 1 &&
                    MessageBox.Show(this, $"That drive has {freeGb:0.0} GB free; the model needs {model.SizeText}. Download anyway?", "Download model",
                        MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
            }
            catch { /* can't tell: just try */ }

            ShowAiTab();
            SetAiBusy(true);
            _aiStopBtn.Enabled = true;
            _aiCts = new CancellationTokenSource();
            AiWrite("Downloading " + model.Name.Trim() + ". This happens once and can take a while (" + model.SizeText + "). Stop cancels it.\n", Color.Gray, false);

            var progress = new Progress<(long done, long total)>(p =>
            {
                double mb = p.done / 1048576.0;
                _aiStatus.Text = p.total > 0
                    ? $"Downloading... {mb:0} MB of {p.total / 1048576.0:0} MB ({100.0 * p.done / p.total:0}%)"
                    : $"Downloading... {mb:0} MB";
            });

            try
            {
                await AiEngine.DownloadAsync(model.Url, target, progress, _aiCts.Token);
                for (int i = 0; i < extraUrls.Length; i++)
                {
                    string name = Uri.UnescapeDataString(Path.GetFileName(new Uri(extraUrls[i]).AbsolutePath));
                    AiWrite("Part " + (i + 2) + " of " + (extraUrls.Length + 1) + ": " + name + "\n", Color.Gray, false);
                    await AiEngine.DownloadAsync(extraUrls[i], Path.Combine(Path.GetDirectoryName(target), name), progress, _aiCts.Token);
                }
                AiEngine.SetModelPath(model, target);
                AiWrite("Download finished.\n\n", Color.Green, false);
            }
            catch (OperationCanceledException)
            {
                AiWrite("Download stopped.\n\n", Color.Gray, false);
            }
            catch (Exception ex)
            {
                AiWrite("Download failed: " + ex.Message + "\n\n", Color.Red, false);
            }
            finally
            {
                SetAiBusy(false);
                UpdateAiStatus();
            }

            if (_ai.IsLoaded == false && File.Exists(AiEngine.SavedModelPath ?? ""))
                await EnsureModelLoaded();
        }

        /// <summary>AI > llama-server (Qwen4)...: the background server's window (one at a time, not blocking the editor).</summary>
        private void ShowServerWindow()
        {
            if (_serverForm != null && !_serverForm.IsDisposed)
            {
                if (_serverForm.WindowState == FormWindowState.Minimized) _serverForm.WindowState = FormWindowState.Normal;
                _serverForm.Activate();
                return;
            }
            _serverForm = new LlamaServerForm(_ai,
                start: async () => { if (!_aiBusy) await EnsureModelLoaded(); UpdateAiStatus(); },
                stop: () => { if (_aiBusy) return; _ai.Unload(); UpdateAiStatus(); },
                busy: () => _aiBusy,
                serverModelPicked: () => AiEngine.SelectedModel.UsesServer,
                settingsChanged: () => { _aiModelUiLoading = true; SetupGpuNumberBox(AiEngine.SelectedModel); _aiModelUiLoading = false; UpdateAiStatus(); });
            _serverForm.Show(this);
        }

        /// <summary>Loads the model if needed. Returns false if there is no model to load.</summary>
        private async Task<bool> EnsureModelLoaded()
        {
            if (_ai.IsLoaded) return true;

            string path = AiEngine.SavedModelPath;
            if (string.IsNullOrEmpty(path) || !File.Exists(path))
            {
                ShowAiTab();
                AiWrite("There's no file for " + AiEngine.SelectedModel.Name.Trim() + " yet. Click \"Download model\" above (one time, " + AiEngine.SelectedModel.SizeText + "), " +
                        "or \"Load model file...\" if you already have a .gguf file.\n\n", Color.FromArgb(170, 100, 0), false);
                UpdateAiStatus();
                return false;
            }

            var model = AiEngine.SelectedModel;
            bool server = model.UsesServer;
            if (server && (string.IsNullOrEmpty(LlamaServer.ExePath) || !File.Exists(LlamaServer.ExePath)))
            {
                ShowAiTab();
                AiWrite(model.Name.Trim() + " runs in llama.cpp's own llama-server, which isn't set up yet. In the llama-server window, " +
                        "click \"Download newest llama.cpp (Vulkan)\" (one time, about 50 MB), then ask again.\n\n", Color.FromArgb(170, 100, 0), false);
                UpdateAiStatus();
                ShowServerWindow();
                return false;
            }

            ShowAiTab();
            SetAiBusy(true);
            _aiStopBtn.Enabled = server;              // starting llama-server can be stopped
            if (server) _aiCts = new CancellationTokenSource();
            _aiStatus.Text = server ? "Starting llama-server..." : "Loading model... (10–30 seconds, longer for the 30B)";
            var started = DateTime.Now;
            try
            {
                var status = new Progress<string>(t => _aiStatus.Text = t);
                string note = await _ai.LoadAsync(path, _aiGpuBox.Checked, (int)_aiLayersBox.Value, model.ContextSize, model,
                                                  status, server ? _aiCts.Token : default);
                if (note.Length > 0) AiWrite(note + "\n", Color.FromArgb(170, 100, 0), false);
                if (server)
                    AiWrite("llama-server ready" + (_ai.Server.RunningBuild > 0 ? " (build " + _ai.Server.RunningBuild + ")" : "") +
                            $" in {(DateTime.Now - started).TotalSeconds:0} s: " +
                            (!_ai.OnGpu ? "CPU only" : _ai.GpuExperts < 0 ? "graphics card filled automatically, the rest in RAM"
                                : _ai.GpuExperts + " expert layers on the GPU, the rest in RAM") +
                            ", thinking " + LlamaServer.ReasoningEffort + (LlamaServer.UseMtp && AiEngine.SelectedModel.HasMtp ? ", MTP on" : "") +
                            ", context " + _ai.Server.ContextSize / 1024 + "K.\n\n", Color.Gray, false);
                return true;
            }
            catch (OperationCanceledException)
            {
                AiWrite("Stopped starting llama-server.\n\n", Color.Gray, false);
                return false;
            }
            catch (Exception ex) when (server)
            {
                AiWrite("Couldn't start llama-server:\n" + AiEngine.FullError(ex) + "\n", Color.Red, false);
                AiWrite("(The whole log is in AI > llama-server (Qwen4)... . Out of memory on the card: lower \"Experts on GPU\" or the GPU limit. " +
                        "Unknown option: remove it from Extra options, or turn MTP off.)\n\n", Color.DimGray, false);
                return false;
            }
            catch (Exception ex)
            {
                AiWrite("Couldn't load the model:\n" + AiEngine.FullError(ex) + "\n", Color.Red, false);
                AiWrite("Engine files check:\n" + AiEngine.NativeFilesReport() + "\n", Color.DimGray, false);
                if (AiEngine.NativeSetupNote.Length > 0)
                    AiWrite(AiEngine.NativeSetupNote + "\n\n", Color.DimGray, false);
                return false;
            }
            finally
            {
                SetAiBusy(false);
                UpdateAiStatus();
            }
        }

        // ---- the different ways to ask ----
        private string SelectionOrCurrentLine()
        {
            string sel = _editor.SelectedText;
            if (!string.IsNullOrWhiteSpace(sel)) return sel;
            return _editor.Lines[_editor.CurrentLine].Text.TrimEnd();
        }

        /// <summary>The code to send along: the selection, or the whole file (trimmed around the cursor if huge).</summary>
        private string CodeForContext()
        {
            string sel = _editor.SelectedText;
            if (!string.IsNullOrWhiteSpace(sel)) return sel;

            string all = _editor.Text;
            const int max = 12000;
            if (all.Length <= max) return all;
            int caret = Math.Min(_editor.CurrentPosition, all.Length);
            int start = Math.Clamp(caret - max / 2, 0, all.Length - max);
            return all.Substring(start, max);
        }

        private void AiExplainSelection()
        {
            string code = SelectionOrCurrentLine();
            if (string.IsNullOrWhiteSpace(code)) return;
            SetTargetSelectionOrLine();
            _ = AskAi("Explain what this C++ code does, step by step, in simple words:\n```cpp\n" + code + "\n```",
                      "Explain this code:\n" + code);
        }

        private void AiFixSelection()
        {
            string code = SelectionOrCurrentLine();
            if (string.IsNullOrWhiteSpace(code)) return;
            SetTargetSelectionOrLine();
            _ = AskAi("Find the mistakes in this C++ code and show the corrected version.\n" + CodeHeader() + "\n```cpp\n" + code + "\n```" + OpenTabsText() + AttachedText(),
                      "Fix this code:\n" + code);
        }

        private void AiExplainProblem()
        {
            if (_problemList.SelectedItems.Count == 0 || _problemList.SelectedItems[0].Tag is not Problem p)
            {
                MessageBox.Show(this, "Pick a problem in the Problems list first.", "AI helper", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            int first = Math.Max(0, p.Line - 3);
            int last = Math.Min(_editor.Lines.Count - 1, p.Line + 3);
            var sb = new System.Text.StringBuilder();
            for (int i = first; i <= last; i++) sb.Append(_editor.Lines[i].Text);
            int tStart = _editor.Lines[first].Position;
            SetTarget(tStart, _editor.Lines[last].EndPosition - tStart, false);

            _ = AskAi($"My beginner code checker says: \"{p.Message}\" on line {p.Line + 1} of this code:\n```cpp\n{sb.ToString().TrimEnd()}\n```\n" +
                      "Explain what it means and how to fix it.",
                      $"Line {p.Line + 1}: {p.Message}");
        }

        private void AiAskTyped()
        {
            if (_agentReplyWait != null) { AgentReplyTyped(); return; }   // the agent asked something: this is the answer
            string q = _aiInput.Text.Trim();
            if (q.Length == 0 || _aiBusy) return;
            _aiInput.Clear();

            string prompt = q;
            if (!string.IsNullOrWhiteSpace(_editor.SelectedText))
                SetTarget(_editor.SelectionStart, _editor.SelectionEnd - _editor.SelectionStart, false);
            else if (_aiSendCodeBox.Checked && _editor.TextLength > 0 && _editor.TextLength <= 12000)
                SetTarget(0, _editor.TextLength, true);
            else
                ClearTarget();
            if (_aiSendCodeBox.Checked)
            {
                string code = CodeForContext();
                if (!string.IsNullOrWhiteSpace(code))
                {
                    prompt += "\n\n" + CodeHeader() + "\n```cpp\n" + code + "\n```";
                    prompt += PartnerFileText();
                }
            }
            prompt += OpenTabsText();
            prompt += AttachedText();
            _ = DefineOrAsk(prompt, q);
        }

        // =========================================================
        //  Agent: Qwen4 works on a task in steps with tools (AgentRunner / AgentTools). Read only for now.
        // =========================================================
        private static readonly Color AgentStepColor = Color.FromArgb(120, 160, 200);
        private static readonly Color AgentAskColor = Color.FromArgb(230, 160, 60);
        private static readonly Color ReviewColor = Color.FromArgb(170, 130, 220);

        /// <summary>Dual mode: Qwen2.5 on the CPU checks the server model's work (AI > Model > Dual mode + "Deep reasoning" ticked).</summary>

        /// <summary>Your answer to the agent's ask_user question.</summary>
        private void AgentReplyTyped()
        {
            string reply = _aiInput.Text.Trim();
            if (reply.Length == 0) return;
            _aiInput.Clear();
            var wait = _agentReplyWait;
            _agentReplyWait = null;
            _aiView.State.Clear();
            _aiAskBtn.Enabled = false;
            _aiInput.PlaceholderText = "Ask one thing — Enter to send";
            AiWrite("You: ", Color.FromArgb(140, 180, 255), true);
            AiWrite(reply + "\n", Color.FromArgb(140, 180, 255), false);
            _aiStatus.Text = "Agent working...";
            if (TakeFolderFrom(reply)) reply += LoadWorkFolder(_lastTask + " " + reply);   // "it is in D:\\Tools\\X": load it now
            wait.TrySetResult(reply);
        }

        /// <summary>The language of the last answer's files (the question's, when it has none).</summary>
        private Lang AnswerLang() =>
            CodeLang.OfFiles(CodeBlockSpans((_lastAnswer ?? "").Replace("\r\n", "\n")).Select(b => PlanFileName(b.Code))) ?? CodeLang.Of(_lastQuestion);

        private string AgentSystemPrompt(Lang lang = Lang.Cpp)
        {
            var sb = new System.Text.StringBuilder();
            sb.Append("You are the Agent in CinderCode Forge, a C++, C#, Lua and JavaScript helper running on the user's own PC")
              .Append(GitHubCode.Enabled ? " (the only way to the internet is the github_ tools). " : ", offline. ")
              .Append("The user works on CRYENGINE 5.7 C++ (the engine source, a game project's Code folder, Sandbox editor plugins), small C# tools, Lua scripts and web pages.\n\n");
            if (lang != Lang.Cpp) sb.Append(CodeLang.Rules(lang)).Append('\n');
            sb.Append("HOW TO WORK\n")
              .Append("- Work in steps. Before you answer, look things up in the user's REAL code with the tools. Don't answer from memory when the code can tell you.\n")
              .Append("- Start with search_code or find_files. Then read_file only the lines you need (around a hit), not whole big files.\n")
              .Append("- Check an engine class with class_api before you use a method you aren't sure exists.\n")
              .Append("- Check knowledge(\"...\") for every class and topic you use (Qt widgets like QTableWidget, search tips, build errors) " +
                      "BEFORE you write code: it holds lessons from earlier mistakes and how the user's own code does it, and the self-check holds you to them. " +
                      "Each file is one small topic: open the ones that fit by their id, not everything. knowledge(\"index cryengine\") lists the topics.\n")
              .Append("- A search that says \"stopped after 30 s\" is not complete: don't claim \"nothing else uses X\" from it.\n")
              .Append("- The guide tool has tested CRYENGINE rules and templates (call it with no topic for the list). code_library has tested examples.\n")
              .Append("- Long guide parts list their topics and say which were NOT shown: read every topic you need with guide(\"Part/Topic\") before answering.\n")
              .Append("- Complete tested samples to copy the structure from: code_library(\"sample editor plugin\") (all 7 files + tool pane + QProcess queue) and " +
                      "code_library(\"sample component\") (Enabled + Set nodes, per-frame, Begin/End, signal). They are long: read them in full with read_file.\n")
              .Append("- When the guide says to look in a file first (e.g. BuildSandbox.cmake), find it with find_files and read it. If it isn't in the folders you can see, say you couldn't check it.\n")
              .Append(GitHubCode.Enabled ? GitHubCode.AgentRule : "")
              .Append("- Call several tools in one step when they don't depend on each other.\n")
              .Append("- Use ask_user only when you can't go on without the user." +
                      (GitHubCode.Enabled ? " Before asking how something is written or called, search your folders and github_search: ask him what he WANTS, not what you could look up." : "") + "\n")
              .Append("- When you have enough, stop calling tools and answer: short and simple, with the exact paths of the files you used.\n")
              .Append("- Say plainly what you couldn't find or check. Never invent engine types, functions, headers or file paths.\n")
              .Append(Diagrams.AgentRule);
                sb.Append("- Put new or changed code in your answer: ").Append(CodeLang.BlockRule(lang)).Append(".\n")
                  .Append("- WHOLE FILES ONLY: every file you give is complete, first line to last. Never a piece of a file, never a \"replacement for X\" " +
                          "snippet. The only exception: files listed under FILES YOU MAY EDIT below (open in the user's pad or attached).\n\n");
                sb.Append("BEFORE YOU ANSWER (check your own code first, silently):\n")
                  .Append("- Read every file block once more. Fix any mistake INSIDE that block before you send it.\n")
                  .Append("- Each file comes ONCE, complete. If you find a mistake after writing a file, write that WHOLE file again (never a snippet): " +
                          "the LAST copy of a file is the one saved. Better: fix it before you answer.\n")
                  .Append("- Check that what you say the code does matches what the code really does (e.g. \"one per texture set\" must not be one per file). " +
                          "If it doesn't, fix the code or fix the words.\n")
                  .Append(lang == Lang.Cpp ? "- Check every pointer type matches the object made for it, and every header you include exists in the code you looked at.\n\n"
                        : lang == Lang.CSharp ? "- Check that every type you use is in your files or in .NET 10, every using is there, and the .csproj is in the answer.\n\n"
                        : lang == Lang.Web ? "- Check that every file index.html or an import names is in your answer and exports that name, and walk through each constructor: nothing is used before it is made.\n\n"
                        : "- Check that every if / for / while / function has its end, and every function you call is one you saw or standard Lua 5.1.\n\n");
            if (WorkFolder.Active) sb.Append(WorkFolder.Rules()).Append('\n');
            var editable = AgentEditableFiles();
            if (editable.Count > 0)
            {
                sb.Append("FILES YOU MAY EDIT (open in the user's pad or attached; read them with read_file first, by this path):\n");
                foreach (var e in editable) sb.Append("- ").Append(e.Path).Append('\n');
                sb.Append(Edits.Guide).Append("\nEvery OTHER file still goes in full.\n\n");
            }
            else sb.Append(WorkFolder.Active ? "" : "FILES YOU MAY EDIT: none (no file is open in the pad or attached): give every file whole.\n\n");
            sb.Append("FOLDERS YOU CAN SEE (use their labels in the tools, e.g. engine:Code/CryEngine/CryCommon/CryEntitySystem/IEntity.h; copy paths exactly as search_code / find_files show them):\n").Append(AgentTools.RootsText());
            if (lang != Lang.Cpp)
            {
                // no CRYENGINE build steps, macros or save places for these: they only get in the way
                sb.Append("\nWHERE NEW FILES GO: ").Append(lang == Lang.CSharp
                    ? "a C# program goes in its own folder, named like its .csproj. The user saves it with Save files, or Build & fix writes and builds it in " + DotnetBuild.ProjectsFolder + ".\n" +
                      "TO CHANGE A PROGRAM MADE HERE: it is under csharp: (e.g. csharp:FolderSizes/MainForm.cs). Read the files first, then give each file you change whole, " +
                      "with its own name: Build & fix puts them back in that program. Files you don't change: leave them out.\n"
                    : lang == Lang.Web
                    ? "a web page goes in its own folder, named after its <title>. The user saves it with Save files, or Build & fix writes it in " + DotnetBuild.ProjectsFolder + ", opens it in CinderCode's own browser window and tests it there.\n" +
                      "TO CHANGE A PAGE MADE HERE: it is under csharp: (e.g. csharp:Blocky Melee/js/main.js). Read the files first, then give each file you change whole, with its own path: Build & fix puts them back in that page. Files you don't change: leave them out.\n"
                    : "the user saves Lua files with Save files. An entity script belongs in the game's Assets\\Scripts\\Entities folder; the engine only knows it once it is listed in entities.xml (knowledge \"CRYENGINE Lua\").\n");
                return sb.ToString();
            }
            // where new files go: the user's real save places (the folders above may be COPIES of the code)
            sb.Append("\nWHERE NEW FILES GO (say these exact paths; never make up a path, and the folders above may be copies):\n");
            string plugins = SaveTargets.EditorPlugins, game = SaveTargets.GameCode;
            sb.Append("- a new editor plugin: in ITS OWN folder named after the plugin, INSIDE ").Append(string.IsNullOrWhiteSpace(plugins)
                ? "the engine's Code\\Sandbox\\Plugins folder (not set in CinderCode: say that, and tell the user to set it in AI > Folders > Save places)"
                : plugins + " (e.g. " + System.IO.Path.Combine(plugins.Trim(), "EditorSimpleName") + "). Never put the files loose in " + plugins.Trim() +
                  ", and never tell the user to copy that whole folder: only the plugin's own folder").Append('\n');
            sb.Append("- a new game component: ").Append(string.IsNullOrWhiteSpace(game)
                ? "the game project's Code\\Components folder (not set in CinderCode: say that, and tell the user to set it in AI > Folders > Save places)"
                : System.IO.Path.Combine(game, "Components")).Append(". Give only the component's own .h and .cpp: never write, retype or read through the game's CMakeLists.txt for it, the app adds the lines.\n");
            sb.Append("- editor plugins build in the ENGINE solution (guide part Editor plugins, topic Build it); game components build in the game project.\n");
            if (SaveTargets.HasRealProject)
            {
                string realEngine = SaveTargets.RealEngine, realGame = SaveTargets.RealGameCode;
                sb.Append("- READ ONLY: the folders you can see are the user's REAL project. New files are never written there: they go to the save folders above. ")
                  .Append("Tell the user where to copy them in the real project after checking:");
                if (!string.IsNullOrWhiteSpace(realEngine))
                    sb.Append(" plugins -> ").Append(System.IO.Path.Combine(realEngine.Trim(), "Code", "Sandbox", "Plugins")).Append(';');
                if (!string.IsNullOrWhiteSpace(realGame))
                {
                    // the real game folder may be the project folder (blocky) or its Code folder (blocky\Code)
                    string realCode = System.IO.Path.Combine(realGame.Trim(), "Code");
                    if (!Directory.Exists(realCode)) realCode = realGame.Trim();
                    sb.Append(" components -> ").Append(System.IO.Path.Combine(realCode, "Components")).Append(';');
                }
                sb.Append('\n');
            }
            string builtEngine = AgentTools.BuiltEngineRoot();
            sb.Append("- the engine the user builds: ").Append(builtEngine != null
                ? builtEngine + ". Its BuildSandbox.cmake is engine-cmake:BuildSandbox.cmake: for build steps check THAT file only."
                : "unknown (the editor plugins save place isn't inside an engine folder with Tools\\CMake): say you couldn't check its BuildSandbox.cmake.")
              .Append(" Other engine folders above (ref1, ref2...) can be OTHER engines or copies: never tell the user to edit a file there, " +
                      "and never make up a path to a file you didn't find. Say which file you checked.\n");
            if (AgentTools.Roots().Any(r => r.Label == "assets"))
                sb.Append("- assets: is the game's Assets folder (read only). Before writing or explaining asset files (.mtl materials, .cdf characters, .xml...), " +
                          "find_files one or two real ones there (e.g. *.mtl) and read them: copy their exact shape and names, never guess a file format.\n");
            if (_aiCryModeBox.Checked && CryRules.Defaults.TryGetValue(CryRules.GoldenCategory, out var golden))
                sb.Append('\n').Append(golden.Trim()).Append('\n');
            return sb.ToString();
        }

        /// <summary>The file open now and your selection (the agent reads other files itself).</summary>
        /// <summary>The files the agent may change with EDIT FILE edits: your open tabs (saved files) and attached text files.</summary>
        private List<(string Name, string Path)> AgentEditableFiles()
        {
            var list = new List<(string Name, string Path)>();
            var pics = new HashSet<string>(AttachedPictures(), StringComparer.OrdinalIgnoreCase);
            foreach (var p in _docs.Where(d => !d.IsDisposed && d.FilePath != null).Select(d => d.FilePath).Concat(_aiAttached))
            {
                if (string.IsNullOrEmpty(p) || pics.Contains(p) || !File.Exists(p)) continue;
                if (WorkFolder.Contains(p)) continue;   // files of the work folder are retyped whole (WorkFolder.cs)
                if (list.Any(x => string.Equals(x.Path, p, StringComparison.OrdinalIgnoreCase))) continue;
                list.Add((Path.GetFileName(p), p));
            }
            return list;
        }

        private string AgentContextText()
        {
            var sb = new System.Text.StringBuilder();
            if (_currentFile != null) sb.Append("\n\n(The file open in the editor now: ").Append(_currentFile).Append(')');
            string sel = _editor?.SelectedText;
            if (!string.IsNullOrWhiteSpace(sel) && sel.Length <= 8000)
                sb.Append("\n\nThe code I selected in it:\n```").Append(CodeLang.Fence(_currentFile)).Append('\n').Append(sel).Append("\n```");
            return sb.ToString();
        }

        /// <summary>keepTarget: the question was typed with a selection (or Send my code): Apply can replace it.</summary>
        private async Task RunAgent(string task, bool keepTarget = false)
        {
            if (_aiBusy) return;
            if (!AiEngine.SelectedModel.UsesServer)
            {
                ShowAiTab();
                AiWrite("The Agent needs a model that runs in llama-server (that is what lets the model call tools). " +
                        "Pick \"Qwen3.6 35B (agent, runs in llama-server)\" or Qwen4 in the model list.\n\n",
                        Color.FromArgb(170, 100, 0), false);
                return;
            }
            // pictures attached, vision file there but Picture input off: offer to turn it on (restarts the server)
            var pictureFiles = AttachedPictures();
            if (pictureFiles.Count > 0 && !LlamaServer.PictureInput && LlamaServer.FindMmproj(AiEngine.SavedModelPath) != null &&
                MessageBox.Show(this, $"You attached {pictureFiles.Count} picture(s). Turn on Picture input so the AI can look at them?\n\n" +
                                      "The server restarts with the vision file (about 0.9 GB more).",
                                "Pictures", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                LlamaServer.PictureInput = true;
            if (!await EnsureModelLoaded()) return;
            if (!_ai.UsingServer) return;

            ShowAiTab();
            AiWrite("You: ", Color.FromArgb(140, 180, 255), true);
            AiWrite(task + "\n", Color.FromArgb(140, 180, 255), false);
            _lastTask = task;
            _aiView.State.Clear();
            _workAnswer = false;
            _workRecord = null;
            WorkFolder.NamedNow = false;
            WorkFolder.SetDrafts(null);
            if (WorkFolder.EndComponent()) ShowWhatIsOn();   // the last question's component; the user's own work folder comes back
            if (!TakeFolderFrom(task)) TakeComponentFrom(task);
            if (WorkFolder.Active && UnsavedInWorkFolder(componentOnly: true) is { Count: > 0 } unsaved)
            {
                AiWrite("Not started: " + string.Join(", ", unsaved) + (unsaved.Count == 1 ? " has" : " have") + " changes in the pad that aren't saved yet, and the agent works on the saved files. Save first (Ctrl+S), then ask again.\n\n",
                        Color.FromArgb(170, 100, 0), false);
                if (string.IsNullOrWhiteSpace(_aiInput.Text)) _aiInput.Text = task;
                return;
            }
            Lang lang = CodeLang.Of(task + " " + WorkLanguageHint(task) + (_currentFile == null ? "" : Path.GetExtension(_currentFile) is ".cs" or ".lua" or ".js" or ".html" or ".css" && System.Text.RegularExpressions.Regex.IsMatch(task, @"\b(this|my|the) (file|code|script|class|function)\b", System.Text.RegularExpressions.RegexOptions.IgnoreCase) ? Path.GetFileName(_currentFile) : ""));
            var runner = new AgentRunner { MaxSteps = ReviewTools.AgentSteps, Language = lang, Phases = new AgentPhases { Task = task, SystemLanguage = lang, GitHub = GitHubCode.Enabled, FindClosest = GameComponents.ForNew } };   // the states take a few turns of their own
            AiLog.Start(task, AiLogHeader() + "\nAGENT (read only), step limit " + runner.MaxSteps);
            if (_ai.Server.ContextSize < 65536)
                AiWrite("(context is " + _ai.Server.ContextSize / 1024 + "K: the agent may run out of room. " +
                        "AI > llama-server (Qwen4)... > Context 64K gives it more.)\n", Color.Gray, false);

            // the files it may read besides the folders: your open tabs and attachments
            var extra = _docs.Where(d => d.FilePath != null).Select(d => d.FilePath).Concat(_aiAttached).ToList();
            AgentTools.ExtraFiles = () => extra;
            if (AgentTools.Roots().Count == 0)
                AiWrite("(no code folders are set yet, so the agent can only read your open tabs: AI > Folders)\n", Color.FromArgb(170, 100, 0), false);

            string system = AgentSystemPrompt(lang) + AgentPhases.SystemNote;   // understand -> research -> write, the app moves it on
            string user = task + AgentContextText() + LoadWorkFolder(task);
            // (code in the answer to a question is an example, not a file to save)
            bool checkNames = _aiCryModeBox.Checked;      // (read here: the check runs in the background)
            var openTexts = OpenTexts();
            runner.CheckAnswer = a =>
            {
                if (runner.Phases.Kind == AgentPhases.TaskKind.Question) return null;
                string lost = WorkFolder.Check(a, FilesOf), unreal = null;
                if (checkNames) try { unreal = CalledNames.Check(FilesOf(WorkFolder.Finish(a)), openTexts); } catch { /* checks are extra */ }
                return lost == null ? unreal : unreal == null ? lost : lost + "\n\n" + unreal;
            };
            runner.CombineAnswers = (first, again) => WorkFolder.Combine(first, again, FilesOf);
            // knowledge that matches the task goes with it (the agent can look up more with the knowledge tool)
            try
            {
                if (!_knowledgeAgeSaid && KnowledgeBase.OutdatedNote() is { } older) { _knowledgeAgeSaid = true; AiWrite("(" + older + ")\n", WarnColor, false); }
                string know = KnowledgeBase.Lookup(task, null, deep: false);
                if (!string.IsNullOrEmpty(know)) user += "\n\n" + know;
            }
            catch { }
            _aiEditable = AgentEditableFiles();   // EDIT FILE edits may change only these
            // their GUIDs stay (this was still the text of the last quick question before)
            CryRules.ForgetMadeGuids();
            CryRules.KnownGuidSource = string.Join("\n", _aiEditable.Where(e => IsCppName(e.Path)).Select(e => { try { string open = FindDoc(e.Path)?.Editor.Text; return open ?? File.ReadAllText(e.Path); } catch { return ""; } }));

            // pictures go with the task as images (same as a normal question)
            List<string> pictures = null;
            if (pictureFiles.Count > 0)
            {
                string blocked = PicturesBlockedReason();
                if (blocked == null)
                {
                    var converted = await Task.Run(() => pictureFiles
                        .Select(pf => (file: pf, url: PictureFiles.ToDataUrl(pf, out string why), err: why)).ToList());
                    foreach (var bad in converted.Where(x => x.url == null))
                        AiWrite("(picture " + Path.GetFileName(bad.file) + " not sent: " + bad.err + ")\n", Color.FromArgb(170, 100, 0), false);
                    var ok = converted.Where(x => x.url != null).ToList();
                    if (ok.Count > 0)
                    {
                        pictures = ok.Select(x => x.url).ToList();
                        string names = string.Join(", ", ok.Select(x => Path.GetFileName(x.file)));
                        AiWrite("(sending " + ok.Count + " picture" + (ok.Count == 1 ? "" : "s") + ": " + names + ")\n", Color.Gray, false);
                        user += "\n\nI attached " + ok.Count + " picture" + (ok.Count == 1 ? "" : "s") + " (sent as images, in this order): " + names + ". Look at them.";
                    }
                }
                else
                {
                    AiWrite("(" + pictureFiles.Count + " picture" + (pictureFiles.Count == 1 ? "" : "s") + " attached but not sent: " + blocked + ")\n",
                            Color.FromArgb(170, 100, 0), false);
                    user += "\n\n(I attached picture(s), but they could NOT be sent to you. Don't guess what they show.)";
                }
            }
            AiLog.Prompt("agent instructions (system part)", system);
            AiLog.Prompt("agent task", user);

            if (!keepTarget) ClearTarget();
            BeginAiRound("Agent: ", "answer");
            _agentNeedNewline = true;   // right after "Agent: "
            SetAiBusy(true);
            _aiInsertBtn.Enabled = false;
            _aiApplyBtn.Enabled = false;
            _aiStatus.Text = "Agent working...";
            _aiCts = new CancellationTokenSource();
            var token = _aiCts.Token;

            WireRunner(runner);

            // xhigh thinking on every step is very slow: steps think on high (the server's setting stays for normal questions)
            string effort = LlamaServer.ReasoningEffort == "xhigh" ? "high" : null;
            var sampling = _ai.AgentSampling();
            var server = _ai.Server;
            bool finished = false;
            try
            {
                await Task.Run(() => runner.RunAsync(server, sampling, system, user, effort, token, pictures));
                finished = true;
            }
            catch (OperationCanceledException)
            {
                OnUi(new Action(() => AiWrite("  [stopped]", Color.Gray, false)));
            }
            catch (Exception ex)
            {
                OnUi(new Action(() => AiWrite("\n[Agent error: " + ex.Message + "]", Color.Red, false)));
            }

            // (the streamed pieces were queued to the window first, so this runs after them)
            OnUi(new Action(async () =>
            {
                try
                {
                    _agentReplyWait = null;
                    _aiView.State.Clear();
                    _agentStep = 0;
                    StopCindering();
                    _aiInput.PlaceholderText = "Ask one thing — Enter to send";
                    AiWrite("\n\n", Color.Black, false);
                    if (finished)
                        AiWrite("(agent: " + runner.StepsUsed + " step" + (runner.StepsUsed == 1 ? "" : "s") + ")\n\n", Color.Gray, false);
                    _lastAnswer = WorkFolder.Finish(finished && runner.HitLimit ? WithoutCutFile(runner.FinalAnswer) : runner.FinalAnswer);   // one ``` block per file; edits of long files in the work folder made whole
                    _agentReads = runner.Phases?.Reads.ToList() ?? new List<string>();
                    _lastQuestion = task;
                    _lastCard = runner.Phases?.Card;
                    _lastExample = runner.Phases?.Example;
                    await DrawAnswerDiagrams(quiet: true);   // ```mermaid blocks -> the Diagram window

                    // Review twice: the agent reviews its own files against the task, guide, knowledge and checkers, and fixes them
                    if (finished && !runner.HitLimit && _aiReviewBox.Checked && !token.IsCancellationRequested && HasCodeFiles())
                    {
                        try { await ReviewTwice(task, token); }
                        catch (OperationCanceledException) { AiWrite("  [stopped]\n", Color.Gray, false); }
                        catch (Exception ex) { AiWrite("Review stopped: " + ex.Message + "\n\n", Color.FromArgb(170, 100, 0), false); }
                    }

                    // files of the work folder: checked, shown, saved there, and built there
                    bool workRun = finished && !runner.HitLimit && !token.IsCancellationRequested && runner.Phases.Kind != AgentPhases.TaskKind.Question && WorkFolder.IsFor(FilesOf(_lastAnswer), WorkFolder.NamedNow);
                    if (workRun)
                    {
                        try
                        {
                            await SaveToWorkFolder(token);
                            if (_workAnswer && _aiBuildBox.Checked && !token.IsCancellationRequested) await BuildAndFix(token, asked: false);
                        }
                        catch (OperationCanceledException) { AiWrite("  [stopped]\n", Color.Gray, false); }
                        catch (Exception ex) { AiWrite("Work folder: stopped: " + ex.Message + "\n\n", Color.FromArgb(170, 100, 0), false); }
                    }
                    else if (finished && runner.HitLimit && WorkFolder.IsFor(FilesOf(_lastAnswer), WorkFolder.NamedNow))
                        AiWrite("Nothing was saved to the work folder: the answer isn't complete. Ask for a smaller change, or one file at a time.\n\n", Color.FromArgb(170, 100, 0), false);

                    // same self-check as quick answers: the app checks the code, asks the AI once to fix what it found
                    if (workRun) { }
                    else if (finished && !runner.HitLimit && _aiSelfCheckBox.Checked && !token.IsCancellationRequested)
                    {
                        try { await SelfCheckAnswer(token); }
                        catch (Exception ex) { AiWrite("Self-check stopped: " + ex.Message + "\n\n", Color.Gray, false); }
                    }
                    else if (finished)
                    {
                        // self-check off: still keep one copy of each file (the later one)
                        var twice = DropEarlierCopies();
                        if (twice.Count > 0)
                            AiWrite(string.Join(", ", twice) + (twice.Count == 1 ? " was" : " were") + " in the answer twice: the later copy is used.\n", Color.Gray, false);
                    }

                    // Build & fix: the real engine build, real compiler errors back to the AI
                    if (!workRun && finished && !runner.HitLimit && _aiBuildBox.Checked && !token.IsCancellationRequested && HasBuildableAnswer())
                    {
                        try { await BuildAndFix(token, asked: false); }
                        catch (OperationCanceledException) { AiWrite("  [build stopped]\n", Color.Gray, false); }
                        catch (Exception ex) { AiWrite("Build & fix stopped: " + ex.Message + "\n\n", Color.FromArgb(170, 100, 0), false); }
                    }

                    // EDIT FILE: edits to files open in the pad / attached go into those files (preview, .bak, all or nothing)
                    if (finished && Edits.HasEdits(_lastAnswer) && !token.IsCancellationRequested)
                    {
                        try { await ApplyFileEdits(token); }
                        catch (Exception ex) { AiWrite("File edits stopped: " + ex.Message + "\n\n", Color.Red, false); }
                    }

                    SetAiBusy(false);
                    _aiInsertBtn.Enabled = FirstCodeBlock(_lastAnswer) != null;
                    _aiApplyBtn.Enabled = _aiInsertBtn.Enabled && _aiTargetStart >= 0;   // a selection was sent with the question
                    _aiSplitBtn.Enabled = _aiInsertBtn.Enabled;
                    _aiSaveAllBtn.Enabled = _aiInsertBtn.Enabled;
                    _aiLibAddBtn.Enabled = _aiInsertBtn.Enabled;
                    UpdateAiStatus();
                    _thinkLabel.Extra = "";
                    // files that nothing has written yet: say so where the buttons are
                    if (finished && !workRun && (HasCodeFiles() || AnswerFiles().Any(f => !f.Name.StartsWith("unnamed"))) && !(_aiBuildBox.Checked && HasBuildableAnswer()))
                    {
                        var names = AnswerFiles().Select(f => f.Name).ToList();
                        if (names.Count > 0)
                            _aiView.State.Set("Answer ready: " + names.Count + (names.Count == 1 ? " file, not saved yet" : " files, not saved yet"), string.Join(", ", names), ("Save files\u2026", null, () => { _aiView.State.Clear(); SaveAnswerFiles(); }));
                    }
                }
                finally
                {
                    FinishAiLog(finished, token, runner.HitLimit);
                }
            }));
        }

        /// <summary>"define X" is answered from Webster's dictionary (no model needed); anything else goes to the AI.</summary>
        private async Task DefineOrAsk(string prompt, string q)
        {
            bool quick = _quickNext;   // read now: Shift+Enter is only known until the first await
            string word = Webster.DefineRequest(q);
            if (word != null && Webster.Available)
            {
                var entries = await Task.Run(() => Webster.Lookup(word));
                if (entries.Count > 0)
                {
                    ShowDefinition(q, word, entries);
                    return;
                }
                // not an English dictionary word (e.g. constexpr): the AI explains it
            }
            // Qwen4 (llama-server can call tools): every typed question runs as the agent, unless Shift+Enter asked for a quick one.
            // The in-app models (LLamaSharp) can't call tools: they always answer in one go.
            if (AiEngine.SelectedModel.UsesServer && !quick)
                await RunAgent(q, keepTarget: true);
            else
                await AskAi(prompt, q);
        }

        private void ShowDefinition(string shown, string word, List<Webster.Entry> entries)
        {
            ShowAiTab();
            AiWrite("You: ", Color.FromArgb(140, 180, 255), true);
            AiWrite(shown.TrimEnd() + "\n", Color.FromArgb(140, 180, 255), false);
            AiWrite("Webster's: ", Color.FromArgb(120, 60, 0), true);
            AiWrite(Webster.Format(word, entries) + "\n\n", Color.FromArgb(220, 224, 228), false);
        }

        /// <summary>AI > Look up word in dictionary (Ctrl+Shift+D): the selected word, or the word under the cursor.</summary>
        private async Task LookUpWordAtCursor()
        {
            if (!Webster.Available)
            {
                MessageBox.Show(this, "The dictionary file is missing:\n" + Webster.FilePath, "Dictionary", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (_editor == null) return;
            string word = _editor.SelectedText.Trim();
            if (word.Length == 0 || word.Contains(' ') || word.Contains('\n'))
            {
                int pos = _editor.CurrentPosition;
                int start = _editor.WordStartPosition(pos, true), end = _editor.WordEndPosition(pos, true);
                word = end > start ? _editor.GetTextRange(start, end - start) : "";
            }
            if (word.Length == 0) return;
            // FooBar / m_fooBar: look up the plain English part
            word = System.Text.RegularExpressions.Regex.Replace(word, @"^(m_p|m_b|m_|p_)(?=[A-Za-z])", "");
            var entries = await Task.Run(() => Webster.Lookup(word));
            ShowDefinition("define " + word, word, entries);
        }

        private async Task AskAi(string prompt, string shownQuestion)
        {
            if (_aiBusy) return;
            // pictures attached, Qwen4 picked, vision file there but Picture input off: offer to turn it on (restarts the server)
            var pictureFiles = AttachedPictures();
            if (pictureFiles.Count > 0 && AiEngine.SelectedModel.UsesServer && !LlamaServer.PictureInput &&
                LlamaServer.FindMmproj(AiEngine.SavedModelPath) != null &&
                MessageBox.Show(this, $"You attached {pictureFiles.Count} picture(s). Turn on Picture input so the AI can look at them?\n\n" +
                                      "The server restarts with the vision file (about 0.9 GB more).",
                                "Pictures", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                LlamaServer.PictureInput = true;
            if (!await EnsureModelLoaded()) return;

            ShowAiTab();
            AiWrite("You: ", Color.FromArgb(140, 180, 255), true);
            AiWrite(shownQuestion.TrimEnd() + "\n", Color.FromArgb(140, 180, 255), false);
            AiLog.Start(shownQuestion, AiLogHeader());   // (written when the question is done, see FinishAiLog)
            // a component the question names that already exists in your game Components folder: send its files
            // as EXISTING, so the AI edits them instead of writing a new one over them
            _aiAutoFound = new List<string>();
            try
            {
                string found = FoundFilesText(shownQuestion, prompt);
                if (found.Length > 0)
                {
                    prompt += found;
                    AiWrite("(also sent your existing " + string.Join(", ", _aiAutoFound.Select(Path.GetFileName)) + ": the question names it)\n", Color.Gray, false);
                }
            }
            catch { _aiAutoFound.Clear(); /* the lookup is a help, never a blocker */ }
            // a name with a typo ("gravliftcomponent"): say which sent file it means, or the AI decides the file wasn't sent
            _typoNote = "";
            try { _typoNote = TypoNote(shownQuestion, prompt); } catch { }
            if (_typoNote.Length > 0) AiWrite("(" + _typoNote + ")\n", Color.Gray, false);
            // the app's own checker on the files that go with the question: the AI is told what it finds
            _checkNote = "";
            try
            {
                var sentFiles = new List<(string Name, string Code)>();
                var folders = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
                foreach (var x in EditableFiles(prompt))
                {
                    var d = FindDoc(x.Path);
                    string code = d != null ? d.Editor.Text : File.Exists(x.Path) ? File.ReadAllText(x.Path) : null;
                    if (code != null && (IsCppName(x.Name) || CMakeChecker.IsCMakeFile(x.Name)))
                    {
                        sentFiles.Add((x.Name, code.Replace("\r\n", "\n")));
                        folders[x.Name] = Path.GetDirectoryName(x.Path);
                    }
                }
                var found = sentFiles.Count > 0 ? FileMistakes(sentFiles, folders) : new List<string>();
                if (found.Count > 0)
                {
                    AiWrite("(the checker found in your files:\n  " + string.Join("\n  ", found.Take(10)) + ")\n", Color.FromArgb(170, 100, 0), false);
                    _checkNote = "THE APP'S CHECKER found these mistakes in my EXISTING files. Fix them too (with edits), whatever else I asked:\n- " +
                                 string.Join("\n- ", found.Take(10));
                }
            }
            catch { _checkNote = ""; }
            // "check cmakelists": the app looks itself (the AI never sees CMakeLists.txt and would only guess)
            _cmakeMissing = new List<string>();
            _cmakeNote = "";
            if (System.Text.RegularExpressions.Regex.IsMatch(shownQuestion ?? "", @"cmake", System.Text.RegularExpressions.RegexOptions.IgnoreCase))
            {
                try { CheckCMakeForQuestion(prompt); }
                catch (Exception ex) { AiWrite("(CMakeLists check skipped: " + ex.Message + ")\n", Color.Gray, false); }
            }
            // pictures: sent as images when the server can see them; otherwise the AI is told they couldn't be sent
            List<string> pictures = null;
            if (pictureFiles.Count > 0)
            {
                string blocked = PicturesBlockedReason();
                if (blocked == null)
                {
                    var converted = await Task.Run(() => pictureFiles
                        .Select(pf => (file: pf, url: PictureFiles.ToDataUrl(pf, out string why), err: why)).ToList());
                    foreach (var bad in converted.Where(x => x.url == null))
                        AiWrite("(picture " + Path.GetFileName(bad.file) + " not sent: " + bad.err + ")\n", Color.FromArgb(170, 100, 0), false);
                    var ok = converted.Where(x => x.url != null).ToList();
                    if (ok.Count > 0)
                    {
                        pictures = ok.Select(x => x.url).ToList();
                        string names = string.Join(", ", ok.Select(x => Path.GetFileName(x.file)));
                        AiWrite("(sending " + ok.Count + " picture" + (ok.Count == 1 ? "" : "s") + ": " + names + ")\n", Color.Gray, false);
                        prompt += "\n\nI attached " + ok.Count + " picture" + (ok.Count == 1 ? "" : "s") + " (sent as images, in this order): " + names + ". Look at them to answer.";
                    }
                }
                else
                {
                    string names = string.Join(", ", pictureFiles.Select(Path.GetFileName));
                    AiWrite("(" + pictureFiles.Count + " picture" + (pictureFiles.Count == 1 ? "" : "s") + " attached but not sent: " + blocked + ")\n",
                            Color.FromArgb(170, 100, 0), false);
                    prompt += "\n\n(I attached the picture(s) " + names + ", but they could NOT be sent to you. " +
                              "If my question needs them, say you can't see them; don't guess what they show.)";
                }
            }
            else if (IsPictureQuestion(shownQuestion))
            {
                AiWrite("(the question talks about a picture, but none is attached: use Attach... or drop it on the question box)\n", Color.FromArgb(170, 100, 0), false);
                prompt += "\n\n(No picture is attached to this message. If my question needs one, say so instead of guessing what it shows.)";
            }

            // explaining errors or a picture: short thinking is enough (the server's setting stays for everything else)
            bool quickThinking = Skills.IsExplainOnly(shownQuestion) && (pictures != null || Skills.IsErrorQuestion(shownQuestion))
                                 && _ai.UsingServer && (LlamaServer.ReasoningEffort == "high" || LlamaServer.ReasoningEffort == "xhigh");
            if (quickThinking) AiWrite("(explain question: thinking on low for this one)\n", Color.Gray, false);

            BeginAiRound("AI: ", "answer");

            SetAiBusy(true);
            _aiInsertBtn.Enabled = false;
            _aiApplyBtn.Enabled = false;
            _aiStatus.Text = "Thinking...";
            _aiCts = new CancellationTokenSource();
            var token = _aiCts.Token;
            // a question about CMakeLists.txt: only the CMake part of the guide (the file's own names, like Components/... or
            // SimpleAudio, used to pull in C++ parts and real-code examples, and CMake was cut for room)
            var sentNow = EditableFiles(prompt);
            bool cmakeQuestion = System.Text.RegularExpressions.Regex.IsMatch(shownQuestion ?? "", @"cmake", System.Text.RegularExpressions.RegexOptions.IgnoreCase)
                                 || (sentNow.Count > 0 && sentNow.All(x => CMakeChecker.IsCMakeFile(x.Name)));
            // C# question: do not inject CRYENGINE / C++ rules or component naming
            Lang askedLang = cmakeQuestion ? Lang.Cpp : CodeLang.Of(shownQuestion);
            bool csharpQuestion = askedLang == Lang.CSharp, luaQuestion = askedLang == Lang.Lua, webQuestion = askedLang == Lang.Web;
            string rules = csharpQuestion || luaQuestion || webQuestion || !_aiCryModeBox.Checked ? null
                         : cmakeQuestion ? CryRules.Load(shownQuestion, "CMake")
                         : CryRules.Load(prompt, null, shownQuestion);
            if (csharpQuestion)
                rules = "LANGUAGE: C#. The user asked for C#. Write only C# — never C++.\n" +
                        "REQUIRED FILES for an app or project:\n" +
                        "1. Program.cs — ```csharp block, first line exactly: // Program.cs\n" +
                        "2. Other .cs files if needed (MainForm.cs etc.), each in its own ```csharp block, first line // FileName.cs\n" +
                        "3. ALWAYS a project file. One ```xml block whose first line is exactly: // HiApp.csproj\n" +
                        "   The body is an SDK-style csproj: OutputType WinExe, TargetFramework net10.0-windows, UseWindowsForms true.\n" +
                        "Do not put the csproj inside a .cs file. Do not skip the csproj. Do not name it unnamed.\n" +
                        "After the blocks write: OPEN FILE: Program.cs\nOPEN FILE: HiApp.csproj";
            if (luaQuestion) rules = CodeLang.Rules(Lang.Lua) + "- Put " + CodeLang.BlockRule(Lang.Lua) + ".\n";
            if (webQuestion) rules = CodeLang.Rules(Lang.Web) + "- Put " + CodeLang.BlockRule(Lang.Web) + ".\n";
            if (rules != null && !cmakeQuestion)
            {
                // real code from your engine/game folders (Ecode, Gcode...)
                if (EngineRef.Folders.Count > 0 && !EngineRef.TryLoad())
                    await RebuildEngineRef(null);
                string real = EngineRef.Lookup(shownQuestion, prompt);
                if (real.Length > 0) rules += "\n\n" + real;
            }
            // tested examples from the code library (also with CRYENGINE mode off: plain C++ questions)
            string libText = "";
            // 16K-token models (the 30B) have room for a whole saved plugin; the 7B gets less
            CodeLibrary.MaxChars = AiEngine.SelectedModel.ContextSize >= 16384 ? 9000 : 5000;
            if (!cmakeQuestion)
                try { libText = CodeLibrary.Lookup(shownQuestion, prompt); } catch { /* library is optional */ }
            if (libText.Length > 0) rules = rules == null ? libText : rules + "\n\n" + libText;

            // knowledge base (slower fallback / deep reasoning). Not for CMake-only questions: the CMake rules
            // above are the real svfire file's rules and the knowledge articles would only add noise.
            if (!cmakeQuestion)
                rules = AddKnowledge(rules, shownQuestion, prompt);
            string checklist = csharpQuestion || luaQuestion || !_aiCryModeBox.Checked ? null
                             : cmakeQuestion ? CryRules.CMakeChecklist(_checkNote.Length == 0)
                             : CryRules.Checklist(shownQuestion, prompt.Contains("EXISTING file"));
            // name rules: "create component Light" -> CLightComponent / LightComponent.h/.cpp / game/Components
            var namePlan = (cmakeQuestion || csharpQuestion || luaQuestion) ? null : NameRules.FromQuestion(shownQuestion);
            // ...but never rename code you already have: changing an existing component/plugin with that name keeps its names
            if (namePlan != null && prompt.Contains("EXISTING file") && NameRules.AlreadyExists(namePlan, prompt))
                namePlan = null;
            if (namePlan != null) checklist = (checklist ?? "") + "\n" + namePlan.Checklist() + "\n";
            // skills: action lines the app carries out (FOLDER / SAVE FILES / MAKE FOLDER / OPEN FILE / ADD TO CMAKE)
            if (!cmakeQuestion && (namePlan != null || Skills.QuestionWantsFiles(shownQuestion)))
            {
                if (csharpQuestion)
                    checklist = (checklist ?? "") + "\n" +
                        "ACTIONS: write these on their own lines, OUTSIDE the code blocks:\n" +
                        "FOLDER: HiApp\n" +
                        "SAVE FILES\n" +
                        "OPEN FILE: Program.cs\n" +
                        "OPEN FILE: HiApp.csproj\n" +
                        "Do not write ADD TO CMAKE. This is a C# project.\n";
                else if (luaQuestion)
                    checklist = (checklist ?? "") + "\nACTIONS: after the code blocks, on its own line: SAVE FILES\nDo not write ADD TO CMAKE. This is Lua.\n";
                else
                    checklist = (checklist ?? "") + "\n" + Skills.Guide + "\n";
            }
            // dictionary: short meanings of unusual words in the question
            string meanings = "";
            if (!cmakeQuestion)
                try { meanings = await Task.Run(() => Webster.HelpFor(shownQuestion)); } catch { }
            if (meanings.Length > 0) rules = rules == null ? meanings : rules + "\n\n" + meanings;
            // the REAL engine/game API of the classes this question and its code are about
            if (_aiCryModeBox.Checked && !cmakeQuestion && !csharpQuestion && !luaQuestion)
            {
                string apiText = "";
                int apiBudget = AiEngine.SelectedModel.ContextSize >= 16384 ? 3500 : 1200;
                try { apiText = await Task.Run(() => ApiIndex.Current?.ContextFor(shownQuestion + "\n" + prompt, apiBudget) ?? ""); } catch { }
                if (apiText.Length > 0) rules = rules == null ? apiText : rules + "\n\n" + apiText;
            }
            // the user's own code has GUIDs: a fix keeps them (the app also puts them back if the answer replaces them)
            CryRules.ForgetMadeGuids();
            CryRules.KnownGuidSource = prompt;
            _aiEditable = EditableFiles(prompt);
            bool sentExisting = prompt.Contains("EXISTING file");
            bool sentGuids = System.Text.RegularExpressions.Regex.IsMatch(prompt, @"\{[0-9A-Fa-f]{8}-[0-9A-Fa-f]{4}-[0-9A-Fa-f]{4}-[0-9A-Fa-f]{4}-[0-9A-Fa-f]{12}\}""_cry_guid");
            if (sentExisting)
                checklist = (checklist ?? "") +
                    "\nEXISTING file: change only what is broken or what I asked for. Keep its names, structure and every GUID exactly as they are. " +
                    "Write {NEW-GUID} ONLY for something new or missing, or a node whose parameters or return type you change.\n" + Edits.Guide + "\n";
            else if (sentGuids)
                checklist = (checklist ?? "") +
                    "\nMy code already has GUIDs: keep each one exactly as it is. {NEW-GUID} only for something new.\n";
            if (_cmakeNote.Length > 0) checklist = (checklist ?? "") + "\n" + _cmakeNote + "\n";
            if (_typoNote.Length > 0) checklist = (checklist ?? "") + "\nNOTE: " + _typoNote + " They ARE in this message: use them.\n";
            if (_checkNote.Length > 0) checklist = (checklist ?? "") + "\n" + _checkNote + "\n";
            _lastGuideSent = rules == null
                ? "(CRYENGINE mode was off and no library entry matched — nothing extra sent)"
                : rules + "\n----- added right after your question -----\n" + checklist;
            AiLog.Prompt("question + code", prompt);
            AiLog.Prompt("guide, library, real API (system part)", rules ?? "(nothing)");
            AiLog.Prompt("checklist (right after the question)", checklist ?? "(nothing)");
            var answer = new System.Text.StringBuilder();
            bool finished = false;

            try
            {
                await Task.Run(async () =>
                {
                    await foreach (var piece in _ai.AskAsync(prompt, rules, checklist, token, pictures, quickThinking))
                    {
                        answer.Append(piece);
                        OnUi(new Action(() => AiAnswerPiece(piece)));
                    }
                });
                finished = true;
            }
            catch (OperationCanceledException)
            {
                OnUi(new Action(() => AiWrite("  [stopped]", Color.Gray, false)));
            }
            catch (Exception ex)
            {
                OnUi(new Action(() => AiWrite("\n[AI error: " + ex.Message + "]", Color.Red, false)));
            }
            finally
            {
                _lastAnswer = answer.ToString();
                _agentReads = new List<string>();   // a quick answer read no files
                _workAnswer = false;
                _lastQuestion = shownQuestion;
            }
            // (the streamed pieces were queued to the window first, so this runs after them)
            OnUi(new Action(async () =>
            {
              try
              {
                AiWrite("\n\n", Color.Black, false);
                await DrawAnswerDiagrams(quiet: true);

                // double-check the answer's code for simple mistakes; ask the AI once to fix them
                bool hitLimit = _ai.LastAnswerHitLimit;
                if (finished && !hitLimit && _aiSelfCheckBox.Checked && !token.IsCancellationRequested)
                {
                    try { await SelfCheckAnswer(token); }
                    catch (Exception ex) { AiWrite("Self-check stopped: " + ex.Message + "\n\n", Color.Gray, false); }
                }

                // name rules: fix class / file / folder names the model still got wrong
                if (finished && namePlan != null)
                {
                    try { ApplyNameRules(namePlan, prompt); }
                    catch (Exception ex) { AiWrite("Name rules stopped: " + ex.Message + "\n\n", Color.Gray, false); }
                }

                // EDIT FILE: SEARCH/REPLACE edits go straight into the EXISTING files (fix round, preview, .bak, all or nothing)
                if (finished && Edits.HasEdits(_lastAnswer))
                {
                    try { await ApplyFileEdits(token); }
                    catch (Exception ex) { AiWrite("File edits stopped: " + ex.Message + "\n\n", Color.Red, false); }
                }

                SetAiBusy(false);

                // "check cmakelists": the files the app found missing from CMakeLists.txt (it shows what it adds first)
                if (finished && _cmakeMissing.Count > 0)
                {
                    var missing = _cmakeMissing.ToList();
                    _cmakeMissing.Clear();
                    try { AddToCMake(missing); }
                    catch (Exception ex) { AiWrite("CMakeLists: " + ex.Message + "\n\n", Color.Red, false); }
                }

                _aiInsertBtn.Enabled = FirstCodeBlock(_lastAnswer) != null;
                _aiApplyBtn.Enabled = _aiInsertBtn.Enabled && _aiTargetStart >= 0;
                _aiSplitBtn.Enabled = _aiInsertBtn.Enabled;
                _aiSaveAllBtn.Enabled = _aiInsertBtn.Enabled;
                _aiLibAddBtn.Enabled = _aiInsertBtn.Enabled;
                UpdateAiStatus();

                // "FOLDER: X" names where this (and the next parts) go; "save" in the question saves right away
                string named = SaveTargets.FolderFromAnswer(_lastAnswer);
                if (named != null) _lastAnswerFolderName = named;
                // skills: do the action lines (and "save" in the question)
                if (finished && _aiInsertBtn.Enabled)
                {
                    try { RunSkills(shownQuestion); }
                    catch (Exception ex) { AiWrite("Actions stopped: " + ex.Message + "\n\n", Color.Red, false); }
                }
              }
              finally
              {
                FinishAiLog(finished, token);   // the question's block goes into today's log file
              }
            }));
        }

        // =========================================================
        //  Self-check: the app checks the answer's code for simple slips
        //  (brackets, class without };, text never closed) and asks the AI
        //  once to fix only those. The fixed code replaces the broken block,
        //  so Apply / Insert / Save use it.
        // =========================================================
        private static readonly System.Text.RegularExpressions.Regex FileNameFirstLine = new(
            @"^\s*(?://|#|--|<!--|/\*)\s*(?:file\s*(?:name)?\s*:\s*)?([A-Za-z0-9_][\w\-./\\]*\.(?:hpp|h|cpp|csproj|cs|cxx|cc|c|inl|lua|js|mjs|html|htm|css))(?![\w.])",
            System.Text.RegularExpressions.RegexOptions.IgnoreCase);

        /// <summary>The compiler-stopping mistakes in one code block (GUID notes left out: Apply/Save fix GUIDs).</summary>
        private static List<string> SimpleMistakes(string code)
        {
            return CodeChecker.Check(code)
                .Where(p => p.Kind == ProblemKind.Error && !p.Message.Contains("GUID"))
                .Select(p => "line " + (p.Line + 1) + ": " + p.Message)
                .Distinct()
                .Take(8)
                .ToList();
        }

        private static string BlockFileName(string code)
        {
            string first = (code ?? "").TrimStart().Split('\n')[0];
            var m = FileNameFirstLine.Match(first);
            return m.Success ? Path.GetFileName(m.Groups[1].Value.Replace('\\', '/')) : null;
        }

        /// <summary>Two blocks for files of the same name in different folders (// A/Settings.cs and // B/Settings.cs).</summary>
        private static bool OtherFolder(string a, string b)
        {
            static string Dir(string code)
            {
                var m = FileNameLine.Match((code ?? "").TrimStart().Split('\n')[0]);
                return m.Success ? Path.GetDirectoryName(m.Groups[1].Value.Replace('\\', '/'))?.Replace('\\', '/') ?? "" : "";
            }
            string x = Dir(a), y = Dir(b);
            return x.Length > 0 && y.Length > 0 && !x.Equals(y, StringComparison.OrdinalIgnoreCase);
        }

        private static bool IsCppBlock(string lang, string code)
        {
            if (lang is not ("" or "cpp" or "c++" or "c" or "h" or "hpp" or "cxx" or "cc")) return false;
            if (BlockFileName(code) is string bn && CodeLang.OfFiles(new[] { bn }) != Lang.Cpp) return false;   // a .cs / .lua file with no ``` tag
            string first = (code ?? "").TrimStart().Split('\n')[0].Trim().ToLowerInvariant();
            return !(first.EndsWith(".txt") || first.EndsWith(".cmake") || first.StartsWith("#") && !first.StartsWith("#include") && !first.StartsWith("#pragma") && !first.StartsWith("#define") && !first.StartsWith("#if"));
        }

        /// <summary>
        /// Mistakes per code block: CodeChecker's C++ slips, plus (CRYENGINE mode) CryChecker's engine rules,
        /// checked across all the blocks together so a .h method is matched with its registration in the .cpp.
        /// Returns the errors per block and the warnings (shown, never sent back to the AI).
        /// </summary>
        /// <summary>
        /// A class / struct defined in the real engine or game headers (for the member check: the bases of a class in the answer).
        /// Uses the file index: only headers holding the name are read. Null when it isn't found (or the index isn't built yet).
        /// </summary>
        private static AnswerChecks.ClassInfo FindClassInRealCode(string name)
        {
            try
            {
                var roots = AgentTools.Roots();
                foreach (var r in roots)
                {
                    if (r.Label == "library" || AgentTools.OuterOf(r.Path, roots) != null) continue;   // nested labels share the outer index
                    var idx = FileIndexes.Get(r.Label, r.Path, waitIfSmall: false);
                    var cands = idx?.Candidates(" " + name + " ");
                    if (cands == null) continue;
                    // the header named after the class first (IEntityComponent.h), then the rest
                    string bare = System.Text.RegularExpressions.Regex.Replace(name, "^[CIS](?=[A-Z])", "");
                    var headers = cands.Where(f => System.Text.RegularExpressions.Regex.IsMatch(f, @"\.(h|hpp|hxx|inl)$", System.Text.RegularExpressions.RegexOptions.IgnoreCase))
                                       .OrderByDescending(f => Path.GetFileNameWithoutExtension(f).Equals(name, StringComparison.OrdinalIgnoreCase))
                                       .ThenByDescending(f => Path.GetFileNameWithoutExtension(f).Contains(bare, StringComparison.OrdinalIgnoreCase))
                                       .Take(200);
                    foreach (var f in headers)
                    {
                        string text;
                        try { if (new FileInfo(f).Length > 2_000_000) continue; text = File.ReadAllText(f); } catch { continue; }
                        if (!text.Contains(name)) continue;
                        var c = AnswerChecks.FindClassIn(text, name);
                        if (c != null) return c;
                    }
                }
            }
            catch { }
            return null;
        }

        /// <summary>The text of the open tabs (it may not be saved yet): a function that is only there exists too.</summary>
        private List<(string name, string text)> OpenTexts() => _docs.Select(d => (name: d.FilePath ?? d.SuggestedName, text: d.Editor.Text)).Where(d => d.name != null).ToList();

        private (List<List<string>> errors, List<string> notes) AnswerMistakes(List<string> codes)
        {
            var errors = codes.Select(c => SimpleMistakes(c)).ToList();
            var notes = new List<string>();
            var names = codes.Select(c => BlockFileName(c)).ToList();
            // a later copy of a file that is only a piece of it: whole files only (the later copy replaces the one above)
            for (int i = 0; i < codes.Count; i++)
                for (int j = 0; j < i && names[i] != null; j++)
                    if (string.Equals(names[j], names[i], StringComparison.OrdinalIgnoreCase) && !AnswerChecks.IsWholeCopy(codes[i], codes[j]))
                    {
                        errors[i].Add("this is only a piece of " + names[i] + ": send the WHOLE file, complete (it replaces the copy above)");
                        break;
                    }
            // m_ names a class uses but never declared (in the class, or in its bases found in the real engine / game code)
            try
            {
                foreach (var h in AnswerChecks.UndeclaredMembers(codes.Select((c, i) => (names[i], c)).ToList(), FindClassInRealCode))
                {
                    string m = "line " + (h.Line + 1) + ": " + h.Message;
                    if (!errors[h.File].Contains(m)) errors[h.File].Add(m);
                }
            }
            catch { /* checks are extra */ }
            if (!_aiCryModeBox.Checked) return (errors, notes);
            var files = codes.Select(c => new CryChecker.SourceFile { Name = BlockFileName(c), Code = c }).ToList();
            foreach (var f in CryChecker.Check(files))
            {
                string where = (files[f.File].Name ?? "code") + " line " + (f.Problem.Line + 1);
                if (f.Problem.Kind == ProblemKind.Error)
                {
                    string m = "line " + (f.Problem.Line + 1) + ": " + f.Problem.Message + " (CRYENGINE)";
                    if (!errors[f.File].Contains(m)) errors[f.File].Add(m);
                }
                else notes.Add(where + ": " + f.Problem.Message);
            }
            // functions that are in no code file of the engine or the game (the class check above only knows classes it could read)
            try
            {
                foreach (var (call, message) in CalledNames.Missing(codes.Select((c, i) => (names[i], c)).ToList(), OpenTexts()))
                    if (!errors[call.File].Any(e => System.Text.RegularExpressions.Regex.IsMatch(e, @"\b" + call.Name + @"\b"))) errors[call.File].Add("line " + (call.Line + 1) + ": " + message);
            }
            catch { /* checks are extra */ }
            return (errors, notes.Distinct().ToList());
        }

        /// <summary>
        /// A file given twice: the earlier copy is taken out of the answer when a later WHOLE copy follows (the later one has the fix).
        /// Returns the names. A later piece of a file stays (the self-check asks for the whole file).
        /// </summary>
        private List<string> DropEarlierCopies()
        {
            var spans = CodeBlockSpans(_lastAnswer);
            var drop = new List<BlockSpan>();
            var names = new List<string>();
            for (int i = 0; i < spans.Count; i++)
            {
                string nm = BlockFileName(spans[i].Code);
                if (nm == null) continue;
                for (int j = i + 1; j < spans.Count; j++)
                    if (string.Equals(BlockFileName(spans[j].Code), nm, StringComparison.OrdinalIgnoreCase) && !OtherFolder(spans[j].Code, spans[i].Code) && AnswerChecks.IsWholeCopy(spans[j].Code, spans[i].Code))
                    {
                        drop.Add(spans[i]);
                        names.Add(nm);
                        break;
                    }
            }
            foreach (var sp in drop.OrderByDescending(x => x.Start))
                _lastAnswer = _lastAnswer.Substring(0, sp.Start) + _lastAnswer.Substring(sp.Start + sp.Length);
            return names.Distinct(StringComparer.OrdinalIgnoreCase).ToList();
        }

        /// <summary>
        /// Dual mode, after the agent: plan = Qwen4's build plan. Qwen2.5 writes the files from it on the CPU, then Qwen4
        /// reviews them twice (plan, guide, knowledge, checker results) and fixes them itself. Leaves the code in _lastAnswer
        /// (the normal self-check runs after this).
        /// </summary>
        /// <summary>The agent's window hooks: step lines, thinking panel, answer text, tool lines, notes, ask_user.</summary>
        private void WireRunner(AgentRunner runner)
        {
            runner.StepStarted = n => OnUi(new Action(() =>
            {
                if (n > 1)
                {
                    BoxCodeBlocks();   // the last step's text is complete: box its code
                    ThinkWrite((_thinkBox.TextLength + _thinkPending.Length > 0 ? "\n\n" : "") + "----- step " + n + " -----\n");
                    _thinkWords = 0;
                    _thinkFinished = false;
                }
                _thinkRound = "step " + n;
                _agentStep = n;
                _thinkLabel.Text = "Thinking (step " + n + ")";
                _thinkLabel.Extra = runner.Phases != null ? StateName(runner.Phases) : _fixLabel;
                AiLog.Round("step " + n);
                _aiStatus.Text = "Agent step " + n + "...";
            }));
            runner.NextPart = n => OnUi(new Action(() =>
            {
                AiLog.Round("cut off at the length limit: part " + n);
                _aiStatus.Text = StepPrefix() + "Long answer, writing part " + n + "...";
            }));
            runner.Thinking = t => OnUi(new Action(() => AiThinkingPiece(t)));
            runner.Answer = t => OnUi(new Action(() =>
            {
                AiAnswerPiece(t);
                _agentNeedNewline = !t.EndsWith("\n");
            }));
            runner.ToolStarted = (n, name, args) => OnUi(new Action(() =>
            {
                AiWrite((_agentNeedNewline ? "\n" : "") + "\u250C\u2500 " + name + "  " + args + "\n", AgentStepColor, false);
                _agentNeedNewline = true;
                _aiStatus.Text = "Agent step " + n + ": " + name + "...";
            }));
            runner.ToolDone = (n, name, result) => OnUi(new Action(() =>
            {
                string first = (result ?? "").Split('\n')[0].Trim();
                if (first.Length > 140) first = first.Substring(0, 140) + "...";
                AiWrite("\u2514\u2500 " + first + "\n", first.StartsWith("ERROR") ? Color.FromArgb(200, 120, 60) : Color.Gray, false);
                _agentNeedNewline = false;
                AiLog.Prompt("tool result: " + name + " (step " + n + ")", result);
            }));
            runner.Note = t => OnUi(new Action(() =>
            {
                AiWrite((_agentNeedNewline ? "\n" : "") + t, Color.Gray, false);
                _agentNeedNewline = !t.EndsWith("\n");
            }));
            runner.AskUser = (q, ct) =>
            {
                var tcs = new TaskCompletionSource<string>(TaskCreationOptions.RunContinuationsAsynchronously);
                ct.Register(() => tcs.TrySetCanceled());
                OnUi(new Action(() =>
                {
                    AiWrite((_agentNeedNewline ? "\n" : "") + "Agent asks: ", AgentAskColor, true);
                    AiWrite((q ?? "").Trim() + "\n", AgentAskColor, false);
                    _agentNeedNewline = false;
                    _agentReplyWait = tcs;
                    _aiAskBtn.Enabled = true;
                    _aiInput.PlaceholderText = "Type your answer for the agent — Enter to send";
                    _aiStatus.Text = "The agent is waiting for your answer...";
                    ShowAsk(q);
                    _aiInput.Focus();
                }));
                return tcs.Task;
            };

        }

        /// <summary>Fixes go through the agent (with its tools) when the model runs in llama-server; else quick one-go answers.</summary>
        private bool AgentFixes => AiEngine.SelectedModel.UsesServer && _ai.UsingServer && _ai.Server.IsReady;

        /// <summary>
        /// A fix step run by the AGENT: it gets the task (problems + code) and may use its tools (read the real headers, the
        /// sample, the user's similar code, the guide, the knowledge) before it answers with the fixed files.
        /// Returns its answer (null when stopped / failed / out of steps with no answer).
        /// </summary>
        private async Task<string> AgentFixAsync(string label, string task, int maxSteps, CancellationToken token, bool mustSearch = false, int lookups = 0)
        {
            Lang lang = AnswerLang();
            var runner = new AgentRunner { MaxSteps = maxSteps, Language = lang, MustSearch = mustSearch, MaxLookups = lookups };
            WireRunner(runner);
            WorkFolder.SetDrafts(FilesOf(_lastAnswer));
            if (WorkFolder.Active)
            {
                runner.CheckAnswer = a => WorkFolder.Check(a, FilesOf);
                runner.CombineAnswers = (first, again) => WorkFolder.Combine(first, again, FilesOf);
            }
            string system = AgentSystemPrompt(lang) +
                "\nFIX STEP: the message has the user's code and the problems found in it (by the app's checkers, the real compiler, or a review). " +
                (lookups > 0 ? "This is a review with at most " + lookups + " look-ups: the rules above about looking things up before you write are for new code, they were followed already. If you need one: "
                             : "Before you change anything, check what you aren't sure of with the tools: ") +
                (lang == Lang.Cpp ? "the real class in the engine / Qt headers (class_api), " : "") +
                "the user's own working code that does the same thing (search_code / read_file), the " + (lang == Lang.Cpp ? "guide" : "code library") + " and the knowledge" +
                (GitHubCode.Enabled ? ", then public code (github_search)" : "") + ". A problem can be " +
                "WRONG (a checker guessing): if the code is right, leave it and say why. Change only what the problems need; keep every other " +
                "function exactly as it is. Then answer with EVERY file you changed, complete: " + CodeLang.BlockRule(lang) + ".\n";
            BeginAiRound(label, label.Trim().TrimEnd(':'));
            _fixLabel = label.Trim().TrimEnd(':').Replace(" (agent)", "").Replace(", agent", "");
            AiWrite("(agent, up to " + maxSteps + " steps" + (lookups > 0 ? ", " + lookups + " look-ups" : "") + ")\n", Color.Gray, false);
            AiLog.Prompt(_thinkRound + " (agent fix)", task);
            string effort = LlamaServer.ReasoningEffort == "xhigh" ? "high" : null;
            try
            {
                await Task.Run(() => runner.RunAsync(_ai.Server, _ai.AgentSampling(), system, task, effort, token, null));
            }
            catch (OperationCanceledException) { throw; }
            catch (Exception ex) { AiWrite("\n[Agent error: " + ex.Message + "]\n", Color.Red, false); return null; }
            await Task.Yield();   // the streamed pieces reach the window first
            AiWrite("\n\n(" + label.Trim().TrimEnd(':') + ": " + runner.StepsUsed + " step" + (runner.StepsUsed == 1 ? "" : "s") + ")\n", Color.Gray, false);
            string answer = runner.FinalAnswer;
            if (runner.HitLimit) answer = WithoutCutFile(answer);
            return string.IsNullOrWhiteSpace(answer) ? null : WorkFolder.Finish(answer);
        }

        /// <summary>An answer that was cut off: the file it was writing isn't whole, so it is left out (and the window says so).</summary>
        private string WithoutCutFile(string answer)
        {
            string whole = ReviewTools.DropCutFile(answer, out string cut);
            if (cut != null) AiWrite("(not taken: " + cut + ", the answer was cut off in the middle of it)\n", WarnColor, false);
            return whole;
        }

        /// <summary>
        /// The game's whole CMakeLists.txt, typed over by the AI for a component (2026-12-24: 40 of its 112 library file names were made up). It is never
        /// taken: Build &amp; fix and File > Add files to CMakeLists.txt add the component's lines to the real one. A CMakeLists.txt the user sent is another matter.
        /// </summary>
        private bool RetypedGameCMake(string name, string code, IEnumerable<string> all) =>
            Path.GetFileName(name ?? "").Equals("CMakeLists.txt", StringComparison.OrdinalIgnoreCase) && (!WorkFolder.Active || WorkFolder.Component != null) && EngineBuild.PluginName(code) == null &&
            EngineBuild.IsComponent(all) && !(_aiEditable ?? new List<(string Name, string Path)>()).Any(e => Path.GetFileName(e.Path ?? e.Name ?? "").Equals("CMakeLists.txt", StringComparison.OrdinalIgnoreCase));

        /// <summary>
        /// CryRules.GuidFiles: the files on disk that the C++ files in this text (one file, or a whole answer) will replace: the work folder's, else the real
        /// game's Components. Their GUIDs stay. The .h and .cpp both count: a node's GUID is in the .cpp, its parameters are in the .h.
        /// </summary>
        private static string FilesWithGuids(string text)
        {
            if (text == null || !text.Contains("_cry_guid")) return "";
            var names = System.Text.RegularExpressions.Regex.Matches(text, @"^[ \t]*//[ \t]*(?:file[ \t]*(?:name)?[ \t]*:[ \t]*)?([A-Za-z0-9_][\w\-./\\]*)\.(?:h|hpp|cpp|inl)[ \t]*\r?$",
                            System.Text.RegularExpressions.RegexOptions.Multiline | System.Text.RegularExpressions.RegexOptions.IgnoreCase)
                        .Select(m => EngineBuild.FileName(m.Groups[1].Value.Replace('\\', '/'))).Distinct(StringComparer.OrdinalIgnoreCase).ToList();
            if (names.Count == 0) return "";
            var paths = new List<string>();
            if (WorkFolder.Active)
                paths.AddRange(WorkFolder.Listed().Select(f => Path.IsPathRooted(f) ? f : Path.Combine(WorkFolder.Folder, f))
                                         .Where(f => IsCppName(f) && names.Contains(Path.GetFileNameWithoutExtension(f), StringComparer.OrdinalIgnoreCase)));
            else if (SaveTargets.RealGameCode?.Trim() is { Length: > 0 } game)
                foreach (var dir in new[] { Path.Combine(game, "Code", "Components"), Path.Combine(game, "Components") }.Where(Directory.Exists).Take(1))
                    foreach (var n in names)
                        paths.AddRange(new[] { ".h", ".hpp", ".cpp", ".inl" }.Select(x => Path.Combine(dir, n + x)).Where(File.Exists));
            var sb = new System.Text.StringBuilder();
            foreach (var p in paths.Take(40)) { try { sb.Append(File.ReadAllText(p).Replace("\r\n", "\n")).Append('\n'); } catch { } }
            return sb.ToString();
        }

        /// <summary>The last answer has at least one code block with a file name (// X.h, # CMakeLists.txt).</summary>
        private bool HasCodeFiles() => CodeBlockSpans((_lastAnswer ?? "").Replace("\r\n", "\n")).Any(b => PlanFileName(b.Code) != null);

        private GameForm _gameForm;

        /// <summary>Code Puzzles > Broken Build: the 3D game where you type C++ fixes (Game folder, in WebView2, offline).</summary>
        private async Task PlayGame()
        {
            try
            {
                if (_gameForm == null || _gameForm.IsDisposed) _gameForm = new GameForm();
                _gameForm.Show();
                _gameForm.BringToFront();
                await _gameForm.Start();
            }
            catch (Exception ex)
            {
                _gameForm?.Dispose();
                _gameForm = null;
                MessageBox.Show(this, "The game couldn't start:\n" + ex.Message + "\n\nIt needs WebView2 (comes with Windows 10/11) and the Game folder next to the app.",
                    "Broken Build", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private DiagramForm _diagramForm;

        /// <summary>
        /// Draws the last answer's ```mermaid blocks in the Diagram window (bundled mermaid.js in WebView2, offline).
        /// quiet: say nothing when there are none (after every answer); else explain (View menu).
        /// </summary>
        private async Task DrawAnswerDiagrams(bool quiet)
        {
            var diagrams = Diagrams.Extract(_lastAnswer);
            if (diagrams.Count == 0)
            {
                if (!quiet) AiWrite("The last answer has no ```mermaid diagram. Ask for a flow chart / diagram and the agent writes one.\n\n", Color.Gray, false);
                return;
            }
            try
            {
                if (_diagramForm == null || _diagramForm.IsDisposed)
                {
                    _diagramForm = new DiagramForm { Owner = this };
                    _diagramForm.Drawn += msg => OnUi(new Action(() =>
                    {
                        if (msg.StartsWith("errors:"))
                            AiWrite("Diagram: Mermaid couldn't draw it: " + msg.Substring(7) + "\n(the text is still in the answer; ask the agent to fix the diagram)\n\n", Color.FromArgb(170, 100, 0), false);
                    }));
                }
                _diagramForm.Show();
                _diagramForm.BringToFront();
                var snippets = Diagrams.Snippets(_lastAnswer);
                await _diagramForm.ShowDiagrams(diagrams, snippets, dark: true);
                AiWrite("(" + diagrams.Count + " diagram" + (diagrams.Count == 1 ? "" : "s") + (snippets.Count > 0 ? " with " + snippets.Count + " code step" + (snippets.Count == 1 ? "" : "s") : "") +
                        " drawn in the Diagram window: Save HTML / PNG / SVG there; View > Diagram of the last answer opens it again)\n\n", Color.Gray, false);
            }
            catch (Exception ex)
            {
                AiWrite("Diagram: couldn't draw it (" + ex.Message + "). WebView2 comes with Windows 10/11; the Mermaid folder must be next to the app.\n\n", Color.FromArgb(170, 100, 0), false);
            }
        }

        /// <summary>The last answer has something Build &amp; fix can build: an editor plugin (CMakeLists.txt with
        /// CryEditorPlugin) or a game component (Schematyc entity component).</summary>
        private bool HasBuildableAnswer()
        {
            var files = AnswerFiles();
            return DotnetBuild.ProjectFile(files.Select(f => f.Name)) != null || ChangedCSharp(files) != null
                || CodeLang.OfFiles(files.Select(f => f.Name)) == Lang.Web && (WebBuild.Page(files.Select(f => f.Name)) != null || ChangedWeb(files) != null)
                || EngineBuild.PluginName(files.FirstOrDefault(f => Path.GetFileName(f.Name).Equals("CMakeLists.txt", StringComparison.OrdinalIgnoreCase))?.Code) != null
                || EngineBuild.IsComponent(files.Select(f => f.Code));
        }

        /// <summary>
        /// Puts each named file of reply in place of the file with the same name in _lastAnswer (a new name is added at the
        /// end). Returns the names it put in.
        /// </summary>
        private List<string> MergeFilesByName(string reply)
        {
            var names = new List<string>();
            _lastAnswer = (_lastAnswer ?? "").Replace("\r\n", "\n");
            foreach (var f in CodeBlockSpans(ReviewTools.SplitFiles((reply ?? "").Replace("\r\n", "\n"))).Where(b => PlanFileName(b.Code) != null))
            {
                string name = PlanFileName(f.Code);
                if (RetypedGameCMake(name, f.Code, new[] { _lastAnswer, reply }))
                {
                    AiWrite("(not taken: a retyped " + name + ". The app adds the component's lines to the real one itself)\n", WarnColor, false);
                    continue;
                }
                var target = CodeBlockSpans(_lastAnswer).LastOrDefault(b => string.Equals(PlanFileName(b.Code), name, StringComparison.OrdinalIgnoreCase) && !OtherFolder(b.Code, f.Code));
                string code = f.Code.TrimEnd() + "\n";
                if (target != null)
                {
                    var lost = ReviewTools.LostDefinitions(target.Code, code);
                    if (lost.Count > 0)
                    {
                        AiWrite("(not taken: the new " + name + " dropped " + string.Join(", ", lost.Take(5)) + (lost.Count > 5 ? "..." : "") + ")\n", Color.FromArgb(170, 100, 0), false);
                        continue;
                    }
                    _lastAnswer = _lastAnswer.Substring(0, target.Start) + code + _lastAnswer.Substring(target.Start + target.Length);
                }
                else
                    _lastAnswer = _lastAnswer.TrimEnd() + "\n\n```" + CodeLang.Fence(name) + "\n" + code + "```\n";
                if (!names.Contains(name, StringComparer.OrdinalIgnoreCase)) names.Add(name);
            }
            if (WorkFolder.Active) _lastAnswer = CryRules.FillGuids(_lastAnswer);
            return names;
        }

        /// <summary>What Build &amp; fix builds and where its files go.</summary>
        private sealed class BuildJob
        {
            public EngineBuild.Setup Setup;
            public string Target;          // EditorSimpleX, or Game
            public string Where;           // shown to the user
            public bool IsPlugin;          // a new plugin folder needs a CMake configure first
            public Action<List<AnswerFile>, bool> Write;   // (files, first time: make backups)
            public string Ask;
            public Lang Language = Lang.Cpp;
            public string BuildArgs;       // C#: the dotnet build command line (null = CMake)
            public string Page;            // web: the .html file to open and test, inside Where
        }

        // ---------------------------------------------------------
        //  the work folder (WorkFolder.cs): the agent loads its code, retypes the files it changes, the app saves them there
        // ---------------------------------------------------------
        private string _lastTask = "";
        private bool _workAnswer;                      // the last answer was saved to the work folder
        private WorkFolder.SaveRecord _workRecord;     // that save (backups; fix rounds belong to it)
        private static readonly Color WarnColor = Color.FromArgb(170, 100, 0);

        private static List<(string name, string code)> FilesOf(string answer) => AnswerFilesOf(answer).Select(f => (f.Name, f.Code)).ToList();

        /// <summary>A folder named in the user's own words becomes the work folder. True when one was set.</summary>
        private bool TakeFolderFrom(string text)
        {
            bool set = false;
            foreach (var n in WorkFolder.FromTask(text))
            {
                string no = WorkFolder.Refused(n.Folder);
                if (no != null) { AiWrite("(" + n.Folder + " is not used as a folder to work in: " + no + ")\n", WarnColor, false); continue; }
                if (n.ReadOnly) { WorkFolder.SetReadOnly(n.Folder); AiWrite("(the agent may read " + n.Folder + ", nothing is saved there)\n", Color.Gray, false); continue; }
                if (set) { WorkFolder.SetReadOnly(n.Folder); continue; }
                WorkFolder.Set(n.Folder);
                WorkFolder.NamedNow = set = true;
                ShowWhatIsOn();
            }
            return set;
        }

        /// <summary>
        /// "Fix the elevator component: ..." (2.53): its files in the real game become the work folder of this one question, so the agent changes the code
        /// that is built, with its GUIDs, and the app saves it there after the preview. "Fix it" right after a component = that component.
        /// </summary>
        private void TakeComponentFrom(string task)
        {
            if (!GameComponents.WantsChange(task) || CodeLang.Of(task) != Lang.Cpp) return;
            string code = SaveTargets.ReadGameSource?.Trim();
            if (string.IsNullOrEmpty(code) || !Directory.Exists(code)) return;
            var all = GameComponents.All(code);
            var found = GameComponents.InRequest(task, all);
            if (found.Count == 0 && GameComponents.MeansTheLastOne(task)) found = GameComponents.OfFiles(FilesOf(_lastAnswer ?? "").Select(f => f.name), all);
            // (a work folder the user chose that has these files already: that one)
            if (found.Count == 0 || WorkFolder.Active && found.All(c => c.Files.All(f => WorkFolder.Contains(Path.Combine(c.Folder, f))))) return;
            found = found.Where(c => c.Folder.Equals(found[0].Folder, StringComparison.OrdinalIgnoreCase)).ToList();
            if (WorkFolder.Refused(found[0].Folder) != null) return;
            WorkFolder.SetComponent(string.Join(" + ", found.Select(c => c.Name)), found[0].Folder, found.SelectMany(c => c.Files).Distinct(StringComparer.OrdinalIgnoreCase),
                                    playAll: !GameComponents.HasSymptom(task, found));
            WorkFolder.NamedNow = true;
            ShowWhatIsOn();
        }

        private string LoadWorkFolder(string task)
        {
            if (!WorkFolder.Active) return "";
            if (!Directory.Exists(WorkFolder.Folder)) { AiWrite("(the work folder " + WorkFolder.Folder + " is gone, so it isn't used any more)\n", WarnColor, false); WorkFolder.Set(null); ShowWhatIsOn(); return ""; }
            string text = WorkFolder.Load(task, out int files, out int loaded);
            if (WorkFolder.Component != null)
            {
                var mine = WorkFolder.Listed().Where(WorkFolder.IsComponentFile).ToList();
                AiWrite("Component: " + WorkFolder.Component + ". Found " + string.Join(", ", mine) + " in " + WorkFolder.Folder + (loaded == 0 ? " (long: it reads the parts it needs)" : loaded < mine.Count ? " (" + loaded + " loaded, it reads the rest itself)" : " and loaded " + (mine.Count == 1 ? "it" : "them")) +
                        ". It is built already, so its GUIDs stay. The fix is saved there after you see it.\n" +
                        (WorkFolder.PlayAll ? "You don't say what is wrong, so all of it is played through: signals, math, order of events. What goes wrong gets fixed.\n" : ""), BuildColor, false);
                return text;
            }
            AiWrite("Work folder: " + WorkFolder.Folder + " (" + files + " file" + (files == 1 ? "" : "s") + ", " + (loaded == files ? "all" : loaded.ToString()) + " loaded" +
                    (loaded < files ? ", it reads the others when it needs them" : "") + "). Changed files are saved there after you see them.\n", BuildColor, false);
            return text;
        }

        /// <summary>A question that names no language: the kind of files in the folder tells it.</summary>
        private static string WorkLanguageHint(string task)
        {
            if (!WorkFolder.Active || !WorkFolder.NamedNow) return "";
            var exts = WorkFolder.Files().GroupBy(f => Path.GetExtension(f).ToLowerInvariant()).ToDictionary(g => g.Key, g => g.Count());
            int N(params string[] e) => e.Sum(x => exts.TryGetValue(x, out int n) ? n : 0);
            int cs = N(".cs", ".csproj"), lua = N(".lua"), cpp = N(".cpp", ".h", ".hpp", ".c", ".cc", ".inl");
            int web = N(".html", ".htm", ".js", ".mjs");
            return cs > cpp && cs >= lua ? "(C# program) " : lua > cpp ? "(Lua script) " : web > 0 && cs + cpp == 0 ? "(web page) " : "";
        }

        /// <summary>Files of the work folder that are open in the pad with changes that aren't saved.</summary>
        private List<string> UnsavedInWorkFolder(bool componentOnly = false) =>
            _docs.Where(d => !d.IsDisposed && d.Dirty && d.FilePath != null && WorkFolder.Contains(Path.GetFullPath(d.FilePath)) &&
                             (!componentOnly || WorkFolder.IsComponentFile(Path.GetRelativePath(WorkFolder.Folder, Path.GetFullPath(d.FilePath))))).Select(d => Path.GetFileName(d.FilePath)).ToList();

        /// <summary>Writes a file that is open in a tab through its editor (Ctrl+Z works there). False: it isn't open, the caller writes it.</summary>
        private bool WriteInTab(string path, string text, System.Text.Encoding enc)
        {
            var doc = FindDoc(path);
            if (doc == null || doc.IsDisposed || enc is not System.Text.UTF8Encoding) return false;
            var ed = doc.Editor;
            ed.BeginUndoAction();
            ed.TargetStart = 0;
            ed.TargetEnd = ed.TextLength;
            ed.ReplaceTarget(text);
            ed.EndUndoAction();
            if (!WriteTo(doc, path)) throw new IOException("changed in its tab, but not saved");
            return true;
        }

        /// <summary>What the answer changes in the work folder, or null (it said why).</summary>
        private List<WorkFolder.Change> PlanWork(IEnumerable<AnswerFile> files)
        {
            var problems = new List<string>();
            var plan = WorkFolder.Plan(files.Select(f => (f.Name, f.Code)), problems);
            var unsaved = UnsavedInWorkFolder();
            foreach (var c in plan.Where(c => unsaved.Contains(Path.GetFileName(c.Rel), StringComparer.OrdinalIgnoreCase)))
                problems.Add(c.Rel + ": you changed it in the pad and didn't save. Save or close it, then ask again");
            if (problems.Count == 0) return plan;
            AiWrite("Work folder: NOTHING was saved:\n  " + string.Join("\n  ", problems.Distinct()) + "\n\n", WarnColor, false);
            return null;
        }

        /// <summary>The last answer's files go into the work folder: check, preview, backup, save.</summary>
        private async Task SaveToWorkFolder(CancellationToken token)
        {
            _workAnswer = false;
            _lastAnswer = CryRules.FillGuids(_lastAnswer ?? "");   // new GUIDs are made once, so what you see is what is saved and built
            var plan = PlanWork(AnswerFiles());
            if (plan == null) return;
            if (plan.Count == 0) { AiWrite("Work folder: nothing to change (the files already look like that).\n\n", Color.Gray, false); return; }

            if (_aiSelfCheckBox.Checked) plan = await CheckWork(plan, token);
            if (plan == null || plan.Count == 0) return;
            token.ThrowIfCancellationRequested();

            string backups = "The old version of each file is kept in\n" + EngineBuild.BackupRoot + "\n(AI > Folders > Undo the agent's last save puts them back)";
            string build = _aiBuildBox.Checked ? "\n\nBuild & fix is ticked: it is built after this, and fixes for compiler errors are saved without asking again." : "";
            bool ok;
            if (_aiSkipPreviewBox.Checked)
                ok = MessageBox.Show(this, "Save " + plan.Count + " file(s) to\n" + WorkFolder.Folder + "\n\n  " + string.Join("\n  ", plan.Select(c => c.Describe())) + "\n\n" + backups + "." + build,
                                     "Work folder", MessageBoxButtons.YesNo, plan.Any(c => c.Lost.Count > 0) ? MessageBoxIcon.Warning : MessageBoxIcon.Question) == DialogResult.Yes;
            else
            {
                ok = true;
                for (int i = 0; i < plan.Count && ok; i++)
                    ok = ConfirmApply(plan[i].Before ?? "", plan[i].After, false,
                                      "File " + (i + 1) + " of " + plan.Count + ": " + plan[i].Describe() + "   in " + WorkFolder.Folder + (_aiBuildBox.Checked ? "   (then Build & fix)" : ""));
            }
            if (!ok) { AiWrite("Work folder: cancelled, nothing was saved.\n\n", Color.Gray, false); return; }

            _workRecord = WorkFolder.Begin(EngineBuild.BackupRoot);
            WriteWork(plan, "Saved to ");
            _workAnswer = _workRecord.Files.Count > 0;
        }

        private void WriteWork(List<WorkFolder.Change> plan, string word)
        {
            var errors = WorkFolder.Save(_workRecord, plan, (c, text) => WriteInTab(c.Full, text, c.Encoding));
            var bad = errors.Select(e => e.Split(':')[0]).ToHashSet(StringComparer.OrdinalIgnoreCase);
            var good = plan.Where(c => !bad.Contains(c.Rel)).ToList();
            if (good.Count > 0)
                AiWrite(word + WorkFolder.Folder + ":\n  " + string.Join("\n  ", good.Select(c => c.Describe())) + "\n(old versions: " + _workRecord.BackupFolder + ")\n\n", Color.Green, false);
            if (errors.Count > 0) AiWrite("NOT saved:\n  " + string.Join("\n  ", errors) + "\n\n", Color.Red, false);
        }

        /// <summary>Self-check for files that were there already: only mistakes the change ADDED count. One fix round. Lua gets the real syntax check.</summary>
        private async Task<List<WorkFolder.Change>> CheckWork(List<WorkFolder.Change> plan, CancellationToken token)
        {
            if (AnswerLang() == Lang.Lua) { await SelfCheckLua(token); return PlanWork(AnswerFiles()); }
            List<string> Added(List<WorkFolder.Change> p)
            {
                var cpp = p.Where(c => CodeLang.OfFiles(new[] { c.Rel }) == Lang.Cpp).ToList();
                if (cpp.Count == 0) return new List<string>();
                var folders = cpp.GroupBy(c => Path.GetFileName(c.Rel), StringComparer.OrdinalIgnoreCase).ToDictionary(g => g.Key, g => Path.GetDirectoryName(g.First().Full), StringComparer.OrdinalIgnoreCase);
                return EditAddedMistakes(cpp.Where(c => c.Before != null).Select(c => (Path.GetFileName(c.Rel), c.Before)).ToList(), cpp.Select(c => (Path.GetFileName(c.Rel), c.After)).ToList(), null, folders);
            }
            var added = Added(plan);
            if (added.Count == 0) return plan;
            AiWrite("Self-check: the change adds these mistakes:\n  " + string.Join("\n  ", added.Take(10)) + "\n", WarnColor, false);
            if (!AgentFixes || token.IsCancellationRequested) return plan;
            var prompt = new System.Text.StringBuilder("You changed files in the work folder. A checker says your change added these mistakes:\n");
            foreach (var a in added.Take(20)) prompt.Append(a).Append('\n');
            prompt.Append("\nFix only these, keep everything else exactly the same. Send every file you change whole, or NO CHANGE when the checker is wrong.\n");
            foreach (var b in CodeBlockSpans(_lastAnswer).Where(b => PlanFileName(b.Code) != null))
                prompt.Append("\n```").Append(CodeLang.Fence(PlanFileName(b.Code))).Append('\n').Append(b.Code.TrimEnd()).Append("\n```\n");
            string answer = await AgentFixAsync("AI (fixing, agent): ", prompt.ToString(), 8, token);
            if (answer != null && !ReviewTools.IsNoChange(answer) && MergeFilesByName(answer).Count > 0)
            {
                plan = PlanWork(AnswerFiles());
                var left = plan == null ? new List<string>() : Added(plan);
                AiWrite(left.Count == 0 ? "Self-check: fixed.\n\n" : "Self-check: still there (look at them in the preview):\n  " + string.Join("\n  ", left.Take(10)) + "\n\n", left.Count == 0 ? Color.Green : WarnColor, false);
            }
            return plan;
        }

        /// <summary>Builds what the work folder belongs to: its C# project, the editor plugin, or the game.</summary>
        private BuildJob MakeWorkJob(List<AnswerFile> files, out string why)
        {
            why = null;
            string folder = WorkFolder.Folder;
            if (folder == null || _workRecord == null) { why = "the work folder isn't in use any more."; return null; }
            void Write(List<AnswerFile> fs, bool first)
            {
                var plan = PlanWork(fs);
                if (plan == null) throw new IOException("the fix couldn't be saved");
                if (plan.Count > 0) WriteWork(plan, "Build & fix: saved to ");
            }
            bool In(string outer) => (folder + "\\").Replace('/', '\\').StartsWith(outer.TrimEnd('\\', '/').Replace('/', '\\') + "\\", StringComparison.OrdinalIgnoreCase);

            if (CodeLang.OfFiles(files.Select(f => f.Name)) == Lang.Web)
            {
                string page = WebBuild.PageIn(folder);
                if (page != null) return WebJob(folder, page, null, Write);
                if (WorkFolder.CSharpProject(_workRecord.Files.Keys) == null) { why = "the files are saved. There is no .html file in " + folder + ", so there is no page to test."; return null; }
            }
            if (CodeLang.OfFiles(files.Select(f => f.Name)) != Lang.Cpp && WorkFolder.CSharpProject(_workRecord.Files.Keys) is string project)
            {
                string dotnet = DotnetBuild.FindDotnet();
                if (dotnet == null) { why = "can't build the C# program: the .NET SDK (dotnet.exe) wasn't found. It comes with Visual Studio's .NET desktop workload."; return null; }
                // the user's own project file is his; one the agent changed may not run programs while building
                foreach (var f in files.Where(f => f.Name.EndsWith(".csproj", StringComparison.OrdinalIgnoreCase)))
                    if (DotnetBuild.Unsafe(f.Code) is string bad) { why = "not building this C# program: the agent changed " + Path.GetFileName(f.Name) + ", and " + bad + ". Look at it and build it yourself."; return null; }
                return new BuildJob
                {
                    Setup = new EngineBuild.Setup { EngineRoot = folder, BuildDir = Path.GetDirectoryName(project), CMakeExe = dotnet, Generator = "dotnet build" },
                    Target = Path.GetFileNameWithoutExtension(project), Where = folder, Language = Lang.CSharp, BuildArgs = DotnetBuild.BuildArgs(project), Write = Write,
                };
            }
            if (CodeLang.OfFiles(files.Select(f => f.Name)) is Lang.CSharp) { why = "found no single .csproj for these files in " + folder + ": build it yourself."; return null; }

            string engine = !string.IsNullOrWhiteSpace(SaveTargets.RealEngine) ? SaveTargets.RealEngine.Trim() : AgentTools.BuiltEngineRoot();
            if (engine != null && In(Path.Combine(engine, "Code", "Sandbox", "Plugins")) && folder.Length > Path.Combine(engine, "Code", "Sandbox", "Plugins").Length + 1)
            {
                var setup = EngineBuild.Find(engine, out string w);
                if (setup == null) { why = "can't build the plugin: " + w + "."; return null; }
                string name = Path.GetFullPath(folder).Substring(Path.GetFullPath(Path.Combine(engine, "Code", "Sandbox", "Plugins")).Length + 1).Split('\\', '/')[0];
                return new BuildJob { Setup = setup, Target = name, IsPlugin = true, Where = folder, Write = Write };
            }
            string game = SaveTargets.RealGameCode?.Trim().TrimEnd('\\', '/');
            if (!string.IsNullOrEmpty(game) && Directory.Exists(game))
            {
                string code = File.Exists(Path.Combine(game, "Code", "CMakeLists.txt")) ? Path.Combine(game, "Code") : game;
                if (In(code) && File.Exists(Path.Combine(code, "CMakeLists.txt")))
                {
                    var setup = EngineBuild.Find(Path.GetDirectoryName(code), code, out string w);
                    if (setup == null) { why = "can't build the game: " + w + "."; return null; }
                    return new BuildJob { Setup = setup, Target = EngineBuild.GameTarget, Where = folder, Write = Write };
                }
            }
            why = "the files are saved, but " + folder + " isn't in the engine or game project that CinderCode builds (AI > Folders > Project folders), so build it yourself.";
            return null;
        }

        private void PickWorkFolder()
        {
            if (_aiBusy) return;
            using var dlg = new FolderBrowserDialog { Description = "The folder the agent works in: it reads the code there and saves the files it changes (you see them first)", UseDescriptionForTitle = true, SelectedPath = WorkFolder.Folder ?? "" };
            if (dlg.ShowDialog(this) != DialogResult.OK) return;
            ShowAiTab();
            string no = WorkFolder.Refused(dlg.SelectedPath);
            if (no != null) { AiWrite("Work folder: " + dlg.SelectedPath + " can't be used: " + no + ".\n\n", WarnColor, false); return; }
            WorkFolder.Set(dlg.SelectedPath);
            ShowWhatIsOn();
            AiWrite("Work folder: " + WorkFolder.Folder + ". Ask for a change (Enter): the agent retypes the files it changes and saves them there after you see them.\n\n", BuildColor, false);
        }

        private void StopWorkFolder()
        {
            if (_aiBusy) return;
            ShowAiTab();
            AiWrite(WorkFolder.Active ? "The work folder (" + WorkFolder.Folder + ") isn't used any more.\n\n" : "No work folder is set.\n\n", Color.Gray, false);
            WorkFolder.Set(null);
            WorkFolder.SetReadOnly(null);
            _workAnswer = false;
            ShowWhatIsOn();
        }

        private void UndoWorkSave()
        {
            if (_aiBusy) return;
            ShowAiTab();
            var last = WorkFolder.Last;
            if (last == null) { AiWrite("There is no agent save to undo (since CinderCode started).\n\n", Color.Gray, false); return; }
            if (MessageBox.Show(this, "Put these files in\n" + last.Folder + "\nback as they were before the agent's last save?\n\n  " + string.Join("\n  ", last.Files.Select(f => f.Key + (f.Value ? " (new: moved to the backup folder)" : ""))) +
                                      "\n\nChanges you made to them after that save go too. The version there now is kept in\n" + last.BackupFolder, "Undo the agent's last save", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            var done = WorkFolder.Undo();
            foreach (var rel in last.Files.Where(f => !f.Value).Select(f => f.Key))
            {   // a file open in a tab shows the old text again
                string full = Path.Combine(last.Folder, rel.Replace('/', Path.DirectorySeparatorChar));
                try { if (FindDoc(full) != null && WorkFolder.ReadText(full, out var enc) is string text) WriteInTab(full, text, enc); } catch (Exception ex) { done.Add(rel + ": its tab wasn't refreshed (" + ex.Message + ")"); }
            }
            _workAnswer = false;
            AiWrite("Put back:\n  " + string.Join("\n  ", done) + "\n\n", Color.Green, false);
        }

        private List<string> _agentReads = new();   // what the agent read for the last answer (which C# program a change belongs to)

        /// <summary>The C# program made here that the last answer changes, or null (a new program).</summary>
        private (string folder, string project)? ChangedCSharp(List<AnswerFile> files)
        {
            if (CodeLang.OfFiles(files.Select(f => f.Name)) != Lang.CSharp) return null;
            try { return DotnetBuild.Existing(_agentReads, DotnetBuild.ProjectsFolder, files.Select(f => f.Name)); }
            catch { return null; }
        }

        /// <summary>A change to a C# program made here: its files are backed up and replaced in place, then it is built.</summary>
        private BuildJob MakeCSharpChangeJob(List<AnswerFile> files, string folder, string project, out string why)
        {
            why = null;
            string dotnet = DotnetBuild.FindDotnet();
            if (dotnet == null) { why = "can't build the C# program: the .NET SDK (dotnet.exe) wasn't found. It comes with Visual Studio's .NET desktop workload."; return null; }
            string csproj = files.FirstOrDefault(f => f.Name.EndsWith(".csproj", StringComparison.OrdinalIgnoreCase))?.Code ?? File.ReadAllText(Path.Combine(folder, project));
            string bad = DotnetBuild.Unsafe(csproj);
            if (bad != null) { why = "not building this C# program: " + bad + "."; return null; }
            string name = Path.GetFileNameWithoutExtension(project);
            string backup = Path.Combine(EngineBuild.BackupRoot, Path.GetFileName(folder) + "-" + DateTime.Now.ToString("yyyyMMdd-HHmmss"));
            var there = files.Select(f => DotnetBuild.PathIn(folder, f.Name)).Where(n => File.Exists(Path.Combine(folder, n))).ToList();
            var packages = DotnetBuild.Packages(csproj);
            return new BuildJob
            {
                Setup = new EngineBuild.Setup { EngineRoot = folder, BuildDir = folder, CMakeExe = dotnet, Generator = "dotnet build" },
                Target = name, Where = folder, Language = Lang.CSharp, BuildArgs = DotnetBuild.BuildArgs(Path.Combine(folder, project.Replace('/', Path.DirectorySeparatorChar))),
                Ask = "Build & fix will change your C# program " + name + " in\n" + folder + "\n\n" +
                      (there.Count > 0 ? "Replaced (the old ones are backed up first):\n  " + string.Join("\n  ", there) + "\n" : "") +
                      (files.Count > there.Count ? "New: " + (files.Count - there.Count) + " file(s)\n" : "") +
                      (packages.Count > 0 ? "NuGet packages it uses: " + string.Join(", ", packages) + "\n" : "") + "\n",
                Write = (fs, first) =>
                {
                    var named = fs.Select(f => (name: DotnetBuild.PathIn(folder, f.Name), code: f.Code)).ToList();
                    int saved = first ? DotnetBuild.Backup(folder, named.Select(f => f.name), backup) : 0;
                    int n = DotnetBuild.Write(folder, named);
                    AiWrite("Build & fix: wrote " + n + " file(s) to " + folder + (saved > 0 ? " (the old ones are in " + backup + ")" : "") + ".\n", BuildColor, false);
                },
            };
        }

        /// <summary>The web page made here that the last answer changes, or null (a new page).</summary>
        private (string folder, string page)? ChangedWeb(List<AnswerFile> files)
        {
            if (CodeLang.OfFiles(files.Select(f => f.Name)) != Lang.Web) return null;
            try { return WebBuild.Existing(_agentReads, DotnetBuild.ProjectsFolder, files.Select(f => f.Name).ToList()); }
            catch { return null; }
        }

        private static BuildJob WebJob(string folder, string page, string ask, Action<List<AnswerFile>, bool> write) => new()
        {
            Setup = new EngineBuild.Setup { EngineRoot = folder, BuildDir = folder, Generator = "page test" },
            Target = Path.GetFileName(folder.TrimEnd('\\', '/')), Where = folder, Language = Lang.Web, Page = page, Ask = ask, Write = write,
        };

        /// <summary>A web page: written to a new folder of its own (or back into the page it changes), then opened and tested.</summary>
        private BuildJob MakeWebJob(List<AnswerFile> files, out string why)
        {
            why = null;
            if (ChangedWeb(files) is { } old)
            {
                string backup = Path.Combine(EngineBuild.BackupRoot, Path.GetFileName(old.folder) + "-" + DateTime.Now.ToString("yyyyMMdd-HHmmss"));
                var there = files.Select(f => DotnetBuild.PathIn(old.folder, f.Name)).Where(n => File.Exists(Path.Combine(old.folder, n))).ToList();
                return WebJob(old.folder, old.page,
                    "Build & fix will change your web page in\n" + old.folder + "\n\nReplaced (the old ones are backed up first):\n  " + string.Join("\n  ", there) + "\n" +
                    (files.Count > there.Count ? "New: " + (files.Count - there.Count) + " file(s)\n" : "") + "\n",
                    (fs, first) =>
                    {
                        var named = fs.Select(f => (name: DotnetBuild.PathIn(old.folder, f.Name), code: f.Code)).ToList();
                        int saved = first ? DotnetBuild.Backup(old.folder, named.Select(f => f.name), backup) : 0;
                        AiWrite("Build & fix: wrote " + DotnetBuild.Write(old.folder, named) + " file(s) to " + old.folder + (saved > 0 ? " (the old ones are in " + backup + ")" : "") + ".\n", BuildColor, false);
                    });
            }
            string page = WebBuild.Page(files.Select(f => f.Name));
            if (page == null) { why = "can't test the page: the answer has no .html file. Ask for it."; return null; }
            string folder = DotnetBuild.NewFolder(DotnetBuild.ProjectsFolder, WebBuild.Title(files.First(f => f.Name == page).Code));
            return WebJob(folder, page, "Build & fix will write " + files.Count + " file(s) of the web page to a new folder:\n" + folder + "\n\n",
                (fs, first) => AiWrite("Build & fix: wrote " + DotnetBuild.Write(folder, fs.Select(f => (f.Name, f.Code))) + " file(s) to " + folder + ".\n", BuildColor, false));
        }

        private WebPageForm _webPageForm;

        private WebPageForm WebWindow()
        {
            if (_webPageForm == null || _webPageForm.IsDisposed) _webPageForm = new WebPageForm();
            _webPageForm.Show();
            if (_webPageForm.WindowState == FormWindowState.Minimized) _webPageForm.WindowState = FormWindowState.Normal;
            return _webPageForm;
        }

        /// <summary>AI > Build > Open a web page made here: any .html file, without a local server.</summary>
        private void OpenWebPage()
        {
            using var dlg = new OpenFileDialog { Title = "Open a web page", Filter = "Web pages (*.html;*.htm)|*.html;*.htm" };
            if (Directory.Exists(DotnetBuild.ProjectsFolder)) dlg.InitialDirectory = DotnetBuild.ProjectsFolder;
            if (dlg.ShowDialog(this) != DialogResult.OK) return;
            WebWindow().Open(Path.GetDirectoryName(dlg.FileName), Path.GetFileName(dlg.FileName));
        }

        /// <summary>The page test of Build &amp; fix. Null: stop (it said why).</summary>
        private async Task<(bool ok, List<EngineBuild.BuildError> errors)?> TestPage(BuildJob job, CancellationToken token)
        {
            _aiStatus.Text = "Build & fix: testing the page...";
            WebBuild.Report report;
            try { report = await WebWindow().Test(job.Where, job.Page, token); }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                AiWrite("Build & fix: the page is written, but the test window didn't work: " + ex.Message + "\n\n", WarnColor, false);
                return null;
            }
            AiLog.Prompt("page test: " + job.Page, report.Errors.Count == 0 ? "no errors" : string.Join("\n", report.Errors));
            if (report.Offline != null)
            {
                AiWrite("Build & fix: the page loads something from " + report.Offline + ", and that can't be reached now (no internet?). The files are written; test again later with AI > Build > Build & fix the last answer now.\n\n", WarnColor, false);
                return null;
            }
            return (report.Errors.Count == 0, report.Errors);
        }

        /// <summary>A C# program: written to a new folder of its own, built with dotnet build.</summary>
        private BuildJob MakeCSharpJob(List<AnswerFile> files, string project, out string why)
        {
            why = null;
            string dotnet = DotnetBuild.FindDotnet();
            if (dotnet == null) { why = "can't build the C# program: the .NET SDK (dotnet.exe) wasn't found. It comes with Visual Studio's .NET desktop workload."; return null; }
            string bad = files.Where(f => f.Name.EndsWith(".csproj", StringComparison.OrdinalIgnoreCase)).Select(f => DotnetBuild.Unsafe(f.Code)).FirstOrDefault(x => x != null);
            if (bad != null) { why = "not building this C# program: " + bad + "."; return null; }
            string name = Path.GetFileNameWithoutExtension(project);
            string folder = DotnetBuild.NewFolder(DotnetBuild.ProjectsFolder, name);
            var packages = files.Where(f => f.Name.EndsWith(".csproj", StringComparison.OrdinalIgnoreCase)).SelectMany(f => DotnetBuild.Packages(f.Code)).Distinct().ToList();
            return new BuildJob
            {
                Setup = new EngineBuild.Setup { EngineRoot = folder, BuildDir = folder, CMakeExe = dotnet, Generator = "dotnet build" },
                Target = name, Where = folder, Language = Lang.CSharp,
                BuildArgs = DotnetBuild.BuildArgs(Path.Combine(folder, project.Replace('/', Path.DirectorySeparatorChar))),
                Ask = "Build & fix will write " + files.Count + " file(s) of the C# program " + name + " to a new folder:\n" + folder + "\n\n" +
                      (packages.Count > 0 ? "It downloads these NuGet packages from nuget.org:\n  " + string.Join("\n  ", packages) + "\n\n" : ""),
                Write = (fs, first) =>
                {
                    int n = DotnetBuild.Write(folder, fs.Select(f => (f.Name, f.Code)));
                    AiWrite("Build & fix: wrote " + n + " file(s) to " + folder + ".\n", BuildColor, false);
                },
            };
        }

        /// <summary>
        /// Build &amp; fix: writes the answer's editor plugin (into the engine) or game component (into the game project),
        /// builds it with the real CMake + MSBuild, gives the REAL compiler errors to the AI, writes its fixes and builds
        /// again, until it builds or the rounds run out. asked: started from the menu (say why when there is nothing to build).
        /// </summary>
        private async Task BuildAndFix(CancellationToken token, bool asked)
        {
            _lastAnswer = CryRules.FillGuids(_lastAnswer ?? "");   // GUIDs are made once: every fix round and Save files keep them
            var files = AnswerFiles();
            if (files.Count == 0) { if (asked) AiWrite("Build & fix: the last answer has no code files.\n\n", Color.FromArgb(170, 100, 0), false); return; }
            var job = MakeBuildJob(files, out string why);
            if (job == null)
            {
                if (why != null) AiWrite("Build & fix: " + why + "\n\n", Color.FromArgb(170, 100, 0), false);
                return;
            }
            bool cs = job.Language == Lang.CSharp, web = job.Language == Lang.Web;
            string config = web ? "page test" : cs ? "Debug" : EngineBuild.Config;
            if (job.Setup.Configs.Length > 0 && !job.Setup.Configs.Contains(config, StringComparer.OrdinalIgnoreCase))
            {
                AiWrite("Build & fix: the build has no \"" + config + "\" configuration (it has " + string.Join(", ", job.Setup.Configs) + "): AI > Build > Configuration.\n\n", Color.FromArgb(170, 100, 0), false);
                return;
            }
            int rounds = EngineBuild.MaxRounds;
            string ask = web ? job.Ask + "Then it opens the page in a window of its own, presses keys and clicks for about 10 seconds, and lets the AI fix the browser's errors, up to " + rounds + " rounds.\n\nGo ahead?"
                       : job.Ask + "Then it builds " + job.Target + " (" + config + ") with " + (cs ? "dotnet build\n" : "the real CMake + MSBuild\n(" + job.Setup.BuildDir + ")\n") +
                         "and lets the AI fix the real compiler errors, up to " + rounds + " rounds.\n\nGo ahead?";
            if (job.Ask != null && MessageBox.Show(this, ask, "Build & fix", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                AiWrite("Build & fix: skipped (nothing was written).\n\n", Color.Gray, false);
                return;
            }
            job.Write(files, true);
            AiLog.Prompt("build setup", job.Setup + ", target " + job.Target + ", config " + config + ", " + job.Where);

            int lastCount = int.MaxValue, worse = 0;
            List<EngineBuild.BuildError> lastErrors = null;   // of the build before: what is still there = a fix that didn't work
            for (int round = 0; round <= rounds && !token.IsCancellationRequested; round++)
            {
                // a new plugin folder: CMake has to see it first (BuildSandbox.cmake GLOBs EditorSimple* folders when configuring).
                // A game component needs nothing here: its CMakeLists.txt changed, so the build re-runs CMake by itself (ZERO_CHECK).
                if (job.IsPlugin && EngineBuild.NeedsConfigure(job.Setup, job.Target))
                {
                    AiWrite("Build & fix: CMake configure (the engine solution is made again so it has " + job.Target + ")...\n", BuildColor, false);
                    var conf = await RunBuildStep(job.Setup, EngineBuild.ConfigureArgs(job.Setup), "configure", token);
                    if (!conf.Ok || EngineBuild.NeedsConfigure(job.Setup, job.Target))
                    {
                        var cerr = EngineBuild.ParseErrors(conf.Output);
                        AiWrite("Build & fix: CMake configure failed" + (cerr.Count > 0 ? ":\n  " + string.Join("\n  ", cerr.Take(10)) : ". Last lines:\n  " + LastLines(conf.Output, 15)) + "\n\n",
                                Color.FromArgb(170, 100, 0), false);
                        if (cerr.Count == 0 || round == rounds) return;
                        var cstuck = EngineBuild.Stuck(lastErrors, cerr);
                        lastErrors = cerr;
                        if (!await BuildFixRound(round + 1, rounds, job, config, cerr, cstuck, token)) return;
                        continue;
                    }
                }

                AiWrite("Build & fix: " + (web ? "testing the page " + job.Target : "building " + job.Target + " (" + config + ")") + (round > 0 ? ", try " + (round + 1) : "") + "...\n", BuildColor, false);
                List<EngineBuild.BuildError> errors;
                if (web)
                {
                    if (await TestPage(job, token) is not { } page) return;
                    if (page.ok)
                    {
                        AiWrite("Build & fix: " + job.Target + " RUNS without errors" + (round > 0 ? " after " + round + " fix round" + (round == 1 ? "" : "s") : "") + ". Its window is open: Reload starts it fresh. Later: AI > Build > Open a web page made here. The files are in " + job.Where + ".\n" +
                                "(The test pressed some keys and clicked; whether it plays well only you can see.)\n\n", Color.Green, true);
                        return;
                    }
                    errors = page.errors;
                }
                else
                {
                var build = await RunBuildStep(job.Setup, job.BuildArgs ?? EngineBuild.BuildArgs(job.Setup, job.Target, config), "build", token);
                if (build.Ok)
                {
                    AiWrite("Build & fix: " + job.Target + " BUILT (" + build.Time.TotalSeconds.ToString("0") + " s" +
                            (round > 0 ? ", after " + round + " fix round" + (round == 1 ? "" : "s") : "") + "). " +
                            (cs ? "It is in " + (DotnetBuild.BuiltProgram(build.Output) ?? job.Where) + "." :
                             job.IsPlugin ? "Start Sandbox: Tools > its pane." : "Start Sandbox and add the component to an entity.") + "\n\n", Color.Green, true);
                    return;
                }
                errors = cs ? DotnetBuild.ParseErrors(build.Output) : EngineBuild.ParseErrors(build.Output);
                if (cs && DotnetBuild.ExeLocked(errors))
                {
                    AiWrite("Build & fix: the code compiled, but " + job.Target + ".exe couldn't be replaced: it is still running. Close it, then AI > Build > Build & fix the last answer now.\n\n", Color.FromArgb(170, 100, 0), false);
                    return;
                }
                if (EngineBuild.DllLocked(errors))
                {
                    AiWrite("Build & fix: the code compiled, but " + job.Target + ".dll couldn't be written: Sandbox (or the launcher) is probably running and has it loaded. " +
                            "Close it, then AI > Build > Build & fix the last answer now.\n\n", Color.FromArgb(170, 100, 0), false);
                    return;
                }
                if (errors.Count == 0)
                {
                    AiWrite("Build & fix: the build failed but no error lines were found. Last lines:\n  " + LastLines(build.Output, 20) + "\n\n", Color.FromArgb(170, 100, 0), false);
                    return;
                }
                }
                AiWrite("Build & fix: " + errors.Count + (web ? " browser error" : " compiler error") + (errors.Count == 1 ? "" : "s") + ":\n  " + string.Join("\n  ", errors.Take(15)) +
                        (errors.Count > 15 ? "\n  ..." : "") + "\n", Color.FromArgb(200, 90, 60), false);
                if (round == rounds)
                {
                    AiWrite("Build & fix: still failing after " + rounds + " fix rounds. The written files are the last try (" + job.Where + ").\n\n", Color.FromArgb(170, 100, 0), false);
                    return;
                }
                if (errors.Count >= lastCount && ++worse >= 2)
                {
                    AiWrite("Build & fix: the errors aren't going down, so it stops here. The written files are the last try (" + job.Where + ").\n\n", Color.FromArgb(170, 100, 0), false);
                    return;
                }
                if (errors.Count < lastCount) worse = 0;
                lastCount = errors.Count;
                var stuck = EngineBuild.Stuck(lastErrors, errors);
                lastErrors = errors;
                if (!await BuildFixRound(round + 1, rounds, job, config, errors, stuck, token)) return;
            }
        }

        /// <summary>
        /// Editor plugin: Code\Sandbox\Plugins\&lt;name&gt; in the engine (whole folder, old one moved to a backup).
        /// Game component: the game project's Code\Components (files replaced are backed up) + its lines in Code\CMakeLists.txt.
        /// Null with why when there is nothing to build or no build setup.
        /// </summary>
        private BuildJob MakeBuildJob(List<AnswerFile> files, out string why)
        {
            why = null;
            if (_workAnswer) return MakeWorkJob(files, out why);
            string csproj = DotnetBuild.ProjectFile(files.Select(f => f.Name));
            if (ChangedCSharp(files) is { } old) return MakeCSharpChangeJob(files, old.folder, old.project, out why);
            if (csproj != null) return MakeCSharpJob(files, csproj, out why);
            if (CodeLang.OfFiles(files.Select(f => f.Name)) == Lang.Web) return MakeWebJob(files, out why);
            if (CodeLang.OfFiles(files.Select(f => f.Name)) == Lang.CSharp) { why = "can't build the C# program: the answer has no .csproj file. Ask for it."; return null; }
            var cmake = files.FirstOrDefault(f => Path.GetFileName(f.Name).Equals("CMakeLists.txt", StringComparison.OrdinalIgnoreCase));
            string plugin = EngineBuild.PluginName(cmake?.Code);
            if (plugin != null)
            {
                string engine = !string.IsNullOrWhiteSpace(SaveTargets.RealEngine) ? SaveTargets.RealEngine.Trim() : AgentTools.BuiltEngineRoot();
                var setup = EngineBuild.Find(engine, out string w);
                if (setup == null) { why = "can't build the plugin: " + w + "."; return null; }
                string folder = EngineBuild.PluginFolder(setup, plugin);
                bool hasFiles = Directory.Exists(folder) && Directory.EnumerateFileSystemEntries(folder).Any();
                return new BuildJob
                {
                    Setup = setup, Target = plugin, IsPlugin = true, Where = folder,
                    Ask = "Build & fix will write " + files.Count + " file(s) of " + plugin + " to\n" + folder + "\n\n" +
                          (hasFiles ? "That folder already has files: they are MOVED to a backup in\n" + EngineBuild.BackupRoot + "\nfirst (AI > Build > Open the build backups folder).\n\n" : ""),
                    Write = (fs, first) =>
                    {
                        string b = EngineBuild.WriteFiles(folder, fs.Select(f => (f.Name, f.Code)), backup: first);
                        AiWrite("Build & fix: wrote " + fs.Count + " file(s) to " + folder + (b != null ? " (the old files are in " + b + ")" : "") + ".\n", BuildColor, false);
                    },
                };
            }

            if (!EngineBuild.IsComponent(files.Select(f => f.Code)))
            {
                why = "nothing to build: the answer has no editor plugin (CMakeLists.txt with CryEditorPlugin), no game component, no C# program (.csproj) and no web page (.html).";
                return null;
            }
            // game component: the real game project (AI > Folders > Project folders: Real game = the project folder)
            string project = SaveTargets.RealGameCode?.Trim();
            if (string.IsNullOrEmpty(project) || !Directory.Exists(project)) { why = "can't build the component: the real game project folder isn't set (AI > Folders > Project folders)."; return null; }
            string code = Path.Combine(project, "Code");
            if (!File.Exists(Path.Combine(code, "CMakeLists.txt")) && File.Exists(Path.Combine(project, "CMakeLists.txt")))
            {   // the setting points at the Code folder itself
                code = project;
                project = Path.GetDirectoryName(project.TrimEnd('\\', '/'));
            }
            string gameCMake = Path.Combine(code, "CMakeLists.txt");
            if (!File.Exists(gameCMake)) { why = "can't build the component: no CMakeLists.txt in " + code + "."; return null; }
            var gsetup = EngineBuild.Find(project, code, out string gw);
            if (gsetup == null) { why = "can't build the component: " + gw + "."; return null; }

            string comps = Path.Combine(code, "Components");
            var codeFiles = files.Where(f => !Path.GetFileName(f.Name).Equals("CMakeLists.txt", StringComparison.OrdinalIgnoreCase)).ToList();
            var rel = codeFiles.Select(f => "Components/" + EngineBuild.FileName(f.Name)).ToList();
            string newCMake = EngineBuild.AddToGameCMake(File.ReadAllText(gameCMake), rel, out var toAdd);
            if (newCMake == null) { why = "can't build the component: no add_sources block with SOURCE_GROUP \"Components\" in " + gameCMake + "."; return null; }
            var replaced = codeFiles.Where(f => File.Exists(Path.Combine(comps, EngineBuild.FileName(f.Name)))).Select(f => EngineBuild.FileName(f.Name)).ToList();

            return new BuildJob
            {
                Setup = gsetup, Target = EngineBuild.GameTarget, IsPlugin = false, Where = comps,
                Ask = "Build & fix will write " + codeFiles.Count + " file(s) to\n" + comps + "\n" +
                      (replaced.Count > 0 ? "(" + string.Join(", ", replaced) + " already there: backed up to " + EngineBuild.BackupRoot + " first)\n" : "") + "\n" +
                      (toAdd.Count > 0 ? "and add these lines to the Components block of\n" + gameCMake + " (backed up first):\n  " + string.Join("\n  ", toAdd) + "\n\n" : ""),
                Write = (fs, first) =>
                {
                    var cf = fs.Where(f => !Path.GetFileName(f.Name).Equals("CMakeLists.txt", StringComparison.OrdinalIgnoreCase)).ToList();
                    string b = EngineBuild.WriteFilesInto(comps, cf.Select(f => (f.Name, f.Code)), first ? "Components" : null);
                    // the game's CMakeLists.txt: add the new files (again each time, in case a fix added a file)
                    string text = File.ReadAllText(gameCMake);
                    string upd = EngineBuild.AddToGameCMake(text, cf.Select(f => "Components/" + EngineBuild.FileName(f.Name)), out var added);
                    if (upd != null && added.Count > 0)
                    {
                        string cb = Path.Combine(EngineBuild.BackupRoot, "GameCMakeLists-" + DateTime.Now.ToString("yyyyMMdd-HHmmss") + ".txt");
                        Directory.CreateDirectory(EngineBuild.BackupRoot);
                        File.Copy(gameCMake, cb, true);
                        File.WriteAllText(gameCMake, upd, new System.Text.UTF8Encoding(false));
                        AiWrite("Build & fix: added " + string.Join(", ", added) + " to " + gameCMake + " (old copy: " + cb + ").\n", BuildColor, false);
                    }
                    AiWrite("Build & fix: wrote " + cf.Count + " file(s) to " + comps + (b != null ? " (replaced files backed up in " + b + ")" : "") + ".\n", BuildColor, false);
                },
            };
        }

        private static readonly Color BuildColor = Color.FromArgb(110, 160, 220);

        private static string LastLines(string text, int n) =>
            string.Join("\n  ", (text ?? "").Replace("\r\n", "\n").Split('\n').Where(l => l.Trim().Length > 0).TakeLast(n));

        /// <summary>Runs cmake (configure or build); the newest output line shows in the status bar; all of it goes to the log.</summary>
        private async Task<EngineBuild.RunResult> RunBuildStep(EngineBuild.Setup setup, string args, string what, CancellationToken token)
        {
            _aiStatus.Text = "Build & fix: " + what + "...";
            var r = await Task.Run(() => EngineBuild.RunAsync(setup.CMakeExe, args, setup.BuildDir,
                l => OnUi(new Action(() => { if (l.Trim().Length > 0) _aiStatus.Text = what + ": " + (l.Length > 160 ? l.Substring(0, 160) + "..." : l); })), token), token);
            AiLog.Prompt("build " + what + " (exit " + r.ExitCode + ", " + r.Time.TotalSeconds.ToString("0") + " s): " + Path.GetFileName(setup.CMakeExe) + " " + args, r.Output);
            return r;
        }

        /// <summary>One fix round: the real errors + the files go to the AI; its fixed files replace the old ones in the answer and on disk.</summary>
        private async Task<bool> BuildFixRound(int round, int rounds, BuildJob job, string config, List<EngineBuild.BuildError> errors,
                                               List<EngineBuild.BuildError> stuck, CancellationToken token)
        {
            var files = AnswerFiles();
            var api = ApiIndex.Current;
            var real = new System.Text.StringBuilder();
            if (api != null && job.Language == Lang.Cpp)
                foreach (var n in EngineBuild.ClassesInErrors(errors).Take(4))
                {
                    var c = api.FindClass(n);
                    if (c != null) real.Append(api.Describe(c, 1500)).Append('\n');
                }
            bool search = AgentFixes && GitHubCode.Enabled && stuck.Count > 0;   // the user's rule: errors it can't seem to fix -> GitHub
            string prompt = EngineBuild.FixPrompt(round, rounds, job.Target, config, errors, files.Select(f => (f.Name, f.Code)).ToList(), real.ToString(), job.Language,
                                                  search ? stuck : null);
            if (search)
                AiWrite("Build & fix: the last fix didn't solve " + stuck.Count + " error" + (stuck.Count == 1 ? "" : "s") + ", so the agent looks on GitHub first.\n", BuildColor, false);
            _aiStatus.Text = "The AI is fixing the errors (round " + round + ")...";
            string answer;
            if (AgentFixes)
                answer = await AgentFixAsync("AI (build fix " + round + " of " + rounds + ", agent): ", prompt, search ? 14 : 10, token, search);
            else
            {
                BeginAiRound("AI (build fix " + round + " of " + rounds + "): ", "build fix " + round);
                AiLog.Prompt(_thinkRound, prompt);
                var reply = new System.Text.StringBuilder();
                await Task.Run(async () =>
                {
                    await foreach (var piece in _ai.AskAsync(prompt, null, null, token))
                    {
                        reply.Append(piece);
                        OnUi(new Action(() => AiAnswerPiece(piece)));
                    }
                });
                await Task.Yield();
                AiWrite("\n\n", Color.Black, false);
                answer = _ai.LastAnswerHitLimit ? null : reply.ToString();
            }
            if (answer == null)
            {
                AiWrite("Build & fix: the fix gave no answer (stopped, out of steps or length limit), so it stops here.\n\n", Color.FromArgb(170, 100, 0), false);
                return false;
            }
            var changed = MergeFilesByName(answer);
            if (changed.Count == 0)
            {
                AiWrite("Build & fix: no fixed files came back, so it stops here.\n\n", Color.FromArgb(170, 100, 0), false);
                return false;
            }
            job.Write(AnswerFiles(), false);
            AiWrite("Build & fix: the fixed files: " + string.Join(", ", changed) + ".\n", BuildColor, false);
            return true;
        }

        /// <summary>AI > Build > Build &amp; fix the last answer now.</summary>
        private async Task BuildLastNow()
        {
            if (_aiBusy) return;
            if (string.IsNullOrWhiteSpace(_lastAnswer)) { ShowAiTab(); AiWrite("Build & fix: there is no answer to build yet.\n\n", Color.Gray, false); return; }
            if (!await EnsureModelLoaded()) return;
            ShowAiTab();
            SetAiBusy(true);
            _aiCts = new CancellationTokenSource();
            try { await BuildAndFix(_aiCts.Token, asked: true); }
            catch (OperationCanceledException) { AiWrite("  [build stopped]\n", Color.Gray, false); }
            catch (Exception ex) { AiWrite("Build & fix stopped: " + ex.Message + "\n\n", Color.FromArgb(170, 100, 0), false); }
            finally
            {
                SetAiBusy(false);
                _aiInsertBtn.Enabled = FirstCodeBlock(_lastAnswer) != null;
                _aiSaveAllBtn.Enabled = _aiInsertBtn.Enabled;
                UpdateAiStatus();
            }
        }

        /// <summary>A code block's file name for dual mode: // Name.h / .cpp, or # CMakeLists.txt (BlockFileName skips CMake).</summary>
        private static string PlanFileName(string code)
        {
            string n = BlockFileName(code);
            if (n != null) return n;
            var m = System.Text.RegularExpressions.Regex.Match((code ?? "").TrimStart().Split('\n')[0], @"^\s*(?://|#)\s*(CMakeLists\.txt)\b", System.Text.RegularExpressions.RegexOptions.IgnoreCase);
            return m.Success ? "CMakeLists.txt" : null;
        }

        /// <summary>
        /// Review twice (after an agent answer with code): the agent reviews its own files against the task, the guide, the
        /// knowledge and the checker results, and fixes them itself; round 2 checks the fixed files again. NO CHANGE stops early, but not
        /// for C++ (2.51): there round 2 asks something else (signals, math, order of calls), so it runs whatever round 1 said.
        /// </summary>
        private string _lastCard;   // how the agent read the last task (its task card)
        private GameComponents.Example _lastExample;   // the user's component that was closest to it, with its code

        private async Task ReviewTwice(string task, CancellationToken token)
        {
            _lastAnswer = ReviewTools.SplitFiles((_lastAnswer ?? "").Replace("\r\n", "\n"));
            // 3. Qwen4 reviews twice and fixes the code itself
            // files that were there already (work folder): only the change is reviewed, once when it is small
            bool work = WorkFolder.IsFor(FilesOf(_lastAnswer), WorkFolder.NamedNow);
            if (work) _lastAnswer = CryRules.FillGuids(_lastAnswer);   // the GUIDs that are there come back first, so they are no "change" to review
            int rounds = 2;
            for (int round = 1; round <= rounds && !token.IsCancellationRequested; round++)
            {
                string change = null;
                if (work)
                {
                    var diff = new System.Text.StringBuilder();
                    int lines = 0;
                    foreach (var c in WorkFolder.Plan(FilesOf(_lastAnswer), new List<string>()))
                    {
                        if (c.Before == null)
                        {
                            diff.Append("--- ").Append(c.Rel).Append(" (new file: all of it, see below)\n");
                            lines += c.LinesAfter;
                            continue;
                        }
                        diff.Append("--- ").Append(c.Rel).Append('\n').Append(WorkFolder.Diff(c.Before, c.After, out int n));
                        lines += n;
                    }
                    if (lines == 0 && !WorkFolder.PlayAll) return;   // nothing changes: nothing to review
                    if (round == 1 && lines <= 20)
                    {   // one review is enough; for a component that is being fixed the one that plays it through (the build checks the rest)
                        if (WorkFolder.Component != null && ReviewTools.PlaysThrough(2, AnswerLang())) round = 2;
                        else rounds = 1;
                    }
                    change = diff.ToString();
                }
                var spans = CodeBlockSpans(_lastAnswer).Where(b => PlanFileName(b.Code) != null).ToList();
                var files = spans.Select(b => b.Code).ToList();

                // checker results (the real engine / Qt headers)
                var cpp = spans.Where(b => IsCppBlock(b.Lang, b.Code)).ToList();
                var (errors, notes) = AnswerMistakes(cpp.Select(b => b.Code).ToList());
                var checker = new System.Text.StringBuilder();
                for (int i = 0; i < cpp.Count; i++)
                    foreach (var m in errors[i]) checker.Append(PlanFileName(cpp[i].Code)).Append(", ").Append(m).Append('\n');
                foreach (var n in notes.Take(10)) checker.Append("note: ").Append(n).Append('\n');

                // the guide parts this code needs (editor plugins, materials...) and the knowledge for its classes
                string all = task + "\n" + string.Join("\n", files);
                var parts = new List<string>();
                if (System.Text.RegularExpressions.Regex.IsMatch(all, @"CDockableWidget|CryEditorPlugin|REGISTER_VIEWPANE_FACTORY|Sandbox|editor plugin", System.Text.RegularExpressions.RegexOptions.IgnoreCase))
                    parts.Add("Editor plugins");
                if (System.Text.RegularExpressions.Regex.IsMatch(all, @"\.mtl\b|material", System.Text.RegularExpressions.RegexOptions.IgnoreCase))
                    parts.Add("Materials");
                foreach (var cat in AgentTools.GuideParts())
                    if (!parts.Contains(cat) && cat.Length > 3 && task.IndexOf(cat, StringComparison.OrdinalIgnoreCase) >= 0) parts.Add(cat);
                var guide = new System.Text.StringBuilder();
                foreach (var part in parts.Take(3))
                {
                    string g = AgentTools.GuideFull(part, 20000);
                    if (g != null) guide.Append(g).Append('\n');
                }
                Lang lang = AnswerLang();
                if (lang != Lang.Cpp)
                {
                    guide.Clear().Append(CodeLang.Rules(lang));   // no CRYENGINE rules for C# / Lua
                    if (lang == Lang.Lua) checker.Append(LuaErrors());
                    if (lang == Lang.Web) foreach (var m in MissingWebFiles()) checker.Append("missing file: ").Append(m).Append('\n');
                }
                else if (_aiCryModeBox.Checked && CryRules.Defaults.TryGetValue(CryRules.GoldenCategory, out var golden)) guide.Append(golden.Trim()).Append('\n');
                string know = "";
                try { know = KnowledgeBase.Lookup((lang == Lang.Cpp ? "" : CodeLang.Name(lang) + " ") + ReviewTools.KnowledgeWords(files), null, deep: false) ?? ""; } catch { }

                string prompt = ReviewTools.ReviewPrompt(round, task, files, checker.ToString(), guide.ToString(), know, lang, _lastCard, change, rounds,
                                                         _lastExample, lang == Lang.Cpp && _aiCryModeBox.Checked && CalledNames.Ready);
                _aiStatus.Text = "Reviewing the " + (work ? "change" : "code") + " (round " + round + " of " + rounds + (ReviewTools.PlaysThrough(round, lang) ? ": signals, math, order" : "") + ")...";
                if (prompt.Contains("FIRST: COMPARE WITH ")) AiWrite("(review " + round + " puts it next to your " + _lastExample.Name + ")\n", Color.Gray, false);
                bool goOn = round < rounds && ReviewTools.PlaysThrough(round + 1, lang);   // the next round looks at other things
                string answer = await AgentFixAsync("Review " + round + " of " + rounds + " (agent): ", prompt, ReviewTools.ReviewSteps, token, lookups: ReviewTools.Lookups(round, lang));
                if (answer == null)
                {
                    AiWrite("Review " + round + " gave no answer: the code stays as it was before this round.\n\n", Color.FromArgb(170, 100, 0), false);
                    break;
                }
                string r = ReviewTools.SplitFiles(answer.Replace("\r\n", "\n"));
                if (ReviewTools.IsNoChange(r))
                {
                    AiWrite("Review " + round + ": nothing to change." + (goOn ? " Next: signals, math and order." : "") + "\n\n", ReviewColor, false);
                    if (goOn) continue;
                    break;
                }

                if (work && !WorkFolder.PlayAll)
                {
                    // a review of a change stays with that change (not when the whole component has to be right)
                    var now = WorkFolder.Plan(FilesOf(_lastAnswer), new List<string>());
                    string tooMuch = null;
                    foreach (var c in WorkFolder.Plan(FilesOf(r), new List<string>()))
                    {
                        var mine = now.FirstOrDefault(x => x.Rel.Equals(c.Rel, StringComparison.OrdinalIgnoreCase));
                        if (WorkFolder.Overreach(c.Rel, c.Before, mine?.After ?? c.Before, c.After) is string why) tooMuch = c.Rel + ": " + why;
                    }
                    if (tooMuch != null)
                    {
                        AiWrite("Review " + round + ": NOT used, it went further than you asked (" + tooMuch + "). Your change stays as it was before the review. Ask for the rest if you want it.\n\n", ReviewColor, false);
                        break;
                    }
                }

                // put each fixed file in place of the file with the same name (a new name is added at the end)
                var replaced = MergeFilesByName(r);
                if (replaced.Count == 0)
                {
                    AiWrite("Review " + round + ": no corrected files came back, so the code stays as it was.\n\n", Color.FromArgb(170, 100, 0), false);
                    if (goOn) continue;
                    break;
                }
                AiWrite("Review " + round + ": fixed " + string.Join(", ", replaced.Distinct(StringComparer.OrdinalIgnoreCase)) +
                        ". Apply / Insert / Save use the fixed code.\n\n", Color.Green, false);
            }
        }

        /// <summary>The Lua files of the last answer that Lua 5.1 would refuse: "Door.lua, line 12: ..." lines ("" when all are fine).</summary>
        private string LuaErrors()
        {
            var sb = new System.Text.StringBuilder();
            foreach (var b in CodeBlockSpans((_lastAnswer ?? "").Replace("\r\n", "\n")))
            {
                string name = PlanFileName(b.Code);
                if (name == null ? b.Lang != "lua" : !name.EndsWith(".lua", StringComparison.OrdinalIgnoreCase)) continue;
                if (name == null) continue;   // a few lines shown as an example, not a file
                var e = LuaSyntax.Check(b.Code);
                if (e != null) sb.Append(name).Append(", line ").Append(e.Line).Append(": ").Append(e.Message).Append('\n');
            }
            return sb.ToString();
        }

        /// <summary>Local files the answer's page asks for that aren't in the answer (nor in the page or work folder it changes).</summary>
        private List<string> MissingWebFiles()
        {
            var files = AnswerFiles();
            string folder = ChangedWeb(files)?.folder ?? (WorkFolder.Active ? WorkFolder.Folder : null);
            return WebBuild.Missing(files.Select(f => (f.Name, f.Code)).ToList(), folder == null ? null : p => File.Exists(Path.Combine(folder, p)));
        }

        /// <summary>Self-check for Lua: a real 5.1 syntax check; what it finds goes back to the AI (it stops at the first error in a file, so up to 3 rounds).</summary>
        private async Task SelfCheckLua(CancellationToken token)
        {
            if (!HasCodeFiles()) return;
            for (int round = 1; ; round++)
            {
                string errors = LuaErrors();
                if (errors.Length == 0)
                {
                    AiWrite("Self-check: valid Lua 5.1" + (round > 1 ? " after the fix" : "") + " (the text only: whether every engine function exists shows when it runs).\n\n", round > 1 ? Color.Green : Color.Gray, false);
                    return;
                }
                AiWrite("Self-check, Lua 5.1 won't load this:\n  " + errors.TrimEnd().Replace("\n", "\n  ") + "\n", Color.FromArgb(170, 100, 0), false);
                if (round > 3 || !AgentFixes || token.IsCancellationRequested) { AiWrite("\n", Color.Gray, false); return; }
                var prompt = new System.Text.StringBuilder("Lua 5.1 refuses these files. The errors are certain (a real syntax check), the line numbers count from each file's first line:\n");
                prompt.Append(errors).Append("\nFix ONLY these mistakes and anything of the same kind further down. Keep everything else exactly the same.\n");
                foreach (var b in CodeBlockSpans(_lastAnswer).Where(b => PlanFileName(b.Code)?.EndsWith(".lua", StringComparison.OrdinalIgnoreCase) == true))
                    prompt.Append("\n```lua\n").Append(b.Code.TrimEnd()).Append("\n```\n");
                _aiStatus.Text = "The AI is fixing the Lua mistakes (round " + round + ")...";
                string answer = await AgentFixAsync("AI (Lua fix " + round + " of 3, agent): ", prompt.ToString(), 8, token);
                if (answer == null || MergeFilesByName(answer).Count == 0)
                {
                    AiWrite("Self-check: no fixed file came back, so the mistakes above are still in it.\n\n", Color.FromArgb(170, 100, 0), false);
                    return;
                }
            }
        }

        private async Task SelfCheckAnswer(CancellationToken token)
        {
            _lastAnswer = (_lastAnswer ?? "").Replace("\r\n", "\n");
            var twice = DropEarlierCopies();
            if (twice.Count > 0)
                AiWrite(string.Join(", ", twice) + (twice.Count == 1 ? " was" : " were") + " in the answer twice: the later copy is used.\n", Color.Gray, false);
            var spans = CodeBlockSpans(_lastAnswer);
            if (spans.Count == 0) return;
            if (AnswerLang() == Lang.Lua) { await SelfCheckLua(token); return; }
            if (AnswerLang() == Lang.CSharp)
            {
                if (HasCodeFiles() && !_aiBuildBox.Checked)
                    AiWrite("C#: tick Build & fix to have it built for real (dotnet build): that finds the mistakes a text check can't.\n\n", Color.Gray, false);
                return;
            }

            if (AnswerLang() == Lang.Web)
            {
                if (!HasCodeFiles()) return;
                var missing = MissingWebFiles();
                if (missing.Count > 0) AiWrite("Self-check: these files are missing:\n  " + string.Join("\n  ", missing) + "\n\n", WarnColor, false);
                if (!_aiBuildBox.Checked) AiWrite("Web page: tick Build & fix to have it opened and tested in a real browser: that finds the mistakes a text check can't.\n\n", Color.Gray, false);
                return;
            }

            // a code fragment for a selection can only be judged if the selection itself had no such mistakes
            // (explanations often show half-finished examples, so their fragments are not judged)
            bool targetClean = _aiTargetOriginal != null && SimpleMistakes(_aiTargetOriginal).Count == 0
                               && !(_lastQuestion ?? "").StartsWith("Explain", StringComparison.OrdinalIgnoreCase);

            // the C++ blocks worth judging
            var looked = new List<(BlockSpan span, string name)>();
            int n = 0;
            foreach (var sp in spans)
            {
                n++;
                if (!IsCppBlock(sp.Lang, sp.Code)) continue;
                if (Diagrams.IsStepSnippet(sp.Code)) continue;   // a diagram's step code (a few lines out of a file), not code to check
                bool wholeFile = BlockFileName(sp.Code) != null || sp.Code.Contains("#include") || sp.Code.Contains("#pragma once");
                if (!wholeFile && !targetClean) continue;
                looked.Add((sp, BlockFileName(sp.Code) ?? ("code block " + n)));
            }
            if (looked.Count == 0) return;

            var (errors, notes) = AnswerMistakes(looked.Select(l => l.span.Code).ToList());

            int before = errors.Sum(e => e.Count);
            if (notes.Count > 0)
                AiWrite("CRYENGINE notes (not errors):\n  " + string.Join("\n  ", notes.Take(8)) + "\n", Color.FromArgb(120, 90, 0), false);
            if (before == 0)
            {
                AiWrite("Self-check: no mistakes found" + (_aiCryModeBox.Checked ? " (C++ + CRYENGINE rules)" : "") + ".\n\n", Color.Gray, false);
                return;
            }

            var report = new System.Text.StringBuilder();
            for (int i = 0; i < looked.Count; i++)
                foreach (var m in errors[i]) report.Append(looked[i].name).Append(", ").Append(m).Append('\n');
            AiWrite("Self-check found:\n", Color.FromArgb(170, 100, 0), true);
            AiWrite(report.ToString() + "Asking the AI to fix just these...\n", Color.FromArgb(170, 100, 0), false);

            // engine mistakes often need the .h AND the .cpp changed (a pin type in the .h, its BindInput in the .cpp):
            // then every file goes back; plain slips only send the broken files
            bool cry = errors.Any(e => e.Any(m => m.EndsWith("(CRYENGINE)")));
            var send = Enumerable.Range(0, looked.Count).Where(i => cry || errors[i].Count > 0).ToList();

            var prompt = new System.Text.StringBuilder();
            prompt.Append("You wrote the code below, but it has these mistakes (the compiler or the CRYENGINE 5.7 editor will reject them):\n");
            prompt.Append(report);
            prompt.Append("\nSend the corrected file(s) in full, each in its own ```cpp block whose first line is its // Name line. " +
                          "Fix ONLY these mistakes. Keep everything else exactly the same: names, GUIDs, order, comments. " +
                          "After the code, one short line saying what you fixed.\n");
            foreach (int i in send)
                prompt.Append("\n```cpp\n").Append(looked[i].span.Code.TrimEnd()).Append("\n```\n");
            // calls to things that don't exist: show the real methods of those classes
            var api = ApiIndex.Current;
            if (api != null)
            {
                var named = System.Text.RegularExpressions.Regex.Matches(report.ToString(), @"([\w:]+) has no ")
                                  .Select(m => api.FindClass(m.Groups[1].Value)).Where(c => c != null).Distinct().Take(3).ToList();
                if (named.Count > 0)
                {
                    prompt.Append("\nThe REAL methods of those classes (from the engine headers):\n");
                    foreach (var c in named) prompt.Append(api.Describe(c, 1500));
                }
            }

            // knowledge for what was found (e.g. the QTableWidget empty-cell lesson): the fix follows it
            try
            {
                // looked up by the class / function names in the problems (QTableWidget, setItem...): plain words like
                // "when" or "nothing" would pull in unrelated manual pages
                string names = string.Join(" ", System.Text.RegularExpressions.Regex.Matches(report.ToString(), @"\b[A-Za-z_]\w*[a-z][A-Z]\w*\b")
                                                     .Select(m => m.Value).Where(w => w.Length >= 6).Distinct());
                string know = names.Length == 0 ? "" : KnowledgeBase.Lookup(names, null, deep: false);
                if (!string.IsNullOrEmpty(know)) prompt.Append("\n").Append(know);
            }
            catch { }

            _aiStatus.Text = "Fixing the mistakes...";
            var fix = new System.Text.StringBuilder();
            bool done = false;
            try
            {
                string q = prompt.ToString();
                if (AgentFixes)
                {
                    // the agent checks the problems against the real code before it changes anything
                    string a = await AgentFixAsync("AI (fixing, agent): ", q, 8, token);
                    if (a != null) { fix.Append(a); done = true; }
                }
                else
                {
                    BeginAiRound("AI (fixing): ", "self-check fix");
                    AiLog.Prompt(_thinkRound, q);
                    await Task.Run(async () =>
                    {
                        await foreach (var piece in _ai.AskAsync(q, null, null, token))
                        {
                            fix.Append(piece);
                            OnUi(new Action(() => AiAnswerPiece(piece)));
                        }
                    });
                    done = !_ai.LastAnswerHitLimit;
                }
            }
            catch (OperationCanceledException) { AiWrite("  [stopped]", Color.Gray, false); }
            catch (Exception ex) { AiWrite("\n[AI error: " + ex.Message + "]", Color.Red, false); }
            await Task.Yield();   // let the streamed pieces reach the window first
            AiWrite("\n\n", Color.Black, false);
            if (!done)
            {
                AiWrite("Self-check: the fix didn't finish, so the first answer is kept. Check the lines above before building.\n\n", Color.FromArgb(170, 100, 0), false);
                return;
            }

            // match each fixed block to one that was sent (by file name, else by order)
            var fixedBlocks = CodeBlocks(ReviewTools.SplitFiles(fix.ToString())).Where(b => IsCppBlock(b.lang, b.code)).Select(b => b.code).ToList();
            var refused = new List<string>();
            var newCodes = looked.Select(l => l.span.Code).ToList();
            var changed = new List<int>();
            for (int k = 0; k < send.Count; k++)
            {
                int i = send[k];
                string name = BlockFileName(looked[i].span.Code);
                string got = name != null ? fixedBlocks.FirstOrDefault(c => string.Equals(BlockFileName(c), name, StringComparison.OrdinalIgnoreCase)) : null;
                if (got == null && fixedBlocks.Count == send.Count) got = fixedBlocks[k];
                if (got == null) continue;
                if (name != null && BlockFileName(got) == null) got = "// " + name + "\n" + got;   // keep the file name line for Save
                var lost = ReviewTools.LostDefinitions(looked[i].span.Code, got);
                if (lost.Count > 0)
                {
                    refused.Add(looked[i].name + " (the fix dropped " + string.Join(", ", lost.Take(5)) + (lost.Count > 5 ? "..." : "") + ")");
                    continue;
                }
                newCodes[i] = got.TrimEnd() + "\n";
                changed.Add(i);
            }

            if (refused.Count > 0)
                AiWrite("Self-check: not taken: " + string.Join("; ", refused) + ".\n", Color.FromArgb(170, 100, 0), false);
            // keep the fix only if there are fewer mistakes than before (checked all together again)
            var (errorsAfter, _) = AnswerMistakes(newCodes);
            int after = errorsAfter.Sum(e => e.Count);
            bool noGain = after >= before;
            if (changed.Count == 0 || noGain)
            {
                AiWrite("Self-check: " + (changed.Count == 0 ? "no fixed files came back" : "the fix didn't help") +
                        ", so the first answer is kept. Still needs a look:\n" + report, Color.FromArgb(170, 100, 0), false);
                AiWrite("\n", Color.Black, false);
                return;
            }

            // put the fixed code into the answer (back to front so the positions stay right)
            foreach (int i in changed.OrderByDescending(i => looked[i].span.Start))
            {
                var sp = looked[i].span;
                _lastAnswer = _lastAnswer.Substring(0, sp.Start) + newCodes[i] + _lastAnswer.Substring(sp.Start + sp.Length);
            }

            AiWrite("Self-check: fixed " + string.Join(", ", changed.Select(i => looked[i].name)) +
                    $" ({before - after} of {before} mistakes)" +
                    ". Apply / Insert / Save now use the fixed code.\n", Color.Green, false);
            if (after > 0)
            {
                var left = new List<string>();
                for (int i = 0; i < looked.Count; i++)
                    foreach (var m in errorsAfter[i]) left.Add(looked[i].name + ", " + m);
                AiWrite("Self-check: still needs a look:\n  " + string.Join("\n  ", left) + "\n", Color.FromArgb(170, 100, 0), false);
            }
            AiWrite("\n", Color.Black, false);
        }

        // ---- code library ----
        private void PickLibraryFolder()
        {
            using var dlg = new FolderBrowserDialog
            {
                Description = "Pick (or make) the folder for your code library",
                UseDescriptionForTitle = true,
                ShowNewFolderButton = true,
            };
            if (CodeLibrary.Folder != null && Directory.Exists(CodeLibrary.Folder)) dlg.SelectedPath = CodeLibrary.Folder;
            if (dlg.ShowDialog(this) != DialogResult.OK) return;

            CodeLibrary.Folder = dlg.SelectedPath;
            if (CodeLibrary.Entries.Count == 0)
                InstallStarterLibrary(askFirst: true);
            else
                MessageBox.Show(this, $"Code library: {CodeLibrary.WriteIndex()} entries found in\n{dlg.SelectedPath}", "Code library");
        }

        private void InstallStarterLibrary(bool askFirst)
        {
            if (CodeLibrary.Folder == null) { PickLibraryFolder(); return; }
            if (askFirst && MessageBox.Show(this,
                    "This folder has no library entries yet.\n\nAdd the starter library?\n" +
                    "- 46 tested C++ examples (strings, vector, map, classes, smart pointers, lambdas, files, math...)\n" +
                    "- 11 CRYENGINE component examples from svfire (properties, signals, pins, input, physics, spawning...)\n\n" +
                    "Existing files are never overwritten.",
                    "Code library", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;
            int added = CodeLibrary.InstallStarter(out int corrected);
            MessageBox.Show(this, added < 0
                ? "The starter library wasn't found next to the program (" + CodeLibrary.StarterFolder + "). Rebuild the app so the Library folder is copied."
                : $"Added {added} starter entries ({CodeLibrary.Entries.Count} in the library now)." + (corrected > 0 ? $"\nCorrected {corrected} sample that had a mistake (you hadn't changed it)." : "") + "\nindex.md is in the library folder.", "Code library");
        }

        /// <summary>
        /// Saves code blocks from the last answer as a library entry: title, folder, tags, about, status,
        /// a short note and a history line. Same title again = update (code replaced, history kept + new line).
        /// </summary>
        /// <param name="fromTabs">files from the open tabs instead of the last answer (title / about / history from the file name)</param>
        private void AddAnswerToLibrary(List<AnswerFile> fromTabs = null, string tabsTitle = null)
        {
            var files = fromTabs ?? AnswerFiles();
            if (files.Count == 0)
            {
                MessageBox.Show(this, fromTabs != null ? "No C++ files are open in tabs." : "The last answer has no code blocks to add.",
                                "Add to library", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (CodeLibrary.Folder == null || !Directory.Exists(CodeLibrary.Folder))
            {
                MessageBox.Show(this, "Pick a library folder first.", "Add to library", MessageBoxButtons.OK, MessageBoxIcon.Information);
                PickLibraryFolder();
                if (CodeLibrary.Folder == null || !Directory.Exists(CodeLibrary.Folder)) return;
            }

            string q = fromTabs != null ? (tabsTitle ?? "") : (_lastQuestion ?? "").Trim();
            string firstLine = q.Split('\n').FirstOrDefault()?.Trim() ?? "";
            string shortQ = firstLine.Length > 70 ? firstLine.Substring(0, 70).TrimEnd() + "..." : firstLine;

            using var dlg = new Form
            {
                Text = "Add to code library",
                Size = new Size(760, 640),
                MinimumSize = new Size(600, 520),
                StartPosition = FormStartPosition.CenterParent,
                ShowInTaskbar = false,
                MinimizeBox = false,
            };

            var grid = new TableLayoutPanel { Dock = DockStyle.Top, AutoSize = true, ColumnCount = 2, Padding = new Padding(8, 8, 8, 0) };
            grid.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

            var titleBox = new TextBox { Dock = DockStyle.Fill, Text = shortQ };
            var groupBox = new ComboBox { Dock = DockStyle.Fill, DropDownStyle = ComboBoxStyle.DropDown };
            foreach (var g in CodeLibrary.Groups()) groupBox.Items.Add(g);
            groupBox.Text = _aiCryModeBox.Checked ? "Mine/Cryengine" : "Mine";
            var tagsBox = new TextBox { Dock = DockStyle.Fill, Text = CodeLibrary.SuggestTags(q, files.Select(f => f.Code)) };
            var aboutBox = new TextBox { Dock = DockStyle.Fill, Text = firstLine };
            var statusBox = new ComboBox { Dock = DockStyle.Fill, DropDownStyle = ComboBoxStyle.DropDown };
            statusBox.Items.AddRange(new object[] { "built and working", "tested", "not tested yet" });
            statusBox.Text = "built and working";
            var noteBox = new TextBox
            {
                Anchor = AnchorStyles.Left | AnchorStyles.Right, Multiline = true, ScrollBars = ScrollBars.Vertical, Height = 90, AcceptsReturn = true,
                PlaceholderText = "Short note: what it does, what to watch out for, what fixed it (sent to the AI with the code)",
            };
            var historyBox = new TextBox { Dock = DockStyle.Fill, Text = "built and working: " + shortQ };

            void Row(string label, Control c, string tip)
            {
                var l = new Label { Text = label, AutoSize = true, Margin = new Padding(3, 7, 6, 3) };
                grid.Controls.Add(l);
                grid.Controls.Add(c);
                _aiTip.SetToolTip(c, tip);
            }
            Row("Title:", titleBox, "Also the file name. The same title again updates that entry.");
            Row("Folder:", groupBox, "Sub folder in the library, e.g. Mine, Mine/Cryengine, Cryengine/Components");
            Row("Tags:", tagsBox, "Comma-separated words a question would use. Questions are matched against these.");
            Row("About:", aboutBox, "One line: what this entry shows");
            Row("Status:", statusBox, "built and working / tested / not tested yet");
            Row("Note:", noteBox, "Short note sent to the AI with the code");
            Row("History line:", historyBox, "Added with today's date. Updating an entry keeps its old history lines.");

            // which code blocks to keep (name editable)
            var files2 = new DataGridView
            {
                Dock = DockStyle.Fill,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                RowHeadersVisible = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            };
            files2.Columns.Add(new DataGridViewCheckBoxColumn { HeaderText = "Keep", FillWeight = 12 });
            files2.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "File", FillWeight = 50 });
            files2.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Lines", FillWeight = 12, ReadOnly = true });
            foreach (var f in files)
                files2.Rows.Add(true, f.Name, f.Code.Split('\n').Length);
            var filesLabel = new Label { Text = fromTabs != null ? "Files from your open tabs (untick the ones you don't need):" : "Code blocks from the answer (untick the ones you don't need):", Dock = DockStyle.Top, Height = 22, Padding = new Padding(8, 6, 0, 0) };

            var buttons = new FlowLayoutPanel { Dock = DockStyle.Bottom, FlowDirection = FlowDirection.RightToLeft, Height = 40, Padding = new Padding(6) };
            var saveBtn = new Button { Text = "Save to library", AutoSize = true };
            var cancelBtn = new Button { Text = "Cancel", AutoSize = true, DialogResult = DialogResult.Cancel };
            buttons.Controls.Add(cancelBtn);
            buttons.Controls.Add(saveBtn);
            var pathLabel = new Label { AutoSize = true, Margin = new Padding(3, 9, 12, 3), ForeColor = Color.DimGray };
            buttons.Controls.Add(pathLabel);
            void UpdatePath()
            {
                string pth = CodeLibrary.PathFor(groupBox.Text, titleBox.Text);
                pathLabel.Text = (File.Exists(pth) ? "Updates " : "New: ") + Path.GetFileName(pth);
            }
            titleBox.TextChanged += (s, e) => UpdatePath();
            groupBox.TextChanged += (s, e) => UpdatePath();
            UpdatePath();

            var middle = new Panel { Dock = DockStyle.Fill, Padding = new Padding(8, 0, 8, 0) };
            middle.Controls.Add(files2);
            dlg.Controls.Add(middle);
            dlg.Controls.Add(filesLabel);
            dlg.Controls.Add(grid);
            dlg.Controls.Add(buttons);
            dlg.CancelButton = cancelBtn;

            saveBtn.Click += (s, e) =>
            {
                files2.EndEdit();
                var keep = new List<(string name, string code)>();
                for (int i = 0; i < files2.Rows.Count; i++)
                {
                    if (!(files2.Rows[i].Cells[0].Value is bool b && b)) continue;
                    string name = (files2.Rows[i].Cells[1].Value as string ?? files[i].Name).Trim();
                    if (name.Length == 0) name = files[i].Name;
                    keep.Add((name, files[i].Code));
                }
                if (titleBox.Text.Trim().Length == 0) { MessageBox.Show(dlg, "Give it a title.", "Add to library"); return; }
                if (keep.Count == 0) { MessageBox.Show(dlg, "Tick at least one code block.", "Add to library"); return; }
                if (tagsBox.Text.Trim().Length == 0) { MessageBox.Show(dlg, "Add a few tags: questions are matched against them.", "Add to library"); return; }

                try
                {
                    string path = CodeLibrary.Save(new CodeLibrary.NewEntry
                    {
                        Group = groupBox.Text.Trim().Length > 0 ? groupBox.Text.Trim() : "Mine",
                        Title = titleBox.Text.Trim(),
                        Tags = tagsBox.Text.Trim(),
                        About = aboutBox.Text.Trim(),
                        Status = statusBox.Text.Trim(),
                        Note = noteBox.Text,
                        History = historyBox.Text,
                        Files = keep,
                    });
                    dlg.DialogResult = DialogResult.OK;
                    MessageBox.Show(this, "Saved to the library:\n" + path, "Add to library", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(dlg, "Could not save: " + ex.Message, "Add to library", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            };

            dlg.ShowDialog(this);
        }

        private void OpenLibraryFolder()
        {
            string f = CodeLibrary.Folder;
            if (f == null || !Directory.Exists(f)) { PickLibraryFolder(); return; }
            try { System.Diagnostics.Process.Start("explorer.exe", "\"" + f + "\""); } catch { }
        }

        /// <summary>Run on the UI thread, unless the window is already closing.</summary>
        private void OnUi(Action a)
        {
            if (IsDisposed || !IsHandleCreated) return;
            try { BeginInvoke(a); } catch (InvalidOperationException) { /* window closed */ }
        }

        /// <summary>Opens the "teach a rule" box and saves the rule to the guide file.</summary>
        private void TeachRule()
        {
            // only pre-fill from text selected in the AI answer — never from the editor,
            // so a selected block of code can't end up saved as a "rule" by accident
            string start = _aiOutput.SelectionLength > 0 ? StripCodeBoxes(_aiOutput.SelectedText) : "";

            using var dlg = new Form
            {
                Text = "Teach the AI a rule",
                Size = new Size(680, 420),
                MinimumSize = new Size(480, 300),
                StartPosition = FormStartPosition.CenterParent,
                ShowInTaskbar = false,
                MinimizeBox = false,
            };
            var hint = new Label
            {
                Dock = DockStyle.Top,
                Height = 74,
                Padding = new Padding(10, 8, 10, 0),
                Font = new Font("Segoe UI", 9.5f),
                Text = "Write the rule in plain words. It's added to the CRYENGINE guide and the AI reads it with every question.\n" +
                       "Examples:  \"There is no CLight class — use Cry::DefaultComponents::CPointLightComponent.\"\n" +
                       "                  \"In my project, GameToken nodes live in the GameTokenSchematyc plugin.\"",
            };
            var box = new TextBox
            {
                Dock = DockStyle.Fill,
                Multiline = true,
                AcceptsReturn = true,
                ScrollBars = System.Windows.Forms.ScrollBars.Vertical,
                Font = new Font("Consolas", 10f),
                Text = start,
            };
            var catRow = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 36, Padding = new Padding(8, 4, 8, 0), WrapContents = false };
            var catLabel = new Label { Text = "Category:", AutoSize = true, Margin = new Padding(3, 7, 3, 3) };
            var catBox = new ComboBox { DropDownStyle = ComboBoxStyle.DropDown, Width = 260 };
            foreach (var c in CryRules.Categories()) catBox.Items.Add(c);
            catBox.Text = _lastTeachCategory ?? CryRules.GoldenCategory;
            var catHint = new Label { Text = "(pick one, or type a new name to start a new category)", AutoSize = true, ForeColor = Color.Gray, Margin = new Padding(6, 7, 3, 3) };
            catRow.Controls.Add(catLabel);
            catRow.Controls.Add(catBox);
            catRow.Controls.Add(catHint);

            var buttons = new FlowLayoutPanel { Dock = DockStyle.Bottom, FlowDirection = FlowDirection.RightToLeft, Height = 44, Padding = new Padding(6) };
            var ok = new Button { Text = "Add to guide", DialogResult = DialogResult.OK, AutoSize = true };
            var cancel = new Button { Text = "Cancel", DialogResult = DialogResult.Cancel, AutoSize = true };
            buttons.Controls.Add(cancel);
            buttons.Controls.Add(ok);
            dlg.Controls.Add(box);
            dlg.Controls.Add(buttons);
            dlg.Controls.Add(catRow);
            dlg.Controls.Add(hint);
            dlg.CancelButton = cancel;
            dlg.Shown += (s, e) => { box.Focus(); box.SelectionStart = box.TextLength; };

            if (dlg.ShowDialog(this) != DialogResult.OK || string.IsNullOrWhiteSpace(box.Text)) return;

            int lineCount = box.Text.Replace("\r\n", "\n").Split('\n').Length;
            if (lineCount > 12 &&
                MessageBox.Show(this,
                    $"This rule is {lineCount} lines long.\n\n" +
                    "Long rules (especially whole code answers) get copied by the AI into every answer — " +
                    "including any mistakes in them. Short plain-English rules work best.\n\nSave it anyway?",
                    "Teach the AI a rule", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                return;

            try
            {
                string cat = string.IsNullOrWhiteSpace(catBox.Text) ? CryRules.GoldenCategory : catBox.Text.Trim();
                _lastTeachCategory = cat;
                CryRules.AddLearned(cat, box.Text);
                ShowAiTab();
                AiWrite($"Rule added to \"{cat}\" ({CryRules.LearnedCount()} learned rules so far).\n\n", Color.Green, false);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "Couldn't save the rule:\n" + ex.Message, "AI helper", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // =========================================================
        //  Engine code folders (real code lookup)
        // =========================================================
        /// <summary>Scans the engine/game code folders in the background. "info" (optional) also gets the progress text.</summary>
        private async Task RebuildEngineRef(Label info)
        {
            string oldStatus = _aiStatus.Text;
            var progress = new Progress<string>(t =>
            {
                _aiStatus.Text = t;
                if (info != null && !info.IsDisposed) info.Text = t;
            });
            try
            {
                await Task.Run(() => EngineRef.Rebuild(progress, CancellationToken.None));
            }
            catch (Exception ex)
            {
                AiWrite("Couldn't index the engine code folders: " + ex.Message + "\n", Color.Red, false);
            }
            finally
            {
                if (_aiStatus.Text.StartsWith("Indexing") || _aiStatus.Text.StartsWith("Engine reference")) _aiStatus.Text = oldStatus;
            }
        }

        /// <summary>Dialog: pick the code folders (Ecode, Gcode...) the AI may look up real code in.</summary>
        private async Task EditEngineRefFolders()
        {
            using var dlg = new Form
            {
                Text = "Engine code folders",
                Size = new Size(720, 420),
                StartPosition = FormStartPosition.CenterParent,
                ShowInTaskbar = false,
                MinimizeBox = false,
                MaximizeBox = false,
            };
            var help = new Label
            {
                Dock = DockStyle.Top, Height = 84, Padding = new Padding(8, 8, 8, 0),
                Text = "Folders with COPIES of your engine and game code. The AI looks up real classes and functions in them.\n" +
                       "TICK a folder to also read its .cpp files (whole functions = working examples). Tick it for your own code,\n" +
                       "e.g. Ecode\\Code\\Sandbox\\Plugins. Leave the big engine folder unticked (headers only).\n" +
                       "Skipped inside folders: " + string.Join(", ", EngineRef.SkipFolders.Take(8)) + "... (add one of those directly to include it)",
            };
            var list = new CheckedListBox { Dock = DockStyle.Fill, Font = new Font("Consolas", 10f), IntegralHeight = false, CheckOnClick = true };
            foreach (var f in EngineRef.Folders) list.Items.Add(EngineRef.PathOf(f), EngineRef.WantsCpp(f));

            var info = new Label { AutoSize = true, Margin = new Padding(8, 8, 3, 3), Text = EngineRef.TryLoad() ? EngineRef.IndexInfo : "No index yet — click Rebuild index after adding folders." };
            var addBtn = new Button { Text = "Add folder...", AutoSize = true };
            var removeBtn = new Button { Text = "Remove", AutoSize = true };
            var rebuildBtn = new Button { Text = "Rebuild index", AutoSize = true };
            var closeBtn = new Button { Text = "Close", AutoSize = true, DialogResult = DialogResult.OK };
            var row = new FlowLayoutPanel { Dock = DockStyle.Bottom, AutoSize = true, Padding = new Padding(6), WrapContents = true };
            row.Controls.AddRange(new Control[] { addBtn, removeBtn, rebuildBtn, closeBtn, info });

            bool changed = false;
            void SaveList()
            {
                var entries = new List<string>();
                for (int i = 0; i < list.Items.Count; i++)
                    entries.Add((string)list.Items[i] + (list.GetItemChecked(i) ? EngineRef.CppFlag : ""));
                EngineRef.Folders = entries;
                changed = true;
                info.Text = "Folders changed — click Rebuild index (or it rebuilds on your next question).";
            }

            addBtn.Click += (s, e) =>
            {
                using var fb = new FolderBrowserDialog { Description = "Pick a code folder (e.g. Ecode or Gcode)", UseDescriptionForTitle = true };
                if (fb.ShowDialog(dlg) != DialogResult.OK) return;
                if (list.Items.Cast<string>().Any(x => x.Equals(fb.SelectedPath, StringComparison.OrdinalIgnoreCase))) return;
                list.Items.Add(fb.SelectedPath);
                SaveList();
            };
            // ItemCheck fires BEFORE the tick changes, so save after it has changed
            list.ItemCheck += (s, e) => dlg.BeginInvoke(new Action(SaveList));

            removeBtn.Click += (s, e) =>
            {
                if (list.SelectedItem == null) return;
                list.Items.Remove(list.SelectedItem);
                SaveList();
            };
            rebuildBtn.Click += async (s, e) =>
            {
                if (list.Items.Count == 0) { info.Text = "Add a folder first."; return; }
                addBtn.Enabled = removeBtn.Enabled = rebuildBtn.Enabled = closeBtn.Enabled = false;
                await RebuildEngineRef(info);
                addBtn.Enabled = removeBtn.Enabled = rebuildBtn.Enabled = closeBtn.Enabled = true;
                changed = false;
            };
            dlg.FormClosing += (s, e) => { if (!closeBtn.Enabled) e.Cancel = true; };   // still indexing

            dlg.Controls.Add(list);
            dlg.Controls.Add(row);
            dlg.Controls.Add(help);
            dlg.AcceptButton = closeBtn;
            dlg.ShowDialog(this);

            if (changed && EngineRef.Folders.Count > 0 && !_aiBusy)
                await RebuildEngineRef(null);
        }

        /// <summary>Shows the exact guide text sent with the last question, with a find box.</summary>
        private void ShowGuideSent()
        {
            string text = string.IsNullOrEmpty(_lastGuideSent)
                ? "Ask the AI a question first — this shows the guide that was sent with it.\n\nIt reads it from: " + CryRules.Folder
                : _lastGuideSent;

            using var dlg = new Form
            {
                Text = "What the AI read with your last question",
                Size = new Size(900, 700),
                StartPosition = FormStartPosition.CenterParent,
                ShowInTaskbar = false,
                MinimizeBox = false,
            };
            var view = new RichTextBox
            {
                Dock = DockStyle.Fill, ReadOnly = true, WordWrap = false, BackColor = Color.White,
                Font = new Font("Consolas", 10f), Text = text.Replace("\r\n", "\n"),
            };
            var findRow = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 34, Padding = new Padding(6, 4, 6, 0), WrapContents = false };
            var findBox = new TextBox { Width = 260, PlaceholderText = "find text, e.g. SetEnabled" };
            var findBtn = new Button { Text = "Find next", AutoSize = true };
            var findInfo = new Label { AutoSize = true, Margin = new Padding(8, 7, 3, 3) };
            var openBtn = new Button { Text = "Open guide folder", AutoSize = true };
            int from = 0;
            void FindNext()
            {
                string q = findBox.Text;
                if (q.Length == 0) return;
                int i = view.Text.IndexOf(q, from, StringComparison.OrdinalIgnoreCase);
                if (i < 0 && from > 0) i = view.Text.IndexOf(q, 0, StringComparison.OrdinalIgnoreCase);
                if (i < 0) { findInfo.Text = "not found"; return; }

                // which category file is it in?
                int cat = view.Text.LastIndexOf("# Category: ", i, StringComparison.Ordinal);
                string catName = cat < 0 ? "" : view.Text.Substring(cat + 12, view.Text.IndexOf('\n', cat) - cat - 12);
                findInfo.Text = catName.Length > 0 ? $"found in: {catName}.md" : "found";

                view.Select(i, q.Length);
                view.ScrollToCaret();
                view.Focus();
                from = i + q.Length;
            }
            findBtn.Click += (s, e) => FindNext();
            findBox.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; FindNext(); } };
            findBox.TextChanged += (s, e) => { from = 0; findInfo.Text = ""; };
            openBtn.Click += (s, e) => EditCryRules();
            findRow.Controls.Add(findBox);
            findRow.Controls.Add(findBtn);
            findRow.Controls.Add(openBtn);
            findRow.Controls.Add(findInfo);

            dlg.Controls.Add(view);
            dlg.Controls.Add(findRow);
            dlg.ShowDialog(this);
        }

        private void EditCryRules()
        {
            try
            {
                CryRules.EnsureFolder();
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo("explorer.exe", "\"" + CryRules.Folder + "\"") { UseShellExecute = true });
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "Couldn't open the guide folder:\n" + ex.Message + "\n\n" + CryRules.Folder, "AI helper");
            }
        }

        /// <summary>
        /// The code blocks of an answer as (language, code). Handles:
        ///  - normal ```cpp blocks, also with extra text after the language (```cpp // Plugin.h) and a last block with no closing ```
        ///  - answers with NO ``` at all: then each "// Name.ext" (or "# CMakeLists.txt") line starts a new file
        /// </summary>
        private static List<(string lang, string code)> CodeBlocks(string text)
        {
            return CodeBlockSpans((text ?? "").Replace("\r\n", "\n")).Select(b => (b.Lang, b.Code)).ToList();
        }

        /// <summary>One code block of an answer: where its code sits in the (\n-only) answer text, and the code as CodeBlocks gives it.</summary>
        private sealed class BlockSpan
        {
            public int Start, Length;   // the raw code between the fences (what the self-check replaces)
            public string Lang, Code;
        }

        /// <param name="includeEdits">false (normal): SEARCH/REPLACE edit blocks are left out, they're not code to insert or save
        /// (the EDIT FILE skill applies them to the files). true: every block (to blank them out of the prose).</param>
        private static List<BlockSpan> CodeBlockSpans(string text, bool includeEdits = false)
        {
            var all = CodeBlockSpansAll(text);
            return includeEdits ? all : all.Where(b => !Edits.HasEdits(b.Code)).ToList();
        }

        private static List<BlockSpan> CodeBlockSpansAll(string text)
        {
            var list = new List<BlockSpan>();
            var fenced = System.Text.RegularExpressions.Regex.Matches(text,
                @"^[ \t]*```[ \t]*([A-Za-z+#]*)([^\n]*)\n([\s\S]*?)(?:^[ \t]*```|\z)",
                System.Text.RegularExpressions.RegexOptions.Multiline);
            foreach (System.Text.RegularExpressions.Match m in fenced)
            {
                string code = m.Groups[3].Value;
                code = code.Substring(0, CodeEnds.Length(code));      // (notes behind a block that is never closed)
                if (code.Trim().Length == 0) continue;
                // file name on the fence line (```cpp // Plugin.h): put it on the first line where the saver looks for it
                var onFence = System.Text.RegularExpressions.Regex.Match(m.Groups[2].Value, @"([A-Za-z0-9_][\w\-./\\]*\.(?:h|hpp|cpp|c|cs|csproj|sln|inl|txt|cmake))\b");
                string firstLine = code.TrimStart().Split('\n')[0];
                if (onFence.Success && !firstLine.Contains(onFence.Groups[1].Value))
                    code = (onFence.Groups[1].Value.EndsWith(".txt") || onFence.Groups[1].Value.EndsWith(".cmake") ? "# " : "// ") + onFence.Groups[1].Value + "\n" + code;
                list.Add(new BlockSpan { Start = m.Groups[3].Index, Length = CodeEnds.Length(m.Groups[3].Value), Lang = m.Groups[1].Value.ToLowerInvariant(), Code = code });
            }
            if (list.Count > 0) return list;

            // no fences: split at file name lines
            var heads = System.Text.RegularExpressions.Regex.Matches(text,
                @"^[ \t]*(?://|#)[ \t]*([A-Za-z0-9_][\w\-./\\]*\.(?:h|hpp|cpp|c|inl|txt|cmake))[ \t]*$",
                System.Text.RegularExpressions.RegexOptions.Multiline | System.Text.RegularExpressions.RegexOptions.IgnoreCase);
            for (int i = 0; i < heads.Count; i++)
            {
                int start = heads[i].Index;
                int end = i + 1 < heads.Count ? heads[i + 1].Index : text.Length;
                string code = text.Substring(start, end - start);
                code = code.Substring(0, CodeEnds.Length(code));
                // the last file may be followed by an explanation: cut at the first blank line followed by plain prose after the code ends
                if (i + 1 == heads.Count)
                {
                    var tail = System.Text.RegularExpressions.Regex.Match(code, @"\n[ \t]*\n(?=[A-Z][a-z][^\n;{}]*[.:]\s*(?:\n|$))");
                    if (tail.Success) code = code.Substring(0, tail.Index + 1);
                }
                string ext = Path.GetExtension(heads[i].Groups[1].Value).ToLowerInvariant();
                list.Add(new BlockSpan { Start = start, Length = code.Length, Lang = ext == ".txt" || ext == ".cmake" ? "cmake" : "cpp", Code = code });
            }
            return list;
        }

        private static string FirstCodeBlock(string text)
        {
            // all code blocks (e.g. the .h and the .cpp), joined with a blank line
            var blocks = CodeBlocks(text)
                .Select(b => b.code.TrimEnd())
                .Where(b => b.Length > 0)
                .ToList();
            return blocks.Count == 0 ? null : string.Join("\n\n", blocks) + "\n";
        }

        // ---- "Apply to editor" ----
        private void SetTargetSelectionOrLine()
        {
            if (!string.IsNullOrWhiteSpace(_editor.SelectedText))
                SetTarget(_editor.SelectionStart, _editor.SelectionEnd - _editor.SelectionStart, false);
            else
            {
                var line = _editor.Lines[_editor.CurrentLine];
                SetTarget(line.Position, line.EndPosition - line.Position, false);
            }
        }

        private void SetTarget(int start, int length, bool wholeFile)
        {
            _aiTargetStart = start;
            _aiTargetLength = Math.Max(0, length);
            _aiTargetOriginal = _editor.GetTextRange(start, _aiTargetLength);
            _aiTargetWholeFile = wholeFile;
            _aiTargetDoc = _activeDoc;
        }

        private void ClearTarget()
        {
            _aiTargetStart = -1;
            _aiTargetLength = 0;
            _aiTargetOriginal = null;
            _aiTargetWholeFile = false;
            _aiTargetDoc = null;
        }

        /// <summary>Replace the code the question was about with the code from the answer (one Ctrl+Z undoes it).</summary>
        private void ApplyAnswerToEditor()
        {
            string code = FirstCodeBlock(_lastAnswer);
            if (code == null || _aiTargetStart < 0) return;

            // the tab the question was about (you may have switched tabs since asking)
            var doc = _aiTargetDoc;
            if (doc == null || doc.IsDisposed || !_docs.Contains(doc))
            {
                MessageBox.Show(this, "The tab this answer was for has been closed.\n\nUse \"Insert code from answer\" to add it at the cursor instead.",
                                "AI helper", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (doc != _activeDoc) { doc.Activate(); SwitchTo(doc); }
            var ed = doc.Editor;
            code = CryRules.FillGuids(code);

            // find where that code is now (you may have typed since asking)
            int start = _aiTargetStart, length = _aiTargetLength;
            bool stillThere = start + length <= ed.TextLength && ed.GetTextRange(start, length) == _aiTargetOriginal;
            if (!stillThere)
            {
                int idx = string.IsNullOrEmpty(_aiTargetOriginal) ? -1 : ed.Text.IndexOf(_aiTargetOriginal, StringComparison.Ordinal);
                if (idx < 0)
                {
                    MessageBox.Show(this, "The code this answer was about has changed since you asked, so I can't tell where to put it.\n\n" +
                                          "Use \"Insert code from answer\" to add it at the cursor instead.", "AI helper",
                                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                start = idx;
            }

            // keep the line ending the original had
            if (_aiTargetOriginal.EndsWith("\n") && !code.EndsWith("\n")) code += _aiTargetOriginal.EndsWith("\r\n") ? "\r\n" : "\n";
            if (!_aiTargetOriginal.EndsWith("\n") && code.EndsWith("\n")) code = code.TrimEnd('\r', '\n');

            bool preview = !_aiSkipPreviewBox.Checked || _aiTargetWholeFile;
            if (preview && !ConfirmApply(_aiTargetOriginal, code, _aiTargetWholeFile)) return;

            ed.BeginUndoAction();
            ed.TargetStart = start;
            ed.TargetEnd = start + length;
            ed.ReplaceTarget(code);
            ed.EndUndoAction();
            ed.SetSelection(start + code.Length, start);
            ed.ScrollCaret();
            ed.Focus();

            ClearTarget();
            _aiApplyBtn.Enabled = false;
            AiWrite("Applied to the editor (Ctrl+Z undoes it).\n\n", Color.Green, false);
        }

        /// <summary>Before / after window. Returns true if the user clicks Apply.</summary>
        private bool ConfirmApply(string before, string after, bool wholeFile, string heading = null)
        {
            using var dlg = new Form
            {
                Text = "Apply AI change?",
                Size = new Size(1100, 640),
                MinimumSize = new Size(700, 400),
                StartPosition = FormStartPosition.CenterParent,
                ShowInTaskbar = false,
                MinimizeBox = false,
                BackColor = Look.Card,
                ForeColor = Look.Text,
            };
            var note = new Label
            {
                Dock = DockStyle.Top,
                Height = wholeFile || heading != null ? 46 : 28,
                Padding = new Padding(10, 7, 10, 0),
                Font = new Font("Segoe UI", 9.5f),
                ForeColor = wholeFile ? Color.FromArgb(230, 165, 70) : Look.Text,
                Text = (heading != null ? heading + "\n" : "") +
                       (wholeFile ? "This replaces your WHOLE file with the AI's code. Check nothing you need is missing on the right.\n" : "") +
                       "Left = your code now. Right = after the change. Ctrl+Z undoes it afterwards.",
            };
            var split = new SplitContainer { Dock = DockStyle.Fill, BackColor = Look.Line };
            RichTextBox Box(string text, string title, SplitterPanel panel)
            {
                var b = new RichTextBox
                {
                    Dock = DockStyle.Fill, ReadOnly = true, WordWrap = false, BackColor = EditorLook.Back, ForeColor = Look.Text,
                    Font = new Font("Consolas", 10f), Text = text.Replace("\r\n", "\n"),
                    BorderStyle = System.Windows.Forms.BorderStyle.None,
                };
                b.HandleCreated += (s, e) => Look.DarkScrollBars(b, true);
                panel.Controls.Add(b);
                panel.Controls.Add(new Label { Text = title, Dock = DockStyle.Top, Height = 20, BackColor = Look.Card, ForeColor = Look.Muted, Font = new Font("Segoe UI", 9f, FontStyle.Bold) });
                return b;
            }
            Box(before, "Now", split.Panel1);
            Box(after, "After", split.Panel2);

            var buttons = new FlowLayoutPanel { Dock = DockStyle.Bottom, FlowDirection = FlowDirection.RightToLeft, Height = 44, Padding = new Padding(6) };
            var ok = new ForgeButton { Text = "Apply", Kind = ForgeButton.Look3.Main, DialogResult = DialogResult.OK, Width = 100, Height = 30 };
            var cancel = new ForgeButton { Text = "Cancel", DialogResult = DialogResult.Cancel, Width = 100, Height = 30 };
            buttons.Controls.Add(cancel);
            buttons.Controls.Add(ok);

            dlg.Controls.Add(split);
            dlg.Controls.Add(buttons);
            dlg.Controls.Add(note);
            dlg.AcceptButton = ok;
            dlg.CancelButton = cancel;
            dlg.Load += (s, e) => split.SplitterDistance = split.Width / 2;
            return dlg.ShowDialog(this) == DialogResult.OK;
        }

        // ---- split into .h + .cpp ----
        /// <summary>Code blocks from the last answer, GUIDs filled in.</summary>
        private List<string> FillAnswerBlocks()
        {
            return CodeBlocks(_lastAnswer)
                .Select(b => b.code.TrimEnd() + "\n")
                .Where(b => b.Trim().Length > 0)
                .Select(CryRules.FillGuids)
                .ToList();
        }

        /// <summary>
        /// Works out the header part and the .cpp part. Accepts either separate blocks
        /// (AI answer) or one piece of text that has both in it (the editor).
        /// </summary>
        private static bool TrySplit(List<string> parts, out string header, out string cpp)
        {
            header = cpp = null;
            if (parts == null || parts.Count == 0) return false;

            if (parts.Count >= 2)
            {
                header = parts.FirstOrDefault(p => p.Contains("#pragma once")) ?? parts[0];
                string h = header;
                cpp = string.Join("\n", parts.Where(p => !ReferenceEquals(p, h)));
                return true;
            }

            // one piece of text: split at the "// Name.cpp" line, or at #include "StdAfx.h"
            string all = parts[0].Replace("\r\n", "\n");
            var m = System.Text.RegularExpressions.Regex.Match(all, @"^[ \t]*//[ \t]*\w+\.cpp\b.*$", System.Text.RegularExpressions.RegexOptions.Multiline);
            if (!m.Success)
                m = System.Text.RegularExpressions.Regex.Match(all, @"^[ \t]*//[ \t]*-+[ \t]*in the \.cpp.*$", System.Text.RegularExpressions.RegexOptions.Multiline | System.Text.RegularExpressions.RegexOptions.IgnoreCase);
            if (!m.Success)
                m = System.Text.RegularExpressions.Regex.Match(all, @"^[ \t]*#include[ \t]*""StdAfx\.h"".*$", System.Text.RegularExpressions.RegexOptions.Multiline | System.Text.RegularExpressions.RegexOptions.IgnoreCase);
            if (!m.Success || m.Index == 0) return false;

            header = all.Substring(0, m.Index).TrimEnd() + "\n";
            cpp = all.Substring(m.Index);
            return header.Trim().Length > 0 && cpp.Trim().Length > 0;
        }

        /// <summary>File name to suggest: from a "// Name.h" line, else the class name without its C prefix.</summary>
        private static string GuessBaseName(string header)
        {
            var m = System.Text.RegularExpressions.Regex.Match(header, @"//[ \t]*(\w+)\.h\b");
            if (m.Success) return m.Groups[1].Value;
            m = System.Text.RegularExpressions.Regex.Match(header, @"\b(?:class|struct)\s+(\w+)");
            if (!m.Success) return "MyComponent";
            string n = m.Groups[1].Value;
            if (n.Length > 1 && (n[0] == 'C' || n[0] == 'S') && char.IsUpper(n[1])) n = n.Substring(1);
            return n;
        }

        /// <summary>Makes sure the .cpp starts with StdAfx.h and includes its header.</summary>
        private static string FixCppIncludes(string cpp, string baseName)
        {
            cpp = cpp.Replace("\r\n", "\n");
            var lines = cpp.Split('\n').ToList();

            // drop the "// Name.cpp" / "---- in the .cpp ----" marker line at the top
            while (lines.Count > 0 && (lines[0].Trim().Length == 0 ||
                   System.Text.RegularExpressions.Regex.IsMatch(lines[0], @"^\s*//\s*(\w+\.cpp\b|-+\s*in the \.cpp)", System.Text.RegularExpressions.RegexOptions.IgnoreCase)))
                lines.RemoveAt(0);

            lines.RemoveAll(l => System.Text.RegularExpressions.Regex.IsMatch(l, @"^\s*#include\s*""StdAfx\.h""", System.Text.RegularExpressions.RegexOptions.IgnoreCase));
            string inc = "#include \"" + baseName + ".h\"";
            lines.RemoveAll(l => l.Trim() == inc);

            var head = new List<string> { "// " + baseName + ".cpp", "#include \"StdAfx.h\"", inc, "" };
            return string.Join("\n", head.Concat(lines)).TrimEnd() + "\n";
        }

        private static string FixHeader(string header, string baseName)
        {
            header = header.Replace("\r\n", "\n");
            // remove an old "// Something.h" first line, put the right one
            header = System.Text.RegularExpressions.Regex.Replace(header, @"^\s*//\s*\w+\.h\b[^\n]*\n", "");
            if (!header.Contains("#pragma once")) header = "#pragma once\n" + header;
            return "// " + baseName + ".h\n" + header.TrimEnd() + "\n";
        }

        private void SaveSplit(List<string> parts)
        {
            if (!TrySplit(parts, out string header, out string cpp))
            {
                MessageBox.Show(this,
                    "I couldn't find where the header ends and the .cpp starts.\n\n" +
                    "Put a line  // Name.cpp  (or  #include \"StdAfx.h\") where the .cpp part begins, then try again.",
                    "Save as .h + .cpp", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string baseName = GuessBaseName(header);
            using var dlg = new SaveFileDialog
            {
                Title = "Save the header (the .cpp is saved next to it with the same name)",
                Filter = "C++ header (*.h)|*.h",
                FileName = baseName + ".h",
                DefaultExt = "h",
            };
            if (_currentFile != null) dlg.InitialDirectory = Path.GetDirectoryName(_currentFile);
            if (dlg.ShowDialog(this) != DialogResult.OK) return;

            baseName = Path.GetFileNameWithoutExtension(dlg.FileName);
            string hPath = dlg.FileName;
            string cppPath = Path.Combine(Path.GetDirectoryName(hPath), baseName + ".cpp");

            if (File.Exists(cppPath) &&
                MessageBox.Show(this, baseName + ".cpp already exists there. Replace it?", "Save as .h + .cpp",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                return;

            try
            {
                File.WriteAllText(hPath, FixHeader(header, baseName));
                File.WriteAllText(cppPath, FixCppIncludes(cpp, baseName));
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "Couldn't save:\n" + ex.Message, "Save as .h + .cpp", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            AiWrite($"Saved {baseName}.h and {baseName}.cpp in {Path.GetDirectoryName(hPath)}\n\n", Color.Green, false);

            if (MessageBox.Show(this, $"Add {baseName}.cpp and {baseName}.h to your CMakeLists.txt now?",
                    "Save as .h + .cpp", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                AddToCMake(new List<string> { cppPath, hPath });

            OpenFile(hPath);   // opens in its own tab
        }

        // ---- save every code block of the answer as its own file ----
        /// <summary>One code block of the answer and the file it wants to be.</summary>
        /// <summary>
        /// Add open files to library: the active tab + its .h/.cpp partner first (from its tab, or from disk), then the other
        /// open C++ tabs (unticked later in the dialog if not wanted). Unsaved edits in tabs are used as they are.
        /// </summary>
        private void AddTabsToLibrary()
        {
            var list = new List<AnswerFile>();
            void Add(string name, string code)
            {
                if (string.IsNullOrWhiteSpace(code) || list.Any(x => string.Equals(x.Name, name, StringComparison.OrdinalIgnoreCase))) return;
                list.Add(new AnswerFile { Name = name, Code = code.Replace("\r\n", "\n") });
            }
            string active = _activeDoc?.FilePath;
            string baseName = null;
            if (active != null && IsCppName(active))
            {
                baseName = Path.GetFileNameWithoutExtension(active);
                foreach (var ext in new[] { ".h", ".hpp", ".cpp" })
                {
                    string f = Path.ChangeExtension(active, ext);
                    var d = FindDoc(f);
                    if (d != null) Add(Path.GetFileName(f), d.Editor.Text);
                    else if (File.Exists(f)) { try { Add(Path.GetFileName(f), File.ReadAllText(f)); } catch { } }
                }
            }
            foreach (var d in _docs)
                if (!d.IsDisposed && d.FilePath != null && IsCppName(d.FilePath)) Add(Path.GetFileName(d.FilePath), d.Editor.Text);

            // "GravityLiftComponent" -> "Gravity Lift Component"
            string title = baseName == null ? "" : System.Text.RegularExpressions.Regex.Replace(baseName, "(?<=[a-z0-9])(?=[A-Z])", " ");
            AddAnswerToLibrary(list, title);
        }

        private sealed class AnswerFile
        {
            public string Name;      // relative path, e.g. "Plugin.h" or "Core/ImageLoad.cpp"
            public string Code;
        }

        private static readonly System.Text.RegularExpressions.Regex FileNameLine = new(
            @"^\s*(?://|#|--|<!--|/\*)\s*(?:file\s*(?:name)?\s*:\s*)?([A-Za-z0-9_][\w\-./\\]*\.(?:h|hpp|hxx|cpp|cxx|cc|c|cs|csproj|sln|vcxproj|inl|txt|cmake|cfg|lua|xml|json|hlsl|cfx|cfi|mtl|py|ini|md|xaml|resx|yml|js|mjs|jsx|ts|tsx|html|htm|css|glsl))\b",
            System.Text.RegularExpressions.RegexOptions.IgnoreCase);

        /// <summary>Every code block of the last answer. The name comes from its first line ("// Plugin.h", "# CMakeLists.txt").</summary>
        /// <param name="dropped">if given: what was left out (CMakeLists pieces, a file given twice)</param>
        private List<AnswerFile> AnswerFiles(List<string> dropped = null)
        {
            var list = AnswerFilesOf(_lastAnswer, dropped);
            if (list.RemoveAll(f => RetypedGameCMake(f.Name, f.Code, new[] { _lastAnswer })) > 0) dropped?.Add("the game's CMakeLists.txt, retyped by the AI");
            return list;
        }

        private static List<AnswerFile> AnswerFilesOf(string answer, List<string> dropped = null)
        {
            var list = new List<AnswerFile>();
            int unnamed = 0;
            foreach (var block in CodeBlocks(answer))
            {
                string lang = block.lang;
                string code = CryRules.FillGuids(Skills.StripActionLines(SaveTargets.StripFolderLines(block.code)).TrimEnd() + "\n");
                if (code.Trim().Length == 0) continue;
                if (lang == "mermaid" || Diagrams.IsStepSnippet(code)) continue;   // a diagram and its step code are not files

                string first = code.Split('\n').FirstOrDefault(l => l.Trim().Length > 0) ?? "";
                var fm = FileNameLine.Match(first);
                string name = fm.Success ? fm.Groups[1].Value.Replace('\\', '/')
                            : lang == "cmake" || code.Contains("start_sources()") || code.Contains("CryEditorPlugin(") ? "CMakeLists.txt"
                            : code.Contains("<Project") && (code.Contains("Sdk=") || code.Contains("Microsoft.NET.Sdk")) ? "HiApp.csproj"
                            : code.Contains("<html", StringComparison.OrdinalIgnoreCase) && lang is "html" or "" && code.TrimStart().StartsWith("<") ? "index.html"
                            : "unnamed" + (++unnamed) + (lang == "csharp" || lang == "cs" || lang == "c#" ? ".cs" : lang == "cpp" || lang == "c++" ? ".cpp" : lang == "lua" ? ".lua"
                              : lang is "js" or "javascript" ? ".js" : lang is "ts" or "typescript" ? ".ts" : lang == "html" ? ".html" : lang == "css" ? ".css" : ".txt");
                // CMake comments are #, but the model sometimes starts CMakeLists.txt with "// CMakeLists.txt" (CMake error on line 1)
                if (name.EndsWith("CMakeLists.txt", StringComparison.OrdinalIgnoreCase) || name.EndsWith(".cmake", StringComparison.OrdinalIgnoreCase))
                {
                    code = System.Text.RegularExpressions.Regex.Replace(code, @"^[ \t]*//[ \t]*CMakeLists\.txt[ \t]*\n(?=[ \t]*#[ \t]*CMakeLists\.txt)", "",
                        System.Text.RegularExpressions.RegexOptions.IgnoreCase);
                    code = System.Text.RegularExpressions.Regex.Replace(code, @"^([ \t]*)//", "$1#", System.Text.RegularExpressions.RegexOptions.Multiline);
                }
                // XML project files cannot start with a // name line — strip it
                if (name.EndsWith(".csproj", StringComparison.OrdinalIgnoreCase)
                    || name.EndsWith(".vcxproj", StringComparison.OrdinalIgnoreCase)
                    || name.EndsWith(".sln", StringComparison.OrdinalIgnoreCase)
                    || name.EndsWith(".xml", StringComparison.OrdinalIgnoreCase))
                {
                    code = System.Text.RegularExpressions.Regex.Replace(code,
                        @"^\s*(?://|#|<!--)\s*" + System.Text.RegularExpressions.Regex.Escape(Path.GetFileName(name)) + @"\s*(?:-->)?\s*\r?\n",
                        "", System.Text.RegularExpressions.RegexOptions.IgnoreCase);
                }
                // a CMakeLists.txt piece (a few add_sources lines, a "SEARCH:" example) is not a file: saving it made a junk CMakeLists.txt.
                // Whole files have these; the game's own CMakeLists is changed by ADD TO CMAKE instead.
                if (Path.GetFileName(name).Equals("CMakeLists.txt", StringComparison.OrdinalIgnoreCase) &&
                    !(code.Contains("end_sources()") || code.Contains("cmake_minimum_required") || code.Contains("CryEditorPlugin(") || code.Contains("CryGameModule(")))
                {
                    dropped?.Add("a CMakeLists.txt piece (not a whole file)");
                    continue;
                }
                // the same file twice: the LATER copy has the fix, so it is the one saved (in the first one's place).
                // A later copy that is only a piece of the file doesn't replace the whole one.
                int prev = list.FindIndex(x => string.Equals(x.Name, name, StringComparison.OrdinalIgnoreCase));
                if (prev >= 0)
                {
                    if (AnswerChecks.IsWholeCopy(code, list[prev].Code))
                    {
                        list[prev] = new AnswerFile { Name = name, Code = code };
                        dropped?.Add("an earlier copy of " + name + " (the later copy is saved)");
                    }
                    else dropped?.Add("a piece of " + name + " (the whole file is saved)");
                    continue;
                }
                list.Add(new AnswerFile { Name = name, Code = code });
            }
            return list;
        }

        /// <summary>True when this file's text was sent with the last question (so the answer was written knowing what's in it).</summary>
        private bool AiSawFile(string path)
        {
            string full;
            try { full = Path.GetFullPath(path); } catch { return false; }
            return (_aiEditable ?? new List<(string Name, string Path)>()).Any(x =>
            {
                try { return string.Equals(Path.GetFullPath(x.Path), full, StringComparison.OrdinalIgnoreCase); } catch { return false; }
            });
        }

        /// <summary>True when the name is a plain relative path that stays inside the folder.</summary>
        private static bool SafeRelative(string name)
        {
            if (string.IsNullOrWhiteSpace(name) || Path.IsPathRooted(name)) return false;
            var parts = name.Replace('\\', '/').Split('/');
            return parts.All(p => p.Length > 0 && p != "." && p != ".." && p.IndexOfAny(Path.GetInvalidFileNameChars()) < 0);
        }

        /// <summary>
        /// Saves each code block of the answer as its own file in one folder (e.g. a new plugin folder).
        /// Names come from each block's first line; you can rename or untick files first.
        /// Files that already exist are backed up as name.bak before being replaced.
        /// </summary>
        private void SaveAnswerFiles(string prefillFolder = null, string note = null)
        {
            _lastAnswer = CryRules.FillGuids(_lastAnswer ?? "");   // GUIDs are made once: Save after Build & fix writes the same files
            var files = AnswerFiles();
            if (files.Count == 0)
            {
                MessageBox.Show(this, "The last answer has no code blocks to save.", "Save files to folder", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using var dlg = new Form
            {
                Text = "Save the answer's files to a folder",
                Size = new Size(760, 440),
                MinimumSize = new Size(560, 320),
                StartPosition = FormStartPosition.CenterParent,
                ShowInTaskbar = false,
                MinimizeBox = false,
            };

            // folder row
            var folderRow = new TableLayoutPanel { Dock = DockStyle.Top, Height = 36, ColumnCount = 3, Padding = new Padding(6, 6, 6, 0) };
            folderRow.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            folderRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            folderRow.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            var folderBox = new TextBox
            {
                Dock = DockStyle.Fill,
                Text = prefillFolder ?? _lastSaveAllFolder ?? (_currentFile != null ? Path.GetDirectoryName(_currentFile) : ""),
                PlaceholderText = @"e.g. D:\CRYENGINE_Source-5.7.1\Code\Sandbox\Plugins\EditorSimpleConvertDDS",
            };
            var browseBtn = new Button { Text = "Browse...", AutoSize = true };
            folderRow.Controls.Add(new Label { Text = "Folder:", AutoSize = true, Margin = new Padding(3, 7, 3, 3) }, 0, 0);
            folderRow.Controls.Add(folderBox, 1, 0);
            folderRow.Controls.Add(browseBtn, 2, 0);

            // file list: tick, name (editable), what will happen
            var grid = new DataGridView
            {
                Dock = DockStyle.Fill, AllowUserToAddRows = false, AllowUserToDeleteRows = false, RowHeadersVisible = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, SelectionMode = DataGridViewSelectionMode.CellSelect,
                BackgroundColor = Color.White,
            };
            grid.Columns.Add(new DataGridViewCheckBoxColumn { HeaderText = "Save", FillWeight = 12 });
            grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "File (rename if needed, sub folders allowed: Core/X.cpp)", FillWeight = 60 });
            grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "What happens", FillWeight = 28, ReadOnly = true });
            foreach (var f in files) grid.Rows.Add(true, f.Name, "");
            foreach (DataGridViewColumn c in grid.Columns) c.SortMode = DataGridViewColumnSortMode.NotSortable;   // rows must stay in answer order

            // a file that already exists but the AI never saw is unticked once (you can tick it again): saving would wipe it with new code
            var unticked = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            void UpdateStates()
            {
                string folder = folderBox.Text.Trim();
                for (int i = 0; i < grid.Rows.Count; i++)
                {
                    string name = (grid.Rows[i].Cells[1].Value as string ?? "").Trim();
                    string state;
                    bool unseen = false;
                    if (!SafeRelative(name)) state = "bad name";
                    else if (folder.Length == 0) state = "";
                    else
                    {
                        string full = Path.Combine(folder, name.Replace('/', Path.DirectorySeparatorChar));
                        if (!File.Exists(full)) state = "new file";
                        else if (AiSawFile(full)) state = "replace (old one -> .bak)";
                        else { state = "REPLACES a file the AI never saw!"; unseen = true; }
                        if (unseen && Path.IsPathRooted(full) && unticked.Add(full)) grid.Rows[i].Cells[0].Value = false;
                    }
                    grid.Rows[i].Cells[2].Value = state;
                    grid.Rows[i].Cells[2].Style.ForeColor = unseen || state == "bad name" ? Color.Red : state.StartsWith("replace") ? Color.DarkOrange : Color.Green;
                }
            }
            folderBox.TextChanged += (s, e) => UpdateStates();
            grid.CellEndEdit += (s, e) => UpdateStates();
            browseBtn.Click += (s, e) =>
            {
                using var fb = new FolderBrowserDialog { Description = "Folder to save the files in (it may be new — make it here)", UseDescriptionForTitle = true, ShowNewFolderButton = true };
                if (Directory.Exists(folderBox.Text.Trim())) fb.SelectedPath = folderBox.Text.Trim();
                if (fb.ShowDialog(dlg) == DialogResult.OK) folderBox.Text = fb.SelectedPath;
            };

            // preview of the picked file
            var preview = new RichTextBox { Dock = DockStyle.Bottom, Height = 140, ReadOnly = true, WordWrap = false, Font = new Font("Consolas", 9f), BackColor = Color.White };
            grid.SelectionChanged += (s, e) =>
            {
                int r = grid.CurrentCell?.RowIndex ?? -1;
                preview.Text = r >= 0 && r < files.Count ? files[r].Code : "";
            };

            var buttons = new FlowLayoutPanel { Dock = DockStyle.Bottom, AutoSize = true, FlowDirection = FlowDirection.RightToLeft, Padding = new Padding(6) };
            var saveBtn = new Button { Text = "Save", AutoSize = true };
            var cancelBtn = new Button { Text = "Cancel", AutoSize = true, DialogResult = DialogResult.Cancel };
            buttons.Controls.Add(cancelBtn);
            buttons.Controls.Add(saveBtn);

            saveBtn.Click += (s, e) =>
            {
                grid.EndEdit();
                string folder = folderBox.Text.Trim();
                if (folder.Length == 0 || !Path.IsPathRooted(folder))
                {
                    MessageBox.Show(dlg, "Pick a folder first (a full path).", "Save files", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                var saved = new List<string>();
                var unchanged = new List<string>();
                var errors = new List<string>();
                for (int i = 0; i < grid.Rows.Count; i++)
                {
                    if (!(grid.Rows[i].Cells[0].Value is bool tick && tick)) continue;
                    string name = (grid.Rows[i].Cells[1].Value as string ?? "").Trim().Replace('\\', '/');
                    if (!SafeRelative(name)) { errors.Add(name + ": bad name"); continue; }
                    string path = Path.Combine(folder, name.Replace('/', Path.DirectorySeparatorChar));
                    try
                    {
                        Directory.CreateDirectory(Path.GetDirectoryName(path));
                        if (File.Exists(path))
                        {
                            // the same text again (Save pressed twice): leave it, so the .bak keeps the REAL earlier version
                            if (File.ReadAllText(path) == files[i].Code) { unchanged.Add(name); continue; }
                            File.Copy(path, path + ".bak", true);
                        }
                        File.WriteAllText(path, files[i].Code);
                        saved.Add(name);
                    }
                    catch (Exception ex) { errors.Add(name + ": " + ex.Message); }
                }
                _lastSaveAllFolder = folder;
                if (saved.Count > 0)
                    AiWrite("Saved " + saved.Count + " file(s) in " + folder + ":  " + string.Join(", ", saved) + "\n\n", Color.Green, false);
                if (unchanged.Count > 0)
                    AiWrite("Already saved, not changed (no new .bak): " + string.Join(", ", unchanged) + "\n\n", Color.Gray, false);
                if (errors.Count > 0)
                    MessageBox.Show(dlg, "Some files were not saved:\n\n" + string.Join("\n", errors), "Save files", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                dlg.DialogResult = DialogResult.OK;
            };

            dlg.Controls.Add(grid);
            dlg.Controls.Add(preview);
            dlg.Controls.Add(buttons);
            dlg.Controls.Add(folderRow);
            if (!string.IsNullOrEmpty(note))
                dlg.Controls.Add(new Label { Dock = DockStyle.Top, AutoSize = false, Height = 26, Padding = new Padding(8, 6, 8, 0), ForeColor = Color.DarkOrange, Text = note });
            dlg.AcceptButton = saveBtn;
            dlg.CancelButton = cancelBtn;
            UpdateStates();
            dlg.ShowDialog(this);
        }

        /// <summary>
        /// The question said "save": write every file of the answer into the FOLDER the AI named.
        /// Only saves on its own when every file is NEW and named; otherwise opens the Save files dialog to check.
        /// </summary>
        /// <param name="typedFolder">a full path you typed in the question ("save to D:\..."): used instead of FOLDER</param>
        private List<string> AutoSaveAnswer(string typedFolder = null)
        {
            var savedPaths = new List<string>();
            var dropped = new List<string>();
            _lastAnswer = CryRules.FillGuids(_lastAnswer ?? "");
            var files = AnswerFiles(dropped);
            if (dropped.Count > 0)
                AiWrite("Not saved: " + string.Join(", ", dropped.Distinct()) + ". (CMakeLists changes for game code: ADD TO CMAKE, or File > Add files to CMakeLists.txt.)\n",
                        Color.Gray, false);
            if (files.Count == 0) return savedPaths;

            string problem = null;
            string folder = typedFolder ?? SaveTargets.Resolve(_lastAnswerFolderName, out problem);
            if (folder == null)
            {
                AiWrite("Not saved automatically: " + problem + ". Pick the folder in the dialog.\n\n", Color.FromArgb(170, 100, 0), false);
                SaveAnswerFiles(null, "Not saved automatically: " + problem + ".");
                return savedPaths;
            }

            bool unnamed = files.Any(f => f.Name.StartsWith("unnamed", StringComparison.OrdinalIgnoreCase));
            var existing = files.Where(f => File.Exists(Path.Combine(folder, f.Name.Replace('/', Path.DirectorySeparatorChar)))).Select(f => f.Name).ToList();
            if (unnamed || existing.Count > 0)
            {
                var unseen = existing.Where(n => !AiSawFile(Path.Combine(folder, n.Replace('/', Path.DirectorySeparatorChar)))).ToList();
                string why = unseen.Count > 0
                    ? "WARNING: " + string.Join(", ", unseen) + " already exist and the AI never saw them: saving would replace them with new code. They are unticked."
                    : existing.Count > 0 ? "Already there (would be replaced): " + string.Join(", ", existing) + ". Check, then Save."
                                         : "Some code blocks have no file name. Name them, then Save.";
                if (unseen.Count > 0)
                    AiWrite("Not saved: " + string.Join(", ", unseen) + " already exist in " + folder + " and weren't sent with the question. " +
                            "Open or attach them and ask again to change them, or tick them in the Save window to replace them.\n\n", Color.FromArgb(170, 100, 0), false);
                SaveAnswerFiles(folder, why);
                return savedPaths;
            }

            var saved = new List<string>();
            try
            {
                foreach (var f in files)
                {
                    string path = Path.Combine(folder, f.Name.Replace('/', Path.DirectorySeparatorChar));
                    Directory.CreateDirectory(Path.GetDirectoryName(path));
                    File.WriteAllText(path, f.Code);
                    saved.Add(f.Name);
                    savedPaths.Add(path);
                }
            }
            catch (Exception ex)
            {
                AiWrite("Saving stopped: " + ex.Message + "\n\n", Color.Red, false);
            }
            _lastSaveAllFolder = folder;
            if (saved.Count > 0)
                AiWrite("Saved " + saved.Count + " file(s) in " + folder + ":  " + string.Join(", ", saved) + "\n\n", Color.Green, false);
            return savedPaths;
        }

        /// <summary>Dialog: the two places "save" writes to.</summary>
        private void EditSavePlaces()
        {
            using var dlg = new Form
            {
                Text = "Project folders",
                Size = new Size(780, 380),
                StartPosition = FormStartPosition.CenterParent,
                ShowInTaskbar = false, MinimizeBox = false, MaximizeBox = false,
                FormBorderStyle = FormBorderStyle.FixedDialog,
            };
            var t = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 3, Padding = new Padding(8) };
            t.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            t.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            t.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));

            Label Heading(int row, string text, string sub)
            {
                var l = new Label
                {
                    AutoSize = true, MaximumSize = new Size(740, 0), Margin = new Padding(3, row == 0 ? 3 : 12, 3, 4),
                    Text = text + "\n" + sub,
                };
                l.Font = new Font(l.Font, FontStyle.Regular);
                t.Controls.Add(l, 0, row);
                t.SetColumnSpan(l, 3);
                return l;
            }
            Heading(0, "REAL project (read only): the AI looks things up here, nothing is ever written here.",
                    "Leave empty to keep using the code copies (AI > Folders > Code copy folders).");

            TextBox Row(int row, string label, string value, string hint)
            {
                var box = new TextBox { Dock = DockStyle.Fill, Text = value, PlaceholderText = hint };
                var b = new Button { Text = "Browse...", AutoSize = true };
                b.Click += (s, e) =>
                {
                    using var fb = new FolderBrowserDialog { Description = label, UseDescriptionForTitle = true };
                    if (Directory.Exists(box.Text)) fb.SelectedPath = box.Text;
                    if (fb.ShowDialog(dlg) == DialogResult.OK) box.Text = fb.SelectedPath;
                };
                t.Controls.Add(new Label { Text = label, AutoSize = true, Margin = new Padding(3, 7, 6, 3) }, 0, row);
                t.Controls.Add(box, 1, row);
                t.Controls.Add(b, 2, row);
                return box;
            }
            var realEngineBox = Row(1, "Real engine (top folder):", SaveTargets.RealEngine, @"e.g. D:\CRYENGINE_Source-5.7.1");
            var realGameBox = Row(2, "Real game (project folder):", SaveTargets.RealGameCode, @"e.g. C:\Users\you\Documents\CRYENGINE Projects\MyGame");
            Heading(3, "SAVE folders: new files from answers go here (\"save\", Save answer files). You copy them into the real project after checking.",
                    "  FOLDER: EditorSimpleXxx  ->  Editor plugins save folder\\EditorSimpleXxx      FOLDER: game/Components  ->  Game code save folder\\Components");
            var editorBox = Row(4, "Editor plugins save folder:", SaveTargets.EditorPlugins, @"e.g. D:\Cryengine code\Save\Plugins");
            var gameBox = Row(5, "Game code save folder:", SaveTargets.GameCode, @"e.g. D:\Cryengine code\Save\GameCode");

            var ok = new Button { Text = "OK", AutoSize = true, DialogResult = DialogResult.OK };
            var cancel = new Button { Text = "Cancel", AutoSize = true, DialogResult = DialogResult.Cancel };
            var row3 = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.RightToLeft, AutoSize = true };
            row3.Controls.Add(cancel);
            row3.Controls.Add(ok);
            t.Controls.Add(row3, 0, 6);
            t.SetColumnSpan(row3, 3);

            dlg.Controls.Add(t);
            dlg.AcceptButton = ok;
            dlg.CancelButton = cancel;
            if (dlg.ShowDialog(this) != DialogResult.OK) return;
            SaveTargets.RealEngine = realEngineBox.Text.Trim().TrimEnd('\\', '/');
            SaveTargets.RealGameCode = realGameBox.Text.Trim().TrimEnd('\\', '/');
            SaveTargets.EditorPlugins = editorBox.Text.Trim();
            SaveTargets.GameCode = gameBox.Text.Trim();
            // a save folder inside the real project would write into it: warn (the real project is read only)
            foreach (var (save, what) in new[] { (SaveTargets.EditorPlugins, "Editor plugins save folder"), (SaveTargets.GameCode, "Game code save folder") })
                foreach (var real in new[] { SaveTargets.RealEngine, SaveTargets.RealGameCode })
                    if (!string.IsNullOrWhiteSpace(save) && !string.IsNullOrWhiteSpace(real) &&
                        (save.TrimEnd('\\') + "\\").StartsWith(real.TrimEnd('\\') + "\\", StringComparison.OrdinalIgnoreCase))
                        MessageBox.Show(this, what + " is inside the real project:\n" + save + "\n\nSaved answers would be written into the real project. " +
                                              "Pick a folder outside it if the real project should stay read only.", "Project folders",
                                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
            ApiIndex.Rebuild();   // the code index reads the real project now
            FileIndexes.StartAll();   // and the agent's folders get their file index
        }

        // ---- add files to CMakeLists.txt ----
        private void PickFilesForCMake()
        {
            using var dlg = new OpenFileDialog
            {
                Title = "Pick the .h / .cpp files to add",
                Filter = "C++ files (*.cpp;*.h)|*.cpp;*.h",
                Multiselect = true,
            };
            if (_currentFile != null) dlg.InitialDirectory = Path.GetDirectoryName(_currentFile);
            if (dlg.ShowDialog(this) == DialogResult.OK) AddToCMake(dlg.FileNames.ToList());
        }

        private void AddToCMake(List<string> files)
        {
            // find the CMakeLists.txt: the one next to (or above) the files, else the last one used, else ask
            string cmake = FindCMakeAbove(Path.GetDirectoryName(files[0]));
            if (cmake == null && File.Exists(CMakeHelper.SavedPath ?? "")) cmake = CMakeHelper.SavedPath;
            if (cmake == null)
            {
                using var pick = new OpenFileDialog { Title = "Where is your project's CMakeLists.txt? (usually in the Code folder)", Filter = "CMakeLists.txt|CMakeLists.txt" };
                if (pick.ShowDialog(this) != DialogResult.OK) return;
                cmake = pick.FileName;
            }
            CMakeHelper.SavedPath = cmake;

            bool ownUnit = CMakeHelper.NeedsOwnUnit(files);
            string comment = Path.GetFileNameWithoutExtension(files[0]) + ": its own translation unit.";

            using var dlg = new Form
            {
                Text = "Add to CMakeLists.txt",
                Size = new Size(820, 560),
                MinimumSize = new Size(600, 420),
                StartPosition = FormStartPosition.CenterParent,
                ShowInTaskbar = false,
                MinimizeBox = false,
            };
            var info = new Label { Dock = DockStyle.Top, Height = 44, Padding = new Padding(10, 8, 10, 0), Font = new Font("Segoe UI", 9.5f),
                                   Text = "CMakeLists.txt: " + cmake + "\nFiles: " + string.Join(", ", files.Select(Path.GetFileName)) };
            var opts = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 64, Padding = new Padding(8, 2, 8, 0) };
            var ownBox = new CheckBox { Text = "Own translation unit (NoUberFile block)", Checked = ownUnit, AutoSize = true, Margin = new Padding(3, 6, 12, 3) };
            var commentLabel = new Label { Text = "Comment:", AutoSize = true, Margin = new Padding(3, 8, 3, 3) };
            var commentBox = new TextBox { Text = comment, Width = 420 };
            var ownHint = new Label { AutoSize = true, ForeColor = Color.Gray, Margin = new Padding(3, 4, 3, 3),
                                      Text = ownUnit ? "(ticked because a file includes GameTokenSchematyc.h — like your other components that do)" : "(normal files go in the folder's _uber.cpp list)" };
            opts.Controls.Add(ownBox); opts.Controls.Add(commentLabel); opts.Controls.Add(commentBox); opts.Controls.Add(ownHint);

            var preview = new RichTextBox { Dock = DockStyle.Fill, ReadOnly = true, WordWrap = false, BackColor = Color.White,
                                            Font = new Font("Consolas", 10f), BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle };
            var buttons = new FlowLayoutPanel { Dock = DockStyle.Bottom, FlowDirection = FlowDirection.RightToLeft, Height = 44, Padding = new Padding(6) };
            var ok = new Button { Text = "Add", DialogResult = DialogResult.OK, Width = 100, Height = 30 };
            var cancel = new Button { Text = "Cancel", DialogResult = DialogResult.Cancel, Width = 100, Height = 30 };
            var other = new Button { Text = "Other CMakeLists...", AutoSize = true, Height = 30 };
            buttons.Controls.Add(cancel); buttons.Controls.Add(ok); buttons.Controls.Add(other);

            CMakeHelper.Plan plan = null;
            void UpdatePlan()
            {
                commentBox.Enabled = ownBox.Checked;
                try { plan = CMakeHelper.MakePlan(cmake, files, ownBox.Checked, commentBox.Text); }
                catch (Exception ex) { plan = new CMakeHelper.Plan { Error = ex.Message }; }

                info.Text = "CMakeLists.txt: " + cmake + "\nFiles: " + string.Join(", ", files.Select(Path.GetFileName));
                if (plan.Error != null)
                {
                    preview.Text = plan.Error;
                    ok.Enabled = false;
                    return;
                }
                preview.Text = "These lines will be added " + plan.Where + ":\n\n" + string.Join("\n", plan.AddedLines).Replace("\t", "    ") +
                               (plan.AlreadyThere.Count > 0 ? "\n\n(already listed, skipped: " + string.Join(", ", plan.AlreadyThere) + ")" : "") +
                               "\n\nA backup (CMakeLists.txt.bak-date-time) is saved first.";
                ok.Enabled = true;
            }
            ownBox.CheckedChanged += (s, e) => UpdatePlan();
            commentBox.TextChanged += (s, e) => UpdatePlan();
            other.Click += (s, e) =>
            {
                using var pick = new OpenFileDialog { Title = "Pick CMakeLists.txt", Filter = "CMakeLists.txt|CMakeLists.txt", InitialDirectory = Path.GetDirectoryName(cmake) };
                if (pick.ShowDialog(dlg) == DialogResult.OK) { cmake = pick.FileName; CMakeHelper.SavedPath = cmake; UpdatePlan(); }
            };

            dlg.Controls.Add(preview);
            dlg.Controls.Add(buttons);
            dlg.Controls.Add(opts);
            dlg.Controls.Add(info);
            dlg.AcceptButton = ok;
            dlg.CancelButton = cancel;
            UpdatePlan();

            if (dlg.ShowDialog(this) != DialogResult.OK || plan?.Error != null || plan?.NewText == null) return;
            try
            {
                string backup = CMakeHelper.Apply(cmake, plan);
                AiWrite($"Added to {cmake}\n(backup: {Path.GetFileName(backup)})\nNow regenerate the solution the way you normally do, then build.\n\n", Color.Green, false);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "Couldn't update CMakeLists.txt:\n" + ex.Message, "Add to CMakeLists.txt", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>Looks for CMakeLists.txt in the folder and up to 3 parents (e.g. Code\Components → Code).</summary>
        /// <summary>A whole CMakeLists.txt (not a piece saved by mistake, like the old Components\\CMakeLists.txt).</summary>
        private static bool IsRealCMakeLists(string path)
        {
            try
            {
                string t = File.ReadAllText(path);
                return t.Contains("end_sources()") || t.Contains("cmake_minimum_required") || t.Contains("CryEditorPlugin(") || t.Contains("CryGameModule(");
            }
            catch { return false; }
        }

        private static string FindCMakeAbove(string dir)
        {
            for (int i = 0; i < 4 && !string.IsNullOrEmpty(dir); i++)
            {
                string f = Path.Combine(dir, "CMakeLists.txt");
                if (File.Exists(f) && IsRealCMakeLists(f)) return f;
                dir = Path.GetDirectoryName(dir);
            }
            return null;
        }

        private void InsertCodeFromAnswer()
        {
            string code = FirstCodeBlock(_lastAnswer);
            if (code == null) return;
            code = CryRules.FillGuids(code);
            if (!code.EndsWith("\n")) code += "\n";
            InsertCode(code);
        }

        // =========================================================
        //  File handling
        // =========================================================
        private const string FileFilter =
            "Code files (*.cpp;*.h;*.hpp;*.cs;*.lua;*.js;*.html;*.css)|*.cpp;*.h;*.hpp;*.cs;*.lua;*.csproj;*.js;*.mjs;*.html;*.htm;*.css|Text files (*.txt)|*.txt|All files (*.*)|*.*";

        private enum OpenWhere { NewTab, CurrentTab, Cancel }

        /// <summary>File > Open: asks whether the file goes in a new tab or replaces the current one.</summary>
        private void OpenDialog()
        {
            using var dlg = new OpenFileDialog { Filter = FileFilter, Multiselect = true };
            if (_currentFile != null) dlg.InitialDirectory = Path.GetDirectoryName(_currentFile);
            if (dlg.ShowDialog(this) != DialogResult.OK) return;

            // files that are already open: just go to their tab
            var fresh = new List<string>();
            foreach (var f in dlg.FileNames)
            {
                var open = FindDoc(f);
                if (open != null) open.Activate();
                else fresh.Add(f);
            }
            if (fresh.Count == 0) return;

            // an empty untitled tab is simply reused; otherwise ask
            var where = _activeDoc == null || _activeDoc.IsBlank ? OpenWhere.CurrentTab : AskWhereToOpen(fresh[0], fresh.Count);
            if (where == OpenWhere.Cancel) return;

            int first = 0;
            if (where == OpenWhere.CurrentTab && _activeDoc != null)
            {
                if (!ConfirmDiscard(_activeDoc)) return;
                LoadInto(_activeDoc, fresh[0]);
                first = 1;
            }
            for (int i = first; i < fresh.Count; i++) OpenInNewTab(fresh[i]);
        }

        private OpenWhere AskWhereToOpen(string path, int count)
        {
            var newBtn = new TaskDialogButton("New tab");
            var curBtn = new TaskDialogButton("Current tab");
            var page = new TaskDialogPage
            {
                Caption = "Open",
                Heading = "Open " + Path.GetFileName(path),
                Text = "In a new tab, or in the current tab (replaces " + _activeDoc.DisplayName + ")?" +
                       (count > 1 ? $"\n\nThe other {count - 1} file(s) open in new tabs." : ""),
                AllowCancel = true,
            };
            page.Buttons.Add(newBtn);
            page.Buttons.Add(curBtn);
            page.Buttons.Add(TaskDialogButton.Cancel);
            page.DefaultButton = newBtn;
            var r = TaskDialog.ShowDialog(this, page);
            return r == newBtn ? OpenWhere.NewTab : r == curBtn ? OpenWhere.CurrentTab : OpenWhere.Cancel;
        }

        /// <summary>
        /// Opens a file in its own tab (goes to its tab if it's already open; reuses an empty untitled tab).
        /// Used by the command line, "Save as .h + .cpp" and the open dialog.
        /// </summary>
        public void OpenFile(string path)
        {
            if (!_layoutReady) { _pendingOpen.Add(path); return; }   // started with a file: opened once the window is up
            var open = FindDoc(path);
            if (open != null) { open.Activate(); return; }
            if (_activeDoc != null && _activeDoc.IsBlank) LoadInto(_activeDoc, path);
            else OpenInNewTab(path);
        }

        private void OpenInNewTab(string path)
        {
            var doc = NewDocument();
            if (!LoadInto(doc, path)) doc.Close();
        }

        private bool LoadInto(EditorDoc doc, string path)
        {
            try
            {
                string text = File.ReadAllText(path);
                if (_aiTargetDoc == doc) { ClearTarget(); _aiApplyBtn.Enabled = false; }   // the code that answer was about is gone
                doc.Editor.Text = text;
                doc.Editor.EmptyUndoBuffer();
                doc.Editor.SetSavePoint();
                doc.FilePath = path;
                ConfigureLanguage(doc.Editor, path);
                doc.Dirty = false;
                doc.UpdateTab();
                doc.Activate();
                SwitchTo(doc);
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "Could not open file:\n" + ex.Message, "Open", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private bool Save(EditorDoc doc = null)
        {
            doc ??= _activeDoc;
            if (doc == null) return false;
            if (doc.FilePath == null) return SaveAs(doc);
            return WriteTo(doc, doc.FilePath);
        }

        private bool SaveAs(EditorDoc doc = null)
        {
            doc ??= _activeDoc;
            if (doc == null) return false;
            using var dlg = new SaveFileDialog { Filter = FileFilter, DefaultExt = "cpp", FileName = doc.FilePath != null ? Path.GetFileName(doc.FilePath) : "untitled.cpp" };
            if (doc.FilePath != null) dlg.InitialDirectory = Path.GetDirectoryName(doc.FilePath);
            if (dlg.ShowDialog(this) != DialogResult.OK) return false;
            if (!WriteTo(doc, dlg.FileName)) return false;
            doc.FilePath = dlg.FileName;
            doc.UpdateTab();
            if (doc == _activeDoc) UpdateTitle();
            return true;
        }

        /// <summary>File > Save all tabs: every tab with unsaved changes (untitled ones ask for a name).</summary>
        private void SaveAllTabs()
        {
            foreach (var d in _docs.ToList())
            {
                if (!d.Dirty) continue;
                if (d.FilePath == null) d.Activate();
                if (!Save(d)) return;   // cancelled: stop here
            }
        }

        private bool WriteTo(EditorDoc doc, string path)
        {
            while (true)
            {
                try
                {
                    // File is marked read-only -> offer to clear the flag (Notepad++ does the same)
                    if (File.Exists(path) && File.GetAttributes(path).HasFlag(FileAttributes.ReadOnly))
                    {
                        var r = MessageBox.Show(this,
                            Path.GetFileName(path) + " is marked Read-only in Windows, so it can't be saved.\n\n" +
                            "Remove the Read-only flag and save?",
                            "Save", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                        if (r != DialogResult.Yes) { ShowSaveStatus("Not saved (read-only)", Color.Red); return false; }
                        File.SetAttributes(path, File.GetAttributes(path) & ~FileAttributes.ReadOnly);
                    }

                    // keep a BOM only if the original file had one
                    bool hadBom = false;
                    if (File.Exists(path))
                    {
                        using var fs = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
                        var b = new byte[3];
                        hadBom = fs.Read(b, 0, 3) == 3 && b[0] == 0xEF && b[1] == 0xBB && b[2] == 0xBF;
                    }

                    File.WriteAllText(path, doc.Editor.Text, new System.Text.UTF8Encoding(hadBom));
                    doc.Editor.SetSavePoint();
                    doc.Dirty = false;
                    doc.UpdateTab();
                    if (doc == _activeDoc) UpdateTitle();
                    ShowSaveStatus("Saved " + Path.GetFileName(path) + " " + DateTime.Now.ToString("h:mm:ss tt"), Color.Green);
                    if (string.Equals(Path.GetFullPath(path), Path.GetFullPath(CheckRules.FilePath), StringComparison.OrdinalIgnoreCase))
                    {
                        _ = CheckRules.Rules;   // re-read now
                        ShowSaveStatus(CheckRules.LoadErrors.Length > 0 ? "Saved - some check rules have a broken regex (AI tab)" : "Saved - check rules updated",
                                       CheckRules.LoadErrors.Length > 0 ? Color.Red : Color.Green);
                        if (CheckRules.LoadErrors.Length > 0) AiWrite("Check rules with a broken regex (skipped):\n" + CheckRules.LoadErrors + "\n\n", Color.Red, false);
                    }
                    return true;
                }
                catch (Exception ex)
                {
                    string why = ex is IOException
                        ? "Another program has the file open and locked (Visual Studio, CMake, or the game/editor)."
                        : ex is UnauthorizedAccessException
                            ? "Windows denied access (folder permissions, or the file is protected)."
                            : "Unexpected error.";

                    var r = MessageBox.Show(this,
                        "Could not save " + Path.GetFileName(path) + "\n\n" + why + "\n\nDetails: " + ex.Message +
                        "\n\nRetry = try again (close the other program first)\nCancel = don't save",
                        "Save", MessageBoxButtons.RetryCancel, MessageBoxIcon.Error);
                    if (r != DialogResult.Retry) { ShowSaveStatus("Not saved", Color.Red); return false; }
                }
            }
        }

        private void ShowSaveStatus(string text, Color color)
        {
            _saveLabel.ForeColor = Look.Readable(color);
            _saveLabel.Text = text;
        }

        /// <summary>Returns true if it's OK to throw away this tab's text (asks to save unsaved changes).</summary>
        private bool ConfirmDiscard(EditorDoc doc = null)
        {
            doc ??= _activeDoc;
            if (doc == null || !doc.Dirty) return true;
            var r = MessageBox.Show(this, "Save changes to " + doc.DisplayName + "?", "CinderCode Forge",
                MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
            if (r == DialogResult.Cancel) return false;
            if (r == DialogResult.Yes) return Save(doc);
            return true;
        }

        private string DisplayName => _activeDoc?.DisplayName ?? "untitled";

        /// <summary>The version in the title bar (matches the zip: CppSnippetPad_52.zip = v52). Bump it with every new zip.</summary>
        public const string AppVersion = "114";

        private void UpdateTitle()
        {
            Text = (_dirty ? "*" : "") + DisplayName + " - CinderCode Forge  v" + AppVersion;
            _fileLabel.Text = _currentFile ?? "(not saved yet)";
            // what the AI is told about the code it gets
            _aiSendCodeBox.Text = "Send my code with the question" + (_currentFile != null ? $" (existing file: {DisplayName})" : " (new code)");
        }

        private const string ExistingMarker = "Here is my EXISTING file";

        // ---- attachments (Attach... next to Ask) ----
        private void PickAttachments()
        {
            using var dlg = new OpenFileDialog
            {
                Title = "Attach existing files (sent with every question until removed)",
                Multiselect = true,
                Filter = "Code files and pictures|*.h;*.hpp;*.cpp;*.c;*.inl;*.cs;*.csproj;*.lua;*.js;*.mjs;*.html;*.htm;*.css;*.txt;*.cmake;*.xml;*.json;*.md;" + PictureFiles.DialogPattern +
                         "|Code files (*.h;*.hpp;*.cpp;*.c;*.inl;*.cs;*.csproj;*.lua;*.js;*.mjs;*.html;*.htm;*.css;*.txt;*.cmake;*.xml;*.json;*.md)|*.h;*.hpp;*.cpp;*.c;*.inl;*.cs;*.csproj;*.lua;*.js;*.mjs;*.html;*.htm;*.css;*.txt;*.cmake;*.xml;*.json;*.md" +
                         "|Pictures (" + PictureFiles.DialogPattern + ")|" + PictureFiles.DialogPattern +
                         "|All files (*.*)|*.*",
            };
            if (_currentFile != null) dlg.InitialDirectory = Path.GetDirectoryName(_currentFile);
            if (dlg.ShowDialog(this) == DialogResult.OK) AttachFiles(dlg.FileNames);
        }

        private const int MaxAttachments = 20;

        private void AttachFiles(IEnumerable<string> paths)
        {
            int skipped = 0;
            foreach (var p in paths)
            {
                if (!File.Exists(p)) continue;   // folders are skipped
                if (_aiAttached.Any(a => string.Equals(a, p, StringComparison.OrdinalIgnoreCase))) continue;
                if (_aiAttached.Count >= MaxAttachments) { skipped++; continue; }
                _aiAttached.Add(p);
            }
            RefreshAttachRow();
            if (skipped > 0)
                MessageBox.Show(this, $"Up to {MaxAttachments} files can be attached. {skipped} file(s) were not added.",
                    "Attach", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void RefreshAttachRow()
        {
            // keep the "Send my code" / "Send all open tabs" checkboxes first, then one chip per attached file
            for (int i = _aiAttachRow.Controls.Count - 1; i >= 0; i--)
                if (_aiAttachRow.Controls[i] != _aiSendCodeBox && _aiAttachRow.Controls[i] != _aiSendTabsBox) { var c = _aiAttachRow.Controls[i]; _aiAttachRow.Controls.RemoveAt(i); c.Dispose(); }
            foreach (var path in _aiAttached.ToList())
            {
                bool picture = PictureFiles.IsPicture(path);
                var chip = new LinkLabel
                {
                    Text = (picture ? "picture: " : "") + Path.GetFileName(path) + " [x]",
                    AutoSize = true,
                    Margin = new Padding(3, 5, 6, 3),
                    LinkBehavior = LinkBehavior.HoverUnderline,
                };
                _aiTip.SetToolTip(chip, path + (picture
                    ? "\nSent as a picture with every question (Qwen4 with Picture input on). Click to remove."
                    : "\nSent as an EXISTING file with every question. Click to remove."));
                chip.LinkClicked += (s, e) => { _aiAttached.Remove(path); RefreshAttachRow(); };
                _aiAttachRow.Controls.Add(chip);
            }
            _aiAttachBtn.Text = _aiAttached.Count == 0 ? "Attach..." : $"Attach ({_aiAttached.Count})";
            if (_aiAttached.Count > 1)
            {
                var clear = new LinkLabel { Text = "remove all", AutoSize = true, Margin = new Padding(3, 5, 6, 3), LinkColor = Color.DimGray };
                clear.LinkClicked += (s, e) => { _aiAttached.Clear(); RefreshAttachRow(); };
                _aiAttachRow.Controls.Add(clear);
            }
        }

        /// <summary>
        /// "Send all open tabs": the code of every other open tab (with unsaved edits). Saved files go as EXISTING,
        /// untitled tabs as NEW. Same size budget as attachments; a tab that doesn't fit is named so the AI knows it exists.
        /// </summary>
        private string OpenTabsText()
        {
            if (!_aiSendTabsBox.Checked) return "";
            int budget = AiEngine.SelectedModel.ContextSize >= 16384 ? 16000 : 6000;   // characters for all other tabs
            var sb = new System.Text.StringBuilder();
            foreach (var d in _docs)
            {
                if (d == _activeDoc || d.IsDisposed || d.Editor.TextLength == 0) continue;
                string name = d.DisplayName;
                string text = d.Editor.Text.TrimEnd();
                if (text.Length > budget)
                {
                    sb.Append(d.FilePath != null
                        ? $"\n\n(My EXISTING file {name} is open in another tab but there was no room to send it. It exists: don't write a new one.)"
                        : $"\n\n(I have more NEW code open in a tab called {name}; there was no room to send it.)");
                    continue;
                }
                budget -= text.Length;
                if (d.FilePath != null)
                    sb.Append($"\n\nAlso my EXISTING file {name} (open in another tab{(d.Dirty ? ", with unsaved edits" : "")}; keep its names, structure and GUIDs; only change it if the question needs it):\n```cpp\n{text}\n```");
                else
                    sb.Append($"\n\nAlso my NEW code in another tab ({name}, not saved to a file yet):\n```cpp\n{text}\n```");
            }
            return sb.ToString();
        }

        // =========================================================
        //  EDIT FILE skill: the answer's SEARCH/REPLACE edits are applied to the EXISTING files
        //  that were sent with the question. All edits must match, or nothing is written.
        //  Preview (unless "skip preview" is ticked), a .bak copy, open tabs are changed in place (Ctrl+Z works) and saved.
        // =========================================================

        /// <summary>The EXISTING files whose text went out with this question (the only ones edits may change).</summary>
        private List<(string Name, string Path)> EditableFiles(string prompt)
        {
            var list = new List<(string Name, string Path)>();
            void Add(string path)
            {
                if (string.IsNullOrEmpty(path)) return;
                string n = Path.GetFileName(path);
                // "Here is my EXISTING file X (" / "Also my EXISTING file X (" = its text was sent (the "no room" notes don't count)
                if (!prompt.Contains("EXISTING file " + n + " (")) return;
                if (list.Any(x => string.Equals(x.Path, path, StringComparison.OrdinalIgnoreCase))) return;
                list.Add((n, path));
            }
            if (_activeDoc != null) Add(_activeDoc.FilePath);
            if (_currentFile != null)
            {
                string ext = Path.GetExtension(_currentFile).ToLowerInvariant();
                string[] partners = ext == ".cpp" || ext == ".c" ? new[] { ".h", ".hpp" } : ext == ".h" || ext == ".hpp" ? new[] { ".cpp" } : Array.Empty<string>();
                foreach (var pe in partners)
                {
                    string other = Path.ChangeExtension(_currentFile, pe);
                    if (File.Exists(other)) Add(other);
                }
            }
            foreach (var d in _docs) if (!d.IsDisposed) Add(d.FilePath);
            foreach (var a in _aiAttached) Add(a);
            foreach (var a in _aiAutoFound) Add(a);
            return list;
        }

        /// <summary>
        /// Names in the question that are a close (typo) match for an EXISTING file that went with it:
        /// "By "gravliftcomponent" I mean my GravityLiftComponent.h, GravityLiftComponent.cpp." Empty when none.
        /// </summary>
        private string TypoNote(string question, string prompt)
        {
            var cands = NameMatch.Candidates(question);
            var parts = new List<string>();
            foreach (var g in EditableFiles(prompt).GroupBy(x => Path.GetFileNameWithoutExtension(x.Name), StringComparer.OrdinalIgnoreCase))
            {
                string said = NameMatch.Find(cands, g.Key, out bool exact);
                if (said == null || exact) continue;
                parts.Add("by \"" + said + "\" I mean my " + string.Join(", ", g.Select(x => x.Name)));
            }
            if (parts.Count == 0) return "";
            string text = string.Join("; ", parts);
            return char.ToUpper(text[0]) + text.Substring(1) + ".";
        }

        /// <summary>
        /// "check cmakelists": are the EXISTING .h/.cpp sent with this question listed in their CMakeLists.txt?
        /// Writes the result in the AI tab, tells the AI (so it doesn't guess) and remembers the missing ones for after the answer.
        /// </summary>
        private void CheckCMakeForQuestion(string prompt)
        {
            var files = EditableFiles(prompt).Select(x => x.Path)
                .Where(f => Path.GetExtension(f).ToLowerInvariant() is ".h" or ".hpp" or ".cpp" or ".c" or ".inl").ToList();
            if (files.Count == 0 && EditableFiles(prompt).Any(x => CMakeChecker.IsCMakeFile(x.Name))) return;   // the CMakeLists itself is the subject: the checker covers it
            if (files.Count == 0)
            {
                AiWrite("(CMakeLists: no existing .h/.cpp files went with this question, so there's nothing to check. New files: ADD TO CMAKE after saving.)\n", Color.Gray, false);
                return;
            }
            string cmake = FindCMakeAbove(Path.GetDirectoryName(files[0]));
            if (cmake == null && File.Exists(CMakeHelper.SavedPath ?? "")) cmake = CMakeHelper.SavedPath;
            if (cmake == null) { AiWrite("(CMakeLists: couldn't find the CMakeLists.txt above " + Path.GetDirectoryName(files[0]) + ")\n", Color.Gray, false); return; }

            string text = File.ReadAllText(cmake).Replace('\\', '/');
            string dir = Path.GetDirectoryName(cmake);
            var listed = new List<string>();
            foreach (var f in files)
            {
                string rel = Path.GetRelativePath(dir, f).Replace('\\', '/');
                if (text.IndexOf("\"" + rel + "\"", StringComparison.OrdinalIgnoreCase) >= 0) listed.Add(Path.GetFileName(f));
                else _cmakeMissing.Add(f);
            }
            if (_cmakeMissing.Count == 0)
            {
                AiWrite("(CMakeLists: " + string.Join(", ", listed) + " are listed in " + cmake + " ✓)\n", Color.Green, false);
                _cmakeNote = "CMakeLists.txt: the app checked it, " + string.Join(", ", listed) + " are already listed. Don't write anything for CMakeLists.";
            }
            else
            {
                AiWrite("(CMakeLists: NOT listed in " + cmake + ": " + string.Join(", ", _cmakeMissing.Select(Path.GetFileName)) +
                        ". After the answer the app offers to add them.)\n", Color.FromArgb(170, 100, 0), false);
                _cmakeNote = "CMakeLists.txt: the app checked it and adds the missing files itself after your answer. Don't write anything for CMakeLists (no edits, no ADD TO CMAKE).";
            }
        }

        /// <summary>
        /// The game Components folder's .h/.cpp whose name the question uses ("GravityLiftComponent", "gravity lift",
        /// "door component"), not sent yet, as EXISTING files for the AI. Fills _aiAutoFound. Empty when none.
        /// A name counts when it's 8+ letters, or "component" is right next to it (so "the player jumps" doesn't send Player.cpp).
        /// </summary>
        private string FoundFilesText(string question, string prompt)
        {
            string folder = SaveTargets.Resolve("game/Components", out _);
            if (folder == null || !Directory.Exists(folder)) return "";

            var cands = NameMatch.Candidates(question);
            var hits = new List<string>();
            foreach (var g in Directory.GetFiles(folder)
                         .Where(f => Path.GetExtension(f).ToLowerInvariant() is ".h" or ".hpp" or ".cpp")
                         .GroupBy(f => Path.GetFileNameWithoutExtension(f), StringComparer.OrdinalIgnoreCase))
            {
                if (NameMatch.Find(cands, g.Key, out _) == null) continue;   // exact, or close (a typo)
                hits.AddRange(g.OrderBy(f => Path.GetExtension(f).ToLowerInvariant() == ".cpp" ? 1 : 0));   // .h first
                if (hits.Count >= 4) break;   // two components at most
            }

            int budget = AiEngine.SelectedModel.ContextSize >= 16384 ? 16000 : 6000;
            var sb = new System.Text.StringBuilder();
            foreach (var path in hits)
            {
                string name = Path.GetFileName(path);
                if (prompt.Contains("EXISTING file " + name + " (")) continue;   // already sent (open, partner, tab, attached)
                string text;
                try { text = File.ReadAllText(path).TrimEnd(); } catch { continue; }
                if (text.Length > budget)
                {
                    sb.Append($"\n\n(My EXISTING file {name} is in my game Components folder but too big to send. It exists: don't write a new one.)");
                    continue;
                }
                budget -= text.Length;
                _aiAutoFound.Add(path);
                sb.Append($"\n\nAlso my EXISTING file {name} (in my game Components folder; the question is about it. Keep its names, structure and GUIDs; change it only with edits):\n```cpp\n{text}\n```");
            }
            return sb.ToString();
        }

        private async Task ApplyFileEdits(CancellationToken token)
        {
            var edits = Edits.Parse(_lastAnswer);
            if (edits.Count == 0) return;
            var editable = _aiEditable ?? new List<(string Name, string Path)>();
            var problems = new List<string>();

            // edits with no file name: fine when only one file was sent
            foreach (var e in edits.Where(x => x.File == null))
            {
                if (editable.Count == 1) e.File = editable[0].Name;
                else problems.Add("edit " + e.Number + " doesn't say which file it is for (no EDIT FILE: line)");
            }

            CryRules.SignatureChanges.Clear();
            var work = new List<(string Name, string Path, EditorDoc Doc, bool Crlf, Edits.FileResult Result)>();
            foreach (var g in edits.Where(x => x.File != null).GroupBy(x => x.File, StringComparer.OrdinalIgnoreCase))
            {
                var target = editable.FirstOrDefault(x => string.Equals(x.Name, g.Key, StringComparison.OrdinalIgnoreCase));
                if (target.Path == null)
                {
                    problems.Add(g.Key + " wasn't sent with the question, so it can't be edited (open it in a tab or Attach it, then ask again)");
                    continue;
                }
                var doc = FindDoc(target.Path);
                string text;
                try { text = doc != null ? doc.Editor.Text : File.ReadAllText(target.Path); }
                catch (Exception ex) { problems.Add(g.Key + ": couldn't read it (" + ex.Message + ")"); continue; }
                bool crlf = text.Contains("\r\n");
                var r = Edits.Apply(target.Name, text.Replace("\r\n", "\n"), g);
                r.After = CMakeChecker.IsCMakeFile(target.Name) ? CMakeChecker.SnapEnding(r.After)   // the real ending, tabs and all
                                                                : CryRules.FillGuids(r.After);   // {NEW-GUID} -> a real one, your GUIDs stay
                foreach (var f in r.Failed) problems.Add(g.Key + ", " + f);
                work.Add((target.Name, target.Path, doc, crlf, r));
            }

            if (CryRules.SignatureChanges.Count > 0 && problems.Count == 0)
                AiWrite("New GUID for " + string.Join(", ", CryRules.SignatureChanges) + ": its parameters or return type changed (guide 4b.2). " +
                        "Graphs that used the old node must put the node in again.\n", Color.FromArgb(120, 90, 0), false);
            if (problems.Count > 0)
            {
                AiWrite("File edits NOT done (nothing was changed):\n  " + string.Join("\n  ", problems) + "\n" +
                        "Ask again (\"the SEARCH lines must be copied exactly from my file\"), or make the change by hand.\n\n", Color.FromArgb(170, 100, 0), false);
                return;
            }
            work = work.Where(w => w.Result.After != w.Result.Before).ToList();
            if (work.Count == 0) { AiWrite("File edits: nothing to change (the files already look like that).\n\n", Color.Gray, false); return; }

            // checks: only mistakes the edits ADDED (the file may already have had some).
            // New mistakes -> the AI gets ONE round to fix them (with edits on the edited text); still broken -> nothing is written.
            // Old mistakes the file already had (and still has) go into the fix round too; only NEW ones block the write.
            var remaining = new List<string>();
            var folders = work.GroupBy(w => w.Name, StringComparer.OrdinalIgnoreCase)
                              .ToDictionary(g => g.Key, g => Path.GetDirectoryName(g.First().Path), StringComparer.OrdinalIgnoreCase);
            if (!CMakeEditsOk(work.Select(w => (w.Name, w.Result)).ToList())) return;
            var added = EditAddedMistakes(work.Select(w => (w.Name, w.Result.Before)).ToList(), work.Select(w => (w.Name, w.Result.After)).ToList(), remaining, folders);
            if (added.Count > 0 || remaining.Count > 0)
            {
                if (added.Count > 0)
                    AiWrite("Check after the edits found new mistakes:\n  " + string.Join("\n  ", added.Take(10)) + "\n", Color.FromArgb(170, 100, 0), false);
                if (remaining.Count > 0)
                    AiWrite("Mistakes your files already had are still there:\n  " + string.Join("\n  ", remaining.Take(10)) + "\n", Color.FromArgb(170, 100, 0), false);
                if (added.Count > 0 && (!_aiSelfCheckBox.Checked || token.IsCancellationRequested))
                {
                    AiWrite("File edits NOT done (nothing was changed): they would leave these mistakes in your files.\n\n", Color.FromArgb(170, 100, 0), false);
                    return;
                }
                bool fixedOk = false;
                if (_aiSelfCheckBox.Checked && !token.IsCancellationRequested)
                {
                    AiWrite("Asking the AI to fix just these...\n", Color.FromArgb(170, 100, 0), false);
                    var snapshot = work.Select(w => w.Result.After).ToList();
                    fixedOk = await FixEditedFiles(work.Select(w => (w.Name, w.Result)).ToList(), added.Concat(remaining).ToList(), token);
                    if (fixedOk)
                    {
                        remaining.Clear();
                        added = EditAddedMistakes(work.Select(w => (w.Name, w.Result.Before)).ToList(), work.Select(w => (w.Name, w.Result.After)).ToList(), remaining, folders);
                        if (!CMakeEditsOk(work.Select(w => (w.Name, w.Result)).ToList())) return;
                    }
                    else
                    {
                        // fix round didn't work out: back to the edits as they were (old mistakes stay old)
                        for (int i = 0; i < work.Count; i++) work[i].Result.After = snapshot[i];
                    }
                }
                if (added.Count > 0)
                {
                    AiWrite("File edits NOT done (nothing was changed): " +
                            (fixedOk ? "still mistakes after the fix:\n  " + string.Join("\n  ", added.Take(10)) : "the fix didn't work out.") +
                            "\nAsk again, or make the change by hand.\n\n", Color.FromArgb(170, 100, 0), false);
                    return;
                }
                if (remaining.Count > 0)
                    AiWrite("Still there from before (the files ARE written, fix these next):\n  " + string.Join("\n  ", remaining.Take(10)) + "\n", Color.FromArgb(170, 100, 0), false);
                else
                    AiWrite("Fixed: the check is clean now.\n", Color.Green, false);
            }

            // preview each file
            if (!_aiSkipPreviewBox.Checked)
            {
                foreach (var w in work)
                {
                    string head = "EDIT FILE: " + w.Path + "  (" + w.Result.Applied + " change" + (w.Result.Applied == 1 ? "" : "s") + ", a .bak copy is kept)";
                    if (!ConfirmApply(w.Result.Before, w.Result.After, false, head))
                    {
                        AiWrite("File edits cancelled: nothing was changed.\n\n", Color.Gray, false);
                        return;
                    }
                }
            }

            // write: .bak first, then the file (an open tab is changed in place and saved)
            var done = new List<string>();
            foreach (var w in work)
            {
                string after = w.Crlf ? w.Result.After.Replace("\n", "\r\n") : w.Result.After;
                try
                {
                    if (File.Exists(w.Path)) File.Copy(w.Path, w.Path + ".bak", true);
                    var doc = w.Doc != null && !w.Doc.IsDisposed && _docs.Contains(w.Doc) ? w.Doc : FindDoc(w.Path);
                    if (doc != null)
                    {
                        var ed = doc.Editor;
                        ed.BeginUndoAction();
                        ed.TargetStart = 0;
                        ed.TargetEnd = ed.TextLength;
                        ed.ReplaceTarget(after);
                        ed.EndUndoAction();
                        if (!WriteTo(doc, w.Path)) { problems.Add(w.Name + ": changed in its tab but not saved"); continue; }
                    }
                    else
                    {
                        bool hadBom = false;
                        using (var fs = new FileStream(w.Path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete))
                        {
                            var b = new byte[3];
                            hadBom = fs.Read(b, 0, 3) == 3 && b[0] == 0xEF && b[1] == 0xBB && b[2] == 0xBF;
                        }
                        File.WriteAllText(w.Path, after, new System.Text.UTF8Encoding(hadBom));
                    }
                    done.Add(w.Name + " (" + w.Result.Applied + ")");
                }
                catch (Exception ex) { problems.Add(w.Name + ": " + ex.Message); }
            }
            if (done.Count > 0)
                AiWrite("Edited " + string.Join(", ", done) + ". Old versions saved as .bak next to them" +
                        (work.Any(w => FindDoc(w.Path) != null) ? "; in an open tab Ctrl+Z undoes it (then save)" : "") + ".\n\n", Color.Green, false);
            if (problems.Count > 0)
                AiWrite("Some edits were not saved:\n  " + string.Join("\n  ", problems) + "\n\n", Color.Red, false);
        }

        /// <summary>
        /// CMakeLists.txt edits may only add or remove file lines ("Components/X.cpp"), and only a few removed unless the
        /// question says remove/delete. Writes why in the AI tab and returns false when an edit goes further.
        /// </summary>
        private bool CMakeEditsOk(List<(string Name, Edits.FileResult Result)> files)
        {
            var problems = new List<string>();
            foreach (var f in files.Where(x => CMakeChecker.IsCMakeFile(x.Name)))
                foreach (var p in CMakeChecker.EditProblems(f.Result.Before, f.Result.After, _lastQuestion))
                    problems.Add(f.Name + ": " + p);
            if (problems.Count == 0) return true;
            AiWrite("File edits NOT done (nothing was changed): CMakeLists.txt edits may only add or remove file lines\n" +
                    "(or replace a broken ending with EXACTLY the real ending from the guide).\n  " +
                    string.Join("\n  ", problems.Take(8)) + "\n\n", Color.FromArgb(170, 100, 0), false);
            return false;
        }

        /// <summary>
        /// One fix round for edits that left mistakes: the AI sees the files as they are NOW and answers with edits again.
        /// On success every Result.After is updated (all or nothing) and true is returned.
        /// </summary>
        private async Task<bool> FixEditedFiles(List<(string Name, Edits.FileResult Result)> files, List<string> mistakes, CancellationToken token)
        {
            var prompt = new System.Text.StringBuilder();
            prompt.Append("You changed my files with edits, but the result has these mistakes (the compiler or the CRYENGINE 5.7 editor will reject them):\n");
            foreach (var m in mistakes) prompt.Append(m).Append('\n');
            prompt.Append("\nFix ONLY these mistakes. Answer with EDIT FILE edits on the files as they are NOW (below): the SEARCH lines copied exactly from this text. " +
                          "Keep everything else the same, every GUID too. Then one short line saying what you fixed.\n\n");
            prompt.Append(Edits.Guide).Append('\n');
            foreach (var f in files)
                prompt.Append("\nMy file ").Append(f.Name).Append(" NOW:\n```cpp\n").Append(f.Result.After.TrimEnd()).Append("\n```\n");

            BeginAiRound("AI (fixing): ", "edit fix");
            _aiStatus.Text = "Fixing the edits...";
            var fix = new System.Text.StringBuilder();
            bool done = false;
            try
            {
                string q = prompt.ToString();
                AiLog.Prompt(_thinkRound, q);
                await Task.Run(async () =>
                {
                    await foreach (var piece in _ai.AskAsync(q, null, null, token))
                    {
                        fix.Append(piece);
                        OnUi(new Action(() => AiAnswerPiece(piece)));
                    }
                });
                done = !_ai.LastAnswerHitLimit;
            }
            catch (OperationCanceledException) { AiWrite("  [stopped]", Color.Gray, false); }
            catch (Exception ex) { AiWrite("\n[AI error: " + ex.Message + "]", Color.Red, false); }
            await Task.Yield();   // let the streamed pieces reach the window first
            AiWrite("\n\n", Color.Black, false);
            if (!done) return false;

            var edits = Edits.Parse(fix.ToString());
            if (edits.Count == 0) { AiWrite("(the fix had no edits in it)\n", Color.Gray, false); return false; }
            foreach (var e in edits.Where(x => x.File == null))
                if (files.Count == 1) e.File = files[0].Name;

            var results = new Dictionary<string, Edits.FileResult>(StringComparer.OrdinalIgnoreCase);
            foreach (var g in edits.Where(x => x.File != null).GroupBy(x => x.File, StringComparer.OrdinalIgnoreCase))
            {
                var target = files.FirstOrDefault(x => string.Equals(x.Name, g.Key, StringComparison.OrdinalIgnoreCase));
                if (target.Result == null) { AiWrite("(the fix edits " + g.Key + ", which isn't one of the files)\n", Color.Gray, false); return false; }
                var r = Edits.Apply(target.Name, target.Result.After, g);
                if (r.Failed.Count > 0) { AiWrite("(fix: " + g.Key + ", " + string.Join("; ", r.Failed) + ")\n", Color.Gray, false); return false; }
                results[target.Name] = r;
            }
            if (edits.Any(x => x.File == null)) { AiWrite("(a fix edit doesn't say which file it is for)\n", Color.Gray, false); return false; }

            foreach (var f in files)
                if (results.TryGetValue(f.Name, out var r))
                {
                    f.Result.After = CMakeChecker.IsCMakeFile(f.Name) ? CMakeChecker.SnapEnding(r.After) : CryRules.FillGuids(r.After);
                    f.Result.Applied += r.Applied;
                }
            return true;
        }

        private static bool IsCppName(string name) =>
            Path.GetExtension(name ?? "").ToLowerInvariant() is ".h" or ".hpp" or ".cpp" or ".c" or ".cc" or ".inl";

        /// <summary>Errors in the edited files that weren't there before (line numbers ignored when comparing).</summary>
        /// <param name="remaining">filled with the mistakes that were already there before and are still there</param>
        private List<string> EditAddedMistakes(List<(string Name, string Code)> before, List<(string Name, string Code)> after, List<string> remaining = null,
                                               Dictionary<string, string> folders = null)
        {
            List<string> All(List<(string Name, string Code)> files) => FileMistakes(files, folders);
            string Key(string m) => System.Text.RegularExpressions.Regex.Replace(m, @" line \d+: ", ": ");
            var old = All(before).Select(Key).GroupBy(k => k).ToDictionary(g => g.Key, g => g.Count());
            var result = new List<string>();
            foreach (var m in All(after))
            {
                string k = Key(m);
                if (old.TryGetValue(k, out int n) && n > 0)
                {
                    old[k] = n - 1;
                    // a project rule the file already broke (no Enabled, no Set node) is not the AI's job in this edit
                    if (!CryChecker.IsProjectRule(m)) remaining?.Add(m);
                    continue;
                }
                result.Add(m);
            }
            return result;
        }

        /// <summary>The errors (C++, and CRYENGINE when that mode is on) in these files: "Name line N: message".</summary>
        /// <param name="folders">file name -> its folder (a CMakeLists.txt needs it to look for the files it lists)</param>
        private List<string> FileMistakes(List<(string Name, string Code)> files, Dictionary<string, string> folders = null)
        {
            var list = new List<string>();
            foreach (var f in files.Where(x => CMakeChecker.IsCMakeFile(x.Name)))
            {
                string folder = null;
                folders?.TryGetValue(f.Name, out folder);
                foreach (var p in CMakeChecker.Check(f.Code, folder).Where(x => x.Kind == ProblemKind.Error))
                    list.Add(f.Name + " line " + (p.Line + 1) + ": " + p.Message + " (CMake)");
            }
            files = files.Where(f => IsCppName(f.Name)).ToList();   // the C++ / CRYENGINE checks only on C++ files
            foreach (var f in files)
                foreach (var p in CodeChecker.Check(f.Code).Where(x => x.Kind == ProblemKind.Error && !x.Message.Contains("GUID")))
                    list.Add(f.Name + " line " + (p.Line + 1) + ": " + p.Message);
            if (_aiCryModeBox.Checked && files.Count > 0)
            {
                var src = files.Select(f => new CryChecker.SourceFile { Name = f.Name, Code = f.Code }).ToList();
                foreach (var f in CryChecker.Check(src).Where(x => x.Problem.Kind == ProblemKind.Error))
                    list.Add(src[f.File].Name + " line " + (f.Problem.Line + 1) + ": " + f.Problem.Message + " (CRYENGINE)");
            }
            return list.Distinct().ToList();
        }

        // =========================================================
        //  Skills: the action lines in an answer, done by the app
        // =========================================================
        /// <summary>The answer with its code blanked out, so action lines are only found in the text around the code.</summary>
        private static string ProseOnly(string answer)
        {
            string t = (answer ?? "").Replace("\r\n", "\n");
            var sb = new System.Text.StringBuilder(t);
            foreach (var sp in CodeBlockSpans(t, includeEdits: true))
                for (int i = sp.Start; i < sp.Start + sp.Length && i < sb.Length; i++)
                    if (sb[i] != '\n') sb[i] = ' ';
            return sb.ToString();
        }

        /// <summary>
        /// After an answer: FOLDER / SAVE FILES ("save" in the question too) / MAKE FOLDER / OPEN FILE / ADD TO CMAKE.
        /// Done automatically; an existing file is never replaced without asking (the Save files dialog opens instead).
        /// </summary>
        private void RunSkills(string question)
        {
            var acts = Skills.Parse(ProseOnly(_lastAnswer));
            bool save = acts.SaveFiles || SaveTargets.AsksToSave(question);
            if (!save && !acts.Any && SaveTargets.PathFromQuestion(question) == null) return;

            var notes = new List<string>();
            var done = new List<string>();
            string folderName = SaveTargets.FolderFromAnswer(_lastAnswer) ?? _lastAnswerFolderName;
            string problem = "the answer has no FOLDER: line";
            string folder = folderName == null ? null : SaveTargets.Resolve(folderName, out problem);

            // a full path typed in the question ("save the files to D:\Cryengine code\components") wins, and is made if missing
            string typed = SaveTargets.PathFromQuestion(question);
            if (typed != null)
            {
                try
                {
                    if (!Directory.Exists(typed)) { Directory.CreateDirectory(typed); done.Add("made folder " + typed); }
                    folder = typed;
                    folderName = typed;
                    save = true;
                }
                catch (Exception ex)
                {
                    notes.Add("couldn't use " + typed + ": " + ex.Message);
                    typed = null;
                }
            }

            // MAKE FOLDER
            foreach (var sub in acts.MakeFolders)
            {
                if (folder == null) { notes.Add("folder " + sub + " not made: " + problem); continue; }
                if (!SafeRelative(sub)) { notes.Add("folder \"" + sub + "\" skipped (must be a plain folder inside " + folderName + ")"); continue; }
                try
                {
                    Directory.CreateDirectory(Path.Combine(folder, sub.Replace('/', Path.DirectorySeparatorChar)));
                    done.Add("made folder " + folderName + "/" + sub);
                }
                catch (Exception ex) { notes.Add("folder " + sub + ": " + ex.Message); }
            }
            if (done.Count > 0) AiWrite("Done: " + string.Join(", ", done) + "\n", Color.Green, false);

            // SAVE FILES (writes its own "Saved ..." line, or opens the dialog when a file exists / has no name)
            var saved = save ? AutoSaveAnswer(typed) : new List<string>();

            // OPEN FILE
            foreach (var name in acts.OpenFiles)
            {
                if (folder == null || !SafeRelative(name)) { notes.Add("couldn't open " + name + (folder == null ? ": " + problem : "")); continue; }
                string path = Path.Combine(folder, name.Replace('/', Path.DirectorySeparatorChar));
                if (!File.Exists(path))
                {
                    // the model may give just the file name of something saved in a sub folder
                    path = saved.FirstOrDefault(x => string.Equals(Path.GetFileName(x), Path.GetFileName(name), StringComparison.OrdinalIgnoreCase));
                }
                if (path != null && File.Exists(path)) OpenFile(path);
                else notes.Add(name + " is not saved yet, so it wasn't opened");
            }

            // ADD TO CMAKE (shows what it adds; a backup of CMakeLists.txt is made first)
            if (acts.AddToCMake)
            {
                var files = saved.Where(IsCodeFile).ToList();
                if (files.Count == 0 && folder != null)
                    files = AnswerFiles().Where(f => SafeRelative(f.Name))
                                         .Select(f => Path.Combine(folder, f.Name.Replace('/', Path.DirectorySeparatorChar)))
                                         .Where(f => IsCodeFile(f) && File.Exists(f)).ToList();
                if (files.Count > 0) AddToCMake(files);
                else notes.Add("nothing added to CMakeLists.txt: save the files first");
            }

            if (notes.Count > 0) AiWrite("Actions: " + string.Join("; ", notes) + "\n\n", Color.FromArgb(170, 100, 0), false);
        }

        private static bool IsCodeFile(string path)
        {
            string ext = Path.GetExtension(path ?? "").ToLowerInvariant();
            return ext is ".h" or ".hpp" or ".cpp" or ".c" or ".inl";
        }

        // =========================================================
        //  Name rules: fix what the model still named wrong
        // =========================================================
        /// <param name="sentText">everything sent with the question: a class / plugin already in YOUR code is never renamed</param>
        private void ApplyNameRules(NamePlan plan, string sentText)
        {
            string text = (_lastAnswer ?? "").Replace("\r\n", "\n");
            if (CodeBlockSpans(text).Count == 0) return;

            // the answer works on something that already exists in your files: leave its names alone
            sentText ??= "";
            var existingClass = System.Text.RegularExpressions.Regex.Match(text, plan.IsPlugin
                ? @"CryEditorPlugin\(\s*([A-Za-z_]\w*)"
                : @"\bclass\s+([A-Za-z_]\w*)\s+(?:final\s*)?:\s*public\s+(?:Schematyc::)?IEntityComponent\b");
            if (existingClass.Success && existingClass.Groups[1].Value != (plan.IsPlugin ? plan.Folder : plan.ClassName) &&
                System.Text.RegularExpressions.Regex.IsMatch(sentText, (plan.IsPlugin ? @"CryEditorPlugin\(\s*" : @"\b(?:class|struct)\s+") +
                    System.Text.RegularExpressions.Regex.Escape(existingClass.Groups[1].Value) + @"\b"))
            {
                AiWrite("Name rules: left the names alone - " + existingClass.Groups[1].Value + " is already in your code.\n\n", Color.Gray, false);
                return;
            }
            var changes = new List<string>();
            const System.Text.RegularExpressions.RegexOptions ic = System.Text.RegularExpressions.RegexOptions.None;

            if (plan.IsPlugin)
            {
                // the plugin name lives in three places: FOLDER, CryEditorPlugin(Name ...) and Name_EXPORTS
                var t = System.Text.RegularExpressions.Regex.Match(text, @"CryEditorPlugin\(\s*([A-Za-z_]\w*)", ic);
                if (t.Success && t.Groups[1].Value != plan.Folder)
                {
                    string old = t.Groups[1].Value;
                    text = System.Text.RegularExpressions.Regex.Replace(text, @"CryEditorPlugin\(\s*" + System.Text.RegularExpressions.Regex.Escape(old) + @"\b", "CryEditorPlugin(" + plan.Folder);
                    changes.Add("CMake target " + old + " -> " + plan.Folder);
                }
                var x = System.Text.RegularExpressions.Regex.Match(text, @"\b([A-Za-z_]\w*?)_EXPORTS\b", ic);
                if (x.Success && x.Groups[1].Value != plan.Folder)
                {
                    string old = x.Groups[1].Value;
                    text = System.Text.RegularExpressions.Regex.Replace(text, @"\b" + System.Text.RegularExpressions.Regex.Escape(old) + @"_EXPORTS\b", plan.Folder + "_EXPORTS");
                    changes.Add(old + "_EXPORTS -> " + plan.Folder + "_EXPORTS");
                }
                if (SaveTargets.FolderFromAnswer(text) != plan.Folder)
                {
                    text = SaveTargets.SetFolder(text, plan.Folder);
                    changes.Add("FOLDER: " + plan.Folder);
                }
            }
            else
            {
                // class name (only when the answer has exactly one component class)
                var classes = System.Text.RegularExpressions.Regex.Matches(text,
                    @"\bclass\s+([A-Za-z_]\w*)\s+(?:final\s*)?:\s*public\s+(?:Schematyc::)?IEntityComponent\b", ic);
                if (classes.Count == 1 && classes[0].Groups[1].Value != plan.ClassName)
                {
                    string old = classes[0].Groups[1].Value;
                    text = NameRules.ReplaceName(text, old, plan.ClassName);
                    changes.Add(old + " -> " + plan.ClassName);
                }
                // register function
                var regs = System.Text.RegularExpressions.Regex.Matches(text, @"CRY_STATIC_AUTO_REGISTER_FUNCTION\(\s*&\s*([A-Za-z_]\w*)\s*\)", ic);
                if (regs.Count == 1 && regs[0].Groups[1].Value != "Register" + plan.FileBase)
                {
                    string old = regs[0].Groups[1].Value;
                    text = NameRules.ReplaceName(text, old, "Register" + plan.FileBase);
                    changes.Add(old + " -> Register" + plan.FileBase);
                }
                // file names: the block that declares the class is the .h, the one that uses it with StdAfx/registration is the .cpp
                var inserts = new List<(int pos, string line)>();
                var renames = new List<(string oldName, string newName)>();
                string declRx = @"\bclass\s+" + System.Text.RegularExpressions.Regex.Escape(plan.ClassName) + @"\b[^;{]*\{";
                foreach (var sp in CodeBlockSpans(text))
                {
                    if (!IsCppBlock(sp.Lang, sp.Code)) continue;
                    bool isHeader = System.Text.RegularExpressions.Regex.IsMatch(sp.Code, declRx);
                    bool isCpp = !isHeader && sp.Code.Contains(plan.ClassName) &&
                                 (sp.Code.Contains("StdAfx.h") || sp.Code.Contains("SCHEMATYC_MAKE_ENV_COMPONENT") || sp.Code.Contains(plan.ClassName + "::"));
                    if (!isHeader && !isCpp) continue;
                    string want = plan.FileBase + (isHeader ? ".h" : ".cpp");
                    string have = BlockFileName(sp.Code);
                    if (have == null) inserts.Add((sp.Start, "// " + want + "\n"));
                    else if (!string.Equals(have, want, StringComparison.OrdinalIgnoreCase) && !renames.Any(r => r.oldName == have)) renames.Add((have, want));
                }
                foreach (var ins in inserts.OrderByDescending(i => i.pos))
                {
                    text = text.Insert(ins.pos, ins.line);
                    changes.Add("named " + ins.line.Substring(3).Trim());
                }
                foreach (var r in renames)
                {
                    text = NameRules.ReplaceName(text, r.oldName, r.newName);   // also fixes #include "Old.h"
                    changes.Add(r.oldName + " -> " + r.newName);
                }
                string f = SaveTargets.FolderFromAnswer(text);
                if (f == null || !f.StartsWith("game/Components", StringComparison.OrdinalIgnoreCase))
                {
                    text = SaveTargets.SetFolder(text, plan.Folder);
                    changes.Add("FOLDER: " + plan.Folder);
                }
            }

            _lastAnswer = text;
            if (changes.Count > 0)
                AiWrite("Name rules fixed: " + string.Join(", ", changes) + ". Apply / Insert / Save use the fixed names.\n\n", Color.FromArgb(0, 110, 110), false);
        }

        /// <summary>The attached pictures that still exist (sent as images, not text).</summary>
        private List<string> AttachedPictures() =>
            _aiAttached.Where(p => PictureFiles.IsPicture(p) && File.Exists(p)).ToList();

        /// <summary>The question asks about a picture ("this screenshot", "what's in the image", "look at the picture").</summary>
        private static bool IsPictureQuestion(string q) =>
            !string.IsNullOrWhiteSpace(q) && System.Text.RegularExpressions.Regex.IsMatch(q,
                @"\b(screen ?shot|(this|the|my|attached|that|these) (picture|pic|image|photo|screen ?shot)s?)\b" +
                @"|\b(look at|see|check) (the |this |my )?(picture|pic|image|photo|attachment)\b" +
                @"|\bwhat('?s| is| does) (in|on|this) (the |this )?(picture|pic|image|photo|screen)\b",
                System.Text.RegularExpressions.RegexOptions.IgnoreCase);

        /// <summary>Why attached pictures can't be seen right now (null = they can).</summary>
        private string PicturesBlockedReason()
        {
            if (!_ai.UsingServer) return "only Qwen4 (runs in llama-server) can look at pictures; pick it in the model list";
            if (_ai.Server.HasVision) return null;
            if (!LlamaServer.PictureInput) return "Picture input is off: tick it in AI > llama-server (Qwen4)...";
            return "no vision file (mmproj*.gguf) was found: use Download vision file in AI > llama-server (Qwen4)...";
        }

        /// <summary>The attached files, read fresh from disk, as EXISTING files for the AI (within a size budget).</summary>
        private string AttachedText()
        {
            if (_aiAttached.Count == 0) return "";
            int budget = AiEngine.SelectedModel.ContextSize >= 16384 ? 16000 : 6000;   // characters for all attachments
            var sb = new System.Text.StringBuilder();
            foreach (var path in _aiAttached)
            {
                string name = Path.GetFileName(path);
                if (_currentFile != null && string.Equals(path, _currentFile, StringComparison.OrdinalIgnoreCase)) continue;   // already sent as the open file
                if (_aiSendTabsBox.Checked && FindDoc(path) != null) continue;   // sent from its tab (with unsaved edits)
                if (PictureFiles.IsPicture(path)) continue;   // pictures go as images (AskAi), never as text
                string text;
                try { text = File.ReadAllText(path).TrimEnd(); }
                catch { sb.Append($"\n\n(My attached file {name} could not be read.)"); continue; }
                if (text.Length > budget)
                {
                    // too big, or no room left after the files before it: say it exists so the AI doesn't invent it
                    sb.Append($"\n\n(My EXISTING file {name} is attached but there was no room to send it. It exists: don't write a new one.)");
                    continue;
                }
                budget -= text.Length;
                sb.Append($"\n\nAlso my EXISTING file {name} (attached by me; keep its names, structure and GUIDs; only change it if the question needs it):\n```cpp\n{text}\n```");
            }
            return sb.ToString();
        }

        /// <summary>
        /// The open file's partner (X.cpp <-> X.h in the same folder), sent as an EXISTING file for reference,
        /// so the AI knows it exists (doesn't write a new one) and its GUIDs are kept. Empty when there is none.
        /// </summary>
        private string PartnerFileText()
        {
            if (_currentFile == null) return "";
            string ext = Path.GetExtension(_currentFile).ToLowerInvariant();
            string[] partners = ext == ".cpp" || ext == ".c" ? new[] { ".h", ".hpp" }
                              : ext == ".h" || ext == ".hpp" ? new[] { ".cpp" }
                              : Array.Empty<string>();
            foreach (var pe in partners)
            {
                string other = Path.ChangeExtension(_currentFile, pe);
                if (!File.Exists(other)) continue;
                if (_aiSendTabsBox.Checked && FindDoc(other) != null) return "";   // sent from its tab (with unsaved edits)
                if (_aiAttached.Any(a => string.Equals(a, other, StringComparison.OrdinalIgnoreCase))) return "";   // already attached
                try
                {
                    string text = File.ReadAllText(other);
                    if (text.Length > 8000) return $"\n\n(My existing file {Path.GetFileName(other)} is next to it but too big to send. It exists: don't write a new one.)";
                    return $"\n\nAlso my EXISTING file {Path.GetFileName(other)} (same folder, for reference; only change it if the problem is in it):\n```cpp\n{text.TrimEnd()}\n```";
                }
                catch { return ""; }
            }
            return "";
        }

        /// <summary>
        /// The line in front of the code sent to the AI. A file opened from (or saved to) disk is EXISTING:
        /// the AI must keep its GUIDs and structure. Untitled code is NEW: it may be written fresh.
        /// </summary>
        private string CodeHeader()
        {
            if (_currentFile != null)
                return ExistingMarker + " " + Path.GetFileName(_currentFile) + " (opened from disk" + (_dirty ? ", with unsaved edits" : "") +
                       "). Keep its names, structure and GUIDs; change only what the question asks:";
            return "Here is my NEW code (not saved to a file yet):";
        }

        /// <summary>Joins the KnowledgeBase text for this question onto the rules string. Never throws.</summary>
        private string AddKnowledge(string rules, string shownQuestion, string prompt)
        {
            bool deep = KnowledgeBase.WantsDeep(shownQuestion, _lastAnswer)
                        || _aiDeepReasoningBox.Checked;

            string knowledge = "";
            try { knowledge = KnowledgeBase.Lookup(shownQuestion, prompt, deep); } catch { }

            if (knowledge.Length > 0)
                rules = rules == null ? knowledge : rules + "\n\n" + knowledge;

            return rules;
        }

        private void PickKnowledgeFolder()
        {
            using var dlg = new FolderBrowserDialog
            {
                Description = "Knowledge folder (Markdown articles for the AI fallback)",
                UseDescriptionForTitle = true,
                ShowNewFolderButton = true,
            };
            if (KnowledgeBase.Folder != null && Directory.Exists(KnowledgeBase.Folder))
                dlg.SelectedPath = KnowledgeBase.Folder;
            if (dlg.ShowDialog(this) != DialogResult.OK) return;
            KnowledgeBase.Folder = dlg.SelectedPath;
            MessageBox.Show(this, KnowledgeBase.Info(), "Knowledge");
        }

        private bool _knowledgeAgeSaid;      // said once per run of the app

        private void OpenKnowledgeFolder()
        {
            if (KnowledgeBase.Folder == null || !Directory.Exists(KnowledgeBase.Folder))
            {
                PickKnowledgeFolder();
                return;
            }
            try { System.Diagnostics.Process.Start("explorer.exe", KnowledgeBase.Folder); } catch { }
        }

        /// <summary>Flat menu and status bar, instead of the old XP gradient.</summary>
        private sealed class FlatMenuColors : ProfessionalColorTable
        {
            static readonly Color Bar = Look.Card;
            static readonly Color Hover = Color.FromArgb(50, 56, 64);
            static readonly Color Press = Color.FromArgb(64, 70, 80);
            static readonly Color Line = Color.FromArgb(50, 54, 60);

            public override Color MenuStripGradientBegin => Bar;
            public override Color MenuStripGradientEnd => Bar;
            public override Color ToolStripGradientBegin => Bar;
            public override Color ToolStripGradientMiddle => Bar;
            public override Color ToolStripGradientEnd => Bar;
            public override Color ToolStripBorder => Line;
            public override Color MenuBorder => Line;
            public override Color MenuItemBorder => Hover;
            public override Color MenuItemSelected => Hover;
            public override Color MenuItemSelectedGradientBegin => Hover;
            public override Color MenuItemSelectedGradientEnd => Hover;
            public override Color MenuItemPressedGradientBegin => Press;
            public override Color MenuItemPressedGradientMiddle => Press;
            public override Color MenuItemPressedGradientEnd => Press;
            public override Color ImageMarginGradientBegin => Color.FromArgb(36, 40, 46);
            public override Color ImageMarginGradientMiddle => Color.FromArgb(36, 40, 46);
            public override Color ImageMarginGradientEnd => Color.FromArgb(36, 40, 46);
            public override Color SeparatorDark => Line;
            public override Color SeparatorLight => Line;
            public override Color ToolStripDropDownBackground => Color.FromArgb(36, 40, 46);
            public override Color StatusStripGradientBegin => CinderTheme.Window;
            public override Color StatusStripGradientEnd => CinderTheme.Window;
            public override Color CheckBackground => Hover;
            public override Color CheckSelectedBackground => Press;
            public override Color CheckPressedBackground => Press;
            public override Color ButtonSelectedHighlight => Hover;
            public override Color ButtonSelectedBorder => Color.FromArgb(90, 140, 190);
            public override Color ButtonPressedHighlight => Press;
            public override Color ButtonPressedBorder => Color.FromArgb(90, 140, 190);
            public override Color ButtonCheckedHighlight => Hover;
            public override Color ButtonCheckedHighlightBorder => Color.FromArgb(90, 140, 190);
        }
    }

    /// <summary>Windows calls for the AI answer box (pause drawing, keep the scroll place).</summary>
    internal static class NativeAi
    {
        public const int WM_SETREDRAW = 0x000B, EM_GETSCROLLPOS = 0x04DD, EM_SETSCROLLPOS = 0x04DE;
        public const int SB_VERT = 1;
        public const uint SIF_ALL = 0x17;

        [System.Runtime.InteropServices.StructLayout(System.Runtime.InteropServices.LayoutKind.Sequential)]
        public struct POINT { public int X, Y; }

        [System.Runtime.InteropServices.StructLayout(System.Runtime.InteropServices.LayoutKind.Sequential)]
        public struct SCROLLINFO { public uint cbSize, fMask; public int nMin, nMax; public uint nPage; public int nPos, nTrackPos; }

        [System.Runtime.InteropServices.DllImport("user32.dll")]
        public static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, IntPtr lParam);

        [System.Runtime.InteropServices.DllImport("user32.dll")]
        public static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, ref POINT lParam);

        [System.Runtime.InteropServices.DllImport("user32.dll")]
        [return: System.Runtime.InteropServices.MarshalAs(System.Runtime.InteropServices.UnmanagedType.Bool)]
        public static extern bool GetScrollInfo(IntPtr hWnd, int nBar, ref SCROLLINFO lpsi);
    }
}

// CinderCode Forge - Copyright (C) 2026 Gform
// SPDX-License-Identifier: GPL-3.0-or-later. Additional terms (keep the credit, mark changes): see NOTICE.md
using System.Drawing;
using WeifenLuo.WinFormsUI.Docking;

namespace CppSnippetPad
{
    /// <summary>The colours of the window around the editor: tabs, panel titles, side strips. Visual Studio's dark theme with CinderCode's colours.</summary>
    internal sealed class CinderTheme : VS2015DarkTheme
    {
        public static readonly Color Window = Color.FromArgb(18, 21, 26);       // behind the tabs
        public static readonly Color Tab = Color.FromArgb(36, 41, 51);          // the tab you work in, panel titles
        public static readonly Color Hover = Color.FromArgb(45, 51, 63);

        public CinderTheme()
        {
            var p = ColorPalette;
            p.MainWindowActive.Background = Window;
            foreach (var t in new[] { p.TabSelectedActive, p.TabSelectedInactive })
            {
                t.Background = Tab;
                t.Text = Look.Text;
                t.Button = Look.Muted;
            }
            p.TabUnselected.Background = Window;
            p.TabUnselected.Text = Look.Muted;
            p.TabUnselectedHovered.Background = Hover;
            p.TabUnselectedHovered.Text = Look.Text;
            p.TabUnselectedHovered.Button = Look.Muted;
            foreach (var t in new[] { p.ToolWindowTabSelectedActive, p.ToolWindowTabSelectedInactive })
            {
                t.Background = Tab;
                t.Text = Look.Text;
            }
            p.ToolWindowTabUnselected.Background = Window;
            p.ToolWindowTabUnselected.Text = Look.Muted;
            p.ToolWindowTabUnselectedHovered.Background = Hover;
            p.ToolWindowTabUnselectedHovered.Text = Look.Text;
            foreach (var c in new[] { p.ToolWindowCaptionActive, p.ToolWindowCaptionInactive })
            {
                c.Background = c.Grip = Tab;            // the row of dots goes away in the title's own colour
                c.Text = Look.Text;
                c.Button = Look.Muted;
            }
            p.ToolWindowCaptionInactive.Text = Look.Muted;
            foreach (var b in new[] { p.OverflowButtonHovered, p.OverflowButtonPressed, p.TabButtonSelectedActiveHovered, p.TabButtonSelectedActivePressed,
                                      p.TabButtonSelectedInactiveHovered, p.TabButtonSelectedInactivePressed, p.TabButtonUnselectedTabHoveredButtonHovered,
                                      p.TabButtonUnselectedTabHoveredButtonPressed, p.ToolWindowCaptionButtonActiveHovered, p.ToolWindowCaptionButtonPressed,
                                      p.ToolWindowCaptionButtonInactiveHovered })
            {
                b.Background = b.Border = Look.Line;
                b.Glyph = Color.White;
            }
            p.OverflowButtonDefault.Glyph = Look.Muted;
            p.ToolWindowBorder = Color.FromArgb(44, 50, 61);
            p.ToolWindowSeparator = Window;
            p.AutoHideStripDefault.Background = Window;
            p.AutoHideStripDefault.Border = Look.Line;
            p.AutoHideStripDefault.Text = Look.Muted;
            p.AutoHideStripHovered.Background = Window;
            p.AutoHideStripHovered.Border = Look.Orange;
            p.AutoHideStripHovered.Text = Look.Text;

            // the little button pictures were drawn with the old colours: draw them again
            try { ImageService = (IImageService)Activator.CreateInstance(ImageService.GetType(), this); }
            catch { /* the old pictures stay: they are light grey, that works too */ }
            Extender.DockPaneStripFactory = new MarkedStrips(Extender.DockPaneStripFactory);
        }

        /// <summary>The ordinary tab rows, with an orange line on top of the tab you work in.</summary>
        private sealed class MarkedStrips : DockPanelExtender.IDockPaneStripFactory
        {
            private readonly DockPanelExtender.IDockPaneStripFactory _inner;
            public MarkedStrips(DockPanelExtender.IDockPaneStripFactory inner) => _inner = inner;

            public DockPaneStripBase CreateDockPaneStrip(DockPane pane)
            {
                var strip = _inner.CreateDockPaneStrip(pane);
                var line = new TopLine { BackColor = Look.Orange, Visible = false };
                strip.Controls.Add(line);
                bool asked = false;
                strip.Paint += (s, e) =>
                {
                    // the tabs get their places while the row is painted: look right after that
                    if (asked || !strip.IsHandleCreated) return;
                    asked = true;
                    strip.BeginInvoke(new Action(() => { asked = false; Place(strip, pane, line); }));
                };
                return strip;
            }

            private static void Place(DockPaneStripBase strip, DockPane pane, Control line)
            {
                try
                {
                    if (strip.IsDisposed || pane.IsDisposed) return;
                    int at = pane.Appearance == DockPane.AppearanceStyle.Document && pane.ActiveContent != null ? pane.DisplayingContents.IndexOf(pane.ActiveContent) : -1;
                    if (at < 0 || at >= strip.AccessibilityObject.GetChildCount()) { line.Visible = false; return; }
                    var tab = strip.RectangleToClient(strip.AccessibilityObject.GetChild(at).Bounds);
                    var want = new Rectangle(tab.X, 0, tab.Width, 2);
                    want.Intersect(strip.ClientRectangle);
                    if (line.Bounds != want) line.Bounds = want;
                    line.Visible = want.Width > 0;
                    line.BringToFront();
                }
                catch { line.Visible = false; }   // only decoration
            }

            /// <summary>Two orange pixels that let the mouse through to the tab.</summary>
            private sealed class TopLine : Control
            {
                protected override void WndProc(ref Message m)
                {
                    if (m.Msg == 0x84) { m.Result = new IntPtr(-1); return; }   // WM_NCHITTEST -> HTTRANSPARENT
                    base.WndProc(ref m);
                }
            }
        }
    }

    /// <summary>The colours of the code editor: dark (as designed) or the old white one (View > Dark editor).</summary>
    internal static class EditorLook
    {
        private static string File1 => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "CppSnippetPad", "editor-look.txt");

        public static bool Dark
        {
            get { try { return !File.Exists(File1) || File.ReadAllText(File1).Trim() != "light"; } catch { return true; } }
            set { try { Directory.CreateDirectory(Path.GetDirectoryName(File1)); File.WriteAllText(File1, value ? "dark" : "light"); } catch { } }
        }

        public static readonly Color Back = Color.FromArgb(21, 23, 29);
        public static readonly Color Margin = Color.FromArgb(29, 33, 40);
        public static readonly Color Keyword = Color.FromArgb(226, 150, 74);
        public static readonly Color Type = Color.FromArgb(78, 201, 176);
        public static readonly Color Function = Color.FromArgb(97, 175, 239);
        public static readonly Color Number = Color.FromArgb(188, 140, 232);
        public static readonly Color Text = Color.FromArgb(214, 145, 115);
        public static readonly Color Comment = Color.FromArgb(106, 153, 105);
        public static readonly Color Directive = Color.FromArgb(198, 134, 192);
        public const int TypeMark = 11, FunctionMark = 12;      // indicators that colour names (8, 9, 10 are the checker's squiggles)

        private static string DarkFont => _font ??= Has("Cascadia Mono") ? "Cascadia Mono" : "Consolas";
        private static string _font;
        private static bool Has(string name) { try { using var f = new FontFamily(name); return f.Name == name; } catch { return false; } }

        /// <summary>Fonts and colours of one editor. Everything else (language, keys, checks) is set in MainForm.SetupEditor.</summary>
        public static void Apply(ScintillaNET.Scintilla ed)
        {
            bool dark = Dark;
            var cpp = ed.Styles;
            ed.StyleResetDefault();
            var basic = cpp[ScintillaNET.Style.Default];
            basic.Font = dark ? DarkFont : "Consolas";
            basic.Size = dark && DarkFont != "Consolas" ? 10 : 11;
            basic.ForeColor = dark ? Look.Text : Color.Black;
            basic.BackColor = dark ? Back : Color.White;
            ed.StyleClearAll();
            ed.CaretForeColor = dark ? Color.White : Color.Black;

            void Set(int style, Color darkColor, Color light, bool boldInLight = false)
            {
                cpp[style].ForeColor = dark ? darkColor : light;
                cpp[style].Bold = !dark && boldInLight;
            }
            Set(ScintillaNET.Style.Cpp.Comment, Comment, Color.FromArgb(0, 128, 0));
            Set(ScintillaNET.Style.Cpp.CommentLine, Comment, Color.FromArgb(0, 128, 0));
            Set(ScintillaNET.Style.Cpp.CommentDoc, Comment, Color.FromArgb(0, 128, 128));
            Set(ScintillaNET.Style.Cpp.Number, Number, Color.FromArgb(255, 128, 0));
            Set(ScintillaNET.Style.Cpp.Word, Keyword, Color.FromArgb(0, 0, 255), true);
            Set(ScintillaNET.Style.Cpp.Word2, Type, Color.FromArgb(128, 0, 255));
            Set(ScintillaNET.Style.Cpp.String, Text, Color.FromArgb(128, 128, 128));
            Set(ScintillaNET.Style.Cpp.Character, Text, Color.FromArgb(128, 128, 128));
            Set(ScintillaNET.Style.Cpp.Preprocessor, Directive, Color.FromArgb(128, 64, 0));
            Set(ScintillaNET.Style.Cpp.Operator, Look.Text, Color.FromArgb(0, 0, 128), true);
            if (dark)
            {   // these stayed plain on white; on dark they would look like code
                Set(ScintillaNET.Style.Cpp.CommentLineDoc, Comment, Color.Black);
                Set(ScintillaNET.Style.Cpp.StringEol, Text, Color.Black);
                Set(ScintillaNET.Style.Cpp.Verbatim, Text, Color.Black);
            }

            cpp[ScintillaNET.Style.LineNumber].BackColor = dark ? Margin : Color.FromArgb(240, 240, 240);
            cpp[ScintillaNET.Style.LineNumber].ForeColor = dark ? Color.FromArgb(104, 113, 128) : Color.FromArgb(100, 100, 100);
            cpp[ScintillaNET.Style.IndentGuide].ForeColor = dark ? Color.FromArgb(52, 59, 71) : Color.FromArgb(200, 200, 200);
            ed.CaretLineBackColor = dark ? Color.FromArgb(31, 36, 45) : Color.FromArgb(232, 240, 254);
            cpp[ScintillaNET.Style.BraceLight].BackColor = dark ? Color.FromArgb(62, 78, 98) : Color.FromArgb(180, 255, 180);
            cpp[ScintillaNET.Style.BraceLight].ForeColor = dark ? Color.White : Color.Black;
            cpp[ScintillaNET.Style.BraceBad].ForeColor = dark ? Look.Red : Color.Red;
#pragma warning disable CS0618   // the newer property isn't in every 5.x version of the package
            ed.SetSelectionBackColor(true, dark ? Color.FromArgb(56, 74, 104) : Color.FromArgb(192, 192, 192));
#pragma warning restore CS0618

            // the empty strip next to the line numbers (for bookmarks, not used) would be a light bar on dark
            ed.Margins[1].Width = dark ? 0 : 16;
            ed.Margins.Left = dark ? 6 : 1;

            // tips over a squiggle
            cpp[ScintillaNET.Style.CallTip].Font = "Segoe UI";
            cpp[ScintillaNET.Style.CallTip].Size = 9;
            cpp[ScintillaNET.Style.CallTip].BackColor = dark ? Look.Card : Color.White;
            cpp[ScintillaNET.Style.CallTip].ForeColor = dark ? Look.Text : Color.FromArgb(64, 64, 64);
            ed.CallTipTabSize(32);                   // (this call also makes it use that style)

            foreach (var (mark, color) in new[] { (TypeMark, Type), (FunctionMark, Function) })
            {
                ed.Indicators[mark].Style = ScintillaNET.IndicatorStyle.TextFore;
                ed.Indicators[mark].ForeColor = color;
            }
        }

        /// <summary>
        /// Colours the names of types and functions in the lines on screen (dark look only): a moment after typing or scrolling, so it never
        /// gets in the way. Names in comments and strings are left alone.
        /// </summary>
        public static void ColourNames(ScintillaNET.Scintilla ed)
        {
            var wait = new System.Windows.Forms.Timer { Interval = 120 };
            string last = null;
            ed.UpdateUI += (s, e) => { if ((e.Change & (ScintillaNET.UpdateChange.Content | ScintillaNET.UpdateChange.VScroll)) != 0) { wait.Stop(); wait.Start(); } };
            ed.Resize += (s, e) => { wait.Stop(); wait.Start(); };
            ed.Disposed += (s, e) => wait.Dispose();
            wait.Tick += (s, e) =>
            {
                wait.Stop();
                if (ed.IsDisposed || !ed.IsHandleCreated || !ed.Visible) return;
                int first = Math.Max(0, ed.DocLineFromVisible(ed.FirstVisibleLine) - 5), end = Math.Min(ed.Lines.Count - 1, first + ed.LinesOnScreen + 15);
                int from = ed.Lines[first].Position, to = ed.Lines[end].EndPosition;
                if (to <= from || to - from > 60000) return;
                string text = ed.GetTextRange(from, to - from);
                // colouring counts as a change too: the same text at the same place is done already
                string key = Dark + "|" + from + "|" + text;
                if (key == last) return;
                last = key;
                int was = ed.IndicatorCurrent;
                try
                {
                    foreach (int mark in new[] { TypeMark, FunctionMark }) { ed.IndicatorCurrent = mark; ed.IndicatorClearRange(from, to - from); }
                    if (!Dark) return;
                    foreach (var h in CodeNames.Find(text))
                    {
                        // 11 = an ordinary name for the C++ / C# lexer and for the Lua one: not a keyword, comment or string
                        if (ed.GetStyleAt(from + h.Start) != ScintillaNET.Style.Cpp.Identifier) continue;
                        ed.IndicatorCurrent = h.IsType ? TypeMark : FunctionMark;
                        ed.IndicatorFillRange(from + h.Start, h.Length);
                    }
                }
                finally { ed.IndicatorCurrent = was; }
            };
        }
    }
}

// CinderCode Forge - Copyright (C) 2026 Gform
// SPDX-License-Identifier: GPL-3.0-or-later. Additional terms (keep the credit, mark changes): see NOTICE.md
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace CppSnippetPad
{
    /// <summary>The colours of the AI panel, and the little drawing it needs.</summary>
    internal static class Look
    {
        public static readonly Color Back = Color.FromArgb(22, 25, 31);        // the panel
        public static readonly Color Card = Color.FromArgb(31, 35, 43);        // cards and bars
        public static readonly Color Field = Color.FromArgb(26, 29, 36);       // text boxes
        public static readonly Color Line = Color.FromArgb(56, 63, 75);        // borders
        public static readonly Color Text = Color.FromArgb(224, 228, 233);
        public static readonly Color Muted = Color.FromArgb(150, 158, 169);
        public static readonly Color Orange = Color.FromArgb(236, 122, 32);
        public static readonly Color Green = Color.FromArgb(84, 200, 124);
        public static readonly Color Red = Color.FromArgb(226, 84, 76);
        public static readonly Color Quiet = Color.FromArgb(47, 53, 64);       // ordinary buttons

        public static Color Mix(Color a, Color b, double part) =>
            Color.FromArgb((int)(a.R + (b.R - a.R) * part), (int)(a.G + (b.G - a.G) * part), (int)(a.B + (b.B - a.B) * part));

        /// <summary>The chat is dark: dark greens, reds and browns that were chosen for a white box are made light enough to read.</summary>
        public static Color Readable(Color c)
        {
            if (c.ToArgb() == Color.Green.ToArgb()) return Green;
            if (c.ToArgb() == Color.Red.ToArgb()) return Red;
            double light = 0.3 * c.R + 0.59 * c.G + 0.11 * c.B;
            return light < 118 ? Mix(c, Color.White, Math.Min(0.6, (118 - light) / 160 + 0.12)) : c;
        }

        public static GraphicsPath Round(Rectangle r, int radius)
        {
            int d = Math.Max(1, Math.Min(radius * 2, Math.Min(r.Width, r.Height)));
            var p = new GraphicsPath();
            p.AddArc(r.X, r.Y, d, d, 180, 90);
            p.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            p.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            p.CloseFigure();
            return p;
        }

        public static void Box(Graphics g, Rectangle r, int radius, Color fill, Color? line = null)
        {
            if (r.Width < 3 || r.Height < 3) return;
            var old = g.SmoothingMode;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using (var p = Round(new Rectangle(r.X, r.Y, r.Width - 1, r.Height - 1), radius))
            {
                using (var b = new SolidBrush(fill)) g.FillPath(b, p);
                if (line != null) using (var pen = new Pen(line.Value)) g.DrawPath(pen, p);
            }
            g.SmoothingMode = old;
        }

        [System.Runtime.InteropServices.DllImport("uxtheme.dll", CharSet = System.Runtime.InteropServices.CharSet.Unicode)]
        private static extern int SetWindowTheme(IntPtr window, string app, string ids);

        /// <summary>Dark scroll bars where Windows has them (10 and 11); anywhere else the ordinary ones stay.</summary>
        public static void DarkScrollBars(Control c, bool dark)
        {
            try { if (c.IsHandleCreated) SetWindowTheme(c.Handle, dark ? "DarkMode_Explorer" : null, null); } catch { }
        }

        public const TextFormatFlags OneLine = TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix | TextFormatFlags.VerticalCenter;
        public const TextFormatFlags Lines = TextFormatFlags.WordBreak | TextFormatFlags.NoPrefix | TextFormatFlags.EndEllipsis;

        public static int Width(string text, Font f) => TextRenderer.MeasureText(text ?? "", f, new Size(int.MaxValue, 0), TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix).Width;
    }

    /// <summary>A flat button with round corners. Orange for the main action, red for Stop, grey for the rest; readable when it is off too.</summary>
    internal sealed class ForgeButton : Button
    {
        public enum Look3 { Quiet, Main, Danger }
        private bool _over, _down;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Look3 Kind { get; set; } = Look3.Quiet;

        public ForgeButton()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            Cursor = Cursors.Hand;
        }

        private string Shown => (Text ?? "").Replace("&&", "\u0001").Replace("&", "").Replace('\u0001', '&');

        public override Size GetPreferredSize(Size proposed) =>
            new(Math.Max(MinimumSize.Width, Look.Width(Shown, Font) + Font.Height * 3 / 2), Math.Max(MinimumSize.Height, Font.Height + 14));

        protected override void OnMouseEnter(EventArgs e) { _over = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { _over = _down = false; Invalidate(); base.OnMouseLeave(e); }
        protected override void OnMouseDown(MouseEventArgs e) { _down = true; Invalidate(); base.OnMouseDown(e); }
        protected override void OnMouseUp(MouseEventArgs e) { _down = false; Invalidate(); base.OnMouseUp(e); }
        protected override void OnTextChanged(EventArgs e) { base.OnTextChanged(e); Invalidate(); }
        protected override void OnEnabledChanged(EventArgs e) { base.OnEnabledChanged(e); Invalidate(); }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.Clear(Parent?.BackColor ?? Look.Back);
            Color fill = Kind == Look3.Main ? Look.Orange : Kind == Look3.Danger ? Color.FromArgb(142, 44, 42) : Look.Quiet;
            Color text = Color.White;
            if (!Enabled) { fill = Look.Mix(fill, Look.Card, Kind == Look3.Quiet ? 0.55 : 0.78); text = Color.FromArgb(118, 126, 138); }
            else if (_down) fill = Look.Mix(fill, Color.Black, 0.22);
            else if (_over) fill = Look.Mix(fill, Color.White, 0.12);
            var r = ClientRectangle;
            Look.Box(g, r, 5, fill, Kind == Look3.Quiet ? Look.Line : (Color?)null);
            if (Focused && ShowFocusCues) Look.Box(g, Rectangle.Inflate(r, -2, -2), 4, fill, Color.White);
            TextRenderer.DrawText(g, Shown, Font, r, text, Look.OneLine | TextFormatFlags.HorizontalCenter);
        }
    }

    /// <summary>A check box that is orange when it is on.</summary>
    internal sealed class ForgeCheck : CheckBox
    {
        private bool _over;

        public ForgeCheck()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            Cursor = Cursors.Hand;
        }

        private string Shown => (Text ?? "").Replace("&&", "\u0001").Replace("&", "").Replace('\u0001', '&');
        private int Side => Math.Max(13, Font.Height - 1);

        public override Size GetPreferredSize(Size proposed) => new(Side + 8 + Look.Width(Shown, Font), Math.Max(Side, Font.Height) + 6);

        protected override void OnMouseEnter(EventArgs e) { _over = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { _over = false; Invalidate(); base.OnMouseLeave(e); }
        protected override void OnCheckedChanged(EventArgs e) { base.OnCheckedChanged(e); Invalidate(); }
        protected override void OnEnabledChanged(EventArgs e) { base.OnEnabledChanged(e); Invalidate(); }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.Clear(Parent?.BackColor ?? Look.Back);
            int s = Side;
            var box = new Rectangle(0, (Height - s) / 2, s, s);
            Color on = Enabled ? Look.Orange : Look.Mix(Look.Orange, Look.Card, 0.6);
            Look.Box(g, box, 3, Checked ? on : Look.Field, Checked ? on : _over || Focused && ShowFocusCues ? Look.Muted : Look.Line);
            if (Checked)
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                using var pen = new Pen(Color.White, Math.Max(1.6f, s / 8f));
                g.DrawLines(pen, new[] { new PointF(box.X + s * 0.24f, box.Y + s * 0.5f), new PointF(box.X + s * 0.42f, box.Y + s * 0.69f), new PointF(box.X + s * 0.75f, box.Y + s * 0.29f) });
            }
            TextRenderer.DrawText(g, Shown, Font, new Rectangle(s + 5, 0, Math.Max(0, Width - s - 5), Height), Enabled ? Look.Text : Look.Muted, Look.OneLine);
        }
    }

    /// <summary>
    /// The status line as a pill with a coloured dot: green ready, orange working, red needs something, grey not loaded. It is still a Label:
    /// the rest of the app just sets its Text. The whole text is in the tooltip when it doesn't fit.
    /// </summary>
    internal sealed class StatusPill : Label
    {
        public StatusPill()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            AutoSize = false;
            Cursor = Cursors.Hand;
        }

        public static Color DotFor(string text)
        {
            string t = (text ?? "").ToLowerInvariant();
            if (t.StartsWith("ready")) return Look.Green;
            if (t.StartsWith("needs") || t.StartsWith("no file") || t.Contains("error") && !t.Contains("compiler error") || t.Contains("failed") || t.Contains("couldn't")) return Look.Red;
            if (t.Length == 0 || t.StartsWith("loads on") || t.StartsWith("chat cleared")) return Look.Muted;
            return Look.Orange;
        }

        private int Pad => Font.Height / 2 + 2;
        public int WantedWidth => Pad * 2 + Font.Height / 2 + 6 + Look.Width(Text, Font);

        protected override void OnTextChanged(EventArgs e) { base.OnTextChanged(e); Invalidate(); }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.Clear(Parent?.BackColor ?? Look.Back);
            int w = Math.Min(Width, WantedWidth), dot = Font.Height / 2;
            var r = new Rectangle(Width - w, 0, w, Height);   // sits at the right end
            Look.Box(g, r, Height / 2, Look.Field, Look.Line);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using (var b = new SolidBrush(DotFor(Text))) g.FillEllipse(b, r.X + Pad, (Height - dot) / 2f, dot, dot);
            int x = r.X + Pad + dot + 4;
            TextRenderer.DrawText(g, Text, Font, new Rectangle(x, 0, Math.Max(0, r.Right - x - Pad / 2), Height), Look.Text, Look.OneLine);
        }
    }

    /// <summary>The two tabs of the AI panel: Agent and Settings.</summary>
    internal sealed class ForgeTabs : Control
    {
        private readonly string[] _names;
        private int _over = -1;
        public event Action<int> Picked;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int Selected { get; private set; }

        public ForgeTabs(params string[] names)
        {
            _names = names;
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw | ControlStyles.Selectable, true);
            TabStop = true;
            Cursor = Cursors.Hand;
            AccessibleRole = AccessibleRole.PageTabList;
            AccessibleName = string.Join(", ", names);
        }

        private Font Bold => _bold ??= new Font(Font, FontStyle.Bold);
        private Font _bold;
        protected override void OnFontChanged(EventArgs e) { _bold?.Dispose(); _bold = null; base.OnFontChanged(e); }
        protected override void Dispose(bool disposing) { if (disposing) _bold?.Dispose(); base.Dispose(disposing); }

        private Rectangle TabAt(int i)
        {
            int x = 0;
            for (int k = 0; k < i; k++) x += Look.Width(_names[k], Bold) + Font.Height * 2;
            return new Rectangle(x, 0, Look.Width(_names[i], Bold) + Font.Height * 2, Height);
        }

        public int WantedWidth => TabAt(_names.Length - 1).Right;

        public void Pick(int i)
        {
            if (i < 0 || i >= _names.Length || i == Selected) return;
            Selected = i;
            Invalidate();
            Picked?.Invoke(i);
        }

        private int Hit(Point p) { for (int i = 0; i < _names.Length; i++) if (TabAt(i).Contains(p)) return i; return -1; }
        protected override void OnMouseMove(MouseEventArgs e) { int h = Hit(e.Location); if (h != _over) { _over = h; Invalidate(); } base.OnMouseMove(e); }
        protected override void OnMouseLeave(EventArgs e) { _over = -1; Invalidate(); base.OnMouseLeave(e); }
        protected override void OnMouseDown(MouseEventArgs e) { if (e.Button == MouseButtons.Left) Pick(Hit(e.Location)); base.OnMouseDown(e); }
        protected override bool IsInputKey(Keys k) => k is Keys.Left or Keys.Right || base.IsInputKey(k);
        protected override void OnKeyDown(KeyEventArgs e) { if (e.KeyCode == Keys.Left) Pick(Selected - 1); else if (e.KeyCode == Keys.Right) Pick(Selected + 1); base.OnKeyDown(e); }
        protected override void OnGotFocus(EventArgs e) { Invalidate(); base.OnGotFocus(e); }
        protected override void OnLostFocus(EventArgs e) { Invalidate(); base.OnLostFocus(e); }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.Clear(Parent?.BackColor ?? Look.Card);
            for (int i = 0; i < _names.Length; i++)
            {
                var r = TabAt(i);
                bool on = i == Selected;
                if (on) using (var b = new SolidBrush(Look.Mix(Look.Card, Look.Orange, 0.16))) g.FillRectangle(b, r);
                TextRenderer.DrawText(g, _names[i], on ? Bold : Font, r, on ? Look.Orange : _over == i ? Color.White : Look.Muted, Look.OneLine | TextFormatFlags.HorizontalCenter);
                if (on) using (var b = new SolidBrush(Look.Orange)) g.FillRectangle(b, r.X, r.Bottom - 2, r.Width, 2);
                if (on && Focused && ShowFocusCues) ControlPaint.DrawFocusRectangle(g, Rectangle.Inflate(r, -4, -4));
            }
        }
    }

    /// <summary>A panel with a thin round border around what is in it.</summary>
    internal class CardPanel : Panel
    {
        public CardPanel()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            BackColor = Look.Card;
            Padding = new Padding(1, 1, 1, 2);
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            e.Graphics.Clear(Parent?.BackColor ?? Look.Back);
            Look.Box(e.Graphics, ClientRectangle, 6, BackColor, Look.Line);
        }
    }

    /// <summary>Title line of the thinking card. A click folds the card; it is still a Label, so its Text is set as before.</summary>
    internal sealed class FoldTitle : Label
    {
        private bool _open = true;
        private string _extra = "";
        private Font _plain;

        public FoldTitle()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            AutoSize = false;
            Cursor = Cursors.Hand;
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool Open { get => _open; set { _open = value; Invalidate(); } }

        /// <summary>Shown after the title: "State 2: research".</summary>
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string Extra { get => _extra; set { if (_extra == value) return; _extra = value ?? ""; Invalidate(); } }

        protected override void OnTextChanged(EventArgs e) { base.OnTextChanged(e); Invalidate(); }
        protected override void Dispose(bool disposing) { if (disposing) _plain?.Dispose(); base.Dispose(disposing); }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.Clear(Look.Card);
            int s = Font.Height / 2, x = 9, y = (Height - s) / 2;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using (var b = new SolidBrush(Look.Muted))
                g.FillPolygon(b, _open ? new[] { new PointF(x, y + s * 0.15f), new PointF(x + s, y + s * 0.15f), new PointF(x + s / 2f, y + s * 0.9f) }
                                       : new[] { new PointF(x + s * 0.2f, y), new PointF(x + s * 0.95f, y + s / 2f), new PointF(x + s * 0.2f, y + s) });
            x += s + 7;
            int w = Math.Min(Look.Width(Text, Font), Math.Max(0, Width - x));
            TextRenderer.DrawText(g, Text, Font, new Rectangle(x, 0, w, Height), Look.Text, Look.OneLine);
            if (_extra.Length > 0)
                TextRenderer.DrawText(g, "\u2022  " + _extra, _plain ??= new Font(Font, FontStyle.Regular), new Rectangle(x + w + 2, 0, Math.Max(0, Width - x - w - 8), Height), Look.Muted, Look.OneLine);
        }
    }

    /// <summary>
    /// The card above the question box: what the app waits for, with buttons to answer it with one click ("A", "B", "Yes"), or what to do with
    /// the finished answer. The same text always stands in the chat too.
    /// </summary>
    internal sealed class StateCard : Control
    {
        private string _title = "", _body = "";
        /// <summary>There is something to show (Visible is also false while the whole panel is hidden).</summary>
        public bool On { get; private set; }
        private readonly List<ForgeButton> _buttons = new();
        private readonly ForgeButton _close = new() { Text = "\u00D7", AccessibleName = "Hide this card", TabStop = false };
        private Font _bold;

        public StateCard()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw | ControlStyles.ContainerControl, true);
            Visible = false;
            BackColor = Look.Card;
            _close.Click += (s, e) => Clear();
            Controls.Add(_close);
        }

        public void Set(string title, string body, params (string text, string tip, Action click)[] buttons)
        {
            foreach (var b in _buttons) { Controls.Remove(b); b.Dispose(); }
            _buttons.Clear();
            _title = title ?? "";
            _body = System.Text.RegularExpressions.Regex.Replace(body ?? "", @"\s+", " ").Trim();
            foreach (var (text, tip, click) in buttons)
            {
                var b = new ForgeButton { Text = text.Replace("&", "&&"), Font = Font, AccessibleDescription = tip, Kind = _buttons.Count == 0 && buttons.Length == 1 ? ForgeButton.Look3.Main : ForgeButton.Look3.Quiet };
                b.Click += (s, e) => click();
                _buttons.Add(b);
                Controls.Add(b);
            }
            AccessibleName = _title + ". " + _body;
            On = Visible = true;
            PerformLayout();
            Parent?.PerformLayout();
            Invalidate();
        }

        public void Clear()
        {
            if (!On) return;
            On = Visible = false;
            Parent?.PerformLayout();
        }

        private Font Bold => _bold ??= new Font(Font, FontStyle.Bold);
        protected override void OnFontChanged(EventArgs e) { _bold?.Dispose(); _bold = null; base.OnFontChanged(e); }
        protected override void Dispose(bool disposing) { if (disposing) _bold?.Dispose(); base.Dispose(disposing); }

        private const int Left0 = 14, Gap = 6;
        private int BodyHeight(int width) => _body.Length == 0 ? 0 : Math.Min(Font.Height * 3 + 2, TextRenderer.MeasureText(_body, Font, new Size(Math.Max(40, width - Left0 - 12), 0), TextFormatFlags.WordBreak | TextFormatFlags.NoPrefix).Height);

        /// <summary>Room for the buttons next to the text (the panel at the bottom of the window is wide and low).</summary>
        private int Beside(int width)
        {
            int all = _buttons.Sum(b => b.GetPreferredSize(Size.Empty).Width + Gap);
            return width >= 700 && all < width / 3 ? all + Font.Height + 14 : 0;
        }

        /// <summary>Puts the buttons in rows under the text, or on the right of it. Returns the height of it all.</summary>
        private int Place(int width, bool set)
        {
            int side = Beside(width);
            if (side > 0)
            {
                int high = Math.Max(8 + Font.Height + 2 + BodyHeight(width - side) + 9, _buttons.Count > 0 ? _buttons[0].GetPreferredSize(Size.Empty).Height + 14 : 0), at = width - side;
                if (set)
                    foreach (var b in _buttons)
                    {
                        var s = b.GetPreferredSize(Size.Empty);
                        b.SetBounds(at, (high - s.Height) / 2, s.Width, s.Height);
                        at += s.Width + Gap;
                    }
                return high;
            }
            int y = 8 + Font.Height + 2 + BodyHeight(width) + (_buttons.Count > 0 ? Gap : 0), x = Left0, h = 0;
            foreach (var b in _buttons)
            {
                var s = b.GetPreferredSize(Size.Empty);
                s.Width = Math.Min(s.Width, Math.Max(60, width - Left0 - 12));
                if (x > Left0 && x + s.Width > width - 10) { x = Left0; y += h + 4; }
                if (set) b.SetBounds(x, y, s.Width, s.Height);
                x += s.Width + Gap;
                h = s.Height;
            }
            return y + h + 9;
        }

        public override Size GetPreferredSize(Size p) => new(p.Width, Place(p.Width > 0 ? p.Width : Width, false));

        protected override void OnLayout(LayoutEventArgs e)
        {
            base.OnLayout(e);
            int s = Font.Height + 4;
            _close.SetBounds(Width - s - 6, 5, s, s);
            Place(Width, true);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.Clear(Parent?.BackColor ?? Look.Back);
            Look.Box(g, ClientRectangle, 5, BackColor, Look.Line);
            using (var b = new SolidBrush(Look.Orange)) g.FillRectangle(b, 0, 2, 3, Height - 4);
            TextRenderer.DrawText(g, _title, Bold, new Rectangle(Left0 - 3, 8, Width - Left0 - 30 - Beside(Width), Font.Height + 2), Look.Text, Look.OneLine);
            if (_body.Length > 0)
                TextRenderer.DrawText(g, _body, Font, new Rectangle(Left0 - 3, 8 + Font.Height + 2, Width - Left0 - 12 - Beside(Width), BodyHeight(Width - Beside(Width))), Look.Muted, Look.Lines);
        }
    }

    /// <summary>Puts what is in it under each other, each as wide as the panel and as high as it needs, and is itself as high as all of them.</summary>
    internal sealed class Stack : Panel
    {
        private bool _busy;
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int Space { get; set; } = 6;

        public Stack() { SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true); }

        /// <summary>A button in a row appears or goes, a row wraps: the rows under it move.</summary>
        protected override void OnControlAdded(ControlEventArgs e)
        {
            base.OnControlAdded(e);
            var c = e.Control;
            c.Layout += (s, a) =>
            {
                if (_busy || c.Width < 20) return;
                int h = c is FlowLayoutPanel { Controls.Count: 0 } ? 0 : c.GetPreferredSize(new Size(c.Width, 0)).Height;
                if (h != c.Height) PerformLayout();
            };
        }

        private int Run(int width, bool set)
        {
            int w = Math.Max(20, width - Padding.Horizontal), y = Padding.Top;
            bool any = false;
            foreach (Control c in Controls)
            {
                if (c is StateCard { On: false }) continue;
                int h = c.GetPreferredSize(new Size(w, 0)).Height;
                if (c is FlowLayoutPanel { Controls.Count: 0 }) { if (set) c.SetBounds(Padding.Left, y, w, 0); continue; }
                if (any) y += Space;
                if (set) c.SetBounds(Padding.Left, y, w, h);
                y += h;
                any = true;
            }
            return y + Padding.Bottom;
        }

        public override Size GetPreferredSize(Size p) => new(p.Width, Run(p.Width > 0 ? p.Width : Width, false));

        protected override void OnLayout(LayoutEventArgs e)
        {
            if (_busy) return;
            _busy = true;
            try
            {
                int h = Run(ClientSize.Width, true);
                if (Dock is DockStyle.Top or DockStyle.Bottom && Height != h) { Height = h; Run(ClientSize.Width, true); }
            }
            finally { _busy = false; }
        }
    }

    /// <summary>The question box with its buttons on the right.</summary>
    internal sealed class AskRow : Panel
    {
        private readonly TextBox _input;
        private readonly Control[] _buttons;

        public AskRow(TextBox input, params Control[] buttons)
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            _input = input;
            _buttons = buttons;
            input.BorderStyle = System.Windows.Forms.BorderStyle.None;
            input.BackColor = Look.Field;
            input.ForeColor = Look.Text;
            foreach (var b in buttons) b.TextChanged += (s, e) => PerformLayout();   // "Attach (2)"
            input.GotFocus += (s, e) => Invalidate();
            input.LostFocus += (s, e) => Invalidate();
            Controls.Add(input);
            Controls.AddRange(buttons);
        }

        private int RowHeight => Math.Max(_input.Font.Height + 14, 32);
        private int ButtonsWidth => _buttons.Sum(b => Math.Max(b.MinimumSize.Width, b.GetPreferredSize(Size.Empty).Width) + 6);
        /// <summary>No room for the question next to the buttons: they go under it.</summary>
        private bool Two(int width) => width - ButtonsWidth < 190;
        public override Size GetPreferredSize(Size p) => new(p.Width, Two(p.Width > 0 ? p.Width : Width) ? RowHeight * 2 + 6 : RowHeight);
        private Rectangle Field => new(0, 0, Two(Width) ? Width : Math.Max(40, Width - ButtonsWidth), RowHeight);

        protected override void OnLayout(LayoutEventArgs e)
        {
            var f = Field;
            _input.SetBounds(f.X + 9, f.Y + (f.Height - _input.PreferredHeight) / 2 + 1, f.Width - 18, _input.PreferredHeight);
            int x = Two(Width) ? 0 : f.Right + 6, y = Two(Width) ? RowHeight + 6 : 0;
            foreach (var b in _buttons)
            {
                int w = Math.Max(b.MinimumSize.Width, b.GetPreferredSize(Size.Empty).Width);
                b.SetBounds(x, y, w, RowHeight);
                x += w + 6;
            }
        }

        protected override void OnMouseDown(MouseEventArgs e) { if (Field.Contains(e.Location)) _input.Focus(); base.OnMouseDown(e); }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.Clear(Parent?.BackColor ?? Look.Back);
            Look.Box(e.Graphics, Field, 5, Look.Field, _input.Focused ? Look.Orange : Look.Line);
        }
    }

    /// <summary>
    /// How the AI panel is put together. It only places controls: MainForm makes them and says what they do.
    /// Agent tab: model + status, thinking card, chat, state card, question, answer buttons. Settings tab: everything that is set once.
    /// </summary>
    internal sealed class AiPanelView : Panel
    {
        public sealed class Parts
        {
            public ComboBox Model;
            public StatusPill Status;
            public FoldTitle ThinkTitle;
            public RichTextBox ThinkBox, Chat;
            public TextBox Input;
            public Control[] AskButtons;                 // right of the question
            public Control[] AnswerButtons;              // Apply, Insert...
            public Control[] QuestionChecks;             // Send my code...
            public FlowLayoutPanel Attached;
            /// <summary>Settings tab: group title, its controls in one wrapped row, and rows of a check box with its explanation.</summary>
            public (string title, Control[] row, (Control box, string text)[] checks)[] Settings;
        }

        public readonly ForgeTabs Tabs = new("Agent", "Settings");
        public readonly StateCard State = new();
        public readonly SplitContainer Split;
        private readonly Panel _header, _agent, _settings;
        private readonly CardPanel _think = new() { Dock = DockStyle.Fill };
        private readonly OneLine _on = new() { Cursor = Cursors.Hand };
        private readonly Parts _p;
        private readonly Stack _bottom, _groups;
        private int _openHeight = 116, _openWidth;       // the thinking card as the user set it: above the chat, or left of it
        private bool _folded, _fitting, _fits;

        public AiPanelView(Parts p, Font font)
        {
            _p = p;
            Font = font;
            Dock = DockStyle.Fill;
            BackColor = Look.Back;
            SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint, true);

            foreach (var b in p.AskButtons.Concat(p.AnswerButtons).OfType<ForgeButton>()) b.Font = new Font(font, FontStyle.Bold);

            // ---- header: tabs, model, what is on, status ----
            _header = new Panel { Dock = DockStyle.Top, BackColor = Look.Card, Height = 40 };
            p.Model.FlatStyle = FlatStyle.Flat;
            p.Model.DropDownWidth = 330;
            p.Model.BackColor = Look.Field;
            p.Model.ForeColor = Look.Text;
            _header.Controls.AddRange(new Control[] { Tabs, p.Model, _on, p.Status });
            _header.Layout += (s, e) => LayoutHeader();
            _on.Click += (s, e) => Tabs.Pick(1);
            p.Status.Click += (s, e) => Tabs.Pick(1);

            // ---- agent tab ----
            _agent = new Panel { Dock = DockStyle.Fill, BackColor = Look.Back };
            p.ThinkTitle.Dock = DockStyle.Top;
            p.ThinkTitle.Height = TitleHeight;
            p.ThinkTitle.Font = new Font(font, FontStyle.Bold);
            p.ThinkTitle.Click += (s, e) => Fold(!_folded);
            p.ThinkBox.Dock = DockStyle.Fill;
            p.ThinkBox.BorderStyle = System.Windows.Forms.BorderStyle.None;
            p.ThinkBox.BackColor = Look.Field;
            p.ThinkBox.ForeColor = Look.Muted;
            var inner = new Panel { Dock = DockStyle.Fill, Padding = new Padding(8, 0, 2, 4), BackColor = Look.Field };
            inner.Controls.Add(p.ThinkBox);
            _think.Controls.Add(inner);
            _think.Controls.Add(p.ThinkTitle);

            p.Chat.Dock = DockStyle.Fill;
            p.Chat.BorderStyle = System.Windows.Forms.BorderStyle.None;
            p.Chat.BackColor = Look.Back;
            p.Chat.ForeColor = Look.Text;

            Split = new SplitContainer
            {
                Dock = DockStyle.Fill,
                Orientation = Orientation.Horizontal,
                FixedPanel = FixedPanel.Panel1,     // the thinking card keeps its height when the panel is resized
                SplitterWidth = 6,
                BackColor = Look.Back,
            };
            Split.Panel1.BackColor = Split.Panel2.BackColor = Look.Back;
            Split.Panel1.Padding = new Padding(8, 8, 8, 0);
            Split.Panel2.Padding = new Padding(10, 2, 2, 0);
            Split.Panel1.Controls.Add(_think);
            Split.Panel2.Controls.Add(p.Chat);
            Split.SizeChanged += (s, e) => Fit();
            Split.SplitterMoved += (s, e) =>
            {
                if (_fitting || _folded || !_fits) return;   // moved by the user: that is how he wants it
                if (Split.Orientation == Orientation.Vertical) _openWidth = Split.SplitterDistance; else _openHeight = Split.SplitterDistance;
            };
            foreach (var box in new[] { p.ThinkBox, p.Chat }) box.HandleCreated += (s, e) => Look.DarkScrollBars(box, true);

            _bottom = new Stack { Dock = DockStyle.Bottom, BackColor = Look.Card, Padding = new Padding(8, 8, 8, 6), Space = 6 };
            State.Font = font;
            p.Attached.BackColor = Look.Card;
            var ask = new AskRow(p.Input, p.AskButtons);
            p.Attached.Dock = DockStyle.None;
            p.Attached.AutoSize = false;
            p.Attached.ControlAdded += (s, e) => _bottom.PerformLayout();
            p.Attached.ControlRemoved += (s, e) => _bottom.PerformLayout();
            _bottom.Controls.AddRange(new Control[] { State, p.Attached, ask, Row(p.AnswerButtons.Concat(p.QuestionChecks).ToArray()) });
            _agent.Controls.Add(Split);
            _agent.Controls.Add(_bottom);

            // ---- settings tab ----
            _settings = new Panel { Dock = DockStyle.Fill, BackColor = Look.Back, AutoScroll = true, Visible = false };
            _groups = new Stack { Dock = DockStyle.Top, BackColor = Look.Back, Padding = new Padding(8, 8, 8, 8), Space = 8 };
            foreach (var (title, row, boxes) in p.Settings)
            {
                var g = new Stack { BackColor = Look.Card, Padding = new Padding(12, 9, 12, 10), Space = 5 };
                g.Paint += (s, e) => { e.Graphics.Clear(Look.Back); Look.Box(e.Graphics, g.ClientRectangle, 6, Look.Card, Look.Line); };
                g.Controls.Add(new Wrapped { Text = title, Font = new Font(font, FontStyle.Bold), ForeColor = Look.Text, BackColor = Look.Card });
                if (row != null) g.Controls.Add(Row(row));
                foreach (var (box, text) in boxes ?? Array.Empty<(Control, string)>())
                {
                    g.Controls.Add(Row(box));
                    g.Controls.Add(new Wrapped { Text = text, ForeColor = Look.Muted, BackColor = Look.Card, Padding = new Padding(font.Height + 6, 0, 0, 4) });
                }
                _groups.Controls.Add(g);
            }
            _settings.Controls.Add(_groups);

            var line = new Panel { Dock = DockStyle.Top, Height = 1, BackColor = Look.Line };
            Controls.Add(_agent);
            Controls.Add(_settings);
            Controls.Add(line);
            Controls.Add(_header);
            Tabs.Picked += i => { _settings.Visible = i == 1; _agent.Visible = i == 0; (i == 1 ? _groups : _bottom).PerformLayout(); };
        }

        private int TitleHeight => Font.Height + 11;

        /// <summary>A label that wraps and is as high as its text.</summary>
        private sealed class Wrapped : Label
        {
            public Wrapped() { AutoSize = false; UseMnemonic = false; }
            public override Size GetPreferredSize(Size p) =>
                new(p.Width, TextRenderer.MeasureText(Text, Font, new Size(Math.Max(40, p.Width - Padding.Horizontal), 0), TextFormatFlags.WordBreak | TextFormatFlags.NoPrefix).Height + Padding.Vertical + 1);
        }

        /// <summary>Grey text on one line, cut off with ... when there is no room.</summary>
        private sealed class OneLine : Control
        {
            public OneLine() { SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true); }
            protected override void OnTextChanged(EventArgs e) { base.OnTextChanged(e); Invalidate(); }
            protected override void OnPaint(PaintEventArgs e)
            {
                e.Graphics.Clear(Parent?.BackColor ?? Look.Card);
                TextRenderer.DrawText(e.Graphics, Text, Font, ClientRectangle, Look.Muted, Look.OneLine);
            }
        }

        private static FlowLayoutPanel Row(params Control[] controls)
        {
            var row = new FlowLayoutPanel { AutoSize = false, WrapContents = true, BackColor = Look.Card, Margin = new Padding(0), Padding = new Padding(0) };
            foreach (var c in controls)
            {
                if (c is Label l) { l.ForeColor = Look.Muted; c.Margin = new Padding(0, 7, 4, 2); }
                else if (c is ForgeCheck) { c.AutoSize = true; c.Margin = new Padding(0, 6, 16, 1); }
                else if (c is ForgeButton b) { b.AutoSizeMode = AutoSizeMode.GrowAndShrink; b.AutoSize = true; b.Margin = new Padding(0, 1, 6, 3); }
                else if (c is NumericUpDown n) { n.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle; c.BackColor = Look.Field; c.ForeColor = Look.Text; c.Margin = new Padding(0, 4, 16, 2); }
                else c.Margin = new Padding(0, 1, 6, 1);
                row.Controls.Add(c);
            }
            return row;
        }

        /// <summary>What is switched on, said next to the model: a click opens the Settings tab.</summary>
        public void ShowOn(string text)
        {
            if (_on.Text == text) return;
            _on.Text = text;
            _header.PerformLayout();
        }

        private void LayoutHeader()
        {
            int w = _header.ClientSize.Width, row = Font.Height + 15, x = 8, tabs = Tabs.WantedWidth;
            int model = Math.Min(260, Math.Max(150, w / 4)), small = Font.Height + 8;
            if (w < 40) return;
            bool wide = w >= 820;   // the panel at the bottom of the window: all in one line
            Tabs.SetBounds(wide ? 4 : 0, 0, tabs, row);
            if (wide)
            {
                x = tabs + 16;
                _p.Model.SetBounds(x, (row - _p.Model.Height) / 2, model, _p.Model.Height);
                x += model + 12;
                int pill = Math.Min(_p.Status.WantedWidth, Math.Max(180, (w - x) * 6 / 10));
                _p.Status.SetBounds(w - pill - 8, (row - small) / 2, pill, small);
                _on.SetBounds(x, 0, Math.Max(0, w - pill - 16 - x), row);
                if (_header.Height != row) _header.Height = row;
                return;
            }
            _on.SetBounds(tabs + 10, 0, Math.Max(0, w - tabs - 18), row);
            model = Math.Min(model, Math.Max(110, w * 45 / 100));
            _p.Model.SetBounds(8, row + 7, model, _p.Model.Height);
            _p.Status.SetBounds(8 + model + 8, row + 7 + (_p.Model.Height - small) / 2, Math.Max(40, w - model - 24), small);
            int h = row + 7 + Math.Max(_p.Model.Height, small) + 8;
            if (_header.Height != h) _header.Height = h;
        }

        /// <summary>The status text changed: in one line it takes the room it needs.</summary>
        public void StatusChanged()
        {
            // (it changes with every few words of thinking: small differences are not worth moving things)
            int want = _p.Status.WantedWidth;
            if (_header.ClientSize.Width >= 820 && (want > _p.Status.Width || want < _p.Status.Width - 80)) _header.PerformLayout();
        }

        // ---- the thinking card ----
        private int FoldedHeight => TitleHeight + Split.Panel1.Padding.Vertical + 3;

        /// <summary>
        /// Gives the thinking card its place: above the chat, or on the left of it when the panel is wide and low (docked at the bottom).
        /// The chat always keeps some room.
        /// </summary>
        public void Fit()
        {
            if (_fitting || Split.Panel1Collapsed || Split.Height < 40 || Split.Width < 100) return;
            _fitting = true;
            try
            {
                bool left = !_folded && Split.Width >= 900 && Split.Height < Split.Width * 45 / 100;
                var want = left ? Orientation.Vertical : Orientation.Horizontal;
                if (Split.Orientation != want)
                {
                    Split.Panel1MinSize = Split.Panel2MinSize = 0;
                    Split.Orientation = want;
                }
                Split.Panel1.Padding = left ? new Padding(8, 8, 0, 8) : new Padding(8, 8, 8, 0);
                Split.Panel2.Padding = left ? new Padding(4, 8, 2, 0) : new Padding(10, 2, 2, 0);
                int room = left ? Split.Width : Split.Height, d;
                if (left) d = Math.Clamp(_openWidth > 0 ? _openWidth : room * 38 / 100, 200, room - 300);
                else d = _folded ? FoldedHeight : Math.Max(FoldedHeight, Math.Min(_openHeight, room - Font.Height * 7));
                Split.SplitterDistance = Math.Clamp(d, 0, Math.Max(0, room - Split.SplitterWidth));
                Split.IsSplitterFixed = _folded;
                _fits = true;
            }
            catch (Exception ex) when (ex is InvalidOperationException or ArgumentException) { /* not laid out yet: tried again on the next resize */ }
            finally { _fitting = false; }
        }

        public void Fold(bool folded)
        {
            if (folded == _folded) return;
            _folded = folded;
            _p.ThinkTitle.Open = !folded;
            Fit();
        }

    }
}

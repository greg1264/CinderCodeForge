// CinderCode Forge - Copyright (C) 2026 Gform
// SPDX-License-Identifier: GPL-3.0-or-later. Additional terms (keep the credit, mark changes): see NOTICE.md

using System.Drawing;
using System.Text;
using System.Text.RegularExpressions;

namespace CppSnippetPad
{
    public enum FieldKind { Name, Number, Text, Character }

    /// <summary>One blank the user can fill in (a name, a number, some text).</summary>
    public class TemplateField
    {
        public FieldKind Kind;
        public string Original;   // exactly as written in the example
        public string Value;      // what's in the box (strings/chars without their quotes)
        public int Uses;          // how many places this name appears
        public int FirstIndex;

        public string Label => Kind switch
        {
            FieldKind.Name => $"Name: {Original}" + (Uses > 1 ? $"  (used {Uses}×)" : ""),
            FieldKind.Number => $"Number: {Original}",
            FieldKind.Text => $"Text: {Original}",
            _ => $"Character: {Original}",
        };
    }

    /// <summary>
    /// Splits a snippet's example into fixed code + blanks. Works on every snippet
    /// automatically — no special markup needed in Snippets.cs.
    /// </summary>
    public class SnippetTemplate
    {
        public static readonly HashSet<string> Reserved = new(StringComparer.Ordinal)
        {
            // C++ keywords
            "alignas","alignof","and","asm","auto","bool","break","case","catch","char","char16_t","char32_t","class",
            "const","constexpr","const_cast","continue","decltype","default","delete","do","double","dynamic_cast",
            "else","enum","explicit","export","extern","false","float","for","friend","goto","if","inline","int","long",
            "mutable","namespace","new","noexcept","not","nullptr","operator","or","override","final","private",
            "protected","public","register","reinterpret_cast","return","short","signed","sizeof","static",
            "static_assert","static_cast","struct","switch","template","this","thread_local","throw","true","try",
            "typedef","typeid","typename","union","unsigned","using","virtual","void","volatile","wchar_t","while",
            // library / engine names that shouldn't be renamed
            "std","main","size_t","int8_t","int16_t","int32_t","int64_t","uint8_t","uint16_t","uint32_t","uint64_t",
            "cout","cin","endl","NULL","IEntity",
        };

        private static readonly Regex TokenRx = new(
            @"(?<skip>//[^\n]*|/\*[\s\S]*?\*/|#[^\n]*)" +
            @"|(?<str>""(?:\\.|[^""\\\n])*"")" +
            @"|(?<chr>'(?:\\.|[^'\\\n])*')" +
            @"|(?<num>\b\d+(?:\.\d+)?[fF]?(?![\w.]))" +
            @"|(?<id>[A-Za-z_]\w*)");

        private static readonly Regex IdentRx = new(@"^[A-Za-z_]\w*$");
        private static readonly Regex NumberRx = new(@"^-?\d+(\.\d+)?[fF]?$");
        private static readonly Regex IntRx = new(@"^-?\d+$");
        private static readonly Regex DecimalRx = new(@"^-?\d+\.\d+$");
        private static readonly Regex CharRx = new(@"^(\\.|[^'\\])$");

        private readonly string _source;
        private readonly List<(int start, int len, TemplateField field)> _spots = new();
        public readonly List<TemplateField> Fields = new();

        public SnippetTemplate(string source)
        {
            _source = source ?? "";

            var idSpots = new List<(int start, int len, string name, bool member)>();
            foreach (Match m in TokenRx.Matches(_source))
            {
                if (m.Groups["skip"].Success) continue;

                if (m.Groups["id"].Success)
                {
                    string name = m.Value;
                    if (Reserved.Contains(name)) continue;
                    string before = _source.Substring(0, m.Index).TrimEnd();
                    if (before.EndsWith("std::")) continue;                       // std::vector etc
                    bool member = before.EndsWith(".") || before.EndsWith("->");  // scores.push_back
                    idSpots.Add((m.Index, m.Length, name, member));
                    continue;
                }

                FieldKind kind = m.Groups["num"].Success ? FieldKind.Number
                               : m.Groups["str"].Success ? FieldKind.Text
                               : FieldKind.Character;
                var f = new TemplateField
                {
                    Kind = kind,
                    Original = m.Value,
                    Value = kind == FieldKind.Number ? m.Value : m.Value.Substring(1, m.Value.Length - 2),
                    Uses = 1,
                    FirstIndex = m.Index,
                };
                Fields.Add(f);
                _spots.Add((m.Index, m.Length, f));
            }

            // a name is a blank if it's declared/used somewhere other than after . or ->
            var editable = idSpots.Where(s => !s.member).Select(s => s.name).Distinct().ToList();
            foreach (var name in editable)
            {
                var uses = idSpots.Where(s => s.name == name).ToList();
                var f = new TemplateField
                {
                    Kind = FieldKind.Name,
                    Original = name,
                    Value = name,
                    Uses = uses.Count,
                    FirstIndex = uses.Min(u => u.start),
                };
                Fields.Add(f);
                foreach (var u in uses) _spots.Add((u.start, u.len, f));
            }

            Fields.Sort((a, b) => a.FirstIndex.CompareTo(b.FirstIndex));
            _spots.Sort((a, b) => a.start.CompareTo(b.start));
        }

        public bool IsValid(TemplateField f)
        {
            string v = (f.Value ?? "").Trim();
            return f.Kind switch
            {
                FieldKind.Name => IdentRx.IsMatch(v) && !Reserved.Contains(v),
                FieldKind.Number => NumberRx.IsMatch(v) || (IdentRx.IsMatch(v) && !Reserved.Contains(v)),
                FieldKind.Character => CharRx.IsMatch(f.Value ?? ""),
                _ => true,
            };
        }

        public string Build() => Build(out _);

        /// <summary>Builds the finished code. marks = where the filled-in parts landed (for highlighting).</summary>
        public string Build(out List<(int start, int len)> marks)
        {
            marks = new List<(int, int)>();
            var sb = new StringBuilder();
            int last = 0;
            foreach (var s in _spots)
            {
                sb.Append(_source, last, s.start - last);
                string r = Render(s.field);
                marks.Add((sb.Length, r.Length));
                sb.Append(r);
                last = s.start + s.len;
            }
            sb.Append(_source, last, _source.Length - last);
            return sb.ToString();
        }

        private string Render(TemplateField f)
        {
            if (!IsValid(f)) return f.Original;
            string v = (f.Value ?? "").Trim();

            switch (f.Kind)
            {
                case FieldKind.Name:
                    return v;

                case FieldKind.Number:
                    // keep floats as floats: 5 -> 5.0f, 2.5 -> 2.5f
                    if (f.Original.EndsWith("f") || f.Original.EndsWith("F"))
                    {
                        if (IntRx.IsMatch(v)) return v + ".0f";
                        if (DecimalRx.IsMatch(v)) return v + "f";
                    }
                    return v;

                case FieldKind.Text:
                    return "\"" + EscapeQuotes(f.Value ?? "") + "\"";

                default:
                    return "'" + f.Value + "'";
            }
        }

        private static string EscapeQuotes(string s)
        {
            var sb = new StringBuilder();
            for (int i = 0; i < s.Length; i++)
            {
                if (s[i] == '"' && (i == 0 || s[i - 1] != '\\')) sb.Append('\\');
                sb.Append(s[i]);
            }
            return sb.ToString();
        }
    }

    /// <summary>The "Fill in the blanks" window.</summary>
    public class SnippetWizardForm : Form
    {
        private readonly SnippetTemplate _tpl;
        private readonly RichTextBox _preview = new();
        private readonly Button _ok = new() { Text = "Insert", DialogResult = DialogResult.OK, Width = 100, Height = 30 };
        private readonly Button _cancel = new() { Text = "Cancel", DialogResult = DialogResult.Cancel, Width = 100, Height = 30 };
        private readonly List<(TextBox box, TemplateField field)> _boxes = new();
        private static readonly Color BadColor = Color.FromArgb(255, 215, 215);
        private static readonly Color MarkColor = Color.FromArgb(255, 245, 170);

        /// <summary>The finished code to insert.</summary>
        public string ResultCode => _tpl.Build();

        public SnippetWizardForm(Snippet sn)
        {
            _tpl = new SnippetTemplate(sn.Example);

            Text = "Fill in the blanks — " + sn.Name;
            Size = new Size(980, 600);
            MinimumSize = new Size(640, 400);
            StartPosition = FormStartPosition.CenterParent;
            ShowInTaskbar = false;
            MinimizeBox = false;

            // ---- top explanation ----
            var header = new Label
            {
                Dock = DockStyle.Top,
                Height = 64,
                Padding = new Padding(10, 8, 10, 0),
                Font = new Font("Segoe UI", 10f),
                Text = sn.Explain + "\n" +
                       "Change the boxes on the left. The code on the right updates as you type (yellow = your parts). A red box means that value won't work.",
            };

            var split = new SplitContainer { Dock = DockStyle.Fill };

            // ---- left: one row per blank ----
            var fields = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                AutoScroll = true,
                Padding = new Padding(8),
            };
            fields.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            fields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

            int row = 0;
            foreach (var f in _tpl.Fields)
            {
                fields.RowStyles.Add(new RowStyle(SizeType.AutoSize));
                var lbl = new Label { Text = f.Label, AutoSize = true, Anchor = AnchorStyles.Left, Margin = new Padding(3, 7, 6, 3) };
                var box = new TextBox { Text = f.Value, Anchor = AnchorStyles.Left | AnchorStyles.Right, Font = new Font("Consolas", 10f) };
                var field = f;
                box.TextChanged += (s, e) => { field.Value = box.Text; UpdatePreview(); };
                fields.Controls.Add(lbl, 0, row);
                fields.Controls.Add(box, 1, row);
                _boxes.Add((box, f));
                row++;
            }
            if (_tpl.Fields.Count == 0)
            {
                fields.RowStyles.Add(new RowStyle(SizeType.AutoSize));
                var none = new Label { Text = "Nothing to fill in for this one.\nPress Insert to add it as-is.", AutoSize = true, Margin = new Padding(3, 8, 3, 3) };
                fields.Controls.Add(none, 0, row);
                fields.SetColumnSpan(none, 2);
                row++;
            }
            fields.RowStyles.Add(new RowStyle(SizeType.Percent, 100));   // filler so rows stay at the top
            fields.RowCount = row + 1;
            split.Panel1.Controls.Add(fields);

            // ---- right: live preview ----
            _preview.Dock = DockStyle.Fill;
            _preview.ReadOnly = true;
            _preview.WordWrap = false;
            _preview.BackColor = Color.White;
            _preview.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            _preview.Font = new Font("Consolas", 11f);
            var previewLabel = new Label { Text = "Preview", Dock = DockStyle.Top, Height = 22, Font = new Font("Segoe UI", 9f, FontStyle.Bold) };
            split.Panel2.Controls.Add(_preview);
            split.Panel2.Controls.Add(previewLabel);

            // ---- bottom buttons ----
            var buttons = new FlowLayoutPanel { Dock = DockStyle.Bottom, FlowDirection = FlowDirection.RightToLeft, Height = 46, Padding = new Padding(8) };
            buttons.Controls.Add(_cancel);
            buttons.Controls.Add(_ok);

            Controls.Add(split);
            Controls.Add(buttons);
            Controls.Add(header);

            AcceptButton = _ok;
            CancelButton = _cancel;

            Load += (s, e) => split.SplitterDistance = Math.Min(400, split.Width / 2);
            Shown += (s, e) =>
            {
                if (_boxes.Count > 0) { _boxes[0].box.Focus(); _boxes[0].box.SelectAll(); }
                else _ok.Focus();
            };

            UpdatePreview();
        }

        private void UpdatePreview()
        {
            bool allOk = true;
            foreach (var (box, f) in _boxes)
            {
                bool ok = _tpl.IsValid(f);
                box.BackColor = ok ? SystemColors.Window : BadColor;
                allOk &= ok;
            }
            _ok.Enabled = allOk;

            string code = _tpl.Build(out var marks);
            _preview.Text = code;
            foreach (var (start, len) in marks)
            {
                if (len == 0) continue;
                _preview.Select(start, len);
                _preview.SelectionBackColor = MarkColor;
            }
            _preview.Select(0, 0);
        }
    }
}

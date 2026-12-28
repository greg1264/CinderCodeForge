// CinderCode Forge - Copyright (C) 2026 Gform
// SPDX-License-Identifier: GPL-3.0-or-later. Additional terms (keep the credit, mark changes): see NOTICE.md

using ScintillaNET;
using WeifenLuo.WinFormsUI.Docking;

namespace CppSnippetPad
{
    /// <summary>
    /// A side panel (Snippets, Problems, AI helper). Drag its tab or title bar and a diamond shows where it snaps:
    /// left / right / top / bottom of the window, or center (as a tab). The X only hides it: View menu brings it back.
    /// </summary>
    public sealed class ToolPanel : DockContent
    {
        public string Key { get; }

        public ToolPanel(string title, string key)
        {
            Key = key;
            Text = title;
            TabText = title;
            HideOnClose = true;
        }

        // the name saved in layout.xml, so the layout comes back next start
        protected override string GetPersistString() => "panel:" + Key;
    }

    /// <summary>One editor tab: a Scintilla editor plus the file it belongs to.</summary>
    public sealed class EditorDoc : DockContent
    {
        public Scintilla Editor { get; } = new Scintilla();
        public string FilePath;     // null = untitled
        public bool Dirty;
        public string SuggestedName;   // shown on the tab when the file is not saved yet
        private readonly int _untitledNumber;

        public EditorDoc(int untitledNumber)
        {
            _untitledNumber = untitledNumber;
            DockAreas = DockAreas.Document;     // editors stay in the middle (they can still be split side by side there)
            Editor.Dock = DockStyle.Fill;
            Controls.Add(Editor);
            UpdateTab();
        }

        public string DisplayName => FilePath != null ? Path.GetFileName(FilePath)
                                   : !string.IsNullOrEmpty(SuggestedName) ? SuggestedName
                                   : _untitledNumber <= 1 ? "untitled" : "untitled " + _untitledNumber;

        /// <summary>Nothing typed, never saved: safe to load a file into without asking.</summary>
        public bool IsBlank => FilePath == null && !Dirty && Editor.TextLength == 0;

        public void UpdateTab()
        {
            TabText = (Dirty ? "*" : "") + DisplayName;
            Text = TabText;
            ToolTipText = FilePath ?? "not saved yet";
        }

        // editor tabs are not restored from layout.xml
        protected override string GetPersistString() => "doc";
    }
}

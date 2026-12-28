// CinderCode Forge - Copyright (C) 2026 Gform
// SPDX-License-Identifier: GPL-3.0-or-later. Additional terms (keep the credit, mark changes): see NOTICE.md

namespace CppSnippetPad
{
    internal static class Program
    {
        [STAThread]
        static void Main(string[] args)
        {
            ApplicationConfiguration.Initialize();
            var form = new MainForm();
            if (args.Length > 0 && File.Exists(args[0]))
                form.OpenFile(args[0]);
            Application.Run(form);
        }
    }
}

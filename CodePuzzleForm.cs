// CinderCode Forge - Copyright (C) 2026 Gform
// SPDX-License-Identifier: GPL-3.0-or-later. Additional terms (keep the credit, mark changes): see NOTICE.md

using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace CppSnippetPad
{
    /// <summary>
    /// Drag-and-drop puzzle that teaches the structure of a real working component.
    /// Blocks are the exact text from GravityLiftComponent.h and GravityLiftComponent.cpp.
    /// A block only locks into a slot when it is the correct one for that place.
    /// When both files are complete, Open in tabs creates a tab for each.
    /// </summary>
    public class CodePuzzleForm : Form
    {
        private sealed class Block
        {
            public int Index;
            public string Title;
            public string Tip;
            public string Code;
            public Panel Card;
        }

        private sealed class Puzzle
        {
            public string Name;
            public string FileName;
            public List<Block> Blocks = new();
            public Panel[] Slots;
            public Label[] SlotLabels;
            public FlowLayoutPanel Pool;
            public bool Done;
        }

        private readonly MainForm _owner;
        private readonly ToolTip _tip = new() { AutoPopDelay = 12000, InitialDelay = 300, ReshowDelay = 100 };
        private readonly bool _hard;
        private readonly Puzzle _header = new() { Name = "Header (.h)", FileName = "GravityLiftComponent.h" };
        private readonly Puzzle _source = new() { Name = "Source (.cpp)", FileName = "GravityLiftComponent.cpp" };
        private readonly Label _status;
        private readonly Button _openTabsBtn;
        private Puzzle _current;
        private bool _single;        // one file (.cs, .lua) instead of a .h and a .cpp

        public CodePuzzleForm(MainForm owner, bool hardMode = false)
            : this(owner, "Gravity Lift Puzzle", "GravityLiftComponent.h", null, "GravityLiftComponent.cpp", null, hardMode)
        {
        }

        public CodePuzzleForm(MainForm owner, string displayName,
            string hFile, List<ComponentSplitter.Piece> hPieces,
            string cppFile, List<ComponentSplitter.Piece> cppPieces,
            bool hardMode)
        {
            _owner = owner;
            _hard = hardMode;
            _header.FileName = hFile;
            _source.FileName = cppFile;
            Text = hardMode ? displayName + " (hard)" : displayName;
            StartPosition = FormStartPosition.CenterParent;
            Size = new Size(1180, 820);
            MinimumSize = new Size(960, 640);
            Font = new Font("Segoe UI", 11f);
            BackColor = Color.FromArgb(28, 30, 34);
            ForeColor = Color.FromArgb(230, 232, 235);

            if (hPieces == null) BuildHeaderBlocks();
            else LoadPieces(_header, hPieces);
            if (cppPieces == null) BuildSourceBlocks();
            else LoadPieces(_source, cppPieces);

            var title = new Label
            {
                Text = hardMode ? displayName + "  —  hard" : displayName,
                Font = new Font("Segoe UI", 16f, FontStyle.Bold),
                AutoSize = true,
                ForeColor = Color.FromArgb(230, 232, 235),
            };
            var help = new Label
            {
                Text = hardMode
                    ? "Hard mode: the blocks on the left have no names. Hover a block to read what it is for.\n" +
                      "Drag them into order. A block only locks when it is the right piece for that place."
                    : "Drag the blocks into order. Hover a block for what it does and where it sits in the file.\n" +
                      "A block only locks when it is the right piece for that place. Finish both files, then open them in tabs.",
                AutoSize = true,
                MaximumSize = new Size(940, 0),
                ForeColor = Color.FromArgb(168, 174, 182),
            };

            var fileTabs = new TabControl
            {
                Dock = DockStyle.Fill,
                DrawMode = TabDrawMode.OwnerDrawFixed,
                ItemSize = new Size(160, 34),
                SizeMode = TabSizeMode.Fixed,
                BackColor = Color.FromArgb(28, 30, 34),
            };
            fileTabs.DrawItem += (s, e) =>
            {
                bool on = e.Index == fileTabs.SelectedIndex;
                var r = e.Bounds;
                using var bg = new SolidBrush(on ? Color.FromArgb(44, 48, 54) : Color.FromArgb(28, 30, 34));
                e.Graphics.FillRectangle(bg, r);
                if (on)
                {
                    using var bar = new SolidBrush(Color.FromArgb(224, 122, 47));
                    e.Graphics.FillRectangle(bar, r.X, r.Bottom - 3, r.Width, 3);
                }
                TextRenderer.DrawText(e.Graphics, fileTabs.TabPages[e.Index].Text, Font,
                    r, on ? Color.FromArgb(240, 240, 240) : Color.FromArgb(160, 166, 174),
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            };
            // rename tabs when the files are C#
            if (_header.FileName.EndsWith(".cs", StringComparison.OrdinalIgnoreCase))
                _header.Name = "Header (.cs)";
            if (_source.FileName.EndsWith(".cs", StringComparison.OrdinalIgnoreCase))
                _source.Name = "Source (.cs)";

            if (_source.FileName.EndsWith(".lua", StringComparison.OrdinalIgnoreCase))
                _source.Name = _source.FileName;

            // single-file puzzle (C#, Lua): header is a dummy — only show the source tab
            _single = (_source.FileName.EndsWith(".cs", StringComparison.OrdinalIgnoreCase) || _source.FileName.EndsWith(".lua", StringComparison.OrdinalIgnoreCase))
                            && _header.Blocks.Count <= 1
                            && (_header.Blocks.Count == 0 || _header.Blocks[0].Title == "File" || _header.Blocks[0].Title == "Dummy");
            if (!_single)
                fileTabs.TabPages.Add(MakePage(_header, SlotNames(_header)));
            fileTabs.TabPages.Add(MakePage(_source, SlotNames(_source)));
            if (_single)
            {
                _current = _source;
                // adjust help text
                help.Text = _hard
                    ? "Hard mode: the blocks on the left have no names. Hover a block to read what it is for.\n" +
                      "A block only locks when it is the right piece for that place. Finish the file, then open it in a tab."
                    : "Drag the blocks into order. Hover a block for what it does and where it sits in the file.\n" +
                      "A block only locks when it is the right piece for that place. Finish the file, then open it in a tab.";
            }
            fileTabs.SelectedIndexChanged += (s, e) =>
            {
                _current = (_single || fileTabs.SelectedIndex == 1) ? _source : _header;
                RefreshStatus();
            };
            _current = _single ? _source : _header;

            _status = new Label
            {
                Text = "Drag a block onto the slot it belongs in.",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                ForeColor = Color.FromArgb(200, 204, 210),
                Padding = new Padding(8, 0, 0, 0),
            };
            var resetBtn = FlatButton("Reset this file", false);
            resetBtn.Click += (s, e) => Reset(_current);
            _openTabsBtn = FlatButton(_single ? "Open " + _source.FileName + " in a tab" : "Open .h and .cpp in tabs", true);
            _openTabsBtn.Enabled = false;
            _openTabsBtn.Click += (s, e) =>
            {
                if (_single)
                {
                    _owner?.OpenPuzzleTabs(FullFile(_source), "", _source.FileName, "");
                    _status.Text = "Opened " + _source.FileName + " in a tab.";
                }
                else
                {
                    _owner?.OpenPuzzleTabs(FullFile(_header), FullFile(_source), _header.FileName, _source.FileName);
                    _status.Text = "Opened " + _header.FileName + " and " + _source.FileName + " in tabs.";
                }
            };

            var bottom = new TableLayoutPanel
            {
                Dock = DockStyle.Bottom,
                Height = 48,
                ColumnCount = 3,
                BackColor = Color.FromArgb(28, 30, 34),
                Padding = new Padding(8, 6, 8, 6),
            };
            bottom.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            bottom.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            bottom.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            bottom.Controls.Add(_status, 0, 0);
            bottom.Controls.Add(resetBtn, 1, 0);
            bottom.Controls.Add(_openTabsBtn, 2, 0);

            var head = new Panel { Dock = DockStyle.Top, Height = 86, Padding = new Padding(12, 6, 12, 2), BackColor = Color.FromArgb(28, 30, 34) };
            var headFlow = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown, WrapContents = false };
            headFlow.Controls.Add(title);
            headFlow.Controls.Add(help);
            head.Controls.Add(headFlow);

            Controls.Add(fileTabs);
            Controls.Add(bottom);
            Controls.Add(head);

            if (_header.Pool != null) Reset(_header);
            if (_source.Pool != null) Reset(_source);
        }

        private TabPage MakePage(Puzzle puzzle, string[] slotNames)
        {
            var page = new TabPage(puzzle.Name) { BackColor = Color.FromArgb(28, 30, 34), Padding = new Padding(4), ForeColor = Color.FromArgb(230, 232, 235) };

            var left = new Panel { Dock = DockStyle.Fill, Padding = new Padding(6), BackColor = Color.FromArgb(28, 30, 34) };
            var leftTitle = new Label { Text = "Available blocks", Dock = DockStyle.Top, Height = 28, Font = new Font("Segoe UI", 12f, FontStyle.Bold), ForeColor = Color.FromArgb(230, 232, 235) };
            var pool = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                BackColor = Color.FromArgb(36, 40, 46),
                Padding = new Padding(4),
            };
            puzzle.Pool = pool;
            pool.Resize += (s, e) =>
            {
                int w = Math.Max(200, pool.ClientSize.Width - 28);
                foreach (Control c in pool.Controls)
                    c.Width = w;
            };
            left.Controls.Add(pool);
            left.Controls.Add(leftTitle);

            var right = new Panel { Dock = DockStyle.Fill, Padding = new Padding(6), BackColor = Color.FromArgb(28, 30, 34) };
            var rightTitle = new Label { Text = "Build " + puzzle.FileName + "  (top to bottom)", Dock = DockStyle.Top, Height = 28, Font = new Font("Segoe UI", 12f, FontStyle.Bold), ForeColor = Color.FromArgb(230, 232, 235) };
            var slotsHost = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = slotNames.Length,
                BackColor = Color.FromArgb(36, 40, 46),
                Padding = new Padding(4),
            };
            slotsHost.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            puzzle.Slots = new Panel[slotNames.Length];
            puzzle.SlotLabels = new Label[slotNames.Length];
            for (int i = 0; i < slotNames.Length; i++)
            {
                slotsHost.RowStyles.Add(new RowStyle(SizeType.Percent, 100f / slotNames.Length));
                var slot = new Panel
                {
                    Dock = DockStyle.Fill,
                    Margin = new Padding(4, 2, 4, 2),
                    BackColor = Color.FromArgb(36, 40, 46),
                    AllowDrop = true,
                    Tag = i,
                };
                var cap = new Label
                {
                    Text = slotNames[i],
                    Dock = DockStyle.Top,
                    Height = 24,
                    Font = new Font("Segoe UI", 10f),
                    ForeColor = Color.FromArgb(224, 122, 47),
                    Padding = new Padding(6, 2, 0, 0),
                };
                var body = new Label
                {
                    Text = "drop the correct block here",
                    Dock = DockStyle.Fill,
                    ForeColor = Color.FromArgb(120, 126, 134),
                    Font = new Font("Consolas", 11f),
                    Padding = new Padding(8, 2, 8, 4),
                    AutoEllipsis = true,
                };
                slot.Controls.Add(body);
                slot.Controls.Add(cap);
                int captured = i;
                slot.DragEnter += (s, e) =>
                {
                    if (e.Data != null && e.Data.GetDataPresent(typeof(int)))
                        e.Effect = DragDropEffects.Move;
                };
                slot.DragDrop += (s, e) => OnDrop(puzzle, captured, e);
                puzzle.Slots[i] = slot;
                puzzle.SlotLabels[i] = body;
                slotsHost.Controls.Add(slot, 0, i);
            }
            right.Controls.Add(slotsHost);
            right.Controls.Add(rightTitle);

            var split = new SplitContainer
            {
                Dock = DockStyle.Fill,
                Orientation = Orientation.Vertical,
                SplitterDistance = 460,
                BackColor = Color.FromArgb(58, 64, 72),
            };
            split.Panel1.Controls.Add(left);
            split.Panel2.Controls.Add(right);
            page.Controls.Add(split);
            return page;
        }

        private static string[] SlotNames(Puzzle puzzle)
        {
            var names = new string[puzzle.Blocks.Count];
            for (int i = 0; i < puzzle.Blocks.Count; i++)
                names[i] = (i + 1) + ".  " + puzzle.Blocks[i].Title;
            return names;
        }

        private static void LoadPieces(Puzzle puzzle, List<ComponentSplitter.Piece> pieces)
        {
            for (int i = 0; i < pieces.Count; i++)
                puzzle.Blocks.Add(new Block
                {
                    Index = i,
                    Title = pieces[i].Title,
                    Tip = pieces[i].Tip,
                    Code = pieces[i].Code,
                });
        }

        private void BuildHeaderBlocks()
        {
            // Exact text from the working GravityLiftComponent.h. No GUIDs invented.
            Add(_header, 0, "Includes",
                "Top of the .h file. #pragma once stops the header being included twice. " +
                "These includes pull in the entity component base, Schematyc reflection, and the physics types the lift uses.",
                "// GravityLiftComponent.h\r\n" +
                "#pragma once\r\n" +
                "#include <CryEntitySystem/IEntityComponent.h>\r\n" +
                "#include <CrySchematyc/Reflection/TypeDesc.h>\r\n" +
                "#include <CrySchematyc/Env/IEnvRegistrar.h>\r\n" +
                "#include <CrySchematyc/Env/Elements/EnvComponent.h>\r\n" +
                "#include <CrySchematyc/Env/Elements/EnvFunction.h>\r\n" +
                "#include <CryCore/StaticInstanceList.h>\r\n" +
                "#include <CryPhysics/physinterface.h>");

            Add(_header, 1, "Class + ReflectType",
                "The class itself, then ReflectType — how Schematyc learns the component exists. " +
                "SetGUID is the component's own id (must be unique). Category, label and flags decide where it shows in the editor.",
                "class CGravityLiftComponent final : public IEntityComponent\r\n" +
                "{\r\n" +
                "public:\r\n" +
                "    CGravityLiftComponent() = default;\r\n" +
                "    virtual ~CGravityLiftComponent() = default;\r\n" +
                "\r\n" +
                "    static void ReflectType(Schematyc::CTypeDesc<CGravityLiftComponent>& desc)\r\n" +
                "    {\r\n" +
                "        desc.SetGUID(\"{D0C5F6D9-5A82-47C0-B205-CB5D9973CF59}\"_cry_guid);\r\n" +
                "        desc.SetEditorCategory(\"Game\");\r\n" +
                "        desc.SetLabel(\"Gravity Lift Component\");\r\n" +
                "        desc.SetDescription(\"Applies an upward force to entities in its area\");\r\n" +
                "        desc.SetComponentFlags({ IEntityComponent::EFlags::Transform, IEntityComponent::EFlags::Socket, IEntityComponent::EFlags::Attach });");

            Add(_header, 2, "Editor members",
                "AddMember exposes fields in the Sandbox properties panel. " +
                "Each one pairs a member, a short id ('enab', 'lfts', 'radi'), a label, and a default. These close ReflectType.",
                "        desc.AddMember(&CGravityLiftComponent::m_bEnabled, 'enab', \"Enabled\", \"Enabled\", \"Turns the component on or off\", true);\r\n" +
                "        desc.AddMember(&CGravityLiftComponent::m_liftForce, 'lfts', \"Lift Force\", \"Lift Force\", \"Upward acceleration\", 10.0f);\r\n" +
                "        desc.AddMember(&CGravityLiftComponent::m_radius, 'radi', \"Radius\", \"Radius\", \"Area to affect\", 5.0f);\r\n" +
                "    }");

            Add(_header, 3, "Update event",
                "GetEventMask asks for Update, so ProcessEvent runs every frame. " +
                "The body only does work when the event is Update. This is the hook the lift hangs on.",
                "    virtual void Initialize() override {}\r\n" +
                "    virtual Cry::Entity::EventFlags GetEventMask() const override { return Cry::Entity::EEvent::Update; }\r\n" +
                "    virtual void ProcessEvent(const SEntityEvent& event) override\r\n" +
                "    {\r\n" +
                "        if (event.event == Cry::Entity::EEvent::Update)\r\n" +
                "        {");

            Add(_header, 4, "The lift",
                "The working part. Skip if disabled or not in game. Build a box around the entity, " +
                "ask physics for living/rigid entities inside it, then push each one upward with an impulse. Closes ProcessEvent.",
                "            if (!gEnv || !m_bEnabled || !gEnv->IsGameOrSimulation()) return;\r\n" +
                "            const float frameTime = event.fParam[0];\r\n" +
                "            if (!gEnv->pPhysicalWorld) return;\r\n" +
                "\r\n" +
                "            const Vec3 center = m_pEntity->GetWorldPos();\r\n" +
                "            const AABB box(center - Vec3(m_radius, m_radius, 0.0f), center + Vec3(m_radius, m_radius, m_radius));\r\n" +
                "\r\n" +
                "            IPhysicalEntity** pList = nullptr;\r\n" +
                "            const int count = gEnv->pPhysicalWorld->GetEntitiesInBox(box.min, box.max, pList, ent_living | ent_rigid | ent_sleeping_rigid);\r\n" +
                "            if (count <= 0 || pList == nullptr) return;\r\n" +
                "\r\n" +
                "            const Vec3 liftDir(0, 0, 1.0f);\r\n" +
                "            for (int i = 0; i < count; ++i)\r\n" +
                "            {\r\n" +
                "                IPhysicalEntity* pPhys = pList[i];\r\n" +
                "                if (!pPhys) continue;\r\n" +
                "                IEntity* pOther = gEnv->pEntitySystem->GetEntityFromPhysics(pPhys);\r\n" +
                "                if (!pOther || pOther == m_pEntity) continue;\r\n" +
                "\r\n" +
                "                pe_status_dynamics dyn;\r\n" +
                "                const float mass = pPhys->GetStatus(&dyn) ? dyn.mass : 1.0f;\r\n" +
                "\r\n" +
                "                pe_action_impulse push;\r\n" +
                "                push.impulse = liftDir * m_liftForce * mass * frameTime;\r\n" +
                "                pPhys->Action(&push);\r\n" +
                "            }\r\n" +
                "        }\r\n" +
                "    }");

            Add(_header, 5, "Setters and data",
                "Public setters the Schematyc functions call, then the data itself. " +
                "m_bEnabled, m_liftForce and m_radius are what the editor members and the lift both use. Ends the class.",
                "    void SetEnabled(bool bEnabled) { m_bEnabled = bEnabled; }\r\n" +
                "    void SetLiftForce(float force) { m_liftForce = force; }\r\n" +
                "    void SetRadius(float radius) { m_radius = radius; }\r\n" +
                "\r\n" +
                "public:\r\n" +
                "    bool  m_bEnabled = true;\r\n" +
                "    float m_liftForce = 10.0f;\r\n" +
                "    float m_radius = 5.0f;\r\n" +
                "};");
        }

        private void BuildSourceBlocks()
        {
            // Exact text from the working GravityLiftComponent.cpp. No GUIDs invented.
            Add(_source, 0, "Includes",
                "Top of the .cpp. StdAfx.h is the precompiled header. " +
                "GravityLiftComponent.h brings in the class this file registers.",
                "// GravityLiftComponent.cpp\r\n" +
                "#include \"StdAfx.h\"\r\n" +
                "#include \"GravityLiftComponent.h\"");

            Add(_source, 1, "Register component",
                "Opens the registration function. Scope to the entity, then Register the component type " +
                "so Schematyc can create it. The three functions below hang off componentScope.",
                "static void RegisterGravityLiftComponent(Schematyc::IEnvRegistrar& registrar)\r\n" +
                "{\r\n" +
                "    Schematyc::CEnvRegistrationScope scope = registrar.Scope(IEntity::GetEntityScopeGUID());\r\n" +
                "    {\r\n" +
                "        Schematyc::CEnvRegistrationScope componentScope = scope.Register(SCHEMATYC_MAKE_ENV_COMPONENT(CGravityLiftComponent));");

            Add(_source, 2, "SetEnabled",
                "A Schematyc function node. GUID must be unique to this function. " +
                "BindInput(1, 'enab', ...) matches the 'enab' member id from the header. Registers it on the component.",
                "        {\r\n" +
                "            auto pSetEnabledFunction = SCHEMATYC_MAKE_ENV_FUNCTION(&CGravityLiftComponent::SetEnabled, \"{842B2596-B881-48B7-80D9-F31E2C2E1496}\"_cry_guid, \"SetEnabled\");\r\n" +
                "            pSetEnabledFunction->SetDescription(\"Turns the component on or off\");\r\n" +
                "            pSetEnabledFunction->BindInput(1, 'enab', \"Enabled\");\r\n" +
                "            componentScope.Register(pSetEnabledFunction);\r\n" +
                "        }");

            Add(_source, 3, "SetLiftForce",
                "Same shape as SetEnabled, for the lift strength. Its GUID is its own. " +
                "BindInput uses 'lfts', the same short id the header member uses.",
                "        {\r\n" +
                "            auto pSetLiftForceFunction = SCHEMATYC_MAKE_ENV_FUNCTION(&CGravityLiftComponent::SetLiftForce, \"{CFE21FAB-F736-4719-8C19-1B5F4B92C832}\"_cry_guid, \"SetLiftForce\");\r\n" +
                "            pSetLiftForceFunction->SetDescription(\"Changes the upward acceleration\");\r\n" +
                "            pSetLiftForceFunction->BindInput(1, 'lfts', \"Lift Force\");\r\n" +
                "            componentScope.Register(pSetLiftForceFunction);\r\n" +
                "        }");

            Add(_source, 4, "SetRadius",
                "Third Schematyc function, for the area. Own GUID. " +
                "BindInput uses 'radi' so the node pin matches the Radius member.",
                "        {\r\n" +
                "            auto pSetRadiusFunction = SCHEMATYC_MAKE_ENV_FUNCTION(&CGravityLiftComponent::SetRadius, \"{C74CB07D-E9E9-4A3F-9F5A-E2A05A03DB00}\"_cry_guid, \"SetRadius\");\r\n" +
                "            pSetRadiusFunction->SetDescription(\"Changes the area to affect\");\r\n" +
                "            pSetRadiusFunction->BindInput(1, 'radi', \"Radius\");\r\n" +
                "            componentScope.Register(pSetRadiusFunction);\r\n" +
                "        }");

            Add(_source, 5, "Auto-register",
                "Closes the scopes opened at the top, then CRY_STATIC_AUTO_REGISTER_FUNCTION " +
                "calls RegisterGravityLiftComponent when the game starts. Without this line the component never appears.",
                "    }\r\n" +
                "}\r\n" +
                "CRY_STATIC_AUTO_REGISTER_FUNCTION(&RegisterGravityLiftComponent);");
        }

        private static void Add(Puzzle puzzle, int index, string title, string tip, string code)
        {
            puzzle.Blocks.Add(new Block { Index = index, Title = title, Tip = tip, Code = code });
        }

        private void Reset(Puzzle puzzle)
        {
            if (puzzle.Pool == null || puzzle.Slots == null) return;   // tab was never built (single-file puzzle)
            puzzle.Done = false;
            puzzle.Pool.Controls.Clear();
            for (int i = 0; i < puzzle.Slots.Length; i++)
            {
                puzzle.Slots[i].BackColor = Color.FromArgb(36, 40, 46);
                puzzle.SlotLabels[i].Text = "drop the correct block here";
                puzzle.SlotLabels[i].ForeColor = Color.FromArgb(120, 126, 134);
            }
            var order = puzzle.Blocks.OrderBy(_ => Guid.NewGuid()).ToList();
            foreach (var b in order)
            {
                var card = MakeCard(b);
                b.Card = card;
                puzzle.Pool.Controls.Add(card);
            }
            RefreshStatus();
        }

        private Panel MakeCard(Block b)
        {
            string preview = FirstLines(b.Code.Trim('\r', '\n'), 8);
            int lineCount = preview.Replace("\r\n", "\n").Split('\n').Length;
            int titleH = _hard ? 0 : 26;
            int bodyH = Math.Max(48, lineCount * 16 + 12);
            var card = new Panel
            {
                Width = 430,
                Height = titleH + bodyH + 8,
                Margin = new Padding(6),
                BackColor = Color.FromArgb(44, 48, 54),
                BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle,
                Cursor = Cursors.Hand,
                Tag = b.Index,
            };
            Label cap = null;
            if (!_hard)
            {
                cap = new Label
                {
                    Text = b.Title,
                    Dock = DockStyle.Top,
                    Height = 26,
                    Font = new Font("Segoe UI", 11f, FontStyle.Bold),
                    ForeColor = Color.FromArgb(230, 232, 235),
                    BackColor = Color.FromArgb(44, 48, 54),
                    Padding = new Padding(6, 3, 0, 0),
                };
                card.Controls.Add(cap);
            }
            var body = new Label
            {
                Text = preview,
                Dock = DockStyle.Fill,
                Font = new Font("Consolas", 10f),
                ForeColor = Color.FromArgb(200, 204, 210),
                BackColor = Color.FromArgb(44, 48, 54),
                Padding = new Padding(6, 2, 6, 4),
                AutoEllipsis = false,
                UseMnemonic = false,
            };
            card.Controls.Add(body);
            body.BringToFront();      // docked after the title, so the title doesn't cover its first lines
            string tip = WrapTip(b.Title + " — " + b.Tip, 48);
            _tip.SetToolTip(card, tip);
            _tip.SetToolTip(body, tip);
            if (cap != null) _tip.SetToolTip(cap, tip);
            MouseEventHandler start = (s, e) =>
            {
                if (e.Button == MouseButtons.Left)
                    card.DoDragDrop(b.Index, DragDropEffects.Move);
            };
            card.MouseDown += start;
            body.MouseDown += start;
            if (cap != null) cap.MouseDown += start;
            card.Resize += (s, e) => body.MaximumSize = new Size(card.ClientSize.Width - 8, 0);
            return card;
        }

        private static string WrapTip(string text, int width)
        {
            var words = text.Split(' ');
            var lines = new System.Text.StringBuilder();
            int col = 0;
            foreach (var w in words)
            {
                if (col > 0 && col + 1 + w.Length > width)
                {
                    lines.Append('\n');
                    col = 0;
                }
                else if (col > 0)
                {
                    lines.Append(' ');
                    col++;
                }
                lines.Append(w);
                col += w.Length;
            }
            return lines.ToString();
        }

        private void OnDrop(Puzzle puzzle, int slotIndex, DragEventArgs e)
        {
            if (e.Data == null || !e.Data.GetDataPresent(typeof(int))) return;
            int blockIndex = (int)e.Data.GetData(typeof(int));
            var block = puzzle.Blocks.FirstOrDefault(b => b.Index == blockIndex);
            if (block == null) return;

            if (blockIndex != slotIndex)
            {
                _status.Text = "Not this slot. Look at what the piece does and try another place.";
                _status.ForeColor = Color.FromArgb(240, 140, 120);
                puzzle.Slots[slotIndex].BackColor = Color.FromArgb(90, 42, 42);
                var t = new System.Windows.Forms.Timer { Interval = 350 };
                t.Tick += (s, ev) =>
                {
                    t.Stop();
                    t.Dispose();
                    if (puzzle.SlotLabels[slotIndex].Text.StartsWith("drop"))
                        puzzle.Slots[slotIndex].BackColor = Color.FromArgb(36, 40, 46);
                };
                t.Start();
                return;
            }

            puzzle.SlotLabels[slotIndex].Text = block.Code.Replace("\r\n", "  ");
            puzzle.SlotLabels[slotIndex].ForeColor = Color.FromArgb(150, 220, 160);
            puzzle.Slots[slotIndex].BackColor = Color.FromArgb(32, 72, 48);
            if (block.Card != null) block.Card.Visible = false;

            int done = puzzle.Slots.Count(s => s.BackColor == Color.FromArgb(32, 72, 48));
            puzzle.Done = done == puzzle.Slots.Length;
            RefreshStatus();
        }

        private void RefreshStatus()
        {
            bool both = _single ? _source.Done : (_header.Done && _source.Done);
            _openTabsBtn.Enabled = both;
            if (both)
            {
                _status.Text = _single ? "File is correct. Open it in a tab." : "Both files are correct. Open them in tabs.";
                _status.ForeColor = Color.FromArgb(150, 220, 160);
                return;
            }
            var p = _current ?? _header;
            int done = p.Slots == null ? 0 : p.Slots.Count(s => s.BackColor == Color.FromArgb(32, 72, 48));
            if (p.Done)
            {
                _status.Text = _single ? p.FileName + " is complete." : p.FileName + " is complete. Finish the other file too.";
                _status.ForeColor = Color.FromArgb(150, 220, 160);
            }
            else
            {
                _status.Text = p.FileName + ": " + done + " of " + (p.Slots?.Length ?? 0) + " pieces in place.";
                _status.ForeColor = Color.FromArgb(200, 204, 210);
            }
        }

        private static string FullFile(Puzzle puzzle)
        {
            return string.Join("\r\n", puzzle.Blocks.OrderBy(b => b.Index).Select(b => b.Code));
        }

        private static string FirstLines(string text, int n)
        {
            var lines = text.Replace("\r\n", "\n").Split('\n');
            var take = lines.Take(n).ToArray();
            string s = string.Join("\n", take);
            if (lines.Length > n) s += "  …";
            return s;
        }

        private static Button FlatButton(string text, bool primary)
        {
            var b = new Button
            {
                Text = text,
                AutoSize = true,
                MinimumSize = new Size(120, 28),
                Margin = new Padding(6, 0, 0, 0),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                Font = new Font("Segoe UI", 9f),
            };
            b.FlatAppearance.BorderSize = 1;
            if (primary)
            {
                b.BackColor = Color.FromArgb(224, 122, 47);
                b.ForeColor = Color.White;
                b.FlatAppearance.BorderColor = Color.FromArgb(224, 122, 47);
                b.FlatAppearance.MouseOverBackColor = Color.FromArgb(200, 100, 30);
            }
            else
            {
                b.BackColor = Color.FromArgb(37, 99, 235);
                b.ForeColor = Color.White;
                b.FlatAppearance.BorderColor = Color.FromArgb(37, 99, 235);
                b.FlatAppearance.MouseOverBackColor = Color.FromArgb(29, 78, 216);
            }
            return b;
        }
    }
}

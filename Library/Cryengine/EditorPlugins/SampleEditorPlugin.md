# Sample editor plugin (DdsToTiff): all 7 files, the standard tool pane and a QProcess queue
tags: editor plugin, sandbox plugin, basic editor plugin, sample editor plugin, plugin, tool, tool pane, pane, tools menu, cdockablewidget, register_viewpane_factory, register_plugin, iplugin, cryeditorplugin, qprocess, queue, qplaintextedit, qfiledialog, qdiriterator, texconv, dds, tiff, convert textures, editorsimple
about: A complete Sandbox tool that builds and works: 7 files, pick folder/files, one outside program run on each file through a QProcess queue, OK/SKIPPED/FAILED log.
status: built and working (EditorSimpleDdsToTiff, CinderCode sample, 2026-12-20; FitText added 2026-12-21 after a cut-off check box label)
---
CinderCode's sample editor plugin: copy its STRUCTURE for any new tool (rename DdsToTiff everywhere, change what OnConvert/StartNext run).
- Folder Code/Sandbox/Plugins/EditorSimpleDdsToTiff (must start with EditorSimple). Classes CDdsToTiffPlugin / CDdsToTiffPane, macro DDS_TO_TIFF_PLUGIN_API with EditorSimpleDdsToTiff_EXPORTS.
- No Q_OBJECT / slots / signals (no moc step): buttons connect to lambdas capturing [this].
- Everything the buttons share is a member; ONE QProcess made in the constructor; one file at a time (StartNext <-> OnProcessFinished), never waitForFinished in a loop.
- Success = exit code 0 AND the output file exists; on failure log m_pProcess->readAll() (MergedChannels).
- texconv path worked out once: applicationDirPath, cdUp() twice on separate lines, Tools/texconv/texconv.exe. Missing exe: log once, count this file + the rest as failed.
- A tool with no outside program: keep the pane and the log, drop the QProcess parts.
- Every QPushButton / QCheckBox with a label gets FitText(p, extra) (24 for buttons, 32 for check boxes): without it Sandbox's
  style cuts long labels off ("Overwrite existin", "emove selected row"). Tables: share the width with
  horizontalHeader()->setSectionResizeMode(QHeaderView::Stretch) so path columns aren't squeezed.


```cmake
# CMakeLists.txt
start_sources()
sources_platform(ALL)
add_sources("NoUberFile"
    SOURCE_GROUP "Plugin"
        "StdAfx.cpp"
        "StdAfx.h"
        "Plugin.cpp"
        "Plugin.h"
        "DdsToTiffPane.cpp"
        "DdsToTiffPane.h"
)
end_sources()
CryEditorPlugin(EditorSimpleDdsToTiff PCH "StdAfx.cpp" SOLUTION_FOLDER "Sandbox/Plugins")
```

```cpp
// StdAfx.h
#pragma once
#include <CryCore/Platform/platform.h>
#if defined(CRY_PLATFORM_WINDOWS)
#include <CryCore/Platform/CryWindows.h>
#endif
#include "EditorCommon.h"
```

```cpp
// StdAfx.cpp
#include "StdAfx.h"
```

```cpp
// Plugin.h
#pragma once
#include "IPlugin.h"
#if defined(EditorSimpleDdsToTiff_EXPORTS)
#define DDS_TO_TIFF_PLUGIN_API DLL_EXPORT
#else
#define DDS_TO_TIFF_PLUGIN_API DLL_IMPORT
#endif
class DDS_TO_TIFF_PLUGIN_API CDdsToTiffPlugin : public IPlugin
{
public:
    int32       GetPluginVersion() override     { return 1; }
    const char* GetPluginName() override        { return "DdsToTiff"; }
    const char* GetPluginDescription() override { return "Converts .dds textures to .tif with texconv."; }
};
```

```cpp
// Plugin.cpp
#include "StdAfx.h"
#include "Plugin.h"
#include <CryCore/Platform/platform_impl.inl>
REGISTER_PLUGIN(CDdsToTiffPlugin)
```

```cpp
// DdsToTiffPane.h
// CinderCode sample editor plugin: the standard tool pane from the Editor plugins guide.
// Pick files (folder or single files), then one outside program runs on them one at a time
// through a QProcess queue, with an OK / SKIPPED / FAILED log. Here: texconv turns .dds into .tif.
#pragma once
#include <QtViewPane.h>
#include <QProcess>
#include <QStringList>
// Qt classes used only as pointers: declared here, #included in the .cpp
class QPlainTextEdit;
class QCheckBox;
class QPushButton;

// No Q_OBJECT, no slots/signals: Sandbox plugins have no moc step. Buttons connect to lambdas.
class CDdsToTiffPane : public CDockableWidget
{
public:
    CDdsToTiffPane();
    virtual const char*                       GetPaneTitle() const override        { return "DdsToTiff"; }
    virtual IViewPaneClass::EDockingDirection GetDockingDirection() const override { return IViewPaneClass::DOCK_FLOAT; }
    virtual QRect                             GetPaneRect() override               { return QRect(0, 0, 800, 600); }
private:
    void OnPickFolder();
    void OnPickFiles();
    void OnClearList();
    void OnConvert();
    void StartNext();                                                // starts the next file in m_queue
    void OnProcessFinished(int exitCode, QProcess::ExitStatus status);
    void SetBusy(bool busy);                                         // buttons off while running
    QString OutputFor(const QString& input) const;

    // everything the buttons share is a MEMBER, never a local in the constructor
    QPlainTextEdit* m_pLog = nullptr;
    QCheckBox*      m_pOverwrite = nullptr;
    QPushButton*    m_pPickFolder = nullptr;
    QPushButton*    m_pPickFiles = nullptr;
    QPushButton*    m_pClear = nullptr;
    QPushButton*    m_pConvert = nullptr;
    QProcess*       m_pProcess = nullptr;   // ONE process, made once, reused for every file
    QString         m_texconvPath;          // the outside program, worked out once
    QStringList     m_files;                // the picked files (kept after a run)
    QStringList     m_queue;                // files still to do in this run
    QString         m_current;              // file being worked on now
    int             m_ok = 0, m_skipped = 0, m_failed = 0;
};
```

```cpp
// DdsToTiffPane.cpp
#include "StdAfx.h"
#include "DdsToTiffPane.h"
// one #include per Qt class used in this file
#include <QVBoxLayout>
#include <QHBoxLayout>
#include <QPushButton>
#include <QCheckBox>
#include <QPlainTextEdit>
#include <QFileDialog>
#include <QDirIterator>
#include <QDir>
#include <QFileInfo>
#include <QFile>
#include <QCoreApplication>
#include <PathUtils.h>

// Puts "DdsToTiff" in Sandbox's Tools menu. The name must not clash with any other pane.
REGISTER_VIEWPANE_FACTORY(CDdsToTiffPane, "DdsToTiff", "Tools", true);

// Sandbox's style pads buttons and check boxes more than Qt's size hint allows for, so in a row with addStretch()
// a label gets cut off ("Overwrite existin"). FitText makes the widget at least as wide as its own text.
// extra = room for the padding (push button) or the tick box + gap (check box).
static void FitText(QAbstractButton* pButton, int extra)
{
    pButton->setMinimumWidth(pButton->fontMetrics().horizontalAdvance(pButton->text()) + extra);
}

CDdsToTiffPane::CDdsToTiffPane()
{
    setWindowTitle("DdsToTiff");

    m_pLog = new QPlainTextEdit();
    m_pLog->setReadOnly(true);

    m_pOverwrite = new QCheckBox("Overwrite existing");
    m_pOverwrite->setChecked(false);   // safe default: never replace files unless asked

    m_pPickFolder = new QPushButton("Pick folder");
    m_pPickFiles = new QPushButton("Pick files");
    m_pClear = new QPushButton("Clear list");
    m_pConvert = new QPushButton("Convert");

    // every labelled button / check box: never cut its text off
    FitText(m_pOverwrite, 32);
    FitText(m_pPickFolder, 24);
    FitText(m_pPickFiles, 24);
    FitText(m_pClear, 24);
    FitText(m_pConvert, 24);

    connect(m_pPickFolder, &QPushButton::clicked, [this]() { OnPickFolder(); });
    connect(m_pPickFiles, &QPushButton::clicked, [this]() { OnPickFiles(); });
    connect(m_pClear, &QPushButton::clicked, [this]() { OnClearList(); });
    connect(m_pConvert, &QPushButton::clicked, [this]() { OnConvert(); });

    // row 1: picking; row 2: options + the action; then the log
    auto* pTopLayout = new QHBoxLayout;
    pTopLayout->addWidget(m_pPickFolder);
    pTopLayout->addWidget(m_pPickFiles);
    pTopLayout->addWidget(m_pClear);
    pTopLayout->addStretch();

    auto* pBottomLayout = new QHBoxLayout;
    pBottomLayout->addWidget(m_pOverwrite);
    pBottomLayout->addStretch();
    pBottomLayout->addWidget(m_pConvert);

    auto* pMainLayout = new QVBoxLayout;
    pMainLayout->addLayout(pTopLayout);
    pMainLayout->addLayout(pBottomLayout);
    pMainLayout->addWidget(m_pLog);

    setLayout(pMainLayout);

    // The engine root is two folders up from the editor's bin\win_x64.
    // cdUp() returns bool, so it's called on its own line, never chained.
    QDir engineRoot(QCoreApplication::applicationDirPath());
    engineRoot.cdUp();
    engineRoot.cdUp();
    m_texconvPath = engineRoot.filePath("Tools/texconv/texconv.exe");

    // One process for the whole run. MergedChannels: errors come out of readAll().
    m_pProcess = new QProcess(this);
    m_pProcess->setProcessChannelMode(QProcess::MergedChannels);
    // Qt 5: finished is overloaded, so the static_cast picks the (int, ExitStatus) one
    connect(m_pProcess, static_cast<void (QProcess::*)(int, QProcess::ExitStatus)>(&QProcess::finished),
            [this](int code, QProcess::ExitStatus status) { OnProcessFinished(code, status); });
}

void CDdsToTiffPane::OnPickFolder()
{
    QString folder = QFileDialog::getExistingDirectory(this, "Select Folder", QString(PathUtil::GetGameProjectAssetsPath().c_str()));
    if (folder.isEmpty()) return;   // Cancel: do nothing, log nothing

    // sub folders too
    QDirIterator it(folder, QStringList() << "*.dds", QDir::Files, QDirIterator::Subdirectories);
    int added = 0;
    while (it.hasNext())
    {
        QString file = it.next();
        if (!m_files.contains(file))   // no duplicates
        {
            m_files.push_back(file);
            ++added;
        }
    }

    m_pLog->appendPlainText(QString("Added %1 file(s). %2 in the list.").arg(added).arg(m_files.size()));
}

void CDdsToTiffPane::OnPickFiles()
{
    QStringList files = QFileDialog::getOpenFileNames(this, "Select DDS Files", QString(PathUtil::GetGameProjectAssetsPath().c_str()), "DDS Files (*.dds)");
    if (files.empty()) return;

    int added = 0;
    for (const auto& file : files)
    {
        if (!m_files.contains(file))
        {
            m_files.push_back(file);
            ++added;
        }
    }

    m_pLog->appendPlainText(QString("Added %1 file(s). %2 in the list.").arg(added).arg(m_files.size()));
}

void CDdsToTiffPane::OnClearList()
{
    m_files.clear();
    m_queue.clear();
    m_pLog->clear();
    m_pLog->appendPlainText("No files. Use Pick folder or Pick files first.");
}

void CDdsToTiffPane::OnConvert()
{
    if (m_files.isEmpty())
    {
        m_pLog->appendPlainText("No files. Use Pick folder or Pick files first.");
        return;
    }

    m_queue = m_files;   // the list stays for the next run
    m_ok = m_skipped = m_failed = 0;
    SetBusy(true);
    StartNext();
}

// One file at a time: start it and return. OnProcessFinished calls StartNext again.
// Never waitForFinished() in a loop: that freezes Sandbox.
void CDdsToTiffPane::StartNext()
{
    while (!m_queue.isEmpty())
    {
        m_current = m_queue.takeFirst();

        QString output = OutputFor(m_current);

        if (QFile::exists(output) && !m_pOverwrite->isChecked())
        {
            ++m_skipped;
            m_pLog->appendPlainText("SKIPPED: " + m_current + " (output exists)");
            continue;
        }

        // a .dds with a .dds.1 next to it keeps its big mip levels in the split files
        if (QFile::exists(m_current + ".1"))
        {
            m_pLog->appendPlainText("WARNING split mips, TIFF will be low resolution: " + m_current);
        }

        if (!QFile::exists(m_texconvPath))
        {
            // say it ONCE with the full path, count this file and the rest as failed, stop
            m_pLog->appendPlainText(QString("ERROR texconv not found at %1").arg(m_texconvPath));
            m_failed += 1 + m_queue.size();
            m_queue.clear();
            break;
        }

        QStringList args;
        args << "-ft" << "tif" << "-y" << "-o" << QDir::toNativeSeparators(QFileInfo(output).absolutePath()) << QDir::toNativeSeparators(m_current);

        m_pProcess->start(m_texconvPath, args);
        return;
    }

    m_pLog->appendPlainText(QString("--- Done: %1 OK, %2 skipped, %3 failed ---").arg(m_ok).arg(m_skipped).arg(m_failed));
    SetBusy(false);
}

void CDdsToTiffPane::OnProcessFinished(int exitCode, QProcess::ExitStatus status)
{
    // success = exit code 0 AND the output file really exists
    if (status == QProcess::NormalExit && exitCode == 0 && QFile::exists(OutputFor(m_current)))
    {
        ++m_ok;
        m_pLog->appendPlainText("OK: " + m_current);
    }
    else
    {
        ++m_failed;
        QString error = QString::fromLocal8Bit(m_pProcess->readAll()).trimmed();   // the program's own message
        m_pLog->appendPlainText(QString("FAILED (exit code %1): %2\n    %3").arg(exitCode).arg(m_current).arg(error));
    }
    StartNext();
}

void CDdsToTiffPane::SetBusy(bool busy)
{
    m_pPickFolder->setEnabled(!busy);
    m_pPickFiles->setEnabled(!busy);
    m_pClear->setEnabled(!busy);
    m_pOverwrite->setEnabled(!busy);
    m_pConvert->setEnabled(!busy);
}

// "texture.dds" -> "texture.tif" in the same folder (completeBaseName drops only the last extension)
QString CDdsToTiffPane::OutputFor(const QString& input) const
{
    QFileInfo info(input);
    return QDir(info.absolutePath()).filePath(info.completeBaseName() + ".tif");
}
```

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

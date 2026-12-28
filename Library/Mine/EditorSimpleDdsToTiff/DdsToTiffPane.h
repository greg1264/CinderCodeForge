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

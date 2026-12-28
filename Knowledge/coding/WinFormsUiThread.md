# WinForms UI-thread rule
tags: csharp, winforms, ui thread, invoke, begininvoke, cross-thread, control.invoke, synchronizationcontext
about: All UI updates must happen on the UI thread. The AI must not touch controls from background threads.
status: reference
---
**Rule:** WinForms controls may only be accessed from the thread that created them (the UI thread).

**Correct**
```csharp
private async void OnButtonClick(object sender, EventArgs e)
{
    string result = await Task.Run(() => DoHeavyWork());

    // back on the UI thread after await in a WinForms event handler
    labelStatus.Text = result;
}

// or explicit marshal
private void UpdateLabel(string text)
{
    if (labelStatus.InvokeRequired)
        labelStatus.BeginInvoke(new Action(() => labelStatus.Text = text));
    else
        labelStatus.Text = text;
}
```

**Wrong**
```csharp
Task.Run(() =>
{
    labelStatus.Text = "done";   // cross-thread exception
});
```

**Notes**
- `async void` is acceptable for event handlers; prefer `async Task` everywhere else.
- After an `await` in a WinForms event handler you are normally back on the UI thread.
- If you use `ConfigureAwait(false)` you must marshal back yourself before touching any control.

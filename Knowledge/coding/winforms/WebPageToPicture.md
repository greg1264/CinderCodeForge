# Print or export HTML with WebView2
tags: webview2, html to png, capture, print html, capturepreview, ensurecorewebview2, invisible browser, screenshot of page
about: Load HTML in a hidden WebView2, wait for it, resize it, and capture it.
status: after the user's own working desktop app; needs the package Microsoft.Web.WebView2
---
```csharp
var view = new WebView2 { Dock = DockStyle.Fill };
using var host = new Form { FormBorderStyle = FormBorderStyle.None, ShowInTaskbar = false,
	StartPosition = FormStartPosition.Manual, Location = new Point(-4000, -4000), Size = new Size(900, 1200) };
host.Controls.Add(view);
host.Show();                                                    // it needs a real window
await view.EnsureCoreWebView2Async();

var ready = new TaskCompletionSource<bool>();
view.NavigationCompleted += (_, _) => ready.TrySetResult(true);
view.NavigateToString(html);
await Task.WhenAny(ready.Task, Task.Delay(8000));               // never wait for ever

var height = await view.CoreWebView2.ExecuteScriptAsync("Math.ceil(document.documentElement.scrollHeight)");
if (int.TryParse(height, out var pixels)) host.Height = Math.Clamp(pixels + 20, 200, 6000);
await Task.Delay(350);                                          // let it lay out again

using var stream = new MemoryStream();
await view.CoreWebView2.CapturePreviewAsync(CoreWebView2CapturePreviewImageFormat.Png, stream);
```

- CapturePreviewAsync takes only the visible part. That is why the window is made as high as the page.
- Hook up NavigationCompleted **before** you navigate.
- The WebView2 runtime comes with Windows 11 and current Windows 10, but it can be missing. Have a second way and say which one ran.
- NavigateToString takes up to 2 MB. Bigger pages go through a file.
- For printing: `ExecuteScriptAsync("window.print()")`.

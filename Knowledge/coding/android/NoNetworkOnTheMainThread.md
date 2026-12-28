# NetworkOnMainThreadException and frozen screens
tags: networkonmainthread, main thread, coroutine, lifecyclescope, dispatchers.io, runonuithread, anr, ui thread, thread, kotlin
about: Fetch in the background, touch the views only on the main thread.
status: after the user's own working Android app; Android names compiled, androidx parts not
---
```kotlin
fun onRefreshClicked() {
    val address = addressField.text.toString()          // views are read here, on the main thread
    refreshButton.isEnabled = false
    lifecycleScope.launch {
        try {
            val list = withContext(Dispatchers.IO) { loadList(address) }     // network
            showList(list)                                                    // main thread again
        } catch (ex: IOException) {
            statusView.text = "No connection: ${ex.message}"
        } finally {
            refreshButton.isEnabled = true
        }
    }
}
```

- lifecycleScope stops the work when the screen is closed. A bare Thread goes on and writes into views that are gone.
- Without coroutines: `Thread { val list = loadList(address); runOnUiThread { showList(list) } }.start()`
- "Only the original thread that created a view hierarchy can touch its views" is the other half of this mistake.
- http:// is blocked since Android 9. Use https, or allow single hosts in a network security config, not usesCleartextTraffic for everything.

# A half downloaded file counts as complete
tags: download, partial file, part, rename, httpurlconnection, cache, truncated, connection lost, kotlin, stream
about: Load into a .part file and rename it at the end.
status: after the user's own working Android app; Android names compiled, androidx parts not
---
```kotlin
/** Blocking: call it from a background thread. */
fun download(url: String, target: File): File {
    if (target.exists() && target.length() > 0L) return target
    val connection = URL(url).openConnection() as HttpURLConnection
    val part = File(target.path + ".part")
    try {
        connection.connectTimeout = 10_000
        connection.readTimeout = 30_000
        if (connection.responseCode !in 200..299) throw IOException("HTTP ${connection.responseCode}")
        connection.inputStream.use { input -> part.outputStream().use { output -> input.copyTo(output) } }
        val expected = connection.contentLengthLong
        if (expected >= 0 && part.length() != expected) throw IOException("got ${part.length()} of $expected bytes")
        if (!part.renameTo(target)) throw IOException("could not store ${target.name}")
        return target
    } finally {
        part.delete()                       // does nothing after a rename
        connection.disconnect()
    }
}
```

- The default timeouts are endless. Set both.
- For an error status inputStream throws. The server's text is in errorStream.
- Put a hash or a version into the cached file's name. A changed picture then gets a new file.
- Anything the user must find belongs into MediaStore, not into filesDir.

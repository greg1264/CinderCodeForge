# Out of memory with photos
tags: outofmemory, bitmap, insamplesize, decodefile, large image, crash, photo, scale, bitmapfactory, imageview
about: Decode a photo near the size it is shown at.
status: after the user's own working Android app; Android names compiled, androidx parts not
---
A 12 megapixel photo is 3 MB as a file and 48 MB in memory: 4 bytes per pixel.

```kotlin
fun decodeFor(file: File, maxWidth: Int, maxHeight: Int): Bitmap? {
    val bounds = BitmapFactory.Options().apply { inJustDecodeBounds = true }     // reads only the size
    BitmapFactory.decodeFile(file.absolutePath, bounds)
    if (bounds.outWidth <= 0 || bounds.outHeight <= 0) return null

    var sample = 1
    while (bounds.outWidth / (sample * 2) >= maxWidth && bounds.outHeight / (sample * 2) >= maxHeight) sample *= 2

    return BitmapFactory.decodeFile(file.absolutePath, BitmapFactory.Options().apply {
        inSampleSize = sample                                    // 2 = half the width = a quarter of the memory
        inPreferredConfig = Bitmap.Config.RGB_565                // 2 bytes per pixel, no transparency
    })
}
```

- inSampleSize works in powers of two. Other numbers are rounded down.
- Decode in the background. It takes a quarter of a second, and the screen stands still meanwhile.
- The photo lies on its side: the turn is in the EXIF data. Read it with ExifInterface.
- Lists of pictures: use Coil or Glide. They do all this and keep a cache.

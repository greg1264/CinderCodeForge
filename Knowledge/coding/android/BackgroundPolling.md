# Do something every 15 minutes
tags: workmanager, background, periodic, coroutineworker, polling, alarm, doze, service, every minutes, sync in background, kotlin
about: Use WorkManager for regular work, with its limits.
status: after the user's own working Android app; Android names compiled, androidx parts not
---
```kotlin
class SyncWorker(context: Context, params: WorkerParameters) : CoroutineWorker(context, params) {
    override suspend fun doWork(): Result = withContext(Dispatchers.IO) {
        try {
            syncNow(applicationContext)
            Result.success()
        } catch (ex: IOException) {
            Result.retry()                    // tries again later by itself
        }
    }

    companion object {
        fun schedule(context: Context) {
            val online = Constraints.Builder().setRequiredNetworkType(NetworkType.CONNECTED).build()
            val work = PeriodicWorkRequestBuilder<SyncWorker>(15, TimeUnit.MINUTES).setConstraints(online).build()
            WorkManager.getInstance(context.applicationContext)
                .enqueueUniquePeriodicWork("sync", ExistingPeriodicWorkPolicy.UPDATE, work)
        }
    }
}
```

`implementation 'androidx.work:work-runtime-ktx:2.9.1'`

- 15 minutes is the shortest. Anything smaller is quietly raised to it, and the phone may delay it further to save power.
- For "at once" you need push messages (Firebase), not a shorter time.
- enqueue instead of enqueueUnique starts one more job at every app start.
- Save the time and the error of the last run and show them in the settings. Background work that fails is invisible.
- Ask the server for a small version number first, and load the list only when it changed.

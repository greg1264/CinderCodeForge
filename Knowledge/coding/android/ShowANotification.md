# Notifications don't appear
tags: notification, channel, post_notifications, android 13, permission, pendingintent, flag_immutable, small icon, heads up, notify
about: Channel, permission and PendingIntent: the three things a notification needs today.
status: after the user's own working Android app; Android names compiled, androidx parts not
---
```kotlin
fun notifyUser(context: Context, title: String, text: String) {
    val manager = context.getSystemService(NotificationManager::class.java)
    if (Build.VERSION.SDK_INT >= Build.VERSION_CODES.O) {
        manager.createNotificationChannel(
            NotificationChannel("news", "News", NotificationManager.IMPORTANCE_HIGH))     // calling it again is harmless
    }
    val open = PendingIntent.getActivity(context, 1,
        Intent(context, MainActivity::class.java).addFlags(Intent.FLAG_ACTIVITY_NEW_TASK or Intent.FLAG_ACTIVITY_CLEAR_TOP),
        PendingIntent.FLAG_UPDATE_CURRENT or PendingIntent.FLAG_IMMUTABLE)
    val notification = NotificationCompat.Builder(context, "news")
        .setSmallIcon(R.drawable.ic_small)
        .setContentTitle(title).setContentText(text)
        .setAutoCancel(true).setContentIntent(open)
        .build()
    manager.notify(1001, notification)
}
```

- Android 13 and up: `<uses-permission android:name="android.permission.POST_NOTIFICATIONS" />` **and** asking the user while the app runs. Without a yes nothing appears, and no error either.
- Android 12 and up: a PendingIntent without FLAG_IMMUTABLE or FLAG_MUTABLE crashes.
- The importance of a channel is fixed once it exists. For another one use a new channel id.
- The small icon must be white on transparent. A colourful one becomes a grey square.
- The same number replaces the old notification; different ones stack up.

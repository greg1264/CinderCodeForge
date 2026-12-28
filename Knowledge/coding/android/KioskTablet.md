# Lock a tablet to one app
tags: kiosk, lock task, device owner, pin app, screen pinning, startlocktask, home button, boot completed, always on, keep screen on
about: Kiosk mode with a device owner app, and starting again after a power cut.
status: after the user's own working Android app; Android names compiled, androidx parts not
---
```kotlin
fun enterKiosk(activity: Activity) {
    val policy = activity.getSystemService(DevicePolicyManager::class.java)
    val admin = ComponentName(activity, KioskAdminReceiver::class.java)
    if (policy.isDeviceOwnerApp(activity.packageName)) {
        policy.setLockTaskPackages(admin, arrayOf(activity.packageName))     // no question to the user
        policy.setKeyguardDisabled(admin, true)
        policy.setStatusBarDisabled(admin, true)
    }
    activity.window.addFlags(WindowManager.LayoutParams.FLAG_KEEP_SCREEN_ON)
    activity.startLockTask()
}
```

Once per tablet, right after a factory reset and without any account on it:
`adb shell dpm set-device-owner com.example.app/.KioskAdminReceiver`

- Without device owner startLockTask only pins the app. The user is asked, and can leave it by holding two buttons.
- Call it again in onResume. Some system dialogs drop the lock.
- After a power cut: a receiver for BOOT_COMPLETED that starts the activity. From Android 10 on that is only allowed for a device owner.
- Build a way out (long press + PIN) **before** you switch it on.
- `adb shell dpm remove-active-admin` only works for test builds (android:testOnly). Otherwise the way back is clearDeviceOwnerApp in the app or a factory reset.

# Turning the phone restarts the screen
tags: rotation, configuration change, oncreate, activity recreated, state lost, configchanges, singletask, onnewintent, onsaveinstancestate
about: What survives a rotation, and how to handle a second start of the app.
status: after the user's own working Android app; Android names compiled, androidx parts not
---
Android destroys the activity on every rotation and makes a new one. Members are gone, listeners from the old one may still be running.

```kotlin
class EditModel : ViewModel() { var draft: String = "" }        // survives the rotation

class EditActivity : AppCompatActivity() {
    private val model: EditModel by viewModels()

    override fun onNewIntent(intent: Intent) {                  // launchMode="singleTask": the running one gets it
        super.onNewIntent(intent)
        setIntent(intent)
        openFrom(intent)
    }

    override fun onDestroy() {
        listener.stop()                                         // or two of them run after a rotation
        super.onDestroy()
    }
}
```

- A ViewModel doesn't survive the system ending the app in the background. Small things go into onSaveInstanceState, real data into a file.
- `android:configChanges="orientation|screenSize|smallestScreenSize|screenLayout|keyboardHidden|uiMode"` stops the restart. Good for screens built in code, wrong when you have a layout for landscape.
- Without singleTask every tap on a notification puts one more copy of the screen on top.
- An intent can arrive while the app is still starting. Keep it and use it when the screen is ready.

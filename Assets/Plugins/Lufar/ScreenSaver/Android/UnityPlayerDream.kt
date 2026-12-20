package jp.tkoolerlufar.madewithunity.screensaver

class UnityPlayerDream {
    enum class LaunchMode(val intValue: Int) {
        Show(0),
        Settings(2),
    }
    companion object {
        const val PLAYER_PREFS_PREFIX = "jp.tkoolerlufar.madewithunity.screensaver"
        var currentService: UnityPlayerDreamService? = null
            internal set(dreamService) {
                if (dreamService !== null
                    && field !== null
                    && dreamService !== field
                ) {
                    throw IllegalStateException("Only one UnityPlayer can run at once.")
                }
                field = dreamService
            }
    }
}

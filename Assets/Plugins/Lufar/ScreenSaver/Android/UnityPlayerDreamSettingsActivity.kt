package jp.tkoolerlufar.madewithunity.screensaver

import android.os.Bundle
import com.unity3d.player.UnityPlayerActivity

open class UnityPlayerDreamSettingsActivity : UnityPlayerActivity() {
    override fun onCreate(savedInstanceState: Bundle?) {
        super.onCreate(savedInstanceState)

        // 起動モードを設定表示に設定する
        // Set the launch mode to Settings
        getSharedPreferences(
            "${applicationContext.packageName}.v2.playerprefs",
            MODE_PRIVATE
        )?.edit()?.apply {
            putInt(
                "${UnityPlayerDream.PLAYER_PREFS_PREFIX}.LaunchMode",
                UnityPlayerDream.LaunchMode.Settings.intValue
            )
            commit()
        }
    }
}

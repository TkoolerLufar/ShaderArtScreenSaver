using Lufar.ScreenSaver;
using TMPro;
using UnityEngine;

public class ServiceGetterScript : MonoBehaviour
{
    public TextMeshProUGUI TextMesh;

    // Start is called before the first frame update
    void Start()
    {
        if (TextMesh == null)
        {
            return;
        }
#if !UNITY_EDITOR && UNITY_ANDROID
        using var UnityPlayerDream = new AndroidJavaClass("jp.tkoolerlufar.madewithunity.screensaver.UnityPlayerDream");
        using var UnityPlayerDreamCompanion = UnityPlayerDream.GetStatic<AndroidJavaObject>("Companion");
        using var currentService = UnityPlayerDreamCompanion.Call<AndroidJavaObject>("getCurrentService");
        if (currentService is not null)
        {
            TextMesh.text = "Android Screen Saver Running";
        }
        else
        {
            TextMesh.text = "Android Screen Saver Failed";
        }
#elif UNITY_STANDALONE_WIN
        if (PlayerPrefs.GetInt($"{ScreenSaverController.PackageId}.LaunchMode", (int)LaunchMode.Show) == (int)LaunchMode.Preview)
        {
            TextMesh.text = "Preview";
        }
        else
        {
            TextMesh.text = "Windows Screen Saver Running";
        }
#endif
    }
}

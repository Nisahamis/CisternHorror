using UnityEngine;

namespace CisternHorror.KorkuArayuz
{
    /// <summary>Telefon titreşimi. Editörde ve Android dışında hiçbir şey yapmaz.</summary>
    static class Haptics
    {
        /// <summary>milliseconds: süre, amplitude: güç (1-255).</summary>
        public static void Vibrate(long milliseconds, int amplitude)
        {
#if UNITY_ANDROID && !UNITY_EDITOR
            try
            {
                using var player = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
                using var activity = player.GetStatic<AndroidJavaObject>("currentActivity");
                using var vibrator = activity.Call<AndroidJavaObject>("getSystemService", "vibrator");
                using var effects = new AndroidJavaClass("android.os.VibrationEffect");
                using var effect = effects.CallStatic<AndroidJavaObject>("createOneShot", milliseconds, amplitude);
                vibrator.Call("vibrate", effect);
            }
            catch (System.Exception e)
            {
                Debug.LogWarning("[CisternHorror] Titreşim ayarlı güçte çalışmadı, standart titreşim kullanılıyor: " + e.Message);
                // Bu çağrı aynı zamanda Unity'nin titreşim iznini uygulamaya eklemesini sağlar.
                Handheld.Vibrate();
            }
#endif
        }
    }
}

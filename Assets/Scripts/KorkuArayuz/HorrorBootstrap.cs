using UnityEngine;

namespace CisternHorror.KorkuArayuz
{
    /// <summary>
    /// Oyun başlarken korku/arayüz sistemlerini kendiliğinden kurar.
    /// Sahneye hiçbir şey eklemek gerekmez; sahne dosyası ekiple çakışmaz.
    /// </summary>
    static class HorrorBootstrap
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Create()
        {
            if (Object.FindAnyObjectByType<HorrorUI>() != null)
                return;

            var root = new GameObject("[KorkuArayuz]");
            Object.DontDestroyOnLoad(root);
            root.AddComponent<CameraShake>();
            root.AddComponent<HorrorAudio>();
            root.AddComponent<HorrorUI>();
            root.AddComponent<MonsterDirector>();
#if UNITY_EDITOR || DEVELOPMENT_BUILD
            root.AddComponent<HorrorTestKeys>();
#endif
        }
    }
}

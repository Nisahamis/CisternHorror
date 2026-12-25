using Sarnic.Gorsel;
using UnityEngine;

namespace CisternHorror.KorkuArayuz
{
    /// <summary>
    /// Görsel entegrasyonun açıkça eklendiği sahnede ekip sistemlerini kurar.
    /// </summary>
    static class HorrorBootstrap
    {
        internal static void Create(SarnicEkipSahnesi owner, SarnicEkipArayuzu skin, bool previewKeys)
        {
            if (Object.FindAnyObjectByType<HorrorUI>() != null)
                return;

            HorrorProgress.UsePreviewData(previewKeys);
            var root = new GameObject("[KorkuArayuz]");
            root.transform.SetParent(owner.transform, false);
            root.AddComponent<CameraShake>();
            root.AddComponent<HorrorAudio>();
            var ui = root.AddComponent<HorrorUI>();
            root.AddComponent<MonsterDirector>();
            if (skin) skin.Bagla(ui);
#if UNITY_EDITOR || DEVELOPMENT_BUILD
            if (previewKeys) root.AddComponent<HorrorTestKeys>();
#endif
        }
    }
}

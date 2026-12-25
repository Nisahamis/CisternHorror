using UnityEngine;

namespace CisternHorror.KorkuArayuz
{
    /// <summary>
    /// Telefonda saklanan bilgiler (en iyi bölüm, ses ayarı) ve
    /// bölüm numarasına göre korku yoğunluğu.
    /// </summary>
    static class HorrorProgress
    {
        const string BestLevelKey = "CisternHorror.BestLevel";
        const string MutedKey = "CisternHorror.Muted";
        static bool preview;
        static int previewBest;
        static bool previewMuted;

        /// <summary>Ulaşılan en yüksek bölüm. Hiç oynanmadıysa 0.</summary>
        public static int BestLevel => preview ? previewBest : PlayerPrefs.GetInt(BestLevelKey, 0);

        internal static void UsePreviewData(bool enabled)
        {
            preview = enabled;
            previewBest = 0;
            previewMuted = PlayerPrefs.GetInt(MutedKey, 0) == 1;
        }

        public static void RecordLevel(int level)
        {
            if (level <= BestLevel)
                return;
            if (preview)
            {
                previewBest = level;
                return;
            }
            PlayerPrefs.SetInt(BestLevelKey, level);
            PlayerPrefs.Save();
        }

        public static bool Muted
        {
            get => preview ? previewMuted : PlayerPrefs.GetInt(MutedKey, 0) == 1;
            set
            {
                if (preview)
                    previewMuted = value;
                else
                {
                    PlayerPrefs.SetInt(MutedKey, value ? 1 : 0);
                    PlayerPrefs.Save();
                }
                ApplyVolume();
            }
        }

        public static void ApplyVolume() => AudioListener.volume = Muted ? 0f : 1f;

        /// <summary>
        /// Korku yoğunluğu: 1. bölümde 0, sonra hızla artar ve 1'e yaklaşır
        /// (yaklaşık: 3. bölüm 0.28, 7. bölüm 0.63, 15. bölüm 0.90).
        /// </summary>
        public static float FearFor(int level) => 1f - Mathf.Exp(-Mathf.Max(0, level - 1) / 6f);
    }
}

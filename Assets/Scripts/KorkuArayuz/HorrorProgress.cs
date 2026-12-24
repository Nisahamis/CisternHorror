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

        /// <summary>Ulaşılan en yüksek bölüm. Hiç oynanmadıysa 0.</summary>
        public static int BestLevel => PlayerPrefs.GetInt(BestLevelKey, 0);

        public static void RecordLevel(int level)
        {
            if (level <= BestLevel)
                return;
            PlayerPrefs.SetInt(BestLevelKey, level);
            PlayerPrefs.Save();
        }

        public static bool Muted
        {
            get => PlayerPrefs.GetInt(MutedKey, 0) == 1;
            set
            {
                PlayerPrefs.SetInt(MutedKey, value ? 1 : 0);
                PlayerPrefs.Save();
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

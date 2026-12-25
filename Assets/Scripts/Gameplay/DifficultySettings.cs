using UnityEngine;

namespace Sarnic
{
    /// <summary>Bir zorluk kademesinin değerleri (Kolay / Orta / Zor).</summary>
    [System.Serializable]
    public class DifficultyTier
    {
        public string name = "Kolay";
        [Range(0f, 1f), Tooltip("Bir satırın 3 tuşlu olma ihtimali.")]
        public float threeTileChance;
        [Tooltip("Koridordaki dönüş sayısı (en az / en çok).")]
        public int minTurns, maxTurns;
        [Tooltip("Rota gösterilirken kameranın bir satır ilerleme süresi (sn). Küçük = hızlı.")]
        public float previewSecondsPerRow = 1f;
        [Tooltip("Doğru tuşun parlama süresi (sn).")]
        public float flashSeconds = 0.9f;
        [Tooltip("Oyunda satır başına verilen süre (sn). Küçük = su daha hızlı yükselir.")]
        public float waterSecondsPerRow = 3f;
        [Range(0f, 0.9f)] public float waterStart;
        [Range(0f, 1f), Tooltip("Koridor parçalarının karanlık bölge olma ihtimali (ilk parça hariç).")]
        public float darkZoneChance;
        [Range(0f, 1f), Tooltip("3. kişinin korku sistemine öneri: 0 sakin, 1 yoğun.")]
        public float scareIntensity = 0.3f;
    }

    /// <summary>
    /// Zorluk ayarları. Inspector'dan (GameManager > Difficulty) değiştirilebilir.
    /// Satır sayısı bölümle artar; satır sayısı da kademeyi belirler:
    /// 3-4 satır Kolay, 5-7 Orta, 8 ve üzeri Zor.
    /// </summary>
    [System.Serializable]
    public class DifficultySettings
    {
        [Header("Satır sayısı")]
        public int startRows = 3;
        public int rowsPerLevel = 1;
        public int maxRows = 12;

        [Header("Kademe sınırları (satır sayısına göre)")]
        public int mediumFromRows = 5;
        public int hardFromRows = 8;

        [Header("Kademeler")]
        public DifficultyTier easy = new DifficultyTier
        {
            name = "Kolay", threeTileChance = 0f, minTurns = 0, maxTurns = 0,
            previewSecondsPerRow = 1.0f, flashSeconds = 0.9f, waterSecondsPerRow = 3.0f,
            waterStart = 0f, darkZoneChance = 0f, scareIntensity = 0.3f
        };
        public DifficultyTier medium = new DifficultyTier
        {
            name = "Orta", threeTileChance = 0f, minTurns = 1, maxTurns = 1,
            previewSecondsPerRow = 0.75f, flashSeconds = 0.6f, waterSecondsPerRow = 2.4f,
            waterStart = 0.05f, darkZoneChance = 0f, scareIntensity = 0.6f
        };
        public DifficultyTier hard = new DifficultyTier
        {
            name = "Zor", threeTileChance = 0.35f, minTurns = 2, maxTurns = 3,
            previewSecondsPerRow = 0.55f, flashSeconds = 0.35f, waterSecondsPerRow = 1.8f,
            waterStart = 0.1f, darkZoneChance = 0.35f, scareIntensity = 1f
        };

        [Header("Satır sayısı tavana ulaştıktan sonra")]
        [Tooltip("Her yeni bölümde satır başına süre bu kadar azalır.")]
        public float waterSecondsDecreasePerLevel = 0.05f;
        public float waterSecondsPerRowMin = 1.4f;

        [Header("Ortak")]
        [Tooltip("Çıkışa zıplamak ve ilk düşünme için ek süre (sn).")]
        public float extraSeconds = 3f;
        [Range(0f, 0.9f)] public float firstMistakeSurge = 0.25f;
        [Range(0.1f, 1f), Tooltip("Karanlık bölgede parlama süresi çarpanı.")]
        public float darkZoneFlashMultiplier = 0.5f;

        int UncappedRows(int level) => startRows + (level - 1) * rowsPerLevel;
        public int RowsFor(int level) => Mathf.Clamp(UncappedRows(level), 1, maxRows);
        /// <summary>Satır tavanını kaç bölüm geçtik (0 = henüz değil).</summary>
        public int LevelsPastMaxRows(int level) => Mathf.Max(0, UncappedRows(level) - maxRows);

        public DifficultyTier TierFor(int rows) =>
            rows >= hardFromRows ? hard : rows >= mediumFromRows ? medium : easy;
    }
}

using System;
using System.Collections.Generic;

namespace Sarnic
{
    public enum TileColor { Red, Green, Blue, Yellow, Purple }

    /// <summary>Koridorun o satırdaki ilerleme yönü. Koridor hiç aşağı inmez.</summary>
    public enum CorridorDir { Up, Left, Right }

    /// <summary>Bir satır: 2 ya da 3 tuş, yalnızca biri güvenli.</summary>
    [Serializable]
    public class RowData
    {
        public TileColor[] colors;
        public int safeIndex;
        public CorridorDir direction = CorridorDir.Up;
        [UnityEngine.Tooltip("Karanlık bölge: rota gösterilirken doğru tuş çok kısa parlar.")]
        public bool darkZone;
        public int Count => colors.Length;
    }

    /// <summary>
    /// Bir bölümün tamamı. Ölümde AYNI LevelData tekrar kullanılır (hafıza mekaniği),
    /// bölüm bitince yenisi üretilir.
    /// </summary>
    [Serializable]
    public class LevelData
    {
        public int levelNumber;
        public int seed;
        public string tierName;          // Kolay / Orta / Zor
        public List<RowData> rows = new List<RowData>();
        public int turns;                // koridordaki dönüş sayısı

        public float waterStart;         // 0..1, bölüm başındaki su seviyesi
        public float waterRiseSpeed;     // saniyede artış (0..1 ölçeğinde)
        public float surgeAmount;        // ilk hatada ani yükselme

        public float previewSecondsPerRow; // rota gösterilirken kameranın bir satırdan diğerine geçme süresi
        public float flashSeconds;         // doğru tuşun parlama süresi
        public float darkZoneFlashMultiplier = 0.5f;
        public float scareIntensity;       // 0..1, 3. kişinin korku sistemine öneri (sıklık/yakınlık)

        public float TimeLimit => waterRiseSpeed > 0f ? (1f - waterStart) / waterRiseSpeed : float.PositiveInfinity;

        public float FlashSecondsFor(int row) =>
            rows[row].darkZone ? Math.Max(0.15f, flashSeconds * darkZoneFlashMultiplier) : flashSeconds;
    }
}

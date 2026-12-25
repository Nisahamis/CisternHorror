using UnityEngine;

namespace Sarnic
{
    public enum SpawnPointType
    {
        Water,   // koridorun yanında, suyun içinde (gözler, sudan çıkan baş)
        Column,  // sütunun arkası (sütunun arkasından bakan gözler, silüet)
        Corner   // dönüşlü koridorun dış köşesi, karanlıkta kalan yer
    }

    /// <summary>
    /// Yaratıkların belirebileceği uygun konum. Bölüm kurulurken LevelBuilder üretir;
    /// ne zaman, hangisinde ve nasıl görüneceğine 3. kişinin korku sistemi karar verir.
    /// Hiçbiri tuşların ya da başlangıç/çıkış platformunun üstünde değildir.
    /// </summary>
    [System.Serializable]
    public struct MonsterSpawnPoint
    {
        public Vector3 position;
        public SpawnPointType type;
        [Tooltip("En yakın tuş satırı. Oyuncunun önündekileri seçmek için: nearRow > CurrentRow.")]
        public int nearRow;
        [Tooltip("Koridora doğru bakan yön (gözler/silüet buraya dönük olmalı).")]
        public Vector2 facing;
        [Tooltip("Karanlık bölgedeki nokta mı?")]
        public bool darkZone;
    }
}

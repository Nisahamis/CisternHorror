using UnityEngine;

namespace CisternHorror.KorkuArayuz
{
    /// <summary>
    /// Korku/arayüz ayarları. Boş bırakılan her ses ve görsel yerine
    /// koddan üretilen geçici bir sürüm kullanılır; gerçek sesler/çizimler
    /// hazır olunca buraya sürüklemek yeterli.
    /// Oluşturmak için: üst menü > CisternHorror > Korku ayar dosyası oluştur
    /// (dosya Assets/Resources/HorrorConfig.asset olmalı).
    /// </summary>
    [CreateAssetMenu(menuName = "CisternHorror/Korku Ayarları", fileName = ResourceName)]
    public class HorrorConfig : ScriptableObject
    {
        public const string ResourceName = "HorrorConfig";

        [Tooltip("Oyun açılınca ana menü gösterilsin mi?")]
        public bool showMainMenu = true;

        [Header("Sesler (boşsa geçici ses kullanılır)")]
        public AudioClip keyCorrect;
        public AudioClip keyWrong;
        public AudioClip monsterRoar;
        public AudioClip monsterAttack;
        public AudioClip heartbeat;
        public AudioClip waterDrip;
        public AudioClip waterLoop;

        [Header("Canavar görselleri (boşsa geçici çizim kullanılır)")]
        public Sprite monsterSprite;
        public Sprite monsterEyesSprite;

        static HorrorConfig cached;

        public static HorrorConfig Load()
        {
            if (cached == null)
            {
                cached = Resources.Load<HorrorConfig>(ResourceName);
                if (cached == null)
                    cached = CreateInstance<HorrorConfig>();
            }
            return cached;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetCache() => cached = null;
    }
}

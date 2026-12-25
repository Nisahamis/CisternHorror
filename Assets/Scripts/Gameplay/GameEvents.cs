using System;
using UnityEngine;

namespace Sarnic
{
    /// <summary>Oyuncunun nasıl öldüğü. 3. kişi (canavar/jumpscare) buna göre farklı animasyon oynatır.</summary>
    public enum DeathType
    {
        Water,   // Su yetişti (ya da suya düştü): sudan canavar çıkar
        Monster  // İkinci yanlış tuş: canavar arkadan gelir
    }

    /// <summary>
    /// Ekip için olay merkezi. 2. ve 3. kişi oynanış koduna dokunmadan buraya abone olur.
    /// Örnek: GameEvents.PlayerDied += tip => jumpscare.Play(tip);
    /// (OnDisable içinde -= ile aboneliği bırakmayı unutmayın.)
    /// </summary>
    public static class GameEvents
    {
        // --- Bölüm akışı ---
        public static event Action<int> LevelStarted;        // yeni bölüm üretildi (bölüm no)
        public static event Action<int> AttemptStarted;      // deneme başladı (ölümden sonra da), arg = deneme sayısı
        public static event Action<int> LevelCompleted;      // çıkışa ulaşıldı, arg = tamamlanan bölüm no

        // --- Rota gösterimi ve karanlık ---
        public static event Action<bool> RoutePreviewStarted; // kamera rotayı göstermeye başladı, arg = tekrar izleme mi
        public static event Action<Tile> SafeTileRevealed;    // doğru tuş parladı (parlama sesi)
        /// <summary>
        /// İki parlama ARASINDA korku efekti için güvenli an: sudan yaratık, titreyen meşale vb.
        /// Bu süre içinde hiçbir tuş parlamaz, yani efekt rota bilgisini gizlemez.
        /// arg1 = o anki satırın merkezi, arg2 = satır no, arg3 = süre (sn).
        /// </summary>
        public static event Action<Vector3, int, float> PreviewScareSlot;
        public static event Action RoutePreviewEnded;         // kamera başlangıca döndü
        public static event Action LightsOut;                 // ışıklar sönüyor, oyun başlamak üzere
        public static event Action<float> DarknessChanged;    // 0 aydınlık .. 1 tam karanlık (URP ışıkları buna bağlanabilir)

        // --- Oynanış ---
        public static event Action PlayerJumped;             // karakter zıplamaya başladı
        public static event Action<Tile> TileStepped;        // karakter bir tuşa indi (tuş sesi)
        public static event Action<Tile> CorrectTile;        // güvenli tuş (sessiz/az ses)
        public static event Action<Tile, int> WrongTile;     // yanlış tuş (yüksek ses), arg2 = bu denemedeki hata sayısı (1 ya da 2)
        public static event Action<Tile> TileSank;           // bir tuş suya düşmeye başladı
        public static event Action<float> WaterChanged;      // su seviyesi 0..1 (1 = oyuncuya ulaştı)
        public static event Action<float> WaterSurge;        // su aniden yükseldi (ilk hata), arg = miktar
        public static event Action<DeathType> PlayerDied;    // ölüm: canavar saldırısı, ekran sarsıntısı, ölüm ekranı

        internal static void RaiseLevelStarted(int level) => LevelStarted?.Invoke(level);
        internal static void RaiseAttemptStarted(int attempt) => AttemptStarted?.Invoke(attempt);
        internal static void RaiseLevelCompleted(int level) => LevelCompleted?.Invoke(level);
        internal static void RaiseRoutePreviewStarted(bool replay) => RoutePreviewStarted?.Invoke(replay);
        internal static void RaiseSafeTileRevealed(Tile t) => SafeTileRevealed?.Invoke(t);
        internal static void RaisePreviewScareSlot(Vector3 center, int row, float seconds) => PreviewScareSlot?.Invoke(center, row, seconds);
        internal static void RaiseRoutePreviewEnded() => RoutePreviewEnded?.Invoke();
        internal static void RaiseLightsOut() => LightsOut?.Invoke();
        internal static void RaiseDarknessChanged(float v) => DarknessChanged?.Invoke(v);
        internal static void RaisePlayerJumped() => PlayerJumped?.Invoke();
        internal static void RaiseTileStepped(Tile t) => TileStepped?.Invoke(t);
        internal static void RaiseCorrectTile(Tile t) => CorrectTile?.Invoke(t);
        internal static void RaiseWrongTile(Tile t, int mistakes) => WrongTile?.Invoke(t, mistakes);
        internal static void RaiseTileSank(Tile t) => TileSank?.Invoke(t);
        internal static void RaiseWaterChanged(float level) => WaterChanged?.Invoke(level);
        internal static void RaiseWaterSurge(float amount) => WaterSurge?.Invoke(amount);
        internal static void RaisePlayerDied(DeathType type) => PlayerDied?.Invoke(type);

        // "Enter Play Mode Options" ile domain reload kapalıysa eski abonelikleri temizler.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetAll()
        {
            LevelStarted = null; AttemptStarted = null; LevelCompleted = null;
            RoutePreviewStarted = null; SafeTileRevealed = null; PreviewScareSlot = null;
            RoutePreviewEnded = null; LightsOut = null; DarknessChanged = null;
            PlayerJumped = null; TileStepped = null; CorrectTile = null; WrongTile = null;
            TileSank = null; WaterChanged = null; WaterSurge = null; PlayerDied = null;
        }
    }
}

using System;
using UnityEngine;

namespace CisternHorror
{
    public enum DeathCause
    {
        /// <summary>Bölümdeki ikinci yanlış tuş: canavar arkadan gelir.</summary>
        SecondMistake,
        /// <summary>Su oyuncuya ulaştı: canavar sudan çıkar.</summary>
        Drowned
    }

    /// <summary>
    /// Oynanış (Yeliz) ile korku/arayüz (Zozan) arasındaki ortak olay merkezi.
    /// Oynanış kodu Raise... metotlarını çağırır; korku/arayüz kodu olayları dinler.
    /// Böylece iki taraf birbirinin script'ini bilmeden çalışır. Ayrıntı: OLAYLAR.md
    /// </summary>
    public static class GameEvents
    {
        // ---- Oynanış -> korku/arayüz ----

        /// <summary>Bölüm başladı ya da ölümden sonra yeniden başladı. Parametre: bölüm numarası (1'den başlar).</summary>
        public static event Action<int> LevelStarted;

        /// <summary>Doğru tuşa basıldı. Parametre: tuşun dünya konumu.</summary>
        public static event Action<Vector3> CorrectKeyPressed;

        /// <summary>Yanlış tuşa basıldı. Parametreler: bu bölümdeki hata sayısı (1 = bariyer, 2 = ölüm), tuşun dünya konumu.</summary>
        public static event Action<int, Vector3> WrongKeyPressed;

        /// <summary>Su seviyesi değişti. Parametre: 0 = bölüm başı, 1 = su oyuncuya ulaştı.</summary>
        public static event Action<float> WaterLevelChanged;

        /// <summary>Oyuncu öldü. Parametreler: ölüm nedeni, oyuncunun dünya konumu.</summary>
        public static event Action<DeathCause, Vector3> PlayerDied;

        /// <summary>Oyuncu çıkışa ulaştı. Parametre: biten bölümün numarası.</summary>
        public static event Action<int> LevelCompleted;

        // ---- Korku/arayüz -> oynanış ----

        /// <summary>Ana menüde "BAŞLA"ya basıldı: oynanış ilk bölümü başlatmalı.</summary>
        public static event Action StartGameRequested;

        /// <summary>Ölüm ekranında "TEKRAR DENE"ye basıldı: oynanış bölümü sıfırlayıp LevelStarted göndermeli.</summary>
        public static event Action RestartRequested;
        public static event Action NextLevelRequested;

        /// <summary>"ANA MENÜ"ye basıldı: oynanış bölümü durdurmalı, StartGameRequested gelince 1. bölümden başlamalı.</summary>
        public static event Action ReturnToMenuRequested;

        /// <summary>Oyun duraklatıldı (true) ya da devam etti (false). Duraklayınca Time.timeScale de 0 olur.</summary>
        public static event Action<bool> PauseChanged;

        /// <summary>Oyun duraklatılmış mı? Oynanış, true iken tuşlara dokunmayı yok saymalı.</summary>
        public static bool IsPaused { get; private set; }

        public static void RaiseLevelStarted(int level) => LevelStarted?.Invoke(level);
        public static void RaiseCorrectKeyPressed(Vector3 keyPosition) => CorrectKeyPressed?.Invoke(keyPosition);
        public static void RaiseWrongKeyPressed(int mistakeCount, Vector3 keyPosition) => WrongKeyPressed?.Invoke(mistakeCount, keyPosition);
        public static void RaiseWaterLevelChanged(float normalizedLevel) => WaterLevelChanged?.Invoke(Mathf.Clamp01(normalizedLevel));
        public static void RaisePlayerDied(DeathCause cause, Vector3 playerPosition) => PlayerDied?.Invoke(cause, playerPosition);
        public static void RaiseLevelCompleted(int level) => LevelCompleted?.Invoke(level);
        public static void RaiseStartGameRequested() => StartGameRequested?.Invoke();
        public static void RaiseRestartRequested() => RestartRequested?.Invoke();
        public static void RaiseNextLevelRequested() => NextLevelRequested?.Invoke();
        public static void RaiseReturnToMenuRequested() => ReturnToMenuRequested?.Invoke();

        public static void RaisePauseChanged(bool paused)
        {
            if (IsPaused == paused)
                return;
            IsPaused = paused;
            PauseChanged?.Invoke(paused);
        }

        // Play moduna her girişte eski dinleyicileri temizler (Domain Reload kapalı olsa bile).
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetListeners()
        {
            LevelStarted = null;
            CorrectKeyPressed = null;
            WrongKeyPressed = null;
            WaterLevelChanged = null;
            PlayerDied = null;
            LevelCompleted = null;
            StartGameRequested = null;
            RestartRequested = null;
            NextLevelRequested = null;
            ReturnToMenuRequested = null;
            PauseChanged = null;
            IsPaused = false;
        }
    }
}

using System.Collections;
using CisternHorror.KorkuArayuz;
using Sarnic;
using UnityEngine;
using Oynanis = Sarnic.GameEvents;

namespace CisternHorror
{
    /// <summary>
    /// Oynanış (Yeliz) ile ortak olay merkezi (Shared/GameEvents, Zozan) arasındaki köprü.
    ///
    /// Kullanım: sahnedeki GameManager objesine bu bileşeni ekleyin. Boş bir objeye eklenirse
    /// GameManager da kendiliğinden gelir. Ana menü, duraklatma ve ölüm ekranı böylece çalışır.
    /// Korku/arayüz hazırken DebugHUD ve MonsterPresencePlaceholder eklemeyin (ikisi de sadece test içindir).
    ///
    /// Bu klasöre asmdef koymayın: ortak GameEvents'i ancak böyle görebilir.
    /// Kurallar: Assets/Scripts/Shared/OLAYLAR.md
    /// </summary>
    [RequireComponent(typeof(GameManager))]
    public class OynanisKoprusu : MonoBehaviour
    {
        [Tooltip("Açıkken oyun ana menüdeki BAŞLA'yı bekler. HorrorConfig'te 'Show Main Menu' kapalıysa bunu da kapatın.")]
        [SerializeField] bool waitForMenu = true;

        GameManager gm;

        void Awake()
        {
            gm = GetComponent<GameManager>();
            gm.startOnPlay = !waitForMenu;
            gm.ResumeProgress = waitForMenu;
            gm.LevelTitle = ShowLevelTitle;
            gm.autoRestartAfterDeath = false; // ölümden sonra TEKRAR DENE beklenir
            gm.autoNextLevel = false;

            // Arayüz -> oynanış
            GameEvents.StartGameRequested += OnStartGame;
            GameEvents.RestartRequested += OnRestart;
            GameEvents.NextLevelRequested += OnNext;
            GameEvents.ReturnToMenuRequested += OnReturnToMenu;
            GameEvents.PauseChanged += OnPauseChanged;

            // Oynanış -> korku/arayüz
            Oynanis.AttemptStarted += OnAttemptStarted;
            Oynanis.CorrectTile += OnCorrectTile;
            Oynanis.WrongTile += OnWrongTile;
            Oynanis.WaterChanged += OnWaterChanged;
            Oynanis.PlayerDied += OnPlayerDied;
            Oynanis.LevelCompleted += OnLevelCompleted;
        }

        void OnDestroy()
        {
            GameEvents.StartGameRequested -= OnStartGame;
            GameEvents.RestartRequested -= OnRestart;
            GameEvents.NextLevelRequested -= OnNext;
            GameEvents.ReturnToMenuRequested -= OnReturnToMenu;
            GameEvents.PauseChanged -= OnPauseChanged;

            Oynanis.AttemptStarted -= OnAttemptStarted;
            Oynanis.CorrectTile -= OnCorrectTile;
            Oynanis.WrongTile -= OnWrongTile;
            Oynanis.WaterChanged -= OnWaterChanged;
            Oynanis.PlayerDied -= OnPlayerDied;
            Oynanis.LevelCompleted -= OnLevelCompleted;
        }

        // ---- Arayüz -> oynanış ----

        void OnStartGame() => gm.StartGame();
        static IEnumerator ShowLevelTitle(int level)
        {
            if (HorrorUI.Instance) yield return HorrorUI.Instance.ShowLevelTitle(level);
        }
        void OnRestart() => gm.RestartAttempt();
        void OnNext() => gm.NextLevel();
        void OnPauseChanged(bool paused) => gm.SetPaused(paused);

        // Bölümü olduğu yerde durdurur: rota gösterimi, bölüm geçişi, su ve dokunma.
        void OnReturnToMenu() => gm.ReturnToMenu();

        // ---- Oynanış -> korku/arayüz ----

        // LevelStarted değil AttemptStarted: OLAYLAR.md, ölümden sonraki sıfırlamada da haber istiyor.
        void OnAttemptStarted(int attempt) => GameEvents.RaiseLevelStarted(gm.LevelNumber);
        void OnCorrectTile(Tile tile) => GameEvents.RaiseCorrectKeyPressed(tile.transform.position);
        void OnWrongTile(Tile tile, int mistakes) => GameEvents.RaiseWrongKeyPressed(mistakes, tile.transform.position);
        void OnWaterChanged(float level) => GameEvents.RaiseWaterLevelChanged(level);
        void OnLevelCompleted(int level) => GameEvents.RaiseLevelCompleted(level);

        void OnPlayerDied(DeathType type) => GameEvents.RaisePlayerDied(
            type == DeathType.Water ? DeathCause.Drowned : DeathCause.SecondMistake, gm.PlayerPosition);
    }
}

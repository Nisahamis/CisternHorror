#if UNITY_EDITOR || DEVELOPMENT_BUILD
using Sarnic.Gorsel;
using UnityEngine;
using UnityEngine.InputSystem;

namespace CisternHorror.KorkuArayuz
{
    /// <summary>
    /// Oynanış kodu henüz yokken korku/arayüzü denemek için klavye test tuşları.
    /// Gerçek oynanış kodu bir LevelStarted olayı gönderdiği anda kendini kapatır,
    /// yani Yeliz'in koduyla çakışmaz. Sadece editörde ve geliştirme derlemesinde vardır.
    /// </summary>
    public class HorrorTestKeys : MonoBehaviour
    {
        bool active = true;
        bool raising;
        bool playing;
        int level = 1;
        int mistakes;
        float water;
        GUIStyle style;

        // Ana menü kapalıysa "BAŞLA" beklenmez.
        void Start() => playing = !HorrorConfig.Load().showMainMenu;

        void OnEnable()
        {
            GameEvents.LevelStarted += OnAnyLevelStarted;
            GameEvents.StartGameRequested += OnStartOrRestart;
            GameEvents.RestartRequested += OnStartOrRestart;
            GameEvents.ReturnToMenuRequested += OnReturnToMenu;
        }

        void OnDisable()
        {
            GameEvents.LevelStarted -= OnAnyLevelStarted;
            GameEvents.StartGameRequested -= OnStartOrRestart;
            GameEvents.RestartRequested -= OnStartOrRestart;
            GameEvents.ReturnToMenuRequested -= OnReturnToMenu;
        }

        // LevelStarted'ı biz göndermediysek gerçek oynanış kodu var demektir: test modunu kapat.
        void OnAnyLevelStarted(int startedLevel)
        {
            if (!raising)
                active = false;
        }

        void OnStartOrRestart()
        {
            if (active)
                StartLevel();
        }

        void OnReturnToMenu()
        {
            playing = false;
            level = 1;
        }

        void StartLevel()
        {
            mistakes = 0;
            water = 0f;
            playing = true;
            Raise(() => GameEvents.RaiseLevelStarted(level));
        }

        void Update()
        {
            var keyboard = Keyboard.current;
            if (!active || !playing || GameEvents.IsPaused || keyboard == null)
                return;

            var position = PlayerPosition();

            if (keyboard.digit1Key.wasPressedThisFrame)
                Raise(() => GameEvents.RaiseCorrectKeyPressed(KeyPosition(position)));

            if (keyboard.digit2Key.wasPressedThisFrame)
            {
                mistakes++;
                Raise(() => GameEvents.RaiseWrongKeyPressed(mistakes, KeyPosition(position)));
                if (mistakes >= 2)
                    Die(DeathCause.SecondMistake, position);
            }

            if (playing && keyboard.digit3Key.wasPressedThisFrame)
            {
                water = Mathf.Min(1f, water + 0.1f);
                Raise(() => GameEvents.RaiseWaterLevelChanged(water));
                if (water >= 1f)
                    Die(DeathCause.Drowned, position);
            }

            if (playing && keyboard.digit4Key.wasPressedThisFrame)
            {
                Raise(() => GameEvents.RaiseLevelCompleted(level));
                playing = false;
            }

            if (playing && keyboard.digit5Key.wasPressedThisFrame)
                Die(DeathCause.Drowned, position);
        }

        void Die(DeathCause cause, Vector3 position)
        {
            playing = false;
            Raise(() => GameEvents.RaisePlayerDied(cause, position));
        }

        void Raise(System.Action action)
        {
            raising = true;
            try { action(); }
            finally { raising = false; }
        }

        static Vector3 PlayerPosition()
        {
            var player = GameObject.FindWithTag("Player");
            if (player != null)
                return player.transform.position;
            var cam = Camera.main;
            return cam != null ? new Vector3(cam.transform.position.x, cam.transform.position.y, 0f) : Vector3.zero;
        }

        static Vector3 KeyPosition(Vector3 playerPosition)
        {
            var result = playerPosition;
            float nearest = float.PositiveInfinity;
            foreach (var tile in FindObjectsByType<MekanikTusGorseli>(FindObjectsInactive.Exclude))
            {
                if (tile.durum != MekanikTusGorseli.Durum.Normal) continue;
                float distance = (tile.transform.position - playerPosition).sqrMagnitude;
                if (distance >= nearest) continue;
                nearest = distance;
                result = tile.transform.position;
            }
            return result;
        }

        void OnGUI()
        {
            if (!active)
                return;
            style ??= new GUIStyle(GUI.skin.label) { wordWrap = true };
            style.fontSize = Mathf.Max(12, Screen.height / 55);
            style.normal.textColor = Color.yellow;
            GUI.Label(new Rect(10f, Screen.height - style.fontSize * 4f, Screen.width - 20f, style.fontSize * 4f),
                "TEST TUŞLARI  1: doğru tuş   2: yanlış tuş   3: su +%10   4: bölümü bitir   5: boğul", style);
        }
    }
}
#endif

using System;
using System.Collections;
using UnityEngine;

namespace Sarnic
{
    public enum GameState { Preview, Playing, Busy, Dead, LevelComplete, Paused, Menu, LevelOpening }

    /// <summary>
    /// Oyunun beyni: bölüm üretir, rotayı gösterir, ışıkları söndürür, doğru/yanlış tuşu kontrol eder,
    /// hata haklarını sayar, ölümü, yeniden başlamayı ve bölüm geçişini yönetir.
    ///
    /// Hızlı test: boş bir sahnede boş bir GameObject oluştur, bu scripti ekle, Play'e bas.
    /// Eksik olan her şey otomatik oluşturulur.
    /// </summary>
    [DefaultExecutionOrder(-100)]
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        [Header("Bağlantılar (boşsa otomatik bulunur/oluşturulur)")]
        public LevelBuilder builder;
        public PlayerController player;
        public WaterController water;
        public CameraFollow cameraFollow;
        public DarknessController darkness;
        public ScreenFader fader;

        [Header("Bölüm üretimi")]
        public int startLevel = 1;
        [Tooltip("Kapalıysa bölümler hep aynı seed ile üretilir (test ve hata ayıklama için).")]
        public bool randomSeed = true;
        public int fixedSeed = 12345;
        public DifficultySettings difficulty = new DifficultySettings();

        [Header("Rota gösterimi")]
        public bool showRoutePreview = true;
        [Range(.25f, 2f), Tooltip("Kamera, parlamalar ve rota geçişlerinin süre çarpanı. 1 önceki tempodur.")]
        public float previewDurationScale = .62f;
        [Min(.05f), Tooltip("Karanlık satırlarda bile doğru tuşun görünür kalacağı asgari süre.")]
        public float previewMinimumFlash = .16f;
        public float previewStartDelay = 0.6f;
        [Tooltip("Parlamadan sonra kamera bir sonraki satıra geçmeden önceki kısa bekleme.")]
        public float previewGapAfterFlash = 0.1f;
        [Tooltip("Satır arasında korku efekti için ayrılan süre (sn). 0 = hiç.")]
        public float previewScareSlotSeconds = 0.5f;
        [Range(0f, 1f), Tooltip("Bir satır arasında korku anı olma ihtimali = bu değer x bölümün korku yoğunluğu.")]
        public float previewScareSlotChance = 0.5f;
        public float previewBlackoutSeconds = 0.35f;
        public float previewBlackHoldSeconds = 0.3f;
        [Min(0f)] public float previewExitHoldSeconds = .3f;
        [Tooltip("Başlangıca döndükten sonra ışıklar sönmeden önceki bekleme.")]
        public float pauseBeforeLightsOut = 0.4f;
        [Tooltip("Bu kadar ölümden sonra rota bir kez daha gösterilir. 0 = hiç.")]
        public int routeReplayAfterDeaths = 3;

        [Header("Kurallar")]
        [Tooltip("Bu sayıya ulaşan yanlış seçim ölüm demek (tasarım: 2).")]
        public int maxMistakes = 2;
        [Tooltip("Doğru tuşa basınca aynı satırdaki diğer tuşlar bu kadar sonra suya düşer.")]
        public float otherTilesSinkDelay = 0.15f;
        [Tooltip("İlk yanlıştan sonra karakter bu kadar bekleyip son güvenli yerine geri zıplar, yanlış tuş batar.")]
        public float wrongTileReturnDelay = 0.6f;
        [Range(0f, 1f), Tooltip("İlk hatadan sonra korku yoğunluğuna eklenen değer.")]
        public float scareBoostAfterMistake = 0.3f;

        [Header("Geçişler")]
        [Tooltip("Kapalıysa ölüm ekranındaki 'Tekrar' butonu RestartAttempt() çağırmalı.")]
        public bool autoRestartAfterDeath = true;
        public float deathRestartDelay = 2.5f;
        [Tooltip("Kapalıysa bölüm sonu ekranındaki 'Devam' butonu NextLevel() çağırmalı.")]
        public bool autoNextLevel = true;
        public float levelCompleteDelay = 1.5f;
        public float transitionFadeSeconds = 0.3f;

        public GameState State { get; private set; }
        public LevelData CurrentLevel { get; private set; }
        public int LevelNumber => CurrentLevel != null ? CurrentLevel.levelNumber : 0;
        public int Mistakes { get; private set; }
        public int MistakesLeft => Mathf.Max(0, maxMistakes - Mistakes);
        public int Attempt { get; private set; }
        public int DeathsSincePreview { get; private set; }
        public int CurrentRow => player != null ? player.CurrentRow : -1;
        public Vector3 PlayerPosition => player != null ? player.transform.position : Vector3.zero;
        /// <summary>Rota gösteriliyor mu? (3. kişi: bu sırada tuş parlamalarını örtmeyin.)</summary>
        public bool IsShowingRoute => State == GameState.Preview;

        /// <summary>
        /// 3. kişinin korku sistemi için önerilen yoğunluk (0..1): bölüm zorluğu + ilk hatadan sonra artış.
        /// Görünme sıklığını ve yakınlığını buna göre ayarlayın.
        /// </summary>
        public float ScareIntensity =>
            CurrentLevel == null ? 0f : Mathf.Clamp01(CurrentLevel.scareIntensity + (Mistakes > 0 ? scareBoostAfterMistake : 0f));

        const string BestKey = "Sarnic_BestLevel";
        const string CheckpointKey = "Sarnic_CurrentLevel";
#if UNITY_EDITOR
        public static string EditorSavePrefix { get; set; } = "";
#endif
        /// <summary>Tamamlanan en yüksek bölüm (kişisel rekor).</summary>
        public static int BestLevel => PlayerPrefs.GetInt(SaveKey(BestKey), 0);
        public bool ResumeProgress { get; set; }
        public Func<int, IEnumerator> LevelTitle { get; set; }

        Vector3 lastSafePosition;
        int lastSafeRow;
        GameState stateBeforePause;
        Coroutine pending;

        void Awake()
        {
            Instance = this;
            EnsureComponents();
            SetState(GameState.Menu);
        }

        void OnDestroy()
        {
            if (Instance == this) Instance = null;
            if (State == GameState.Paused) Time.timeScale = 1f;
        }

        [Tooltip("Kapalıysa oyun, menüden StartGame() çağrılınca başlar.")]
        public bool startOnPlay = true;

        void Start()
        {
            if (startOnPlay) StartLevel(startLevel);
        }

        /// <summary>Menüdeki "Başla" ile kayıtlı bölümü başlangıcından açar.</summary>
        public void StartGame()
        {
            if (State != GameState.Menu) return;
            int level = ResumeProgress ? Mathf.Max(startLevel, BestLevel + 1) : startLevel;
            OpenLevel((ResumeProgress ? LoadCheckpoint() : null) ?? GenerateLevel(level));
        }

        public void ReturnToMenu()
        {
            StopPending();
            if (State == GameState.Paused) Time.timeScale = 1f;
            SetState(GameState.Menu);
            water.Running = false;
            water.ResetWater(0f, 0f);
            player.CancelJump();
            cameraFollow.StopMove();
            darkness.SetInstant(0f);
            fader.FadeTo(0f, transitionFadeSeconds);
            builder.Clear();
            CurrentLevel = null;
        }

        void Update()
        {
            if ((State == GameState.Playing || State == GameState.Busy) && water.IsFull)
                Die(DeathType.Water);
        }

        // ---------------- Bölüm akışı ----------------

        /// <summary>Yeni bir bölüm üretir, rotayı gösterir ve başlatır.</summary>
        public void StartLevel(int levelNumber) => OpenLevel(GenerateLevel(levelNumber));

        LevelData GenerateLevel(int level)
        {
            int seed = randomSeed ? UnityEngine.Random.Range(int.MinValue, int.MaxValue) : fixedSeed + level;
            return LevelGenerator.Generate(level, seed, difficulty);
        }

        static string SaveKey(string name)
        {
#if UNITY_EDITOR
            return EditorSavePrefix + name;
#else
            return name;
#endif
        }

        static LevelData LoadCheckpoint()
        {
            string json = PlayerPrefs.GetString(SaveKey(CheckpointKey));
            if (string.IsNullOrEmpty(json)) return null;
            try
            {
                var level = JsonUtility.FromJson<LevelData>(json);
                if (level == null || level.levelNumber <= 0 || level.rows == null || level.rows.Count == 0)
                    return null;
                foreach (var row in level.rows)
                    if (row?.colors == null || row.Count is not (2 or 3) ||
                        row.safeIndex < 0 || row.safeIndex >= row.Count)
                        return null;
                return level;
            }
            catch (ArgumentException) { return null; }
        }

        void OpenLevel(LevelData level)
        {
            StopPending();
            SetState(GameState.LevelOpening);
            CurrentLevel = level;
            if (ResumeProgress)
            {
                string checkpoint = JsonUtility.ToJson(level);
                if (PlayerPrefs.GetString(SaveKey(CheckpointKey)) != checkpoint)
                {
                    PlayerPrefs.SetString(SaveKey(CheckpointKey), checkpoint);
                    PlayerPrefs.Save();
                }
            }
            builder.Build(level);
            cameraFollow.SetBounds(builder.Bounds);
            Attempt = 0;
            DeathsSincePreview = 0;
            GameEvents.RaiseLevelStarted(level.levelNumber);
            BeginAttempt(showRoutePreview, false, showTitle: LevelTitle != null);
        }

        public void NextLevel()
        {
            if (State != GameState.LevelComplete) return;
            int next = LevelNumber + 1;
            var checkpoint = ResumeProgress ? LoadCheckpoint() : null;
            OpenLevel(checkpoint != null && checkpoint.levelNumber == next ? checkpoint : GenerateLevel(next));
        }

        /// <summary>
        /// Aynı bölümü AYNI dizilimle baştan başlatır (hafıza mekaniği).
        /// Rota gösterilmez; yalnızca 'Route Replay After Deaths' kadar ölümden sonra bir kez daha gösterilir.
        /// </summary>
        public void RestartAttempt()
        {
            if (CurrentLevel == null || State != GameState.Dead) return;
            StopPending();
            bool replay = showRoutePreview && routeReplayAfterDeaths > 0 && DeathsSincePreview >= routeReplayAfterDeaths;
            BeginAttempt(replay, replay);
        }

        void BeginAttempt(bool preview, bool replay, bool showTitle = false)
        {
            Attempt++;
            Mistakes = 0;
            builder.ResetTiles();
            lastSafePosition = builder.StartPosition;
            lastSafeRow = -1;
            player.TeleportTo(builder.StartPosition, -1);
            water.Running = false;
            water.ResetWater(CurrentLevel.waterStart, CurrentLevel.waterRiseSpeed);
            cameraFollow.LookDirection = builder.DirectionAfter(-1);
            UpdateCameraFocus(-1);
            cameraFollow.Snap();
            darkness.follow = player.transform;
            fader.FadeTo(0f, transitionFadeSeconds);
            GameEvents.RaiseAttemptStarted(Attempt);

            if (showTitle)
                pending = StartCoroutine(Opening(preview));
            else if (preview)
            {
                DeathsSincePreview = 0;
                pending = StartCoroutine(RoutePreview(replay));
            }
            else
            {
                darkness.SetInstant(1f);
                StartPlay();
            }
        }

        IEnumerator Opening(bool preview)
        {
            darkness.SetInstant(darkness.previewDarkness);
            yield return LevelTitle(LevelNumber);
            if (preview) yield return RoutePreview(false);
            else
            {
                darkness.SetInstant(1f);
                pending = null;
                StartPlay();
            }
        }

        IEnumerator RoutePreview(bool replay)
        {
            SetState(GameState.Preview);
            darkness.follow = cameraFollow.transform;
            darkness.SetInstant(darkness.previewDarkness);
            GameEvents.RaiseRoutePreviewStarted(replay);
            float pace = Mathf.Clamp(previewDurationScale, .25f, 2f);
            float cameraSeconds = CurrentLevel.previewSecondsPerRow * pace;
            yield return new WaitForSeconds(previewStartDelay * pace);

            for (int r = 0; r < builder.Rows.Count; r++)
            {
                Vector3 center = builder.RowCenters[r];
                yield return cameraFollow.MoveTo(center, cameraSeconds);

                Tile safe = builder.Rows[r][CurrentLevel.rows[r].safeIndex];
                float flash = Mathf.Max(previewMinimumFlash, CurrentLevel.FlashSecondsFor(r) * pace);
                safe.Flash(flash);
                GameEvents.RaiseSafeTileRevealed(safe);
                yield return new WaitForSeconds(flash + previewGapAfterFlash * pace);

                // Korku anı sadece iki parlama arasında: rota bilgisini asla örtmez.
                bool slot = r < builder.LastRow && previewScareSlotSeconds > 0f &&
                            UnityEngine.Random.value < previewScareSlotChance * CurrentLevel.scareIntensity;
                if (slot)
                {
                    float scareSeconds = previewScareSlotSeconds * pace;
                    GameEvents.RaisePreviewScareSlot(center, r, scareSeconds);
                    yield return new WaitForSeconds(scareSeconds);
                }
            }

            yield return cameraFollow.MoveTo(builder.Exit.LandingPosition, cameraSeconds);
            yield return new WaitForSeconds(previewExitHoldSeconds * pace);

            // Ekran kararır, kamera başlangıca döner.
            yield return fader.FadeTo(1f, previewBlackoutSeconds * pace);
            cameraFollow.LookDirection = builder.DirectionAfter(-1);
            cameraFollow.Snap();
            darkness.follow = player.transform;
            yield return new WaitForSeconds(previewBlackHoldSeconds * pace);
            yield return fader.FadeTo(0f, previewBlackoutSeconds * pace);
            GameEvents.RaiseRoutePreviewEnded();

            // Işıklar söner, su yükselmeye başlar, kontrol açılır.
            yield return new WaitForSeconds(pauseBeforeLightsOut * pace);
            GameEvents.RaiseLightsOut();
            yield return darkness.LightsOut(pace);

            pending = null;
            StartPlay();
        }

        void StartPlay()
        {
            water.Running = true;
            SetState(GameState.Playing);
        }

        // ---------------- Oyuncu olayları (PlayerController çağırır) ----------------

        public void OnPlayerLanded(Tile tile)
        {
            if (State != GameState.Playing) return;
            GameEvents.RaiseTileStepped(tile);

            if (tile.IsSafe)
            {
                tile.Press();
                lastSafePosition = tile.transform.position;
                lastSafeRow = tile.Row;
                cameraFollow.LookDirection = builder.DirectionAfter(tile.Row);
                UpdateCameraFocus(tile.Row);
                foreach (Tile other in builder.Rows[tile.Row])
                    if (other != tile) other.Sink(otherTilesSinkDelay);
                GameEvents.RaiseCorrectTile(tile);
                return;
            }

            Mistakes++;
            tile.Shake();
            GameEvents.RaiseWrongTile(tile, Mistakes);

            if (Mistakes >= maxMistakes)
            {
                Die(DeathType.Monster); // yüksek ses canavarı tetikledi
                return;
            }

            water.Surge(CurrentLevel.surgeAmount); // ilk hata: su aniden yükselir
            pending = StartCoroutine(ReturnAfterWrong(tile));
        }

        IEnumerator ReturnAfterWrong(Tile wrong)
        {
            SetState(GameState.Busy);
            yield return new WaitForSeconds(wrongTileReturnDelay);
            wrong.Sink();
            bool landed = false;
            player.JumpTo(lastSafePosition, lastSafeRow, () => landed = true);
            yield return new WaitUntil(() => landed);
            pending = null;
            if (State == GameState.Busy) SetState(GameState.Playing);
        }

        public void OnPlayerReachedExit()
        {
            if (State != GameState.Playing) return;
            water.Running = false;
            SetState(GameState.LevelComplete);
            darkness.FadeTo(0f, 0.6f); // çıkışın ışığı
            bool bestChanged = LevelNumber > BestLevel;
            if (bestChanged) PlayerPrefs.SetInt(SaveKey(BestKey), LevelNumber);
            if (ResumeProgress)
            {
                var next = GenerateLevel(LevelNumber + 1);
                PlayerPrefs.SetString(SaveKey(CheckpointKey), JsonUtility.ToJson(next));
            }
            if (bestChanged || ResumeProgress) PlayerPrefs.Save();
            GameEvents.RaiseLevelCompleted(LevelNumber);
            if (autoNextLevel) pending = StartCoroutine(FadeThen(levelCompleteDelay, NextLevel));
        }

        /// <summary>
        /// Ölüm. Su yetişirse ya da ikinci yanlışta otomatik çağrılır.
        /// İleride suya düşme gibi başka ölüm yolları eklenirse buradan çağrılmalı.
        /// </summary>
        public void Die(DeathType type)
        {
            if (State != GameState.Playing && State != GameState.Busy) return;
            StopPending();
            player.CancelJump();
            water.Running = false;
            DeathsSincePreview++;
            SetState(GameState.Dead);
            GameEvents.RaisePlayerDied(type);
            if (autoRestartAfterDeath) pending = StartCoroutine(FadeThen(deathRestartDelay, RestartAttempt));
        }

        // ---------------- Duraklatma (3. kişinin menüsü için) ----------------

        public void SetPaused(bool paused)
        {
            if (paused && State is GameState.Menu or GameState.Dead or GameState.LevelComplete) return;
            if (paused && State != GameState.Paused)
            {
                stateBeforePause = State;
                State = GameState.Paused;
                player.InputEnabled = false;
                Time.timeScale = 0f;
            }
            else if (!paused && State == GameState.Paused)
            {
                Time.timeScale = 1f;
                SetState(stateBeforePause);
            }
        }

        // ---------------- Yardımcılar ----------------

        void SetState(GameState s)
        {
            State = s;
            player.InputEnabled = s == GameState.Playing;
        }

        void UpdateCameraFocus(int row)
        {
            cameraFollow.LookPoint = row < builder.LastRow
                ? builder.RowCenters[row + 1]
                : builder.Exit.LandingPosition;
        }

        IEnumerator FadeThen(float wait, Action action)
        {
            yield return new WaitForSeconds(wait);
            yield return fader.FadeTo(1f, transitionFadeSeconds);
            pending = null;
            action(); // yeni deneme ekranı tekrar açar
        }

        void StopPending()
        {
            if (pending != null) StopCoroutine(pending);
            pending = null;
        }

        void EnsureComponents()
        {
            if (builder == null) builder = GetComponent<LevelBuilder>();
            if (builder == null) builder = gameObject.AddComponent<LevelBuilder>();

            if (water == null) water = GetComponent<WaterController>();
            if (water == null) water = gameObject.AddComponent<WaterController>();

            if (darkness == null) darkness = GetComponent<DarknessController>();
            if (darkness == null) darkness = gameObject.AddComponent<DarknessController>();

            Camera cam = cameraFollow != null ? cameraFollow.GetComponent<Camera>() : Camera.main;
            if (cam == null)
            {
                var camGo = new GameObject("Main Camera") { tag = "MainCamera" };
                cam = camGo.AddComponent<Camera>();
                cam.transform.position = new Vector3(0f, 0f, -10f);
                cam.clearFlags = CameraClearFlags.SolidColor;
                cam.backgroundColor = Color.black;
            }
            if (cameraFollow == null) cameraFollow = cam.GetComponent<CameraFollow>();
            if (cameraFollow == null) cameraFollow = cam.gameObject.AddComponent<CameraFollow>();
            if (fader == null) fader = cam.GetComponent<ScreenFader>();
            if (fader == null) fader = cam.gameObject.AddComponent<ScreenFader>();

            if (player == null) player = FindAnyObjectByType<PlayerController>();
            if (player == null) player = CreatePlaceholderPlayer();

            player.Init(this, builder, cam);
            cameraFollow.target = player.transform;
            darkness.follow = player.transform;
        }

        static PlayerController CreatePlaceholderPlayer()
        {
            var go = new GameObject("Player (placeholder)");
            go.transform.localScale = new Vector3(0.6f, 0.6f, 1f);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = Placeholder.Circle;
            sr.color = new Color(0.95f, 0.85f, 0.7f);
            sr.sortingOrder = 60; // karanlık katmanın (50) üstünde
            return go.AddComponent<PlayerController>();
        }
    }
}

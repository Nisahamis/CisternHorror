using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

namespace CisternHorror.KorkuArayuz
{
    /// <summary>
    /// Bütün arayüz koddan kurulur (sahne dosyasına dokunmaz, ekiple çakışmaz):
    /// ana menü, HUD (bölüm, hata hakları, su çubuğu), kırmızı flaş,
    /// gerilimle koyulaşan karanlık kenarlık (vignette), bölüm yazısı,
    /// duraklatma menüsü ve ölüm ekranı.
    /// </summary>
    public class HorrorUI : MonoBehaviour
    {
        public static HorrorUI Instance { get; private set; }

        static readonly Color Blood = new Color(0.75f, 0.05f, 0.05f);
        static readonly Color Bone = new Color(0.85f, 0.82f, 0.74f);
        static readonly Color WaterColor = new Color(0.15f, 0.45f, 0.5f, 0.9f);
        static readonly Color EmptySlot = new Color(0.25f, 0.25f, 0.25f, 0.8f);

        Font font;
        GameObject hud;
        Text levelText;
        readonly Image[] mistakeIcons = new Image[2];
        RectTransform waterFill;
        Image waterFillImage;
        Image flash;
        Image vignette;
        CanvasGroup menu, death, banner, pause;
        Text bannerText, deathTitle, deathSubtitle, bestText, soundLabel;
        RectTransform safeArea;
        Rect appliedSafeArea;

        int mistakes;
        float water;
        float fear;             // bölümle artan korku, 0-1
        bool playing;
        Coroutine flashRoutine, bannerRoutine, deathRoutine;

        void Awake()
        {
            Instance = this;
            Time.timeScale = 1f;
            AudioListener.pause = false;
            font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            Build();
            EnsureEventSystem();

            RefreshBest();
            RefreshSoundLabel();
            bool showMenu = HorrorConfig.Load().showMainMenu;
            SetVisible(menu, showMenu);
            hud.SetActive(!showMenu);
        }

        void OnDestroy()
        {
            if (Instance != this)
                return;
            Instance = null;
            Time.timeScale = 1f;
            AudioListener.pause = false;
        }

        void OnEnable()
        {
            GameEvents.LevelStarted += OnLevelStarted;
            GameEvents.WrongKeyPressed += OnWrongKey;
            GameEvents.WaterLevelChanged += SetWater;
            GameEvents.LevelCompleted += OnLevelCompleted;
            GameEvents.PlayerDied += OnPlayerDied;
        }

        void OnDisable()
        {
            GameEvents.LevelStarted -= OnLevelStarted;
            GameEvents.WrongKeyPressed -= OnWrongKey;
            GameEvents.WaterLevelChanged -= SetWater;
            GameEvents.LevelCompleted -= OnLevelCompleted;
            GameEvents.PlayerDied -= OnPlayerDied;
        }

        void Update()
        {
            ApplySafeArea();

            // Android'in geri tuşu da Escape olarak gelir.
            if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
                SetPaused(!GameEvents.IsPaused);

            // Bölüm ilerledikçe, su yükseldikçe ve hata yapıldıkça ekran kenarları kararır ve nabız gibi atar.
            float tension = Mathf.Clamp01(Mathf.Max(water, mistakes * 0.4f));
            float pulse = tension > 0.5f
                ? Mathf.Sin(Time.unscaledTime * Mathf.Lerp(2f, 7f, tension)) * 0.06f * tension
                : 0f;
            var color = vignette.color;
            color.a = Mathf.Clamp01(Mathf.Lerp(Mathf.Lerp(0.45f, 0.75f, fear), 0.98f, tension) + pulse);
            vignette.color = color;
        }

        // Telefon arka plana alınınca (arama gelmesi gibi) oyun kendiliğinden duraklar.
        void OnApplicationPause(bool inBackground)
        {
            if (inBackground)
                SetPaused(true);
        }

        // ---------------- Olaylar ----------------

        void OnLevelStarted(int level)
        {
            SetPaused(false);
            playing = true;
            fear = HorrorProgress.FearFor(level);
            if (!Sarnic.GameManager.Instance) HorrorProgress.RecordLevel(level);
            mistakes = 0;
            RefreshMistakes();
            SetWater(0f);
            levelText.text = "BÖLÜM " + level;
            if (deathRoutine != null)
                StopCoroutine(deathRoutine);
            SetVisible(death, false);
            SetVisible(menu, false);
            hud.SetActive(true);
            ShowBanner("BÖLÜM " + level, 1.6f);
        }

        void OnWrongKey(int mistakeCount, Vector3 keyPosition)
        {
            mistakes = Mathf.Clamp(mistakeCount, 0, mistakeIcons.Length);
            RefreshMistakes();
            Flash(mistakeCount >= 2 ? 0.7f : 0.45f);
        }

        void OnPlayerDied(DeathCause cause, Vector3 playerPosition)
        {
            SetPaused(false);
            playing = false;
        }

        void OnLevelCompleted(int level)
        {
            playing = false;
            ShowBanner("ÇIKIŞA ULAŞTIN", 1.4f);
        }

        void SetWater(float level)
        {
            water = Mathf.Clamp01(level);
            waterFill.anchorMax = new Vector2(1f, water);
            waterFillImage.color = Color.Lerp(WaterColor, Blood, Mathf.InverseLerp(0.6f, 1f, water));
        }

        void RefreshMistakes()
        {
            for (int i = 0; i < mistakeIcons.Length; i++)
                mistakeIcons[i].color = i < mistakes ? Blood : EmptySlot;
        }

        // ---------------- Dışarıdan çağrılanlar ----------------

        /// <summary>Ekranı kısa süre kırmızıya boyar. strength: 0-1 arası.</summary>
        public void Flash(float strength)
        {
            if (flashRoutine != null)
                StopCoroutine(flashRoutine);
            flashRoutine = StartCoroutine(FlashRoutine(strength));
        }

        /// <summary>Canavar saldırısı bitince MonsterDirector çağırır.</summary>
        public void ShowDeathScreen(DeathCause cause)
        {
            deathTitle.text = cause == DeathCause.Drowned ? "SULAR SENİ YUTTU" : "CANAVAR SENİ BULDU";
            deathSubtitle.text = "Tuşlar değişmedi. Rotayı hatırla.";
            hud.SetActive(false);
            if (deathRoutine != null)
                StopCoroutine(deathRoutine);
            deathRoutine = StartCoroutine(Fade(death, 0f, 1f, 0.6f));
        }

        void OnStartClicked()
        {
            SetVisible(menu, false);
            hud.SetActive(true);
            GameEvents.RaiseStartGameRequested();
        }

        void SetPaused(bool paused)
        {
            if (paused == GameEvents.IsPaused || (paused && !playing))
                return;
            Time.timeScale = paused ? 0f : 1f;
            AudioListener.pause = paused;
            SetVisible(pause, paused);
            GameEvents.RaisePauseChanged(paused);
        }

        void OnSoundClicked()
        {
            HorrorProgress.Muted = !HorrorProgress.Muted;
            RefreshSoundLabel();
        }

        internal void ToggleSound() => OnSoundClicked();
        internal void ReturnToMenu() => OnMenuClicked();

        void OnMenuClicked()
        {
            SetPaused(false);
            playing = false;
            fear = 0f;
            mistakes = 0;
            RefreshMistakes();
            SetWater(0f);
            RefreshBest();
            if (bannerRoutine != null)
                StopCoroutine(bannerRoutine);
            SetVisible(banner, false);
            SetVisible(death, false);
            hud.SetActive(false);
            SetVisible(menu, true);
            GameEvents.RaiseReturnToMenuRequested();
        }

        void RefreshSoundLabel() => soundLabel.text = HorrorProgress.Muted ? "SES: KAPALI" : "SES: AÇIK";

        void RefreshBest()
        {
            int best = Sarnic.GameManager.Instance ? Sarnic.GameManager.BestLevel : HorrorProgress.BestLevel;
            bestText.text = best > 0 ? "EN İYİ: BÖLÜM " + best : "";
        }

        void OnRestartClicked()
        {
            SetVisible(death, false);
            hud.SetActive(true);
            GameEvents.RaiseRestartRequested();
        }

        // ---------------- Animasyonlar ----------------

        IEnumerator FlashRoutine(float strength)
        {
            const float duration = 0.45f;
            for (float t = 0f; t < duration; t += Time.unscaledDeltaTime)
            {
                SetAlpha(flash, Mathf.Lerp(strength, 0f, t / duration));
                yield return null;
            }
            SetAlpha(flash, 0f);
        }

        void ShowBanner(string text, float hold)
        {
            bannerText.text = text;
            if (bannerRoutine != null)
                StopCoroutine(bannerRoutine);
            bannerRoutine = StartCoroutine(BannerRoutine(hold));
        }

        IEnumerator BannerRoutine(float hold)
        {
            yield return Fade(banner, 0f, 1f, 0.4f, interactive: false);
            yield return new WaitForSecondsRealtime(hold);
            yield return Fade(banner, 1f, 0f, 0.6f, interactive: false);
        }

        static IEnumerator Fade(CanvasGroup group, float from, float to, float duration, bool interactive = true)
        {
            group.interactable = false;
            group.blocksRaycasts = interactive && to > 0f;
            for (float t = 0f; t < duration; t += Time.unscaledDeltaTime)
            {
                group.alpha = Mathf.Lerp(from, to, t / duration);
                yield return null;
            }
            group.alpha = to;
            group.interactable = interactive && to > 0f;
        }

        static void SetVisible(CanvasGroup group, bool visible)
        {
            group.alpha = visible ? 1f : 0f;
            group.interactable = visible;
            group.blocksRaycasts = visible;
        }

        static void SetAlpha(Graphic graphic, float alpha)
        {
            var color = graphic.color;
            color.a = alpha;
            graphic.color = color;
        }

        // ---------------- Arayüzü kurma ----------------

        void Build()
        {
            var canvasObject = new GameObject("HorrorCanvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            canvasObject.transform.SetParent(transform, false);
            var canvas = canvasObject.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 100;
            var scaler = canvasObject.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1080f, 1920f);
            scaler.matchWidthOrHeight = 0.5f;
            var root = canvasObject.transform;

            // Karanlık kenarlık
            vignette = NewImage("Vignette", root, Color.black);
            vignette.sprite = MakeVignetteSprite();
            Stretch(vignette.rectTransform);

            // HUD
            var hudRect = NewRect("HUD", root);
            Stretch(hudRect);
            safeArea = hudRect;
            hud = hudRect.gameObject;

            levelText = NewText("Level", hudRect, "BÖLÜM 1", 56, TextAnchor.UpperLeft, Bone);
            Place(levelText.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(60f, -60f), new Vector2(500f, 80f));

            var mistakeLabel = NewText("MistakeLabel", hudRect, "HATA", 40, TextAnchor.MiddleRight, Bone);
            Place(mistakeLabel.rectTransform, new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-260f, -190f), new Vector2(200f, 70f));
            for (int i = 0; i < mistakeIcons.Length; i++)
            {
                var icon = NewImage("Mistake" + i, hudRect, EmptySlot);
                Place(icon.rectTransform, new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-60f - i * 90f, -190f), new Vector2(70f, 70f));
                mistakeIcons[i] = icon;
            }

            var waterBar = NewImage("WaterBar", hudRect, new Color(0f, 0f, 0f, 0.55f));
            Place(waterBar.rectTransform, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(40f, -40f), new Vector2(36f, 900f));
            waterFillImage = NewImage("Fill", waterBar.transform, WaterColor);
            waterFill = waterFillImage.rectTransform;
            waterFill.anchorMin = Vector2.zero;
            waterFill.anchorMax = new Vector2(1f, 0f);
            waterFill.offsetMin = Vector2.zero;
            waterFill.offsetMax = Vector2.zero;
            var waterLabel = NewText("Label", waterBar.transform, "SU", 34, TextAnchor.LowerCenter, Bone);
            Place(waterLabel.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 0f), new Vector2(0f, 10f), new Vector2(120f, 50f));

            var pauseRect = (RectTransform)NewButton("PauseButton", hudRect, "", Vector2.zero, () => SetPaused(true)).transform.parent;
            Place(pauseRect, new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-60f, -50f), new Vector2(110f, 110f));
            Place(NewImage("BarLeft", pauseRect, Bone).rectTransform, Center, Center, new Vector2(-16f, 0f), new Vector2(14f, 50f));
            Place(NewImage("BarRight", pauseRect, Bone).rectTransform, Center, Center, new Vector2(16f, 0f), new Vector2(14f, 50f));

            // Kırmızı flaş
            flash = NewImage("Flash", root, new Color(Blood.r, Blood.g, Blood.b, 0f));
            Stretch(flash.rectTransform);

            // Bölüm yazısı
            banner = NewGroup("Banner", root);
            bannerText = NewText("Text", banner.transform, "", 110, TextAnchor.MiddleCenter, Bone);
            Stretch(bannerText.rectTransform);
            bannerText.gameObject.AddComponent<Outline>().effectColor = Color.black;
            SetVisible(banner, false);

            // Ölüm ekranı
            death = NewGroup("Death", root);
            Stretch(NewImage("Background", death.transform, new Color(0f, 0f, 0f, 0.88f)).rectTransform);
            deathTitle = NewText("Title", death.transform, "", 88, TextAnchor.MiddleCenter, Blood);
            Place(deathTitle.rectTransform, Center, Center, new Vector2(0f, 260f), new Vector2(1000f, 220f));
            deathSubtitle = NewText("Subtitle", death.transform, "", 46, TextAnchor.MiddleCenter, Bone);
            Place(deathSubtitle.rectTransform, Center, Center, new Vector2(0f, 90f), new Vector2(1000f, 120f));
            NewButton("RetryButton", death.transform, "TEKRAR DENE", new Vector2(0f, -200f), OnRestartClicked);
            NewButton("DeathMenuButton", death.transform, "ANA MENÜ", new Vector2(0f, -390f), OnMenuClicked);
            SetVisible(death, false);

            // Duraklatma menüsü
            pause = NewGroup("Pause", root);
            var pauseBackground = NewImage("Background", pause.transform, new Color(0f, 0f, 0f, 0.85f));
            pauseBackground.raycastTarget = true;
            Stretch(pauseBackground.rectTransform);
            var pauseTitle = NewText("Title", pause.transform, "DURAKLATILDI", 100, TextAnchor.MiddleCenter, Bone);
            Place(pauseTitle.rectTransform, Center, Center, new Vector2(0f, 380f), new Vector2(1000f, 200f));
            NewButton("ResumeButton", pause.transform, "DEVAM ET", new Vector2(0f, 130f), () => SetPaused(false));
            soundLabel = NewButton("SoundButton", pause.transform, "", new Vector2(0f, -60f), OnSoundClicked);
            NewButton("PauseMenuButton", pause.transform, "ANA MENÜ", new Vector2(0f, -250f), OnMenuClicked);
            SetVisible(pause, false);

            // Ana menü
            menu = NewGroup("Menu", root);
            Stretch(NewImage("Background", menu.transform, new Color(0.01f, 0.015f, 0.02f, 0.97f)).rectTransform);
            var title = NewText("Title", menu.transform, "CISTERN\nHORROR", 140, TextAnchor.MiddleCenter, Blood);
            Place(title.rectTransform, Center, Center, new Vector2(0f, 420f), new Vector2(1000f, 420f));
            title.gameObject.AddComponent<Shadow>().effectDistance = new Vector2(6f, -6f);
            var subtitle = NewText("Subtitle", menu.transform, "Sarnıçtan çık.\nDoğru tuşları hatırla.\nSu yükseliyor.", 48, TextAnchor.MiddleCenter, Bone);
            Place(subtitle.rectTransform, Center, Center, new Vector2(0f, 60f), new Vector2(1000f, 260f));
            NewButton("StartButton", menu.transform, "BAŞLA", new Vector2(0f, -300f), OnStartClicked);
            bestText = NewText("Best", menu.transform, "", 48, TextAnchor.MiddleCenter, Bone);
            Place(bestText.rectTransform, Center, Center, new Vector2(0f, -470f), new Vector2(1000f, 100f));
        }

        static readonly Vector2 Center = new Vector2(0.5f, 0.5f);

        // HUD'u kamera çentiğinin dışında tutar.
        void ApplySafeArea()
        {
            var area = Screen.safeArea;
            if (area == appliedSafeArea || Screen.width <= 0 || Screen.height <= 0)
                return;
            appliedSafeArea = area;
            var screen = new Vector2(Screen.width, Screen.height);
            safeArea.anchorMin = area.min / screen;
            safeArea.anchorMax = area.max / screen;
        }

        void EnsureEventSystem()
        {
            if (FindAnyObjectByType<EventSystem>() != null)
                return;
            var eventSystem = new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
            eventSystem.transform.SetParent(transform, false);
        }

        static RectTransform NewRect(string name, Transform parent)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            return (RectTransform)go.transform;
        }

        static Image NewImage(string name, Transform parent, Color color)
        {
            var image = NewRect(name, parent).gameObject.AddComponent<Image>();
            image.color = color;
            image.raycastTarget = false;
            return image;
        }

        Text NewText(string name, Transform parent, string content, int size, TextAnchor anchor, Color color)
        {
            var text = NewRect(name, parent).gameObject.AddComponent<Text>();
            text.font = font;
            text.text = content;
            text.fontSize = size;
            text.alignment = anchor;
            text.color = color;
            text.raycastTarget = false;
            text.horizontalOverflow = HorizontalWrapMode.Wrap;
            text.verticalOverflow = VerticalWrapMode.Overflow;
            return text;
        }

        static CanvasGroup NewGroup(string name, Transform parent)
        {
            var rect = NewRect(name, parent);
            Stretch(rect);
            return rect.gameObject.AddComponent<CanvasGroup>();
        }

        Text NewButton(string name, Transform parent, string label, Vector2 position, UnityAction onClick)
        {
            var background = NewImage(name, parent, new Color(0.12f, 0.02f, 0.02f, 0.95f));
            background.raycastTarget = true;
            Place(background.rectTransform, Center, Center, position, new Vector2(560f, 140f));
            var outline = background.gameObject.AddComponent<Outline>();
            outline.effectColor = Blood;
            outline.effectDistance = new Vector2(4f, -4f);

            var button = background.gameObject.AddComponent<Button>();
            button.targetGraphic = background;
            var colors = button.colors;
            colors.highlightedColor = new Color(1f, 0.75f, 0.75f);
            colors.pressedColor = new Color(0.6f, 0.3f, 0.3f);
            button.colors = colors;
            button.onClick.AddListener(onClick);

            var text = NewText("Label", background.transform, label, 64, TextAnchor.MiddleCenter, Bone);
            Stretch(text.rectTransform);
            return text;
        }

        static void Stretch(RectTransform rect)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
        }

        static void Place(RectTransform rect, Vector2 anchor, Vector2 pivot, Vector2 position, Vector2 size)
        {
            rect.anchorMin = anchor;
            rect.anchorMax = anchor;
            rect.pivot = pivot;
            rect.anchoredPosition = position;
            rect.sizeDelta = size;
        }

        static Sprite MakeVignetteSprite()
        {
            const int size = 128;
            var texture = new Texture2D(size, size, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
            var pixels = new Color32[size * size];
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float dx = (x + 0.5f) / size * 2f - 1f;
                    float dy = (y + 0.5f) / size * 2f - 1f;
                    float distance = Mathf.Sqrt(dx * dx + dy * dy) / 1.4142f;
                    float alpha = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.3f, 0.95f, distance));
                    pixels[y * size + x] = new Color32(255, 255, 255, (byte)(alpha * 255f));
                }
            }
            texture.SetPixels32(pixels);
            texture.Apply();
            return Sprite.Create(texture, new Rect(0f, 0f, size, size), new Vector2(0.5f, 0.5f));
        }
    }
}

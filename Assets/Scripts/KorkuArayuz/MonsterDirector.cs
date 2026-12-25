using System.Collections;
using Sarnic.Gorsel;
using UnityEngine;

namespace CisternHorror.KorkuArayuz
{
    /// <summary>
    /// Canavarın sahnedeki davranışı:
    /// - İlk yanlış tuşta karanlıkta kırmızı gözler belirir ve uzaktan hırıltı gelir.
    /// - 2. bölümden itibaren gözler hata yapılmasa da belirir, bölüm ilerledikçe sıklaşır.
    /// - Ölümde canavar oyuncunun arkasından (ya da sudan) gelir, saldırır, sonra ölüm ekranı açılır.
    /// </summary>
    public class MonsterDirector : MonoBehaviour
    {
        const int SortingOrder = 1000;

        Sprite monsterSprite;
        Sprite eyesSprite;
        Material unlitMaterial;
        SpriteRenderer monster;
        SpriteRenderer eyes;
        Coroutine glimpseRoutine;
        Coroutine attackRoutine;
        bool playing;
        float fear;             // bölümle artan korku, 0-1
        float nextGlimpse;
        SarnicGozYuvasi lastEyeSocket;

        void Awake()
        {
            var config = HorrorConfig.Load();
            monsterSprite = config.monsterSprite ? config.monsterSprite : ProceduralSprites.Monster();
            eyesSprite = config.monsterEyesSprite ? config.monsterEyesSprite : ProceduralSprites.Eyes();

            // Işıksız malzeme: sahne ne kadar karanlık olursa olsun gözler parlar.
            var shader = Shader.Find("Universal Render Pipeline/2D/Sprite-Unlit-Default");
            if (shader != null)
                unlitMaterial = new Material(shader);
        }

        void OnEnable()
        {
            GameEvents.WrongKeyPressed += OnWrongKey;
            GameEvents.PlayerDied += OnPlayerDied;
            GameEvents.LevelStarted += OnLevelStarted;
            GameEvents.RestartRequested += HideAll;
            GameEvents.LevelCompleted += OnLevelCompleted;
            GameEvents.ReturnToMenuRequested += OnReturnToMenu;
        }

        void OnDisable()
        {
            GameEvents.WrongKeyPressed -= OnWrongKey;
            GameEvents.PlayerDied -= OnPlayerDied;
            GameEvents.LevelStarted -= OnLevelStarted;
            GameEvents.RestartRequested -= HideAll;
            GameEvents.LevelCompleted -= OnLevelCompleted;
            GameEvents.ReturnToMenuRequested -= OnReturnToMenu;
        }

        void Update()
        {
            var oyun = Sarnic.GameManager.Instance;
            if (playing && fear > 0f && Time.time >= nextGlimpse &&
                (!oyun || oyun.State == Sarnic.GameState.Playing))
                StartGlimpse();
        }

        void OnLevelStarted(int level)
        {
            HideAll();
            fear = HorrorProgress.FearFor(level);
            playing = true;
            ScheduleGlimpse();
        }

        void OnLevelCompleted(int level)
        {
            playing = false;
            HideAll();
        }

        void OnReturnToMenu()
        {
            playing = false;
            HideAll();
        }

        // Başlarda 20-30, ileri bölümlerde 6-9 saniyede bir.
        void ScheduleGlimpse() =>
            nextGlimpse = Time.time + Mathf.Lerp(24f, 6f, fear) * Random.Range(0.9f, 1.4f);

        internal void ShowPreviewGlimpse(float seconds) => StartGlimpse(seconds);

        void StartGlimpse(float seconds = 1.55f)
        {
            if (glimpseRoutine != null)
                StopCoroutine(glimpseRoutine);
            glimpseRoutine = StartCoroutine(Glimpse(seconds));
            ScheduleGlimpse();
        }

        void OnWrongKey(int mistakeCount, Vector3 keyPosition)
        {
            CameraShake.Shake(mistakeCount >= 2 ? 0.35f : 0.18f, 0.3f);
            Haptics.Vibrate(120, 160);
            if (mistakeCount == 1)
                StartGlimpse();
        }

        void OnPlayerDied(DeathCause cause, Vector3 playerPosition)
        {
            playing = false;
            if (glimpseRoutine != null)
                StopCoroutine(glimpseRoutine);
            if (attackRoutine != null)
                StopCoroutine(attackRoutine);
            if (eyes != null)
                eyes.gameObject.SetActive(false);
            attackRoutine = StartCoroutine(Attack(cause, playerPosition));
        }

        void HideAll()
        {
            if (glimpseRoutine != null)
                StopCoroutine(glimpseRoutine);
            if (attackRoutine != null)
                StopCoroutine(attackRoutine);
            if (monster != null)
                monster.gameObject.SetActive(false);
            if (eyes != null)
                eyes.gameObject.SetActive(false);
        }

        IEnumerator Glimpse(float seconds)
        {
            var cam = Camera.main;
            if (cam == null)
                yield break;

            eyes = Prepare(eyes, eyesSprite, "MonsterEyes");
            float halfHeight = cam.orthographicSize;
            float halfWidth = halfHeight * cam.aspect;
            float side = Random.value < 0.5f ? -1f : 1f;
            var center = cam.transform.position;
            eyes.transform.position = new Vector3(center.x + side * halfWidth * 0.75f, center.y + halfHeight * Random.Range(-0.7f, 0.4f), 0f);
            eyes.transform.localScale = Vector3.one * halfWidth * 0.35f;
            var socket = SarnicGozYuvasi.Sec(cam, lastEyeSocket) ?? SarnicGozYuvasi.Sec(cam);
            if (socket)
            {
                eyes.transform.position = socket.transform.position;
                eyes.transform.localScale = Vector3.one * socket.Olcek;
                eyes.sortingOrder = socket.CizimSirasi;
            }
            else
                eyes.sortingOrder = SortingOrder;
            lastEyeSocket = socket;

            HorrorAudio.Instance?.PlayDistantGrowl();
            yield return FadeSprite(eyes, 0f, 1f, seconds * (0.35f / 1.55f));
            yield return new WaitForSeconds(seconds * (0.7f / 1.55f));
            yield return FadeSprite(eyes, 1f, 0f, seconds * (0.5f / 1.55f));
            eyes.gameObject.SetActive(false);
        }

        IEnumerator Attack(DeathCause cause, Vector3 playerPosition)
        {
            var cam = Camera.main;
            float size = (cam != null ? cam.orthographicSize : 5f) * 0.9f;
            playerPosition.z = 0f;

            // Ölüm nedeni "arkadan gelen canavar" ise aşağıdan uzaktan, "boğulma" ise ayağın dibinden çıkar.
            var game = Sarnic.GameManager.Instance;
            Vector3 behind = game && game.cameraFollow ? -(Vector3)game.cameraFollow.LookDirection : Vector3.down;
            var start = playerPosition + (cause == DeathCause.Drowned ? Vector3.down * .6f : behind * 1.2f) * size;
            float approach = cause == DeathCause.Drowned ? 0.5f : 0.8f;

            monster = Prepare(monster, monsterSprite, "Monster");
            monster.transform.position = start;
            SetAlpha(monster, 0f);
            HorrorAudio.Instance?.PlayRoar();

            var closeIn = Vector3.Lerp(start, playerPosition, 0.6f);
            for (float t = 0f; t < approach; t += Time.unscaledDeltaTime)
            {
                float k = t / approach;
                monster.transform.position = Vector3.Lerp(start, closeIn, k * k);
                monster.transform.localScale = Vector3.one * size * Mathf.Lerp(0.6f, 0.9f, k);
                SetAlpha(monster, k);
                yield return null;
            }

            // Saldırı anı
            CameraShake.Shake(0.6f, 0.5f);
            HorrorUI.Instance?.Flash(0.8f);
            HorrorAudio.Instance?.PlayAttack();
            Haptics.Vibrate(600, 255);
            SetAlpha(monster, 1f);
            const float lunge = 0.18f;
            for (float t = 0f; t < lunge; t += Time.unscaledDeltaTime)
            {
                float k = t / lunge;
                monster.transform.position = Vector3.Lerp(closeIn, playerPosition, k);
                monster.transform.localScale = Vector3.one * size * Mathf.Lerp(0.9f, 1.6f, k);
                yield return null;
            }

            yield return new WaitForSecondsRealtime(0.6f);
            HorrorUI.Instance?.ShowDeathScreen(cause);
        }

        SpriteRenderer Prepare(SpriteRenderer renderer, Sprite sprite, string name)
        {
            if (renderer == null)
            {
                var go = new GameObject(name);
                go.transform.SetParent(transform, false);
                renderer = go.AddComponent<SpriteRenderer>();
                renderer.sprite = sprite;
                renderer.sortingOrder = SortingOrder;
                if (unlitMaterial != null)
                    renderer.sharedMaterial = unlitMaterial;
            }
            renderer.gameObject.SetActive(true);
            return renderer;
        }

        static IEnumerator FadeSprite(SpriteRenderer renderer, float from, float to, float duration)
        {
            for (float t = 0f; t < duration; t += Time.deltaTime)
            {
                SetAlpha(renderer, Mathf.Lerp(from, to, t / duration));
                yield return null;
            }
            SetAlpha(renderer, to);
        }

        static void SetAlpha(SpriteRenderer renderer, float alpha)
        {
            var color = renderer.color;
            color.a = alpha;
            renderer.color = color;
        }
    }
}

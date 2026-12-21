using System.Collections;
using UnityEngine;

namespace CisternHorror.KorkuArayuz
{
    /// <summary>
    /// Canavarın sahnedeki davranışı:
    /// - İlk yanlış tuşta karanlıkta kırmızı gözler belirir ve uzaktan hırıltı gelir.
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
        }

        void OnDisable()
        {
            GameEvents.WrongKeyPressed -= OnWrongKey;
            GameEvents.PlayerDied -= OnPlayerDied;
            GameEvents.LevelStarted -= OnLevelStarted;
            GameEvents.RestartRequested -= HideAll;
        }

        void OnLevelStarted(int level) => HideAll();

        void OnWrongKey(int mistakeCount, Vector3 keyPosition)
        {
            CameraShake.Shake(mistakeCount >= 2 ? 0.35f : 0.18f, 0.3f);
            if (mistakeCount == 1)
            {
                if (glimpseRoutine != null)
                    StopCoroutine(glimpseRoutine);
                glimpseRoutine = StartCoroutine(Glimpse());
            }
        }

        void OnPlayerDied(DeathCause cause, Vector3 playerPosition)
        {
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

        IEnumerator Glimpse()
        {
            var cam = Camera.main;
            if (cam == null)
                yield break;

            eyes = Prepare(eyes, eyesSprite, "MonsterEyes");
            float halfHeight = cam.orthographicSize;
            float halfWidth = halfHeight * cam.aspect;
            float side = Random.value < 0.5f ? -1f : 1f;
            var center = cam.transform.position;
            eyes.transform.position = new Vector3(center.x + side * halfWidth * 0.75f, center.y - halfHeight * 0.55f, 0f);
            eyes.transform.localScale = Vector3.one * halfWidth * 0.35f;

            HorrorAudio.Instance?.PlayDistantGrowl();
            yield return FadeSprite(eyes, 0f, 1f, 0.35f);
            yield return new WaitForSecondsRealtime(0.7f);
            yield return FadeSprite(eyes, 1f, 0f, 0.5f);
            eyes.gameObject.SetActive(false);
        }

        IEnumerator Attack(DeathCause cause, Vector3 playerPosition)
        {
            var cam = Camera.main;
            float size = (cam != null ? cam.orthographicSize : 5f) * 0.9f;
            playerPosition.z = 0f;

            // Ölüm nedeni "arkadan gelen canavar" ise aşağıdan uzaktan, "boğulma" ise ayağın dibinden çıkar.
            var start = playerPosition + Vector3.down * size * (cause == DeathCause.Drowned ? 0.6f : 1.2f);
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
            for (float t = 0f; t < duration; t += Time.unscaledDeltaTime)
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

using UnityEngine;

namespace CisternHorror.KorkuArayuz
{
    /// <summary>
    /// Bütün korku sesleri: tuş sesleri, canavar, su damlaları, su uğultusu
    /// ve su yükseldikçe / hata yapıldıkça hızlanan kalp atışı.
    /// Bölüm ilerledikçe hepsi yoğunlaşır.
    /// </summary>
    public class HorrorAudio : MonoBehaviour
    {
        public static HorrorAudio Instance { get; private set; }

        AudioSource sfx;
        AudioSource variable;   // perdesi değiştirilen sesler (damla, uzak hırıltı)
        AudioSource ambience;

        AudioClip keyCorrect, keyWrong, roar, attack, heartbeat, drip;

        float water;
        int mistakes;
        float fear;             // bölümle artan korku, 0-1
        bool playing;
        float nextBeat;
        float nextDrip;

        void Awake()
        {
            Instance = this;
            var config = HorrorConfig.Load();

            keyCorrect = config.keyCorrect ? config.keyCorrect : ProceduralAudio.KeyCorrect();
            keyWrong = config.keyWrong ? config.keyWrong : ProceduralAudio.KeyWrong();
            roar = config.monsterRoar ? config.monsterRoar : ProceduralAudio.MonsterRoar();
            attack = config.monsterAttack ? config.monsterAttack : ProceduralAudio.MonsterAttack();
            heartbeat = config.heartbeat ? config.heartbeat : ProceduralAudio.Heartbeat();
            drip = config.waterDrip ? config.waterDrip : ProceduralAudio.WaterDrip();

            sfx = NewSource();
            variable = NewSource();
            ambience = NewSource();
            ambience.clip = config.waterLoop ? config.waterLoop : ProceduralAudio.WaterLoop();
            ambience.loop = true;
            ambience.volume = 0.08f;
            ambience.Play();
            HorrorProgress.ApplyVolume();

            nextDrip = Time.unscaledTime + 2f;
        }

        AudioSource NewSource()
        {
            var source = gameObject.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.spatialBlend = 0f;
            return source;
        }

        void OnDestroy()
        {
            if (Instance == this)
                Instance = null;
        }

        void OnEnable()
        {
            GameEvents.LevelStarted += OnLevelStarted;
            GameEvents.CorrectKeyPressed += OnCorrectKey;
            GameEvents.WrongKeyPressed += OnWrongKey;
            GameEvents.WaterLevelChanged += OnWaterLevel;
            GameEvents.PlayerDied += OnPlayerDied;
            GameEvents.ReturnToMenuRequested += OnReturnToMenu;
        }

        void OnDisable()
        {
            GameEvents.LevelStarted -= OnLevelStarted;
            GameEvents.CorrectKeyPressed -= OnCorrectKey;
            GameEvents.WrongKeyPressed -= OnWrongKey;
            GameEvents.WaterLevelChanged -= OnWaterLevel;
            GameEvents.PlayerDied -= OnPlayerDied;
            GameEvents.ReturnToMenuRequested -= OnReturnToMenu;
        }

        void Update()
        {
            if (GameEvents.IsPaused)
                return;

            float now = Time.unscaledTime;
            float tension = Mathf.Clamp01(Mathf.Max(water, Mathf.Max(mistakes * 0.4f, fear * 0.35f)));

            ambience.volume = Mathf.Lerp(Mathf.Lerp(0.08f, 0.2f, fear), 0.5f, water);

            if (playing && tension > 0.15f && now >= nextBeat)
            {
                sfx.PlayOneShot(heartbeat, Mathf.Lerp(0.25f, 0.9f, tension));
                nextBeat = now + Mathf.Lerp(1.3f, 0.42f, tension);
            }

            if (now >= nextDrip)
            {
                variable.pitch = Random.Range(0.8f, 1.3f);
                variable.PlayOneShot(drip, Random.Range(0.1f, 0.3f));
                nextDrip = now + Random.Range(1.5f, 5f) * Mathf.Lerp(1f, 0.5f, fear);
            }
        }

        void OnLevelStarted(int level)
        {
            mistakes = 0;
            water = 0f;
            fear = HorrorProgress.FearFor(level);
            playing = true;
        }

        void OnReturnToMenu()
        {
            mistakes = 0;
            water = 0f;
            fear = 0f;
            playing = false;
        }

        void OnCorrectKey(Vector3 position) => sfx.PlayOneShot(keyCorrect, 0.35f);

        void OnWrongKey(int mistakeCount, Vector3 position)
        {
            mistakes = mistakeCount;
            sfx.PlayOneShot(keyWrong, 1f);
        }

        void OnWaterLevel(float level) => water = level;

        void OnPlayerDied(DeathCause cause, Vector3 position) => playing = false;

        public void PlayRoar() => sfx.PlayOneShot(roar, 1f);

        public void PlayAttack() => sfx.PlayOneShot(attack, 1f);

        /// <summary>Uzaktan gelen, alçak perdeden kısık hırıltı.</summary>
        public void PlayDistantGrowl()
        {
            variable.pitch = 0.7f;
            variable.PlayOneShot(roar, 0.3f);
        }
    }
}

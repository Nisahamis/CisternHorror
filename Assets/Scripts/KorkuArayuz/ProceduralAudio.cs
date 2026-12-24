using UnityEngine;

namespace CisternHorror.KorkuArayuz
{
    /// <summary>
    /// Gerçek ses dosyaları gelene kadar kullanılan, koddan üretilmiş geçici sesler.
    /// </summary>
    static class ProceduralAudio
    {
        const int Rate = 44100;
        const float TwoPi = Mathf.PI * 2f;

        delegate float Synth(float t);

        static AudioClip Make(string name, float seconds, Synth synth)
        {
            int count = Mathf.CeilToInt(seconds * Rate);
            var data = new float[count];
            for (int i = 0; i < count; i++)
                data[i] = Mathf.Clamp(synth(i / (float)Rate), -1f, 1f);

            var clip = AudioClip.Create(name, count, 1, Rate, false);
            clip.SetData(data, 0);
            return clip;
        }

        // Hızlı yükselip üstel sönen zarf.
        static float Env(float t, float attack, float decay) =>
            t < attack ? t / attack : Mathf.Exp(-(t - attack) / decay);

        static float Noise(System.Random rng) => (float)(rng.NextDouble() * 2.0 - 1.0);

        /// <summary>Doğru tuş: alçak, yumuşak "tok" sesi.</summary>
        public static AudioClip KeyCorrect() => Make("KeyCorrect", 0.3f, t =>
            (Mathf.Sin(TwoPi * 170f * t) + 0.3f * Mathf.Sin(TwoPi * 340f * t)) * Env(t, 0.004f, 0.07f) * 0.5f);

        /// <summary>Yanlış tuş: yüksek, sert, kulak tırmalayan ses.</summary>
        public static AudioClip KeyWrong()
        {
            var rng = new System.Random(7);
            return Make("KeyWrong", 0.7f, t =>
            {
                float a = Mathf.Sign(Mathf.Sin(TwoPi * 92f * t));
                float b = Mathf.Sign(Mathf.Sin(TwoPi * 97.5f * t));
                return (0.35f * a + 0.3f * b + 0.25f * Noise(rng)) * Env(t, 0.003f, 0.28f);
            });
        }

        /// <summary>Canavar kükremesi: titreyen alçak testere dalgası + boğuk gürültü.</summary>
        public static AudioClip MonsterRoar()
        {
            const float length = 1.8f;
            var rng = new System.Random(11);
            float phase = 0f, low = 0f;
            return Make("MonsterRoar", length, t =>
            {
                float freq = 70f + 25f * Mathf.Sin(TwoPi * 5f * t) + 30f * (1f - t / length);
                phase += freq / Rate;
                float saw = (phase % 1f) * 2f - 1f;
                low += (Noise(rng) - low) * 0.08f;
                float env = Mathf.Clamp01(t / 0.25f) * Mathf.Clamp01((length - t) / 0.6f);
                return (0.55f * saw + 1.6f * low) * env * 0.6f;
            });
        }

        /// <summary>Saldırı anı: derin darbe + gürültü patlaması.</summary>
        public static AudioClip MonsterAttack()
        {
            var rng = new System.Random(13);
            float phase = 0f, low = 0f;
            return Make("MonsterAttack", 0.9f, t =>
            {
                phase += Mathf.Lerp(80f, 35f, t / 0.9f) / Rate;
                float thump = Mathf.Sin(TwoPi * phase) * Env(t, 0.002f, 0.18f);
                low += (Noise(rng) - low) * 0.2f;
                return thump * 0.9f + low * 1.4f * Env(t, 0.005f, 0.35f);
            });
        }

        /// <summary>Kalp atışı: "güm-güm".</summary>
        public static AudioClip Heartbeat() => Make("Heartbeat", 0.6f, t =>
        {
            float first = Mathf.Sin(TwoPi * 52f * t) * Env(t, 0.01f, 0.06f);
            float t2 = t - 0.2f;
            float second = t2 > 0f ? Mathf.Sin(TwoPi * 46f * t2) * Env(t2, 0.01f, 0.08f) * 0.75f : 0f;
            return (first + second) * 0.9f;
        });

        /// <summary>Su damlası: hızla alçalan kısa ton.</summary>
        public static AudioClip WaterDrip()
        {
            float phase = 0f;
            return Make("WaterDrip", 0.35f, t =>
            {
                phase += Mathf.Lerp(1400f, 500f, Mathf.Clamp01(t / 0.08f)) / Rate;
                return Mathf.Sin(TwoPi * phase) * Env(t, 0.001f, 0.05f) * 0.5f;
            });
        }

        /// <summary>Döngüsel su uğultusu (4 saniye).</summary>
        public static AudioClip WaterLoop()
        {
            var rng = new System.Random(17);
            float a = 0f, b = 0f;
            return Make("WaterLoop", 4f, t =>
            {
                a += (Noise(rng) - a) * 0.03f;
                b += (a - b) * 0.03f;
                float swell = 0.7f + 0.3f * Mathf.Sin(TwoPi * 0.25f * t);
                return b * 4f * swell;
            });
        }
    }
}

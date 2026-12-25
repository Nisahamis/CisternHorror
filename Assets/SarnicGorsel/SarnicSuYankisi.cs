using CisternHorror;
using UnityEngine;

namespace Sarnic.Gorsel
{
    using GameEvents = CisternHorror.GameEvents;
    // Shared world-space pool for water detail. Only the active rings tick.
    public sealed class SarnicSuYankisi : MonoBehaviour
    {
        [SerializeField] Sprite sprite;
        [SerializeField] Material suMalzemesi;
        [SerializeField] Transform[] damlaNoktalari;
        [SerializeField] SarnicKarakterGorseli karakter;
        [SerializeField] bool ekipOlaylari;
        [SerializeField, Range(4, 16)] int kapasite = 8;
        [SerializeField, Min(.4f)] float damlaAraligi = 2.3f;
        [SerializeField, Range(0, 1)] float yogunluk = .75f;

        struct Halka
        {
            public SpriteRenderer Cizim;
            public float Yas, Guc, Hiz;
        }

        Halka[] havuz;
        int sira, damla;
        float bekle, su;

        void Awake()
        {
            if (!sprite) return;
            havuz = new Halka[kapasite];
            for (int i = 0; i < havuz.Length; i++)
            {
                var nesne = new GameObject("Su yankısı");
                nesne.transform.SetParent(transform, false);
                var cizim = nesne.AddComponent<SpriteRenderer>();
                cizim.sprite = sprite;
                if (suMalzemesi) cizim.sharedMaterial = suMalzemesi;
                cizim.sortingOrder = 2;
                cizim.enabled = false;
                havuz[i].Cizim = cizim;
            }
        }

        void OnEnable()
        {
            if (!ekipOlaylari) return;
            GameEvents.CorrectKeyPressed += Dogru;
            GameEvents.WrongKeyPressed += Yanlis;
            GameEvents.PlayerDied += Olum;
            GameEvents.WaterLevelChanged += Seviye;
            GameEvents.LevelStarted += Sifirla;
        }

        void OnDisable()
        {
            if (ekipOlaylari)
            {
                GameEvents.CorrectKeyPressed -= Dogru;
                GameEvents.WrongKeyPressed -= Yanlis;
                GameEvents.PlayerDied -= Olum;
                GameEvents.WaterLevelChanged -= Seviye;
                GameEvents.LevelStarted -= Sifirla;
            }
            Sifirla(0);
        }

        void Sifirla(int bolum)
        {
            su = 0;
            if (havuz == null) return;
            foreach (var halka in havuz) halka.Cizim.enabled = false;
        }

        void Dogru(Vector3 p) => HalkaCiz(p, .8f);
        void Yanlis(int hata, Vector3 p)
        {
            HalkaCiz(p, 1.2f);
            if (karakter) karakter.KorkuTepkisi();
        }
        void Olum(DeathCause _, Vector3 p) => HalkaCiz(p, 1.5f);
        void Seviye(float deger) => su = Mathf.Clamp01(deger);

        public void HalkaCiz(Vector3 p, float guc)
        {
            if (havuz == null || !isActiveAndEnabled) return;
            ref var h = ref havuz[sira++ % havuz.Length];
            h.Yas = 0;
            h.Guc = Mathf.Clamp(guc, .15f, 1.6f);
            h.Hiz = Mathf.Lerp(.75f, 1.25f, su);
            h.Cizim.transform.position = new Vector3(p.x, p.y, transform.position.z);
            h.Cizim.transform.localScale = Vector3.one * .24f;
            h.Cizim.color = Color.clear;
            h.Cizim.enabled = true;
        }

        void Update()
        {
            if (havuz == null) return;
            float dt = Time.deltaTime;
            bekle -= dt;
            if (bekle <= 0 && damlaNoktalari != null && damlaNoktalari.Length > 0)
            {
                bekle = Mathf.Lerp(damlaAraligi, damlaAraligi * .50f, su);
                var nokta = damlaNoktalari[damla++ % damlaNoktalari.Length];
                if (nokta) HalkaCiz(nokta.position, .43f + su * .4f);
            }
            for (int i = 0; i < havuz.Length; i++)
            {
                ref var h = ref havuz[i];
                if (!h.Cizim.enabled) continue;
                h.Yas += dt * h.Hiz;
                if (h.Yas >= 1)
                {
                    h.Cizim.enabled = false;
                    continue;
                }
                float agirlik = Mathf.Min(h.Yas * 7, 1) * (1 - h.Yas);
                h.Cizim.color = new Color(.54f + .28f * su, .85f - .34f * su, .86f - .33f * su, agirlik * yogunluk);
                h.Cizim.transform.localScale = Vector3.one * Mathf.Lerp(.24f, h.Guc, h.Yas);
            }
        }
    }
}

using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace Sarnic.Gorsel
{
    [ExecuteAlways, DisallowMultipleComponent]
    public sealed class SarnicEfekt : MonoBehaviour
    {
        public enum Tur { Dalga, Yansima, Alev, Hale, Sis, Bariyer, Bitki, Isik }
        public Tur tur;
        public Sprite[] kareler;
        [Range(0, 3)] public float yogunluk = 1;
        [Range(0, 15)] public float fps = 6;
        public bool golgeli;
        SarnicAtmosfer atmosfer;
        SpriteRenderer resim;
        Light2D kaynak;
        Vector3 merkez;
        float faz, zaman;

        void OnEnable()
        {
            resim = GetComponent<SpriteRenderer>();
            kaynak = GetComponent<Light2D>();
            merkez = transform.localPosition;
            faz = transform.position.x * 3.1f + transform.position.y * .83f;
            if (!atmosfer && gameObject.scene.IsValid())
                atmosfer = FindAnyObjectByType<SarnicAtmosfer>();
        }

        void OnDisable()
        {
            if (Application.IsPlaying(gameObject) && (tur == Tur.Sis || golgeli)) transform.localPosition = merkez;
        }

        void Update()
        {
            bool oynuyor = Application.IsPlaying(gameObject);
            if (oynuyor) zaman += Time.deltaTime * (atmosfer ? atmosfer.hiz : 1);
            float t = zaman + faz;
            float titre = kaynak || tur == Tur.Hale
                ? 1 + (atmosfer ? atmosfer.titresim : .07f) *
                    (.65f * Mathf.Sin(t*8) + .35f * Mathf.Sin(t*19))
                : 1;
            Color renk = atmosfer ? atmosfer.Isik : new Color(1,.66f,.31f);
            if (kaynak)
            {
                if (oynuyor && golgeli)
                    transform.localPosition = merkez + new Vector3(.043f*Mathf.Sin(t*4), .03f*Mathf.Cos(t*6),0);
                kaynak.color = renk;
                kaynak.intensity = yogunluk * titre * (atmosfer ? atmosfer.yerelIsik : 1);
                kaynak.shadowIntensity = atmosfer ? atmosfer.golge : .6f;
                kaynak.shadowsEnabled = golgeli && kaynak.shadowIntensity > 0;
                return;
            }
            if (!resim) return;
            if (oynuyor && kareler != null && kareler.Length > 0)
            {
                int i = Mathf.FloorToInt(Mathf.Repeat(t * fps, kareler.Length));
                if (resim.sprite != kareler[i]) resim.sprite = kareler[i];
            }
            float a = yogunluk;
            Color c = Color.white;
            switch (tur)
            {
                case Tur.Sis:
                    a *= atmosfer ? atmosfer.Pus : .6f;
                    resim.flipX = faz < 0;
                    resim.flipY = Mathf.Sin(faz) < 0;
                    if (oynuyor) transform.localPosition = merkez +
                        new Vector3(.29f*Mathf.Sin(t*.39f),.16f*Mathf.Cos(t*.53f),0);
                    c = Color.Lerp(renk, new Color(.45f,.65f,.76f), .82f);
                    break;
                case Tur.Bariyer: a *= atmosfer ? atmosfer.bariyer : 1; break;
                case Tur.Bitki: a *= atmosfer ? atmosfer.Bitki : 1; break;
                case Tur.Dalga: a *= atmosfer ? atmosfer.dalga : 1; break;
                case Tur.Yansima:
                    a *= atmosfer ? atmosfer.yansima : 1;
                    c = Color.Lerp(Color.white, renk, .48f);
                    a *= .74f;
                    break;
                case Tur.Hale: c = renk; a *= .68f * titre * (atmosfer ? atmosfer.yerelIsik : 1); break;
            }
            c.a = Mathf.Clamp01(a);
            if (resim.color != c) resim.color = c;
        }
    }
}

using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace Sarnic.Gorsel
{
    [ExecuteAlways, DisallowMultipleComponent, RequireComponent(typeof(Light2D))]
    public sealed class SarnicAtmosfer : MonoBehaviour
    {
        public enum Tema { Eski, Unutulmus, Lanetli }
        public Tema tema;
        [Range(0, 2)] public float aydinlik = 1;
        [Range(0, 2)] public float yerelIsik = 1;
        [Range(0, 1)] public float titresim = .07f;
        [Range(0, 1)] public float golge = .62f;
        [Range(0, 2)] public float sis = .6f;
        [Range(0, 2)] public float dalga = .63f;
        [Range(0, 2)] public float yansima = .85f;
        [Range(0, 1)] public float bariyer = .94f;
        [Range(0, 2)] public float yosun = .65f;
        [Range(0, 2)] public float hiz = 1;

        internal Color Isik => tema == Tema.Eski ? new Color(1,.66f,.31f) :
            tema == Tema.Unutulmus ? new Color(.62f,1,.63f) : new Color(.47f,.71f,1);
        internal float Pus => sis * (tema == Tema.Lanetli ? 2.5f : 1);
        internal float Bitki => yosun * (tema == Tema.Unutulmus ? 2 : 1);
        Light2D kaynak;
        float rotaAydinligi = 1;
        float hedefAydinlik = 1;
        float oynanisKaranligi;
        Tema? gosterilenTema;
        public event System.Action<Tema> TemaDegisti;
        [SerializeField, Range(0, 2)] float rotaGosterimCarpani = 1.24f;
        [SerializeField, Min(.01f)] float gecisSuresi = .45f;

        public void TemaSec(Tema deger) => tema = deger;
        public void OynanisKaranligiAta(float deger) => oynanisKaranligi = Mathf.Clamp01(deger);
        public void RotaGosterimi(bool gosteriliyor) =>
            hedefAydinlik = gosteriliyor ? rotaGosterimCarpani : 1;

        void OnEnable()
        {
            kaynak = GetComponent<Light2D>();
            rotaAydinligi = hedefAydinlik = 1;
            gosterilenTema = null;
        }
        void Update()
        {
            if (!kaynak) return;
            if (gosterilenTema != tema)
            {
                gosterilenTema = tema;
                TemaDegisti?.Invoke(tema);
            }
            kaynak.color = tema == Tema.Eski ? new Color(.92f,.93f,1) :
                tema == Tema.Unutulmus ? new Color(.48f,.81f,.64f) : new Color(.5f,.64f,.9f);
            if (Application.IsPlaying(gameObject))
                rotaAydinligi = Mathf.MoveTowards(rotaAydinligi, hedefAydinlik,
                    Time.unscaledDeltaTime * Mathf.Abs(rotaGosterimCarpani - 1) / Mathf.Max(.01f, gecisSuresi));
            kaynak.intensity = aydinlik * (tema == Tema.Lanetli ? .42f : .77f) * rotaAydinligi *
                Mathf.Lerp(1, .63f, oynanisKaranligi);
        }
    }
}

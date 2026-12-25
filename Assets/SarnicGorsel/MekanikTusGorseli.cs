using UnityEngine;

namespace Sarnic.Gorsel
{
    [ExecuteAlways, RequireComponent(typeof(SpriteRenderer))]
    public sealed class MekanikTusGorseli : MonoBehaviour
    {
        public enum Durum { Normal, Basilmis, SuyaBatma }
        public Durum durum;
        public Sprite normal, basilmis, suyaBatma;
        [SerializeField, Min(0)] float basmaSuresi = .12f;
        [SerializeField, Min(0)] float batmaSuresi = .42f;
        [SerializeField, ColorUsage(false, true)] Color parlamaRengi = new(2f, 1.65f, 1.2f, 1);
        SpriteRenderer hedef;
        static readonly int Ton = Shader.PropertyToID("_Color");
        Color ilkRenk;
        float gecen;
        float parlama;
        float sonParlama;
        MaterialPropertyBlock ilkOzellikler, efektOzellikleri;
        Durum sonDurum;
        bool canlaniyor;

        void OnEnable()
        {
            hedef = GetComponent<SpriteRenderer>();
            ilkRenk = hedef.color;
            gecen = float.PositiveInfinity;
            Yenile();
        }

        void OnDisable()
        {
            if (hedef && Application.IsPlaying(gameObject))
            {
                hedef.color = ilkRenk;
                if (ilkOzellikler != null) hedef.SetPropertyBlock(ilkOzellikler);
            }
            parlama = 0;
            sonParlama = 0;
            ilkOzellikler = null;
            canlaniyor = false;
        }

        void Update()
        {
            if (!Application.IsPlaying(gameObject))
            {
                Yenile();
                return;
            }
            if (durum != sonDurum)
            {
                Goster(durum);
                return;
            }
            if (!canlaniyor) return;
            gecen += Time.deltaTime;
            Yenile();
            canlaniyor = gecen < (durum == Durum.Basilmis ? basmaSuresi : batmaSuresi);
        }

        public void Goster(Durum deger)
        {
            durum = deger;
            gecen = float.PositiveInfinity;
            canlaniyor = false;
            Yenile();
        }

        public void Bas() => Canlandir(Durum.Basilmis);
        public void Batir() => Canlandir(Durum.SuyaBatma);

        public void Parlat(float agirlik)
        {
            parlama = Mathf.Clamp01(agirlik);
            Yenile();
        }

        void Canlandir(Durum yeni)
        {
            durum = yeni;
            gecen = 0;
            canlaniyor = true;
            Yenile();
        }

        void Yenile()
        {
            if (!hedef) return;
            sonDurum = durum;
            Sprite s = durum == Durum.Normal ? normal : durum == Durum.Basilmis ? basilmis : suyaBatma;
            bool oynuyor = Application.IsPlaying(gameObject);
            if (oynuyor && durum == Durum.SuyaBatma && gecen < batmaSuresi * .35f)
                s = basilmis;
            if (hedef.sprite != s) hedef.sprite = s;
            if (!oynuyor) return;

            float basma = durum == Durum.Basilmis && basmaSuresi > 0
                ? 1 - Mathf.Clamp01(gecen / basmaSuresi) : 0;
            RenkParlamasi(Mathf.Max(parlama, basma * .38f));
            Color renk = ilkRenk;
            if (durum == Durum.SuyaBatma && batmaSuresi > 0 && !float.IsPositiveInfinity(gecen))
                renk.a *= Mathf.Lerp(1, .42f, Mathf.Clamp01(gecen / batmaSuresi));
            if (hedef.color != renk) hedef.color = renk;
        }

        void RenkParlamasi(float guc)
        {
            if (Mathf.Approximately(sonParlama, guc)) return;
            sonParlama = guc;
            if (guc <= 0)
            {
                hedef.SetPropertyBlock(ilkOzellikler);
                ilkOzellikler = null;
                return;
            }

            if (ilkOzellikler == null)
            {
                ilkOzellikler = new MaterialPropertyBlock();
                hedef.GetPropertyBlock(ilkOzellikler);
            }
            efektOzellikleri ??= new MaterialPropertyBlock();
            hedef.GetPropertyBlock(efektOzellikleri);
            Color ton = ilkOzellikler.HasColor(Ton) ? ilkOzellikler.GetColor(Ton) : Color.white;
            efektOzellikleri.SetColor(Ton, ton * Color.Lerp(Color.white, parlamaRengi, guc));
            hedef.SetPropertyBlock(efektOzellikleri);
        }
    }
}

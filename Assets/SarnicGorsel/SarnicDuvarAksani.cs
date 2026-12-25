using UnityEngine;

namespace Sarnic.Gorsel
{
    [ExecuteAlways, RequireComponent(typeof(SpriteRenderer))]
    public sealed class SarnicDuvarAksani : MonoBehaviour
    {
        [SerializeField] Sprite eski;
        [SerializeField] Sprite unutulmus;
        [SerializeField] Sprite lanetli;
        SarnicAtmosfer atmosfer;
        SpriteRenderer cizim;

        public void VaryantAta(Sprite bronz, Sprite kok, Sprite heykel)
        {
            eski = bronz;
            unutulmus = kok;
            lanetli = heykel;
            if (cizim) Goster(atmosfer ? atmosfer.tema : SarnicAtmosfer.Tema.Eski);
        }

        void OnEnable()
        {
            cizim = GetComponent<SpriteRenderer>();
            if (!gameObject.scene.IsValid()) return;
            var ortam = FindAnyObjectByType<SarnicAtmosfer>();
            if (ortam && ortam.gameObject.scene == gameObject.scene)
            {
                atmosfer = ortam;
                atmosfer.TemaDegisti += Goster;
            }
            Goster(atmosfer ? atmosfer.tema : SarnicAtmosfer.Tema.Eski);
        }

        void OnDisable()
        {
            if (atmosfer) atmosfer.TemaDegisti -= Goster;
            atmosfer = null;
        }

        void Goster(SarnicAtmosfer.Tema tema) => cizim.sprite = tema switch
        {
            SarnicAtmosfer.Tema.Unutulmus => unutulmus,
            SarnicAtmosfer.Tema.Lanetli => lanetli,
            _ => eski
        };
    }
}

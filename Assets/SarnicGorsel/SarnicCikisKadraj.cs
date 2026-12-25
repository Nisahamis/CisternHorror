using UnityEngine;

namespace Sarnic.Gorsel
{
    [DisallowMultipleComponent]
    public sealed class SarnicCikisKadraj : MonoBehaviour
    {
        [SerializeField] GameObject[] cikisGorselleri;
        [SerializeField, Min(0)] float gorunmeMesafesi = 4.5f;
        [SerializeField] Transform takipHedefi;
        bool? yaklasim;

        public void HedefAta(Transform hedef) => takipHedefi = hedef;
        public void YaklasimAta(bool gorunur) => yaklasim = gorunur;

        void OnEnable() => Yenile();
        void LateUpdate() => Yenile();

        void Yenile()
        {
            bool goster = yaklasim ?? (takipHedefi &&
                ((Vector2)(takipHedefi.position - transform.position)).sqrMagnitude <= gorunmeMesafesi * gorunmeMesafesi);
            if (cikisGorselleri == null) return;
            foreach (var gorsel in cikisGorselleri)
                if (gorsel && gorsel.activeSelf != goster) gorsel.SetActive(goster);
        }
    }
}

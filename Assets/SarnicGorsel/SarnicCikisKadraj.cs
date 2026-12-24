using UnityEngine;

namespace Sarnic.Gorsel
{
    [DisallowMultipleComponent]
    public sealed class SarnicCikisKadraj : MonoBehaviour
    {
        [SerializeField] GameObject[] cikisGorselleri;
        [SerializeField, Min(0)] float gorunmeMesafesi = 4.5f;
        [SerializeField] Transform takipHedefi;

        public void HedefAta(Transform hedef) => takipHedefi = hedef;

        void OnEnable() => Yenile();
        void LateUpdate() => Yenile();

        void Yenile()
        {
            bool goster = takipHedefi &&
                ((Vector2)(takipHedefi.position - transform.position)).sqrMagnitude <= gorunmeMesafesi * gorunmeMesafesi;
            if (cikisGorselleri == null) return;
            foreach (var gorsel in cikisGorselleri)
                if (gorsel && gorsel.activeSelf != goster) gorsel.SetActive(goster);
        }
    }
}

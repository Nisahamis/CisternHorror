using System.Collections.Generic;
using UnityEngine;

namespace Sarnic.Gorsel
{
    // Yerel +Y ileri, bağlantı noktaları açık su kesitinin merkezindedir.
    public sealed class SarnicModul : MonoBehaviour
    {
        public Transform giris, cikis;
        public Vector2Int karoBoyutu;
        public int suGenisligi = 7;

        public bool Bagla(SarnicModul onceki)
        {
            if (!onceki || onceki == this || !giris || !onceki.cikis || suGenisligi != onceki.suGenisligi)
                return false;
            transform.rotation = onceki.cikis.rotation * Quaternion.Inverse(giris.rotation) * transform.rotation;
            transform.position += onceki.cikis.position - giris.position;
            SuyuHizala();
            return true;
        }

        public void SuyuHizala()
        {
            foreach (var cizim in SuKarolari()) cizim.transform.rotation = Quaternion.identity;
            foreach (var dalga in SuDalgalari())
            {
                var alan = dalga.transform;
                var oran = dalga.sprite.rect.width / dalga.sprite.rect.height;
                if (Mathf.Abs(alan.right.x) < .5f)
                {
                    // Dikdörtgen dalga alanının dünya uzayındaki ölçülerini koru.
                    Vector3 olcek = alan.localScale;
                    alan.localScale = new Vector3(olcek.y / oran, olcek.x * oran, olcek.z);
                }
                alan.rotation = Quaternion.identity;
            }
        }

        public IEnumerable<SpriteRenderer> SuDalgalari()
        {
            foreach (var efekt in GetComponentsInChildren<SarnicEfekt>(true))
                if (efekt.tur == SarnicEfekt.Tur.Dalga &&
                    efekt.TryGetComponent<SpriteRenderer>(out var dalga) && dalga.sprite)
                    yield return dalga;
        }

        public IEnumerable<SpriteRenderer> SuKarolari()
        {
            // SuAlani içindeki temel kareler ve dönüşün açık yanına eklenen kareler.
            foreach (var cizim in GetComponentsInChildren<SpriteRenderer>(true))
                if (cizim.sprite && cizim.sprite.rect.size == new Vector2(32, 32) &&
                    cizim.sprite.name is "Su0" or "Su1" or "Su2")
                    yield return cizim;
        }
    }
}

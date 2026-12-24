using UnityEngine;

namespace Sarnic.Gorsel
{
    [DisallowMultipleComponent, RequireComponent(typeof(Animator))]
    public sealed class SarnicKarakterGorseli : MonoBehaviour
    {
        public enum Poz { Bekle, Kuzey, Guney, Dogu, Bati, Zipla, Inis, Olum }
        static readonly int[] Durumlar =
        {
            Animator.StringToHash("Base Layer.Bekle"), Animator.StringToHash("Base Layer.Kuzey"),
            Animator.StringToHash("Base Layer.Guney"), Animator.StringToHash("Base Layer.Dogu"),
            Animator.StringToHash("Base Layer.Bati"), Animator.StringToHash("Base Layer.Zipla"),
            Animator.StringToHash("Base Layer.Inis"), Animator.StringToHash("Base Layer.Olum")
        };
        [SerializeField] Transform ayak;
        [SerializeField] Transform elIsigi;
        [SerializeField] Transform cizim;
        Animator animator;
        Poz? sonPoz;
        Vector3 cizimMerkezi;
        float korku;

        public Transform Ayak => ayak;
        public Transform ElIsigi => elIsigi;

        void OnEnable()
        {
            animator = GetComponent<Animator>();
            sonPoz = null;
            if (cizim) cizimMerkezi = cizim.localPosition;
        }

        public void KorkuTepkisi() => korku = .38f;

        void LateUpdate()
        {
            if (korku <= 0 || !cizim) return;
            korku = Mathf.Max(0, korku - Time.deltaTime);
            int piksel = Mathf.RoundToInt(Mathf.Sin(korku * 82) * (korku / .38f) * 2);
            cizim.localPosition = cizimMerkezi + Vector3.right * (piksel / 32f);
        }

        void OnDisable()
        {
            if (cizim) cizim.localPosition = cizimMerkezi;
            korku = 0;
        }

        public void Goster(Poz poz, bool yenidenBaslat = false)
        {
            int sira = (int)poz;
            if (!isActiveAndEnabled || !animator || !animator.runtimeAnimatorController ||
                sira < 0 || sira >= Durumlar.Length || (!yenidenBaslat && sonPoz == poz)) return;
            sonPoz = poz;
            if (poz == Poz.Olum && cizim)
            {
                korku = 0;
                cizim.localPosition = cizimMerkezi;
            }
            animator.Play(Durumlar[sira], 0, 0);
        }
    }
}

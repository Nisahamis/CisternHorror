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
        Animator animator;
        Poz? sonPoz;

        public Transform Ayak => ayak;
        public Transform ElIsigi => elIsigi;

        void OnEnable()
        {
            animator = GetComponent<Animator>();
            sonPoz = null;
        }

        public void Goster(Poz poz, bool yenidenBaslat = false)
        {
            int sira = (int)poz;
            if (!isActiveAndEnabled || !animator || !animator.runtimeAnimatorController ||
                sira < 0 || sira >= Durumlar.Length || (!yenidenBaslat && sonPoz == poz)) return;
            sonPoz = poz;
            animator.Play(Durumlar[sira], 0, 0);
        }
    }
}

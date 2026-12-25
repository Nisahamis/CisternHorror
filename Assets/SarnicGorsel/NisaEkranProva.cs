using UnityEngine;
using UnityEngine.InputSystem;

namespace Sarnic.Gorsel
{
    // Yalnızca NisaEkranTest sahnesinde görsel önizleme.
    public sealed class NisaEkranProva : MonoBehaviour
    {
        [SerializeField] GameObject[] ekranlar;
        [SerializeField, Min(0)] int ekran;
        int gosterilen = -1;

        public void Goster(int deger)
        {
            if (deger < 0 || deger >= ekranlar.Length || gosterilen == deger) return;
            for (int i = 0; i < ekranlar.Length; i++) ekranlar[i].SetActive(i == deger);
            ekran = gosterilen = deger;
        }

        void Update()
        {
            Goster(ekran);
            var klavye = Keyboard.current;
            if (klavye == null) return;
            for (int i = 0; i < ekranlar.Length; i++)
                if (klavye[(Key)((int)Key.Digit1 + i)].wasPressedThisFrame)
                    Goster(i);
        }
    }
}

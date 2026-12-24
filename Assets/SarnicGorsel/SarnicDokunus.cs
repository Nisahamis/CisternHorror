using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Sarnic.Gorsel
{
    [RequireComponent(typeof(Button))]
    public sealed class SarnicDokunus : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
    {
        Button dugme;
        Vector3 olcek;
        float hedef = 1;
        float mevcut = 1;

        void OnEnable()
        {
            dugme = GetComponent<Button>();
            olcek = transform.localScale;
            hedef = mevcut = 1;
        }

        void OnDisable() => transform.localScale = olcek;
        public void OnPointerDown(PointerEventData olay)
        {
            if (dugme.IsInteractable()) hedef = .96f;
        }
        public void OnPointerUp(PointerEventData olay) => hedef = 1;
        public void OnPointerExit(PointerEventData olay) => hedef = 1;

        void Update()
        {
            if (mevcut == hedef) return;
            mevcut = Mathf.MoveTowards(mevcut, hedef, Time.unscaledDeltaTime * .6f);
            transform.localScale = olcek * mevcut;
        }
    }
}

using UnityEngine;

namespace Sarnic
{
    /// <summary>Işıklı çıkış kapısı. Son satırdan sonra oyuncu buna dokunarak bölümü bitirir.</summary>
    [RequireComponent(typeof(Collider2D))]
    public class ExitDoor : MonoBehaviour
    {
        [Tooltip("Karakterin kapıda duracağı nokta. Boşsa kapının merkezi kullanılır.")]
        public Transform landingPoint;

        public Vector3 LandingPosition => landingPoint != null ? landingPoint.position : transform.position;
    }
}

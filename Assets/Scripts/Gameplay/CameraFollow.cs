using System.Collections;
using UnityEngine;

namespace Sarnic
{
    /// <summary>
    /// Dikey (portre) mobil ekran için kamera: genişliği sabit tutar, karakteri koridor yönünde
    /// (yukarı, sağa, sola) takip eder ve bölümün dışına taşmaz.
    /// Rota gösterimi sırasında MoveTo ile elle sürülür.
    /// </summary>
    [RequireComponent(typeof(Camera))]
    public class CameraFollow : MonoBehaviour
    {
        public Transform target;
        public float smoothTime = 0.25f;
        [Tooltip("Kamera karakterin önüne (bir sonraki satırların yönüne) bu kadar bakar.")]
        public float lookAhead = 2.5f;
        [Tooltip("Açıkken her telefonda yatayda en az 'Visible Width' birim görünür.")]
        public bool fitWidth = true;
        public float visibleWidth = 6.5f;
        [Tooltip("Görsel piksel ızgarası. 0 ise konum yuvarlanmaz.")]
        public int positionPixelsPerUnit;
        public Vector2? LookPoint { get; set; }

        /// <summary>Koridorun gittiği yön. GameManager her adımda ayarlar.</summary>
        public Vector2 LookDirection { get; set; } = Vector2.up;
        /// <summary>Rota gösterimi sırasında true: kamera karakteri takip etmez.</summary>
        public bool Manual { get; private set; }

        Camera cam;
        Rect bounds = new Rect(-1e5f, -1e5f, 2e5f, 2e5f);
        Vector2 velocity;
        Coroutine move;

        void Awake()
        {
            cam = GetComponent<Camera>();
            cam.orthographic = true;
        }

        public void SetBounds(Rect levelBounds) => bounds = levelBounds;

        /// <summary>Takibe döner ve anında karakterin olduğu yere atlar.</summary>
        public void Snap()
        {
            StopMove();
            Manual = false;
            FitSize();
            SetPos(Clamp(Desired()));
            velocity = Vector2.zero;
        }

        /// <summary>Kamerayı bir noktaya yumuşakça götürür. 'yield return' ile beklenebilir.</summary>
        public Coroutine MoveTo(Vector3 worldPos, float seconds)
        {
            StopMove();
            Manual = true;
            move = StartCoroutine(MoveRoutine(worldPos, seconds));
            return move;
        }

        public void StopMove()
        {
            if (move != null) StopCoroutine(move);
            move = null;
        }

        IEnumerator MoveRoutine(Vector2 to, float seconds)
        {
            FitSize();
            Vector2 from = transform.position;
            to = Clamp(to);
            for (float t = 0; t < seconds; t += Time.deltaTime)
            {
                float k = t / seconds;
                SetPos(Vector2.Lerp(from, to, k * k * (3f - 2f * k)));
                yield return null;
            }
            SetPos(to);
            move = null;
        }

        void LateUpdate()
        {
            FitSize();
            if (Manual || target == null) return;
            Vector2 p = Vector2.SmoothDamp(transform.position, Clamp(Desired()), ref velocity, smoothTime);
            SetPos(p);
        }

        void FitSize()
        {
            if (fitWidth && cam.aspect > 0f) cam.orthographicSize = visibleWidth / (2f * cam.aspect);
        }

        Vector2 Desired()
        {
            if (target == null) return transform.position;
            Vector2 position = target.position;
            return LookPoint.HasValue
                ? Vector2.MoveTowards(position, LookPoint.Value, lookAhead)
                : position + LookDirection * lookAhead;
        }

        Vector2 Clamp(Vector2 p)
        {
            float halfH = cam.orthographicSize, halfW = halfH * cam.aspect;
            p.x = bounds.width < halfW * 2f ? bounds.center.x : Mathf.Clamp(p.x, bounds.xMin + halfW, bounds.xMax - halfW);
            p.y = bounds.height < halfH * 2f ? bounds.center.y : Mathf.Clamp(p.y, bounds.yMin + halfH, bounds.yMax - halfH);
            return p;
        }

        void SetPos(Vector2 p)
        {
            if (positionPixelsPerUnit > 0)
                p = new Vector2(Mathf.Round(p.x * positionPixelsPerUnit), Mathf.Round(p.y * positionPixelsPerUnit)) /
                    positionPixelsPerUnit;
            transform.position = new Vector3(p.x, p.y, transform.position.z);
        }
    }
}

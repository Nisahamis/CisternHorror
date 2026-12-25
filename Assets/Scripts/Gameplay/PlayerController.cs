using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace Sarnic
{
    /// <summary>
    /// Dokunmatik kontrol: oyuncu bir sonraki satırdaki tuşa dokunur, karakter oraya zıplar.
    /// Son satırdan sonra çıkış kapısına dokununca kapıya zıplar.
    /// Hem yeni Input System hem eski Input Manager ile çalışır; editörde fare tıklaması dokunma sayılır.
    /// </summary>
    public class PlayerController : MonoBehaviour
    {
        [SerializeField] float jumpDuration = 0.35f;
        [Tooltip("Yukarıdan bakışta zıplama hissi: havadayken karakter bu kadar büyür.")]
        [SerializeField] float jumpScale = 1.35f;
        [Tooltip("Parmak tam tuşa denk gelmese de bu yarıçaptaki en yakın geçerli tuş seçilir.")]
        [SerializeField] float tapRadius = 0.6f;
        [Tooltip("Opsiyonel. Varsa 'IsJumping' (bool) parametresi ayarlanır.")]
        [SerializeField] Animator animator;

        public int CurrentRow { get; private set; } = -1;   // -1 = başlangıç platformu
        public bool InputEnabled { get; set; }
        public bool IsJumping { get; private set; }
        public Vector3 JumpDirection { get; private set; }
        public event Action Landed;

        static readonly int IsJumpingHash = Animator.StringToHash("IsJumping");

        GameManager gm;
        LevelBuilder builder;
        Camera cam;
        Vector3 baseScale;
        Coroutine jump;
        readonly List<RaycastResult> uiHits = new();
        PointerEventData pointerEvent;
        EventSystem pointerEventSystem;
#if ENABLE_INPUT_SYSTEM
        Touchscreen lastTouchDevice;
        double lastTouchStart = double.NegativeInfinity;
#endif

        void Awake() => baseScale = transform.localScale;

        public void Init(GameManager manager, LevelBuilder levelBuilder, Camera camera)
        {
            gm = manager;
            builder = levelBuilder;
            cam = camera;
        }

        void Update()
        {
            if (TryGetTap(out Vector2 screenPos) && InputEnabled && !IsJumping && cam != null)
                TryMoveAtScreenPoint(screenPos);
        }

        public bool TryMoveAtScreenPoint(Vector2 screenPos)
        {
            if (!cam || !cam.pixelRect.Contains(screenPos) || IsOverUI(screenPos)) return false;
            return TryMoveTowards(cam.ScreenToWorldPoint(screenPos));
        }

        /// <summary>Dünya noktasına en yakın geçerli hedefe (sonraki satırdaki tuş ya da çıkış) zıplar.</summary>
        public bool TryMoveTowards(Vector2 worldPoint)
        {
            if (!InputEnabled || IsJumping) return false;
            Collider2D best = null;
            float bestDist = float.MaxValue;
            foreach (Collider2D hit in Physics2D.OverlapCircleAll(worldPoint, tapRadius))
            {
                if (!IsValidTarget(hit)) continue;
                float d = ((Vector2)hit.bounds.center - worldPoint).sqrMagnitude;
                if (d < bestDist) { bestDist = d; best = hit; }
            }
            if (best == null) return false;

            if (best.TryGetComponent(out Tile tile))
                JumpTo(tile.transform.position, tile.Row, () => gm.OnPlayerLanded(tile));
            else if (best.TryGetComponent(out ExitDoor exit))
                JumpTo(exit.LandingPosition, CurrentRow + 1, gm.OnPlayerReachedExit);
            return true;
        }

        bool IsValidTarget(Collider2D c)
        {
            if (c.TryGetComponent(out Tile t)) return !t.IsSunk && t.Row == CurrentRow + 1;
            if (c.TryGetComponent(out ExitDoor _)) return builder != null && CurrentRow == builder.LastRow;
            return false;
        }

        public void JumpTo(Vector3 target, int row, Action onLanded)
        {
            CancelJump();
            jump = StartCoroutine(JumpRoutine(target, row, onLanded));
        }

        IEnumerator JumpRoutine(Vector3 target, int row, Action onLanded)
        {
            JumpDirection = target - transform.position;
            SetJumping(true);
            GameEvents.RaisePlayerJumped();
            Vector3 from = transform.position;
            target.z = from.z;
            for (float t = 0; t < 1f; t += Time.deltaTime / jumpDuration)
            {
                float e = t * t * (3f - 2f * t); // smoothstep
                transform.position = Vector3.Lerp(from, target, e);
                transform.localScale = baseScale * (1f + (jumpScale - 1f) * Mathf.Sin(t * Mathf.PI));
                yield return null;
            }
            transform.position = target;
            transform.localScale = baseScale;
            CurrentRow = row;
            jump = null;
            SetJumping(false);
            Landed?.Invoke();
            onLanded?.Invoke();
        }

        /// <summary>Zıplamayı yarıda keser (ölümde). Karakter olduğu yerde kalır.</summary>
        public void CancelJump()
        {
            if (jump != null) StopCoroutine(jump);
            jump = null;
            transform.localScale = baseScale;
            SetJumping(false);
        }

        public void TeleportTo(Vector3 position, int row)
        {
            CancelJump();
            position.z = transform.position.z;
            transform.position = position;
            CurrentRow = row;
        }

        void SetJumping(bool value)
        {
            IsJumping = value;
            if (animator != null) animator.SetBool(IsJumpingHash, value);
        }

        bool TryGetTap(out Vector2 screenPos)
        {
            screenPos = default;
#if ENABLE_INPUT_SYSTEM
            var touch = Touchscreen.current;
            if (touch != null && touch.primaryTouch.phase.ReadValue() == UnityEngine.InputSystem.TouchPhase.Began)
            {
                double start = touch.primaryTouch.startTime.ReadValue();
                if (touch == lastTouchDevice && start == lastTouchStart) return false;
                lastTouchDevice = touch;
                lastTouchStart = start;
                screenPos = touch.primaryTouch.position.ReadValue();
                return true;
            }
            Pointer pointer = Pointer.current; // dokunmatik ekran ya da fare
            if (pointer == null || !pointer.press.wasPressedThisFrame) return false;
            screenPos = pointer.position.ReadValue();
            return true;
#else
            if (Input.touchCount > 0)
            {
                Touch touch = Input.GetTouch(0);
                if (touch.phase != TouchPhase.Began) return false;
                screenPos = touch.position;
                return true;
            }
            if (!Input.GetMouseButtonDown(0)) return false;
            screenPos = Input.mousePosition;
            return true;
#endif
        }

        // Menü/duraklat butonlarına basınca karakter zıplamasın.
        bool IsOverUI(Vector2 screenPosition)
        {
            EventSystem es = EventSystem.current;
            if (es == null) return false;
            if (pointerEventSystem != es)
            {
                pointerEventSystem = es;
                pointerEvent = new PointerEventData(es);
            }
            pointerEvent.Reset();
            pointerEvent.position = screenPosition;
            uiHits.Clear();
            es.RaycastAll(pointerEvent, uiHits);
            foreach (var hit in uiHits)
                if (hit.module is GraphicRaycaster) return true;
            return false;
        }
    }
}

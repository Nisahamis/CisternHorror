using UnityEngine;
using UnityEngine.Rendering;

namespace CisternHorror.KorkuArayuz
{
    /// <summary>
    /// Ana kamerayı sarsar. Sarsıntı sadece çizim anında eklenip hemen geri alınır;
    /// böylece Yeliz'in kamera takip script'i ne yaparsa yapsın bozulmaz.
    /// </summary>
    public class CameraShake : MonoBehaviour
    {
        static CameraShake instance;

        float strength;
        float duration;
        float timeLeft;
        Camera shakenCamera;
        Vector3 appliedOffset;

        /// <summary>strength: dünya biriminde en büyük kayma, duration: saniye.</summary>
        public static void Shake(float strength, float duration)
        {
            if (instance == null)
                return;
            // Daha güçlü bir sarsıntı zayıf olanı ezer; zayıf olan güçlüyü kesmez.
            float current = instance.timeLeft > 0f ? instance.strength * instance.timeLeft / instance.duration : 0f;
            if (strength < current)
                return;
            instance.strength = strength;
            instance.duration = Mathf.Max(0.01f, duration);
            instance.timeLeft = instance.duration;
        }

        void Awake() => instance = this;

        void OnDestroy()
        {
            if (instance == this)
                instance = null;
        }

        void OnEnable()
        {
            RenderPipelineManager.beginCameraRendering += OnBeginCamera;
            RenderPipelineManager.endCameraRendering += OnEndCamera;
        }

        void OnDisable()
        {
            RenderPipelineManager.beginCameraRendering -= OnBeginCamera;
            RenderPipelineManager.endCameraRendering -= OnEndCamera;
        }

        void Update() => timeLeft = Mathf.Max(0f, timeLeft - Time.unscaledDeltaTime);

        void OnBeginCamera(ScriptableRenderContext context, Camera camera)
        {
            if (timeLeft <= 0f || camera != Camera.main)
                return;
            appliedOffset = (Vector3)(Random.insideUnitCircle * strength * (timeLeft / duration));
            shakenCamera = camera;
            camera.transform.position += appliedOffset;
        }

        void OnEndCamera(ScriptableRenderContext context, Camera camera)
        {
            if (camera != shakenCamera)
                return;
            camera.transform.position -= appliedOffset;
            appliedOffset = Vector3.zero;
            shakenCamera = null;
        }
    }
}

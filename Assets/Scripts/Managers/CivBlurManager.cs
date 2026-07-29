using UnityEngine;
using System.Collections;

namespace MiniCiv
{
    public class CivBlurManager : MonoBehaviour
    {
        public static CivBlurManager Instance;

        // Biến toàn cục dùng để gửi tín hiệu thẳng vào Shader Graph
        private static readonly int BlurStrengthProp = Shader.PropertyToID("_BlurStrength");

        private Coroutine _blurCoroutine;
        private float _currentBlur = 0f;

        void Awake()
        {
            if (Instance != null && Instance != this) Destroy(gameObject);
            else Instance = this;
            
            // Khởi tạo blur = 0
            Shader.SetGlobalFloat(BlurStrengthProp, 0f);
        }

        // Dành cho sự kiện bị đánh (Nhòe nhanh rồi tắt)
        public void PlayHitBlur()
        {
            if (_blurCoroutine != null) StopCoroutine(_blurCoroutine);
            _blurCoroutine = StartCoroutine(HitBlurSequence());
        }

        // Dành cho sự kiện bật Menu UI (Làm mờ từ từ)
        public void SetUIBlur(bool isOn)
        {
            if (_blurCoroutine != null) StopCoroutine(_blurCoroutine);
            _blurCoroutine = StartCoroutine(FadeBlur(isOn ? 0.01f : 0f, 0.3f));
        }

        private IEnumerator HitBlurSequence()
        {
            // Bùng lên mờ tịt trong 0.05 giây (Thay vì 1.0, ta dùng 0.01 do Shader Graph chưa nhân hệ số)
            yield return StartCoroutine(FadeBlur(0.01f, 0.05f));
            
            // Tan biến dần trong 0.3 giây
            yield return StartCoroutine(FadeBlur(0f, 0.3f));
            
            _blurCoroutine = null;
        }

        private IEnumerator FadeBlur(float targetBlur, float duration)
        {
            float startBlur = _currentBlur;
            float elapsed = 0f;

            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime; // Dùng unscaled để lỡ game pause vẫn chạy blur được
                _currentBlur = Mathf.Lerp(startBlur, targetBlur, elapsed / duration);
                Shader.SetGlobalFloat(BlurStrengthProp, _currentBlur);
                yield return null;
            }

            _currentBlur = targetBlur;
            Shader.SetGlobalFloat(BlurStrengthProp, _currentBlur);
        }
        
        void OnDestroy()
        {
            // Dọn dẹp trả lại màn hình trong suốt khi thoát game
            Shader.SetGlobalFloat(BlurStrengthProp, 0f);
        }
    }
}

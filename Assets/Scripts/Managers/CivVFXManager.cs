using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

// Bọc trong try-catch biên dịch phòng trường hợp project chưa cài Visual Effect Graph
#if UNITY_2020_1_OR_NEWER // Thường VFX Graph có sẵn trong URP mới
using UnityEngine.VFX;
#endif

namespace MiniCiv
{
    public class CivVFXManager : MonoBehaviour
    {
        public static CivVFXManager Instance;

#if UNITY_2020_1_OR_NEWER
        [Header("VFX Assets")]
        public VisualEffectAsset explosionAsset;
        public VisualEffectAsset snowAsset;
        
        private VisualEffect _snowEffect;
#endif

        void Awake()
        {
            if (Instance != null && Instance != this) Destroy(gameObject);
            else Instance = this;
        }

        public void InitSnow()
        {
#if UNITY_2020_1_OR_NEWER
            if (snowAsset == null) return;
            if (_snowEffect != null) return;

            // Gắn tuyết vào Camera
            Camera mainCam = Camera.main;
            if (mainCam == null) return;

            GameObject snowObj = new GameObject("VFX_GlobalSnow");
            snowObj.transform.SetParent(mainCam.transform, false);
            // Đặt bão tuyết xê ra xa camera một chút để thấy rõ hạt rơi
            snowObj.transform.localPosition = new Vector3(0, 5f, 10f); 

            _snowEffect = snowObj.AddComponent<VisualEffect>();
            _snowEffect.visualEffectAsset = snowAsset;
            
            // Ép nhỏ Scale của VFX lại để tuyết nhỏ hơn và mờ hơn như yêu cầu của người chơi
            snowObj.transform.localScale = new Vector3(0.3f, 0.3f, 0.3f);
#endif
        }

        public void PlayExplosion(Vector3 position)
        {
#if UNITY_2020_1_OR_NEWER
            if (explosionAsset == null) return;

            GameObject expObj = new GameObject("VFX_Explosion_Instance");
            expObj.transform.position = position;
            
            VisualEffect vfx = expObj.AddComponent<VisualEffect>();
            vfx.visualEffectAsset = explosionAsset;
            
            // Nổ xong 3 giây thì tự dọn rác
            Destroy(expObj, 3f);
#endif
        }
    }
}

// Gắn script này vào: GameObject có chứa component 'Volume' (Global Volume) trên scene
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class De2_Cau2_PostProcessing : MonoBehaviour
{
    public Volume globalVolume;
    
    [Range(0, 100)]
    public float currentHealthPercent = 100f; // Mock health

    private ColorAdjustments colorAdjustments;
    private Vignette vignette;
    private FilmGrain filmGrain;

    void Start()
    {
        if (globalVolume == null)
            globalVolume = GetComponent<Volume>();

        if (globalVolume != null && globalVolume.profile != null)
        {
            globalVolume.profile.TryGet(out colorAdjustments);
            globalVolume.profile.TryGet(out vignette);
            globalVolume.profile.TryGet(out filmGrain);
        }
    }

    void Update()
    {
        // Liên tục kiểm tra trạng thái máu để cập nhật hiệu ứng
        UpdateEffectsBasedOnHealth();
    }

    private void UpdateEffectsBasedOnHealth()
    {
        bool isLowHealth = currentHealthPercent <= 30f;

        if (colorAdjustments != null)
        {
            colorAdjustments.active = true;
            // Tối dần khi máu thấp
            colorAdjustments.postExposure.value = isLowHealth ? Mathf.Lerp(colorAdjustments.postExposure.value, -1.5f, Time.deltaTime * 2f) : Mathf.Lerp(colorAdjustments.postExposure.value, 0f, Time.deltaTime * 2f);
        }

        if (vignette != null)
        {
            vignette.active = true;
            // Vignette mạnh hơn ở cạnh màn hình
            vignette.intensity.value = isLowHealth ? Mathf.Lerp(vignette.intensity.value, 0.6f, Time.deltaTime * 2f) : Mathf.Lerp(vignette.intensity.value, 0.2f, Time.deltaTime * 2f);
        }

        if (filmGrain != null)
        {
            filmGrain.active = isLowHealth;
            if (isLowHealth)
            {
                filmGrain.intensity.value = 0.3f; // Hiệu ứng nhẹ
            }
        }
    }
}

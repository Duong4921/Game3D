// Gắn script này vào: Khối Trigger Zone đặc biệt. Đảm bảo có Collider đánh dấu 'Is Trigger'
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class De3_Cau3_PostProcessingTrigger : MonoBehaviour
{
    public Volume globalVolume;

    private ColorAdjustments colorAdjustments;
    private Vignette vignette;
    private Bloom bloom;

    void Start()
    {
        if (globalVolume == null)
            globalVolume = FindAnyObjectByType<Volume>();

        if (globalVolume != null && globalVolume.profile != null)
        {
            globalVolume.profile.TryGet(out colorAdjustments);
            globalVolume.profile.TryGet(out vignette);
            globalVolume.profile.TryGet(out bloom);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            SetEffectsActive(true);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            SetEffectsActive(false);
        }
    }

    private void SetEffectsActive(bool active)
    {
        if (colorAdjustments != null)
        {
            colorAdjustments.active = active;
            colorAdjustments.saturation.value = active ? -100f : 0f; // Trắng đen
        }

        if (vignette != null)
        {
            vignette.active = active;
            if (active) vignette.intensity.value = 0.5f;
        }

        if (bloom != null)
        {
            bloom.active = active;
            if (active) bloom.intensity.value = 1.5f; // Bloom nhẹ
        }
    }
}

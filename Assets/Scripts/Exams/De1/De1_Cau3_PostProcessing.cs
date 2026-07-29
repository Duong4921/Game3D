// Gắn script này vào: GameObject có chứa component 'Volume' (Global Volume) trên scene
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class De1_Cau3_PostProcessing : MonoBehaviour
{
    public Volume globalVolume;
    
    private ColorAdjustments colorAdjustments;
    private Vignette vignette;
    private DepthOfField depthOfField;
    
    private bool isEffectActive = false;

    void Start()
    {
        if (globalVolume == null)
            globalVolume = GetComponent<Volume>();

        if (globalVolume != null && globalVolume.profile != null)
        {
            globalVolume.profile.TryGet(out colorAdjustments);
            globalVolume.profile.TryGet(out vignette);
            globalVolume.profile.TryGet(out depthOfField);
        }
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.J))
        {
            isEffectActive = !isEffectActive;
            ToggleEffects(isEffectActive);
        }
    }

    private void ToggleEffects(bool active)
    {
        if (colorAdjustments != null)
        {
            colorAdjustments.active = true;
            // Màu lạnh
            colorAdjustments.colorFilter.value = active ? new Color(0.7f, 0.8f, 1f) : Color.white;
        }

        if (vignette != null)
        {
            vignette.active = active;
            if (active)
            {
                vignette.intensity.value = 0.5f;
                vignette.smoothness.value = 0.5f;
            }
        }

        if (depthOfField != null)
        {
            depthOfField.active = active;
        }
    }
}

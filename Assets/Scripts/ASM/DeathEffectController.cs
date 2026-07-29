using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal; 

public class DeathEffectController : MonoBehaviour
{
    
    public Volume globalVolume;

    private ColorAdjustments colorAdjustments;
    private Vignette vignette;

    void Start()
    {
        if (globalVolume != null && globalVolume.profile != null)
        {
            // Lấy các component effect từ profile
            globalVolume.profile.TryGet(out colorAdjustments);
            globalVolume.profile.TryGet(out vignette);

            // Mặc định tắt hiệu ứng khi game bắt đầu
            if (colorAdjustments != null) colorAdjustments.active = false;
            if (vignette != null) vignette.active = false;
        }
        else
        {
           
        }
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.H))
            OnPlayerDeath();
    }
 
    public void OnPlayerDeath()
    {
        if (colorAdjustments != null)
        {
            colorAdjustments.active = true;
            colorAdjustments.saturation.value = -100f; 
        }

        if (vignette != null)
        {
            vignette.active = true;
            vignette.intensity.value = 0.5f;
            vignette.smoothness.value = 0.5f;
        }
    }
}

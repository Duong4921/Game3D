using System.Collections;
using UnityEngine;

public class Lab1_Ex2_FadeMaterial : MonoBehaviour
{
    private Material mat;

    void Start()
    {
        // Lấy material của đối tượng hiện tại
        Renderer rend = GetComponent<Renderer>();
        if (rend != null)
        {
            mat = rend.material;
            // Phải đảm bảo Material đang ở chế độ Transparent hoặc Fade thì mới chỉnh alpha được.
        }
    }

    void Update()
    {
        // Nhấn Space để bắt đầu mờ dần
        if (Input.GetKeyDown(KeyCode.Space))
        {
            StartCoroutine(FadeOutRoutine(5f));
        }
    }

    IEnumerator FadeOutRoutine(float duration)
    {
        if (mat == null) yield break;

        Color startColor = mat.color;
        float timeElapsed = 0f;

        while (timeElapsed < duration)
        {
            timeElapsed += Time.deltaTime;
            float newAlpha = Mathf.Lerp(startColor.a, 0f, timeElapsed / duration);
            
            Color newColor = new Color(startColor.r, startColor.g, startColor.b, newAlpha);
            mat.color = newColor;

            yield return null; // Chờ sang frame tiếp theo
        }
    }
}

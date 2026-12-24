using UnityEngine;
using UnityEngine.UI;

namespace MiniCiv
{
    public class CivHealthBar : MonoBehaviour
    {
        public CivUnit unit;
        public Image fillImage;
        private Camera mainCam;

        private static Sprite _defaultSprite;

        void Start()
        {
            if (fillImage != null)
            {
                // Image.Type.Filled sẽ KHÔNG HOẠT ĐỘNG nếu Image không có Sprite!
                if (fillImage.sprite == null)
                {
                    if (_defaultSprite == null)
                    {
                        Texture2D tex = new Texture2D(2, 2);
                        var colors = new Color[4] { Color.white, Color.white, Color.white, Color.white };
                        tex.SetPixels(colors);
                        tex.Apply();
                        _defaultSprite = Sprite.Create(tex, new Rect(0, 0, 2, 2), new Vector2(0.5f, 0.5f));
                    }
                    fillImage.sprite = _defaultSprite;
                }

                fillImage.type = Image.Type.Filled;
                fillImage.fillMethod = Image.FillMethod.Horizontal;
                
                // Tự động sinh ra hình nền (Background) màu xám đen phía sau thanh máu
                if (fillImage.transform.parent != null)
                {
                    Transform bg = fillImage.transform.parent.Find("HealthBarBackground");
                    if (bg == null)
                    {
                        GameObject bgObj = new GameObject("HealthBarBackground");
                        bgObj.transform.SetParent(fillImage.transform.parent, false);
                        bgObj.transform.SetAsFirstSibling(); // Đưa xuống lớp dưới cùng để Render sau (Làm nền)
                        
                        var bgImage = bgObj.AddComponent<Image>();
                        bgImage.color = new Color(0.1f, 0.1f, 0.1f, 0.85f); // Xám đậm hơi mờ
                        bgImage.sprite = fillImage.sprite; // Dùng chung sprite nền
                        bgImage.type = Image.Type.Sliced; // Nếu có viền thì giữ viền
                        
                        var bgRect = bgObj.GetComponent<RectTransform>();
                        var fillRect = fillImage.GetComponent<RectTransform>();
                        
                        bgRect.anchorMin = fillRect.anchorMin;
                        bgRect.anchorMax = fillRect.anchorMax;
                        bgRect.pivot = fillRect.pivot;
                        bgRect.anchoredPosition = fillRect.anchoredPosition;
                        bgRect.sizeDelta = fillRect.sizeDelta;
                        bgRect.localScale = fillRect.localScale;
                    }
                }
            }
            if (unit == null) unit = GetComponentInParent<CivUnit>();
            mainCam = Camera.main;
        }

        private float lastFillAmount = -1f;

        void LateUpdate()
        {
            if (unit == null || fillImage == null || unit.Object == null) return;
            
            // Cáº­p nháº­t pháº§n trÄƒm mÃ¡u
            float newFillAmount = (float)unit.currentHP / unit.maxHP;
            
            if (newFillAmount != lastFillAmount)
            {
                lastFillAmount = newFillAmount;
                Debug.Log($"<color=orange>[UI HealthBar]</color> Hiển thị thanh máu của {unit.name} thay đổi: {unit.currentHP}/{unit.maxHP} (Độ dài FillAmount: {newFillAmount:F2})");
            }
            
            fillImage.fillAmount = newFillAmount;

            // Hide if full HP
            if (GetComponent<Canvas>() != null)
            {
                GetComponent<Canvas>().enabled = (unit.currentHP < unit.maxHP);
            }

            // LuÃ´n xoay thanh mÃ¡u hÆ°á»›ng vá» phÃ­a Camera Ä‘á»ƒ dá»… nhÃ¬n
            if (mainCam != null)
            {
                transform.rotation = mainCam.transform.rotation;
            }
        }
    }
}


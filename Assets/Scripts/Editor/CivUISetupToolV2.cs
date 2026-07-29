using UnityEngine;
using UnityEditor;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;
using MiniCiv;

public class CivUISetupToolV2 : EditorWindow
{
    [MenuItem("MiniCiv/2. Auto Setup Advanced UI (V2)")]
    public static void SetupAdvancedUI()
    {
        // 1. Quản lý EventSystem một cách thông minh (Chỉ tạo nếu thiếu, hoặc sửa lỗi module)
        EventSystem es = Object.FindFirstObjectByType<EventSystem>();
        if (es == null)
        {
            GameObject esObj = new GameObject("EventSystem");
            esObj.AddComponent<EventSystem>();
#if ENABLE_INPUT_SYSTEM
            esObj.AddComponent<UnityEngine.InputSystem.UI.InputSystemUIInputModule>();
#else
            esObj.AddComponent<StandaloneInputModule>();
#endif
        }
        else
        {
#if ENABLE_INPUT_SYSTEM
            if (es.GetComponent<UnityEngine.InputSystem.UI.InputSystemUIInputModule>() == null)
            {
                var oldModule = es.GetComponent<BaseInputModule>();
                if (oldModule != null) DestroyImmediate(oldModule);
                es.gameObject.AddComponent<UnityEngine.InputSystem.UI.InputSystemUIInputModule>();
            }
#endif
        }

        // 2. Tìm hoặc Tạo Canvas (Tuyệt đối KHÔNG XÓA Canvas cũ)
        CivUIManagerV2 uiManager = Object.FindFirstObjectByType<CivUIManagerV2>();
        GameObject canvasObj;
        if (uiManager == null)
        {
            Canvas existingCanvas = Object.FindFirstObjectByType<Canvas>();
            if (existingCanvas != null && existingCanvas.name == "Canvas_MiniCiv_V2")
            {
                canvasObj = existingCanvas.gameObject;
                uiManager = canvasObj.AddComponent<CivUIManagerV2>();
            }
            else
            {
                canvasObj = new GameObject("Canvas_MiniCiv_V2");
                Canvas canvas = canvasObj.AddComponent<Canvas>();
                canvas.renderMode = RenderMode.ScreenSpaceOverlay;
                canvas.sortingOrder = 10;
                
                CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
                scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
                scaler.referenceResolution = new Vector2(1920, 1080);
                scaler.matchWidthOrHeight = 0.5f;

                canvasObj.AddComponent<GraphicRaycaster>();
                uiManager = canvasObj.AddComponent<CivUIManagerV2>();
            }
        }
        else
        {
            canvasObj = uiManager.gameObject;
        }

        TMP_FontAsset defaultFont = Resources.Load<TMP_FontAsset>("Fonts & Materials/LiberationSans SDF");
        Sprite panelSprite = LoadSprite("Steampunk_UI_Frames_3");
        Sprite buttonSprite = LoadSprite("Steampunk_UI_Buttons_1");

        // ================= LỚP 1: STATIC UI =================
        bool isNew;
        GameObject layer1 = GetOrCreateUIObject("Layer1_Static", canvasObj.transform, out isNew);
        if (isNew) StretchAll(layer1);
        
        GameObject topBar = GetOrCreateUIObject("TopBar", layer1.transform, out isNew);
        if (isNew) SetupRect(topBar, new Vector2(0, 1), new Vector2(1, 1), new Vector2(0.5f, 1), new Vector2(0, -60), new Vector2(0, 0), false);
        SetupImage(topBar, new Color(0.1f, 0.1f, 0.1f, 0.9f), panelSprite);

        GameObject turnTextObj = GetOrCreateText("TurnText", topBar.transform, defaultFont, "Turn: 1 | Gold: 100 | Science: +5 | Culture: +2", 24, out isNew);
        if (isNew) StretchAll(turnTextObj);

        GameObject botRightPanel = GetOrCreateUIObject("BottomRightPanel", layer1.transform, out isNew);
        if (isNew) SetupRect(botRightPanel, new Vector2(1, 0), new Vector2(1, 0), new Vector2(1, 0), new Vector2(-20, 20), new Vector2(300, 300), true);
        SetupImage(botRightPanel, new Color(0.2f, 0.2f, 0.2f, 0.8f), panelSprite);

        GameObject minimapHolder = GetOrCreateUIObject("MinimapPlaceholder", botRightPanel.transform, out isNew);
        if (isNew) SetupRect(minimapHolder, new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0, -20), new Vector2(260, 200), true);
        SetupImage(minimapHolder, Color.black, null);
        if (minimapHolder.GetComponent<CivMinimap>() == null) minimapHolder.AddComponent<CivMinimap>();

        GameObject nextTurnBtnObj = GetOrCreateButton("NextTurnButton", botRightPanel.transform, defaultFont, "NEXT TURN", buttonSprite, out isNew);
        if (isNew) SetupRect(nextTurnBtnObj, new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Vector2(0, 15), new Vector2(260, 50), true);

        // ================= LỚP 2: MODAL DIMMER =================
        GameObject layer2 = GetOrCreateUIObject("Layer2_Modal", canvasObj.transform, out isNew);
        if (isNew) StretchAll(layer2);

        GameObject dimmerObj = GetOrCreateUIObject("Dimmer", layer2.transform, out isNew);
        if (isNew) StretchAll(dimmerObj);
        Image dimmerImg = SetupImage(dimmerObj, new Color(0, 0, 0, 0.6f), null);
        dimmerImg.raycastTarget = true;
        if (dimmerObj.GetComponent<Button>() == null)
        {
            Button btn = dimmerObj.AddComponent<Button>();
            btn.transition = Selectable.Transition.None;
        }

        // ================= LỚP 3: DYNAMIC UI =================
        GameObject layer3 = GetOrCreateUIObject("Layer3_Dynamic", canvasObj.transform, out isNew);
        if (isNew) StretchAll(layer3);

        GameObject unitInfoPanel = GetOrCreateUIObject("UnitInfoPanel", layer3.transform, out isNew);
        if (isNew) SetupRect(unitInfoPanel, new Vector2(0, 0), new Vector2(0, 0), new Vector2(0, 0), new Vector2(20, 20), new Vector2(300, 150), true);
        SetupImage(unitInfoPanel, new Color(0.15f, 0.2f, 0.3f, 0.9f), panelSprite);

        GameObject uName = GetOrCreateText("UnitName", unitInfoPanel.transform, defaultFont, "Tên Lính", 28, out isNew);
        if (isNew) SetupRect(uName, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(150, -25), new Vector2(300, 50), true);
        
        GameObject uHP = GetOrCreateText("UnitHP", unitInfoPanel.transform, defaultFont, "HP: 100/100", 22, out isNew);
        if (isNew) SetupRect(uHP, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(150, -70), new Vector2(300, 50), true);
        
        GameObject uAP = GetOrCreateText("UnitAP", unitInfoPanel.transform, defaultFont, "AP: 2/2", 22, out isNew);
        if (isNew) SetupRect(uAP, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(150, -110), new Vector2(300, 50), true);

        // --- Nút Xây Dựng cho Worker ---
        GameObject workerBuildContainer = GetOrCreateUIObject("WorkerBuildMenu", unitInfoPanel.transform, out isNew);
        if (isNew) SetupRect(workerBuildContainer, new Vector2(1, 0), new Vector2(1, 1), new Vector2(0, 0.5f), new Vector2(10, 0), new Vector2(250, 0), false);

        // Tạo Scroll View an toàn
        ScrollRect sr = workerBuildContainer.GetComponent<ScrollRect>();
        if (sr == null) sr = workerBuildContainer.AddComponent<ScrollRect>();
        sr.horizontal = false; // Tắt cuộn ngang
        sr.vertical = true;
        sr.scrollSensitivity = 20f;

        GameObject viewport = GetOrCreateUIObject("Viewport", workerBuildContainer.transform, out bool vpNew);
        if (vpNew) SetupRect(viewport, new Vector2(0, 0), new Vector2(1, 1), new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero, false);
        Mask mask = viewport.GetComponent<Mask>();
        if (mask == null) mask = viewport.AddComponent<Mask>();
        mask.showMaskGraphic = false;
        Image vpImg = viewport.GetComponent<Image>();
        if (vpImg == null) vpImg = viewport.AddComponent<Image>();
        sr.viewport = viewport.GetComponent<RectTransform>();

        GameObject content = GetOrCreateUIObject("Content", viewport.transform, out bool contentNew);
        if (contentNew) SetupRect(content, new Vector2(0, 1), new Vector2(1, 1), new Vector2(0.5f, 1f), new Vector2(0, -100), new Vector2(0, 100), true);
        sr.content = content.GetComponent<RectTransform>();

        VerticalLayoutGroup wVlg = content.GetComponent<VerticalLayoutGroup>();
        if (wVlg == null) wVlg = content.AddComponent<VerticalLayoutGroup>();
        wVlg.spacing = 10;
        wVlg.childAlignment = TextAnchor.UpperLeft;
        wVlg.childControlHeight = false; 
        wVlg.childControlWidth = false;  
        wVlg.childForceExpandHeight = false;
        wVlg.childForceExpandWidth = false;

        ContentSizeFitter csf = content.GetComponent<ContentSizeFitter>();
        if (csf == null) csf = content.AddComponent<ContentSizeFitter>();
        csf.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
        csf.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;

        GameObject buildBtnPrefab = GetOrCreateButton("BuildButtonTemplate", workerBuildContainer.transform, defaultFont, "Tên Nhà\n(1 Turns)", buttonSprite, out isNew);
        if (isNew) SetupRect(buildBtnPrefab, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(200, 60), true);
        buildBtnPrefab.SetActive(false);

        // --- City Production Menu ---
        GameObject cityMenu = GetOrCreateUIObject("CityProductionMenu", layer3.transform, out isNew);
        if (isNew) SetupRect(cityMenu, new Vector2(0, 0), new Vector2(0, 1), new Vector2(0, 0.5f), new Vector2(0, 0), new Vector2(400, 0), false);
        SetupImage(cityMenu, new Color(0.2f, 0.15f, 0.1f, 0.95f), panelSprite);

        GameObject cHeader = GetOrCreateText("HeaderTitle", cityMenu.transform, defaultFont, "THÀNH PHỐ ATHENS\nSản lượng: 10 Búa/Lượt", 26, out isNew);
        if (isNew) SetupRect(cHeader, new Vector2(0, 1), new Vector2(1, 1), new Vector2(0.5f, 1), new Vector2(20, -100), new Vector2(-20, -20), false);

        GameObject cScroll = GetOrCreateUIObject("AvailableList_ScrollRect", cityMenu.transform, out isNew);
        if (isNew) SetupRect(cScroll, new Vector2(0, 0), new Vector2(1, 1), new Vector2(0.5f, 0.5f), new Vector2(20, 200), new Vector2(-20, -120), false);
        SetupImage(cScroll, new Color(0,0,0,0.3f), null);
        
        if (cScroll.GetComponent<ScrollRect>() == null) cScroll.AddComponent<ScrollRect>();
        if (cScroll.GetComponent<RectMask2D>() == null) cScroll.AddComponent<RectMask2D>();
        
        GameObject cContent = GetOrCreateUIObject("Content", cScroll.transform, out isNew);
        if (isNew) SetupRect(cContent, new Vector2(0, 1), new Vector2(1, 1), new Vector2(0.5f, 1), Vector2.zero, new Vector2(0, 800), false);
        
        if (cContent.GetComponent<VerticalLayoutGroup>() == null)
        {
            VerticalLayoutGroup vlg = cContent.AddComponent<VerticalLayoutGroup>();
            vlg.spacing = 10;
            vlg.padding = new RectOffset(10, 10, 10, 10);
            vlg.childControlHeight = false;
            vlg.childForceExpandHeight = false;
        }
        
        ScrollRect cSr = cScroll.GetComponent<ScrollRect>();
        cSr.content = cContent.GetComponent<RectTransform>();
        cSr.horizontal = false;

        GameObject cQueue = GetOrCreateUIObject("ProductionQueue", cityMenu.transform, out isNew);
        if (isNew) SetupRect(cQueue, new Vector2(0, 0), new Vector2(1, 0), new Vector2(0.5f, 0), new Vector2(20, 20), new Vector2(-20, 180), false);
        SetupImage(cQueue, new Color(0.1f, 0.1f, 0.1f, 0.8f), null);

        GameObject qTitle = GetOrCreateText("QueueTitle", cQueue.transform, defaultFont, "ĐANG XÂY DỰNG:", 20, out isNew);
        if (isNew) SetupRect(qTitle, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(180, -20), new Vector2(300, 50), true);
        
        GameObject progressBar = GetOrCreateUIObject("ProgressBar", cQueue.transform, out isNew);
        if (isNew) SetupRect(progressBar, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, -60), new Vector2(300, 30), true);
        Image pbImg = SetupImage(progressBar, Color.green, null);
        pbImg.type = Image.Type.Filled;
        pbImg.fillMethod = Image.FillMethod.Horizontal;
        pbImg.fillOrigin = (int)Image.OriginHorizontal.Left;

        // ================= CÀI ĐẶT THAM CHIẾU VÀO MANAGER =================
        uiManager.topBar = topBar;
        uiManager.bottomRightPanel = botRightPanel;
        uiManager.nextTurnButton = nextTurnBtnObj.GetComponent<Button>();

        uiManager.modalDimmer = dimmerObj;
        uiManager.dimmerButton = dimmerObj.GetComponent<Button>();

        uiManager.unitInfoPanel = unitInfoPanel;
        uiManager.cityProductionMenu = cityMenu;

        uiManager.unitNameText = uName.GetComponent<TextMeshProUGUI>();
        uiManager.unitHPText = uHP.GetComponent<TextMeshProUGUI>();
        uiManager.unitAPText = uAP.GetComponent<TextMeshProUGUI>();
        uiManager.turnText = turnTextObj.GetComponent<TextMeshProUGUI>();

        uiManager.workerBuildContainer = workerBuildContainer;
        uiManager.buildButtonPrefab = buildBtnPrefab;

        // Chỉ set state Default nếu game đang không chạy (để không phá hỏng UI lúc test)
        if (!Application.isPlaying) uiManager.SetState(UIState.Default);

        EditorUtility.SetDirty(uiManager);
        Debug.Log("<color=cyan>[Thông minh]</color> Đã Cập nhật/Bổ sung kiến trúc UI mới mà KHÔNG LÀM MẤT dữ liệu/vị trí bạn đã căn chỉnh!");
    }

    private static void StretchAll(GameObject go)
    {
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
    }

    private static void SetupRect(GameObject go, Vector2 min, Vector2 max, Vector2 pivot, Vector2 posOrOffsetMin, Vector2 sizeOrOffsetMax, bool useSizeDelta)
    {
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchorMin = min;
        rt.anchorMax = max;
        rt.pivot = pivot;
        if (useSizeDelta)
        {
            rt.anchoredPosition = posOrOffsetMin;
            rt.sizeDelta = sizeOrOffsetMax;
        }
        else
        {
            rt.offsetMin = posOrOffsetMin;
            rt.offsetMax = sizeOrOffsetMax;
        }
    }

    private static Image SetupImage(GameObject go, Color defaultColor, Sprite defaultSprite)
    {
        Image img = go.GetComponent<Image>();
        if (img == null)
        {
            img = go.AddComponent<Image>();
            img.color = defaultColor;
            if (defaultSprite != null)
            {
                img.sprite = defaultSprite;
                img.type = Image.Type.Sliced;
            }
        }
        return img;
    }

    private static Sprite LoadSprite(string name)
    {
        string[] guids = AssetDatabase.FindAssets(name + " t:Sprite");
        if (guids.Length > 0) return AssetDatabase.LoadAssetAtPath<Sprite>(AssetDatabase.GUIDToAssetPath(guids[0]));
        return null;
    }

    private static GameObject GetOrCreateUIObject(string name, Transform parent, out bool isNew)
    {
        Transform child = parent.Find(name);
        if (child != null) 
        {
            isNew = false;
            return child.gameObject;
        }
        
        isNew = true;
        GameObject go = new GameObject(name);
        go.transform.SetParent(parent, false);
        go.AddComponent<RectTransform>();
        return go;
    }

    private static GameObject GetOrCreateText(string name, Transform parent, TMP_FontAsset font, string defaultText, int fontSize, out bool isNew)
    {
        Transform child = parent.Find(name);
        if (child != null) 
        {
            isNew = false;
            return child.gameObject;
        }

        isNew = true;
        GameObject go = new GameObject(name);
        go.transform.SetParent(parent, false);
        go.AddComponent<RectTransform>();

        TextMeshProUGUI tmp = go.AddComponent<TextMeshProUGUI>();
        tmp.font = font;
        tmp.text = defaultText;
        tmp.fontSize = fontSize;
        tmp.alignment = TextAlignmentOptions.Center;
        return go;
    }

    private static GameObject GetOrCreateButton(string name, Transform parent, TMP_FontAsset font, string defaultText, Sprite btnSprite, out bool isNew)
    {
        Transform child = parent.Find(name);
        if (child != null) 
        {
            isNew = false;
            return child.gameObject;
        }

        isNew = true;
        GameObject go = new GameObject(name);
        go.transform.SetParent(parent, false);
        go.AddComponent<RectTransform>();

        SetupImage(go, Color.white, btnSprite);
        go.AddComponent<Button>();

        bool textIsNew;
        GameObject txtObj = GetOrCreateText("Text", go.transform, font, defaultText, 24, out textIsNew);
        txtObj.GetComponent<TextMeshProUGUI>().color = Color.black;
        if (textIsNew) StretchAll(txtObj);
        
        return go;
    }
}

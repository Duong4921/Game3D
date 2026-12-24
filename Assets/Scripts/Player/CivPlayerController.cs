using UnityEngine;

namespace MiniCiv
{
    public class CivPlayerController : MonoBehaviour
    {
        public CivUnit selectedUnit;
        public CivTile hoveredCivTile; // Biến lưu ô đất đang được chỉ chuột
        
        private GameObject _selectionMarker;
        private GameObject _hoverMarker;

        void Start()
        {
            // Tự động tạo một vòng sáng màu Xanh lá cho lính được chọn
            _selectionMarker = CreateRingMarker(Color.green, 1.3f);
            
            // Tự động tạo một vòng sáng màu Vàng cho ô đất đang chỉ chuột
            _hoverMarker = CreateRingMarker(Color.yellow, 1.1f);
        }

        // Hàm tiện ích để nặn ra 1 cái đĩa dẹp (Cylinder) phát sáng
        private GameObject CreateRingMarker(Color color, float scale)
        {
            GameObject marker = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            Destroy(marker.GetComponent<Collider>()); // Bỏ Collider để tia Laze chuột không bị chặn
            
            marker.transform.localScale = new Vector3(scale, 0.05f, scale);
            
            // Ép Material thành trong suốt
            var rend = marker.GetComponent<Renderer>();
            
            // Dùng URP Unlit để tương thích với Universal Render Pipeline
            Shader urpUnlit = Shader.Find("Universal Render Pipeline/Unlit");
            Material mat;
            if (urpUnlit != null)
            {
                mat = new Material(urpUnlit);
                mat.SetFloat("_Surface", 1); // Transparent
                mat.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
                mat.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
                mat.SetInt("_ZWrite", 0);
                mat.renderQueue = 3000;
                mat.SetColor("_BaseColor", new Color(color.r, color.g, color.b, 0.4f));
            }
            else
            {
                mat = new Material(Shader.Find("Sprites/Default"));
                mat.color = new Color(color.r, color.g, color.b, 0.4f);
            }
            
            rend.material = mat;
            marker.SetActive(false); // Ẩn đi tạm thời
            return marker;
        }

        void Update()
        {
            if (CivGameManager.Instance == null || CivGameManager.Instance.currentState != GameState.PlayerTurn)
                return;

            HandleHover();

            bool clicked = Input.GetMouseButtonDown(0);

            if (clicked)
            {
                // Sử dụng EventSystem của Unity UI (Canvas) để chặn click xuyên qua nút bấm / bảng menu
                if (UnityEngine.EventSystems.EventSystem.current != null && UnityEngine.EventSystems.EventSystem.current.IsPointerOverGameObject())
                {
                    // Đang bấm vào UI, không xử lý Raycast xuống map 3D
                }
                else
                {
                    HandleClick();
                }
            }

            if (Input.GetKeyDown(KeyCode.Space))
            {
                FocusOnPlayerUnit();
            }
        }

        private void FocusOnPlayerUnit()
        {
            CivUnit unitToFocus = selectedUnit;
            if (unitToFocus == null || !unitToFocus.HasStateAuthority)
            {
                var allUnits = Object.FindObjectsByType<CivUnit>(FindObjectsSortMode.None);
                foreach (var u in allUnits) {
                    if (u.HasStateAuthority) { unitToFocus = u; break; }
                }
            }
            
            if (unitToFocus != null)
            {
                var cam = Object.FindFirstObjectByType<CivCameraController>();
                if (cam != null) cam.FocusOn(unitToFocus.transform.position);
            }
        }

        Vector2 GetMousePos()
        {
            return Input.mousePosition;
        }

        void HandleHover()
        {
            Ray ray = Camera.main.ScreenPointToRay(GetMousePos());
            if (Physics.Raycast(ray, out RaycastHit hit, 300f))
            {
                var map = CivGameManager.Instance.mapEntity;
                if (map != null)
                {
                    Vector3 hitPoint = hit.point;
                    CivMapGenerator mapGen = FindFirstObjectByType<CivMapGenerator>();
                    if (mapGen != null)
                    {
                        float w = mapGen.worldWidthOffset;
                        // Nếu bấm vào Ảo Ảnh bên Phải, kéo tọa độ X lùi về Bản Đồ Gốc
                        if (hitPoint.x > w / 2f) hitPoint.x -= w;
                        // Nếu bấm vào Ảo Ảnh bên Trái, kéo tọa độ X tiến lên Bản Đồ Gốc
                        else if (hitPoint.x < -w / 2f) hitPoint.x += w;
                    }

                    var tile = map.Tile(hitPoint);
                    if (tile != null)
                    {
                        hoveredCivTile = CivTileManager.Instance.GetCivTile(tile.Position);

                        _hoverMarker.SetActive(true);
                        Vector3 hoverPos = map.WorldPosition(tile.Position);
                        hoverPos.y += 0.52f; // Cho cái đĩa nhô lên mặt cỏ một chút
                        _hoverMarker.transform.position = hoverPos;
                        
                        // Kiểm tra xem trên ô có lính địch không để đổi màu Đỏ
                        CivUnit hoveredUnit = hit.collider.GetComponentInParent<CivUnit>();
                        var mat = _hoverMarker.GetComponent<Renderer>().material;
                        if (hoveredUnit != null && hoveredUnit.factionId != 0)
                        {
                            mat.SetColor("_BaseColor", new Color(1, 0, 0, 0.4f)); 
                            if (!mat.HasProperty("_BaseColor")) mat.color = new Color(1, 0, 0, 0.4f);
                        }
                        else
                        {
                            mat.SetColor("_BaseColor", new Color(1, 1, 0, 0.4f));
                            if (!mat.HasProperty("_BaseColor")) mat.color = new Color(1, 1, 0, 0.4f);
                        }
                        return;
                    }
                }
            }
            else
            {
                // DEBUG FOG LOG (Raycast trượt)
                // Tạm thời tắt dòng này nếu nó bị spam quá nhiều khi chỉ chuột lên trời
                // Debug.Log("<color=red>[Chuột]</color> Tia raycast trượt hoàn toàn, không chạm vào bất cứ thứ gì!");
                _hoverMarker.SetActive(false);
                hoveredCivTile = null;
            }
            // Không trúng ô đất nào thì giấu cái đĩa hover đi
            hoveredCivTile = null;
            _hoverMarker.SetActive(false);
        }

        void HandleClick()
        {
            Ray ray = Camera.main.ScreenPointToRay(GetMousePos());
            
            // Bắn tia xuyên thấu (RaycastAll) để xuyên qua tán cây/núi
            RaycastHit[] hits = Physics.RaycastAll(ray, 300f);
            
            if (hits.Length > 0)
            {
                // 1. ƯU TIÊN: Kiểm tra xem có Lính phe ta nào nằm trên đường tia chuột quét qua không
                foreach (var hit in hits)
                {
                    CivUnit clickedUnit = hit.collider.GetComponentInParent<CivUnit>();
                    if (clickedUnit != null && (clickedUnit.Object != null ? clickedUnit.HasStateAuthority : clickedUnit.factionId == 0))
                    {
                        selectedUnit = clickedUnit;
                        Debug.Log($"<color=cyan>[UI] Tướng quân đã chọn: {selectedUnit.name}</color>");
                        
                        if (CivUIManagerV2.Instance != null)
                        {
                            CivUIManagerV2.Instance.ShowUnitInfo(selectedUnit);
                        }

                        // Gắn vòng sáng xanh lá dưới chân lính
                        if (_selectionMarker == null) _selectionMarker = CreateRingMarker(Color.green, 1.3f);
                        _selectionMarker.SetActive(true);
                        _selectionMarker.transform.SetParent(selectedUnit.transform);
                        _selectionMarker.transform.localPosition = new Vector3(0, -0.4f, 0); 
                        return; // Bấm trúng lính thì kết thúc hàm luôn
                    }

                    // 1b. ƯU TIÊN 2: Kiểm tra xem có Thành Phố phe ta nào nằm trên đường quét không
                    CivCity clickedCity = hit.collider.GetComponentInParent<CivCity>();
                    if (clickedCity != null && (clickedCity.Object != null ? clickedCity.HasStateAuthority : clickedCity.factionId == 0))
                    {
                        selectedUnit = null; // Bỏ chọn lính
                        if (_selectionMarker != null) _selectionMarker.SetActive(false);

                        Debug.Log($"<color=cyan>[UI] Quản lý thành phố: {clickedCity.name}</color>");
                        
                        if (CivUIManagerV2.Instance != null)
                        {
                            CivUIManagerV2.Instance.ShowCityInfo(clickedCity);
                        }
                        return; // Kết thúc
                    }
                }

                // 2. NẾU KHÔNG TRÚNG LÍNH PHE TA: Thực hiện lệnh di chuyển hoặc TẤN CÔNG
                if (selectedUnit != null)
                {
                    var map = CivGameManager.Instance.mapEntity;
                    if (map != null)
                    {
                        // Kiểm tra xem có trúng lính địch không
                        CivUnit clickedEnemy = null;
                        foreach (var hit in hits)
                        {
                            CivUnit u = hit.collider.GetComponentInParent<CivUnit>();
                            if (u != null && (u.Object != null ? !u.HasStateAuthority : u.factionId != 0))
                            {
                                clickedEnemy = u;
                                break;
                            }
                        }

                        System.Array.Sort(hits, (a, b) => a.distance.CompareTo(b.distance));
                        
                        Vector3 hitPoint = hits[0].point;
                        CivMapGenerator mapGen = FindFirstObjectByType<CivMapGenerator>();
                        if (mapGen != null)
                        {
                            float w = mapGen.worldWidthOffset;
                            if (hitPoint.x > w / 2f) hitPoint.x -= w;
                            else if (hitPoint.x < -w / 2f) hitPoint.x += w;
                        }

                        var targetTile = map.Tile(hitPoint);

                        if (clickedEnemy != null)
                        {
                            // TẤN CÔNG
                            var myTile = map.Tile(selectedUnit.transform.position);
                            var enemyTile = map.Tile(clickedEnemy.transform.position);
                            
                            // Tính khoảng cách Hexagon (Khoảng cách = 1 là đứng sát nhau)
                            int distance = CivTileManager.Instance.Distance(myTile.Position, enemyTile.Position);
                            
                            if (distance == 1)
                            {
                                selectedUnit.Attack(clickedEnemy);
                                // Hủy chọn
                                selectedUnit = null;
                                _selectionMarker.transform.SetParent(null);
                                _selectionMarker.SetActive(false);
                                if (CivUIManagerV2.Instance != null) CivUIManagerV2.Instance.HideUnitInfo();
                            }
                            else
                            {
                                Debug.Log($"<color=yellow>[Cảnh báo]</color> Kẻ địch quá xa! Lính cận chiến phải đứng sát vách mới chém được.");
                            }
                        }
                        else if (targetTile != null)
                        {
                            // DI CHUYỂN
                            selectedUnit.MoveTo(targetTile.Position);
                            
                            // Hủy chọn lính sau khi đã ra lệnh đi
                            selectedUnit = null;
                            _selectionMarker.transform.SetParent(null);
                            _selectionMarker.SetActive(false);
                            if (CivUIManagerV2.Instance != null) CivUIManagerV2.Instance.HideUnitInfo();
                        }
                    }
                }
            }
        }
    }
}

using UnityEngine;
using System.Collections.Generic;

namespace MiniCiv
{
    public class CivFogOfWarManager : MonoBehaviour
    {
        public static CivFogOfWarManager Instance;
        
        public Material fogMaterialPrefab;
        
        [Header("Fog Visual Settings")]
        [Tooltip("Màu sắc của sương mù chưa khám phá (Đen đặc)")]
        public Color unexploredColor = new Color(0.15f, 0.15f, 0.15f, 1f); 
        [Tooltip("Độ mờ khi đã khám phá nhưng không có lính")]
        public float discoveredAlpha = 0.6f;
        [Tooltip("Độ mờ khi đang đứng trên ô (0 = trong suốt)")]
        public float visibleAlpha = 0f;
        [Tooltip("Độ cao của sương mù so với mặt đất (Tránh lún)")]
        public float fogHeightOffset = 0.55f;
        [Tooltip("Bán kính của miếng sương mù lục giác")]
        public float fogRadius = 1.0f;
        [Tooltip("Tốc độ sương mù tan/tụ")]
        public float fadeSpeed = 3f;

        private Mesh _hexMesh;
        private List<CivTile> _fadingTiles = new List<CivTile>();

        void Awake()
        {
            // Debug.Log("<color=magenta>[FogOfWar]</color> Khởi tạo CivFogOfWarManager...");
            Instance = this;
            GenerateHexMesh();
        }

        private void GenerateHexMesh()
        {
            _hexMesh = new Mesh();
            _hexMesh.name = "FogHexMesh";
            Vector3[] vertices = new Vector3[7];
            Vector2[] uvs = new Vector2[7];
            Color[] colors = new Color[7];
            int[] triangles = new int[18];

            vertices[0] = Vector3.zero;
            uvs[0] = new Vector2(0.5f, 0.5f);
            colors[0] = Color.white;
            // Bán kính mesh sương mù (Kenney tile thường có bán kính ~1 hoặc 0.866)
            for (int i = 0; i < 6; i++)
            {
                // Xoay 30 độ để khớp đỉnh lục giác Pointy-Top
                float angle_deg = 60 * i + 30; 
                float angle_rad = Mathf.PI / 180f * angle_deg;
                vertices[i + 1] = new Vector3(fogRadius * Mathf.Cos(angle_rad), 0, fogRadius * Mathf.Sin(angle_rad));
                uvs[i + 1] = new Vector2(Mathf.Cos(angle_rad) * 0.5f + 0.5f, Mathf.Sin(angle_rad) * 0.5f + 0.5f);
                colors[i + 1] = Color.white;
            }
            for (int i = 0; i < 6; i++)
            {
                triangles[i * 3] = 0;
                triangles[i * 3 + 1] = (i == 5) ? 1 : i + 2;
                triangles[i * 3 + 2] = i + 1; 
            }
            _hexMesh.vertices = vertices;
            _hexMesh.uv = uvs;
            _hexMesh.colors = colors;
            _hexMesh.triangles = triangles;
            _hexMesh.RecalculateNormals();
        }

        public MeshRenderer AddFogToTile(GameObject tileObj)
        {
            if (_hexMesh == null) GenerateHexMesh();
            
            GameObject fogObj = new GameObject("FogOverlay");
            fogObj.layer = LayerMask.NameToLayer("Ignore Raycast"); // Loại bỏ hoàn toàn tương tác chuột
            fogObj.transform.SetParent(tileObj.transform, false);
            // Sương mù nằm cao hơn mặt đất một chút để không bị z-fighting
            fogObj.transform.localPosition = new Vector3(0, fogHeightOffset, 0); 
            
            MeshFilter mf = fogObj.AddComponent<MeshFilter>();
            mf.sharedMesh = _hexMesh;

            MeshRenderer mr = fogObj.AddComponent<MeshRenderer>();
            
            if (fogMaterialPrefab == null)
            {
                // Fallback về Sprites/Default vì nó tự động hỗ trợ Transparency trên mọi nền tảng (cả URP)
                Shader fogShader = Shader.Find("Sprites/Default");
                if (fogShader != null)
                {
                    fogMaterialPrefab = new Material(fogShader);
                    fogMaterialPrefab.color = unexploredColor;
                }
                else
                {
                    Debug.LogError("<color=red>[FogOfWar]</color> Không tìm thấy Shader Sprites/Default để làm sương mù!");
                }
            }
            
            mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            mr.receiveShadows = false;
            // Debug.Log("<color=magenta>[FogOfWar]</color> Đã tạo Material Fog mặc định thành công.");
            
            mr.material = new Material(fogMaterialPrefab); 
            // Debug.Log($"<color=magenta>[FogOfWar]</color> Đã gắn màng sương mù vào {tileObj.name}");
            return mr;
        }

        public void UpdateVisionForUnit(Vector3Int oldPos, Vector3Int newPos, int range, int factionId)
        {
            // Debug.Log($"<color=magenta>[FogOfWar]</color> Nhận yêu cầu mở sương mù từ Faction {factionId} tại ô {newPos} (Bán kính {range}).");
            
            // Xóa tầm nhìn cũ
            if (oldPos != new Vector3Int(-9999, -9999, -9999))
            {
                var oldTiles = GetTilesInRadius(oldPos, range);
                foreach(var t in oldTiles)
                {
                    var civTile = CivTileManager.Instance.GetCivTile(t);
                    if (civTile != null)
                    {
                        civTile.sightCount--;
                        if (civTile.sightCount <= 0)
                        {
                            civTile.sightCount = 0;
                            if (civTile.playerFogState == FogState.Visible)
                            {
                                civTile.playerFogState = FogState.Discovered;
                                QueueFade(civTile);
                            }
                        }
                    }
                }
            }

            // Thêm tầm nhìn mới
            if (newPos != new Vector3Int(-9999, -9999, -9999))
            {
                var newTiles = GetTilesInRadius(newPos, range);
                foreach(var t in newTiles)
                {
                    var civTile = CivTileManager.Instance.GetCivTile(t);
                    if (civTile != null)
                    {
                        // Debug.Log($"<color=magenta>[FogOfWar]</color> Đang mở sáng ô {t}");
                        civTile.sightCount++;
                        if (civTile.sightCount > 0 && civTile.playerFogState != FogState.Visible)
                        {
                            civTile.playerFogState = FogState.Visible;
                            QueueFade(civTile);
                        }
                    }
                }
                // Debug.Log($"<color=magenta>[FogOfWar]</color> Đã quét xong {newTiles.Count} ô xung quanh {newPos}. Các ô này sẽ được hiện sáng.");
            }
            
            UpdateEnemyVisibility();
        }

        private List<Vector3Int> GetTilesInRadius(Vector3Int center, int radius)
        {
            List<Vector3Int> results = new List<Vector3Int>();
            if (CivGameManager.Instance == null || CivGameManager.Instance.mapEntity == null) return results;
            
            var area = CivGameManager.Instance.mapEntity.Area(center, radius);
            foreach(var a in area) results.Add(a);
            return results;
        }

        private void QueueFade(CivTile tile)
        {
            if (tile.fogRenderer != null && !_fadingTiles.Contains(tile)) 
            {
                // Debug.Log($"<color=orange>[FogFade]</color> Bắt đầu làm mờ ô {tile.hexTile.Position} tới trạng thái {tile.playerFogState}");
                _fadingTiles.Add(tile);
            }
        }

        void Update()
        {
            for (int i = _fadingTiles.Count - 1; i >= 0; i--)
            {
                CivTile t = _fadingTiles[i];
                float targetAlpha = unexploredColor.a;
                if (t.playerFogState == FogState.Discovered) targetAlpha = discoveredAlpha;
                else if (t.playerFogState == FogState.Visible) targetAlpha = visibleAlpha;

                bool done = true;
                if (t.fogRenderer != null)
                {
                    Material mat = t.fogRenderer.material;
                    bool hasBaseColor = mat.HasProperty("_BaseColor");
                    
                    Color c = hasBaseColor ? mat.GetColor("_BaseColor") : mat.color;
                    float oldA = c.a;
                    c.a = Mathf.MoveTowards(c.a, targetAlpha, Time.deltaTime * fadeSpeed); // Tốc độ fade
                    
                    if (hasBaseColor) mat.SetColor("_BaseColor", c);
                    else mat.color = c;
                    
                    // In log mỗi khi Alpha thay đổi đáng kể (khoảng 0.5) hoặc vừa mới bắt đầu
                    if (Mathf.Abs(oldA - 1f) < 0.01f) 
                    {
                        // Debug.Log($"<color=orange>[FogFade]</color> Ô {t.hexTile.Position} BẮT ĐẦU giảm mờ: {oldA} -> {c.a}");
                    }
                    
                    if (t.fogGhostLeftRenderer != null) 
                    {
                        if (hasBaseColor) t.fogGhostLeftRenderer.material.SetColor("_BaseColor", c);
                        else t.fogGhostLeftRenderer.material.color = c;
                    }
                    if (t.fogGhostRightRenderer != null) 
                    {
                        if (hasBaseColor) t.fogGhostRightRenderer.material.SetColor("_BaseColor", c);
                        else t.fogGhostRightRenderer.material.color = c;
                    }

                    if (Mathf.Abs(c.a - targetAlpha) > 0.01f) done = false;
                }

                if (done) _fadingTiles.RemoveAt(i);
            }
        }
        
        public void UpdateEnemyVisibility()
        {
            var units = FindObjectsByType<CivUnit>(FindObjectsSortMode.None);
            foreach(var u in units)
            {
                if (u.factionId != 0) // Kẻ địch
                {
                    var t = CivGameManager.Instance.mapEntity.Tile(u.transform.position);
                    if (t != null)
                    {
                        var civTile = CivTileManager.Instance.GetCivTile(t.Position);
                        if (civTile != null)
                        {
                            bool shouldBeVisible = (civTile.playerFogState == FogState.Visible);
                            
                            // Lấy tất cả Renderer của lính và tắt/bật
                            Renderer[] rends = u.GetComponentsInChildren<Renderer>(true);
                            foreach(var r in rends) r.enabled = shouldBeVisible;
                            
                            Canvas[] canvases = u.GetComponentsInChildren<Canvas>(true);
                            foreach(var c in canvases) c.enabled = shouldBeVisible;
                        }
                    }
                }
            }
        }
    }
}

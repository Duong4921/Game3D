#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using System.Collections.Generic;

public class TDLevelGenerator : EditorWindow
{
    [MenuItem("Advanced Labs/Generate TD Map (Lab 4)")]
    public static void GenerateMap()
    {
        // 1. Tạo Root Object chứa toàn bộ Map
        GameObject mapRoot = new GameObject("TD_MapRoot");
        
        // Thêm NavMeshSurface
        var navSurfaceType = System.Type.GetType("Unity.AI.Navigation.NavMeshSurface, Unity.AI.Navigation");
        if (navSurfaceType != null)
        {
            mapRoot.AddComponent(navSurfaceType);
        }

        // 2. Tạo Materials
        Material pathMat = new Material(Shader.Find("Universal Render Pipeline/Lit")) { color = Color.yellow };
        Material wallMat = new Material(Shader.Find("Universal Render Pipeline/Lit")) { color = Color.cyan };
        Material nodeMat = new Material(Shader.Find("Universal Render Pipeline/Lit")) { color = Color.gray };
        Material obstacleMat = new Material(Shader.Find("Universal Render Pipeline/Lit")) { color = Color.green };

        int gridSize = 15;
        GameObject[,] grid = new GameObject[gridSize, gridSize];
        List<Vector3> pathPositions = new List<Vector3>();

        // STEP A: Lấp đầy bản đồ bằng Tường (Cyan Cubes) ở Y = 1
        for (int x = 0; x < gridSize; x++)
        {
            for (int z = 0; z < gridSize; z++)
            {
                GameObject wall = GameObject.CreatePrimitive(PrimitiveType.Cube);
                wall.name = $"Wall_{x}_{z}";
                wall.transform.position = new Vector3(x, 1, z);
                wall.GetComponent<Renderer>().material = wallMat;
                // GameObjectUtility.SetStaticEditorFlags(wall, StaticEditorFlags.NavigationStatic); // Obsolete API
                wall.transform.parent = mapRoot.transform;
                grid[x, z] = wall;
            }
        }

        // STEP B & C: Thuật toán Carving - Đục đẽo đường đi hình chữ S
        // Xác định các tọa độ đường đi
        for (int z = 1; z <= 13; z++)
        {
            if (z % 2 != 0)
            {
                // Đường ngang
                for (int x = 1; x <= 13; x++)
                {
                    pathPositions.Add(new Vector3(x, 0, z));
                }
            }
            else
            {
                // Đường nối dọc
                // z = 2, 6, 10 thì nối ở cột x = 13
                // z = 4, 8, 12 thì nối ở cột x = 1
                int xPos = (z % 4 == 2) ? 13 : 1;
                pathPositions.Add(new Vector3(xPos, 0, z));
            }
        }

        Vector3 spawnPos = pathPositions[0];
        Vector3 targetPos = pathPositions[pathPositions.Count - 1];

        // Biến Tường thành Đường ở các tọa độ đã xác định
        foreach (Vector3 pos in pathPositions)
        {
            int x = (int)pos.x;
            int z = (int)pos.z;
            
            DestroyImmediate(grid[x, z]); // Hủy bức tường cũ

            GameObject path = GameObject.CreatePrimitive(PrimitiveType.Cube);
            path.name = $"Path_{x}_{z}";
            path.transform.position = pos;
            path.GetComponent<Renderer>().material = pathMat;
            
            // Đảm bảo đường đi được đánh dấu Navigation Static để NavMesh nhận diện
            // GameObjectUtility.SetStaticEditorFlags(path, StaticEditorFlags.NavigationStatic); // Obsolete API
            
            path.transform.parent = mapRoot.transform;
            grid[x, z] = path; // Cập nhật lại grid reference (dù không thực sự cần)
        }

        // TOWER SLOTS: Tại góc cua chữ U
        // Góc cua bên phải nằm ở cột x=12, z=2,6,10
        // Góc cua bên trái nằm ở cột x=2, z=4,8,12
        int[] rightCorners = { 2, 6, 10 };
        int[] leftCorners = { 4, 8, 12 };

        foreach (int z in rightCorners) CreateTowerSlot(12, z, nodeMat, mapRoot);
        foreach (int z in leftCorners) CreateTowerSlot(2, z, nodeMat, mapRoot);

        // OBSTACLES: Lấy 4 điểm ngẫu nhiên trên đường (trừ điểm đầu cuối)
        for (int i = 0; i < 4; i++)
        {
            int randIndex = Random.Range(1, pathPositions.Count - 2);
            Vector3 obsPos = pathPositions[randIndex];
            obsPos.y = 0.25f;

            GameObject obs = GameObject.CreatePrimitive(PrimitiveType.Cube);
            obs.name = $"Obstacle_{i}";
            obs.transform.position = obsPos;
            obs.transform.localScale = new Vector3(0.5f, 0.5f, 0.5f);
            obs.GetComponent<Renderer>().material = obstacleMat;
            obs.transform.parent = mapRoot.transform;
        }

        // SPAWN & TARGET
        GameObject spawnPoint = new GameObject("SpawnPoint");
        spawnPoint.transform.position = spawnPos;
        spawnPoint.transform.parent = mapRoot.transform;

        GameObject targetBase = new GameObject("TargetBase");
        targetBase.transform.position = targetPos;
        targetBase.transform.parent = mapRoot.transform;

        Debug.Log("Tạo Map Tower Defense Zic-zắc thành công!");
    }

    private static void CreateTowerSlot(int x, int z, Material nodeMat, GameObject mapRoot)
    {
        GameObject slot = GameObject.CreatePrimitive(PrimitiveType.Cube);
        slot.name = $"TowerSlot_{x}_{z}";
        slot.tag = "TowerSlot";
        slot.transform.position = new Vector3(x, 1.51f, z);
        slot.transform.localScale = new Vector3(0.9f, 0.05f, 0.9f);
        slot.GetComponent<Renderer>().material = nodeMat;
        slot.transform.parent = mapRoot.transform;
    }
}
#endif

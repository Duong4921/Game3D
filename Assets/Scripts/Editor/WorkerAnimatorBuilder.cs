using UnityEngine;
using UnityEditor;
using UnityEditor.Animations;

namespace MiniCiv.Editor
{
    public class WorkerAnimatorBuilder : EditorWindow
    {
        [MenuItem("MiniCiv/Auto-Build Worker Animator")]
        public static void BuildAnimator()
        {
            string savePath = "Assets/Resources/MiniCivPrefabs/WorkerController.controller";
            
            // Tạo mới Controller
            AnimatorController controller = AnimatorController.CreateAnimatorControllerAtPath(savePath);
            
            // Thêm Parameters
            controller.AddParameter("IsMoving", AnimatorControllerParameterType.Bool);
            controller.AddParameter("Farming", AnimatorControllerParameterType.Trigger);
            controller.AddParameter("Mining", AnimatorControllerParameterType.Trigger);
            controller.AddParameter("Hammering", AnimatorControllerParameterType.Trigger);

            var rootStateMachine = controller.layers[0].stateMachine;

            // Tìm các Clip Animation (Đã sửa lại tên chính xác theo file FBX của Kevin Iglesias)
            AnimationClip idleClip = FindClip("Idle01");
            AnimationClip walkClip = FindClip("unarmed walk forward") ?? FindClip("standing walk forward") ?? idleClip; // Dùng Walk từ thư mục Import
            AnimationClip farmClip = FindClip("FarmingWithPlow01_R - Loop");
            AnimationClip mineClip = FindClip("MiningOneHand01_R - Ground");
            AnimationClip buildClip = FindClip("HammeringGround01_R - Loop");

            // Tạo States
            var idleState = rootStateMachine.AddState("Idle");
            idleState.motion = idleClip;

            var walkState = rootStateMachine.AddState("Walk");
            walkState.motion = walkClip;

            var farmState = rootStateMachine.AddState("Farming");
            farmState.motion = farmClip;

            var mineState = rootStateMachine.AddState("Mining");
            mineState.motion = mineClip;

            var buildState = rootStateMachine.AddState("Hammering");
            buildState.motion = buildClip;

            // Thiết lập Transitions
            // Idle -> Walk
            var idleToWalk = idleState.AddTransition(walkState);
            idleToWalk.AddCondition(AnimatorConditionMode.If, 0, "IsMoving");
            idleToWalk.hasExitTime = false;

            // Walk -> Idle
            var walkToIdle = walkState.AddTransition(idleState);
            walkToIdle.AddCondition(AnimatorConditionMode.IfNot, 0, "IsMoving");
            walkToIdle.hasExitTime = false;

            // Any -> Farming
            var anyToFarm = rootStateMachine.AddAnyStateTransition(farmState);
            anyToFarm.AddCondition(AnimatorConditionMode.If, 0, "Farming");
            
            // Any -> Mining
            var anyToMine = rootStateMachine.AddAnyStateTransition(mineState);
            anyToMine.AddCondition(AnimatorConditionMode.If, 0, "Mining");

            // Any -> Hammering
            var anyToBuild = rootStateMachine.AddAnyStateTransition(buildState);
            anyToBuild.AddCondition(AnimatorConditionMode.If, 0, "Hammering");

            // Đặt Idle làm mặc định
            rootStateMachine.defaultState = idleState;

            AssetDatabase.SaveAssets();
            
            // Cập nhật lại 2 cái Prefab Worker để xài Controller này
            UpdatePrefab("Assets/Resources/MiniCivPrefabs/Player Worker.prefab", controller);
            UpdatePrefab("Assets/Resources/MiniCivPrefabs/AI Worker.prefab", controller);

            Debug.Log($"<color=green>[Animator Builder]</color> Đã tạo xong {savePath} và gắn vào các Worker!");
        }

        private static AnimationClip FindClip(string keyword)
        {
            // Tìm tất cả các file FBX hoặc Anim có chứa từ khóa trong tên file
            string[] guids = AssetDatabase.FindAssets(keyword + " t:Model");
            if (guids.Length == 0) guids = AssetDatabase.FindAssets(keyword + " t:AnimationClip");

            if (guids.Length > 0)
            {
                // Ưu tiên clip của HumanM
                foreach (var g in guids)
                {
                    string path = AssetDatabase.GUIDToAssetPath(g);
                    if (path.Contains("HumanM") || path.Contains("unarmed"))
                    {
                        return ExtractClipFromPath(path);
                    }
                }
                return ExtractClipFromPath(AssetDatabase.GUIDToAssetPath(guids[0]));
            }
            Debug.LogWarning("Không tìm thấy Model/Clip nào chứa chữ: " + keyword);
            return null;
        }

        private static AnimationClip ExtractClipFromPath(string path)
        {
            // Load tất cả các thành phần bên trong file FBX
            Object[] assets = AssetDatabase.LoadAllAssetsAtPath(path);
            foreach (var asset in assets)
            {
                // Bỏ qua các clip Preview mặc định của Unity
                if (asset is AnimationClip clip && !clip.name.Contains("__preview__"))
                {
                    return clip;
                }
            }
            return null;
        }

        private static void UpdatePrefab(string path, AnimatorController controller)
        {
            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (prefab != null)
            {
                Animator anim = prefab.GetComponent<Animator>();
                if (anim != null)
                {
                    anim.runtimeAnimatorController = controller;
                    EditorUtility.SetDirty(prefab);
                }
            }
        }
    }
}

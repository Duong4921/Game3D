using UnityEngine;
using UnityEditor;
using UnityEditor.Animations;

namespace MiniCiv.EditorTools
{
    public class AnimatorSetupTool
    {
        [MenuItem("MiniCiv/Tự tạo 'Não' điều khiển Animation cho Tiny Hero")]
        public static void SetupAnimator()
        {
            string folderPath = "Assets/RPG Tiny Hero Duo/Animator";
            if (!AssetDatabase.IsValidFolder(folderPath))
            {
                Debug.LogError("<color=red>[Lỗi]</color> Không tìm thấy thư mục Animator của Tiny Hero!");
                return;
            }

            string controllerPath = folderPath + "/MiniCiv_TinyHero.controller";
            AnimatorController controller = AnimatorController.CreateAnimatorControllerAtPath(controllerPath);

            // 1. Tạo các biến số (Parameters) để Code có thể giao tiếp với Animator
            controller.AddParameter("IsWalking", AnimatorControllerParameterType.Bool);
            controller.AddParameter("Attack", AnimatorControllerParameterType.Trigger);
            controller.AddParameter("Hit", AnimatorControllerParameterType.Trigger);
            controller.AddParameter("Die", AnimatorControllerParameterType.Trigger);

            var rootStateMachine = controller.layers[0].stateMachine;

            // 2. Đi săn lùng các đoạn phim (Animation Clip) trong Asset
            AnimationClip idleClip = GetClip("Idle_Normal_SwordAndShield");
            AnimationClip walkClip = GetClip("MoveFWD_Normal_InPlace_SwordAndShield");
            AnimationClip attackClip = GetClip("Attack01_SwordAndShiled"); // Có lỗi chính tả "Shiled" từ nhà phát hành
            AnimationClip hitClip = GetClip("GetHit01_SwordAndShield");
            AnimationClip dieClip = GetClip("Die01_Stay_SwordAndShield");

            // 3. Tạo các Trạng thái (States)
            var idleState = rootStateMachine.AddState("Idle");
            idleState.motion = idleClip;

            var walkState = rootStateMachine.AddState("Walk");
            walkState.motion = walkClip;
            
            var attackState = rootStateMachine.AddState("Attack");
            attackState.motion = attackClip;

            var hitState = rootStateMachine.AddState("Hit");
            hitState.motion = hitClip;

            var dieState = rootStateMachine.AddState("Die");
            dieState.motion = dieClip;

            // 4. Nối dây Logic (Transitions)
            // Đứng -> Đi
            var idleToWalk = idleState.AddTransition(walkState);
            idleToWalk.AddCondition(AnimatorConditionMode.If, 0, "IsWalking");
            idleToWalk.hasExitTime = false;
            idleToWalk.duration = 0.1f;

            // Đi -> Đứng
            var walkToIdle = walkState.AddTransition(idleState);
            walkToIdle.AddCondition(AnimatorConditionMode.IfNot, 0, "IsWalking");
            walkToIdle.hasExitTime = false;
            walkToIdle.duration = 0.1f;

            // Bất kỳ lúc nào -> Chém
            var anyToAttack = rootStateMachine.AddAnyStateTransition(attackState);
            anyToAttack.AddCondition(AnimatorConditionMode.If, 0, "Attack");
            anyToAttack.hasExitTime = false;
            anyToAttack.duration = 0.1f;
            
            // Chém xong -> Về đứng im
            var attackToIdle = attackState.AddTransition(idleState);
            attackToIdle.hasExitTime = true;
            attackToIdle.exitTime = 0.9f;
            attackToIdle.duration = 0.1f;

            // Bất kỳ lúc nào -> Bị chém
            var anyToHit = rootStateMachine.AddAnyStateTransition(hitState);
            anyToHit.AddCondition(AnimatorConditionMode.If, 0, "Hit");
            anyToHit.hasExitTime = false;
            anyToHit.duration = 0.1f;

            // Bị chém xong -> Về đứng im
            var hitToIdle = hitState.AddTransition(idleState);
            hitToIdle.hasExitTime = true;
            hitToIdle.exitTime = 0.9f;
            hitToIdle.duration = 0.1f;

            // Bất kỳ lúc nào -> Chết
            var anyToDie = rootStateMachine.AddAnyStateTransition(dieState);
            anyToDie.AddCondition(AnimatorConditionMode.If, 0, "Die");
            anyToDie.hasExitTime = false;
            anyToDie.duration = 0.1f;

            AssetDatabase.SaveAssets();
            Debug.Log($"<color=green>[Thành công]</color> Đã đúc thành công bộ não Animator tại: {controllerPath}. Bạn chỉ cần kéo file này thả vào khe Animator của các Prefab lính là xong!");
        }

        private static AnimationClip GetClip(string name)
        {
            // Tìm chính xác file AnimationClip theo tên
            string[] guids = AssetDatabase.FindAssets(name + " t:AnimationClip");
            if (guids.Length > 0)
            {
                return AssetDatabase.LoadAssetAtPath<AnimationClip>(AssetDatabase.GUIDToAssetPath(guids[0]));
            }
            Debug.LogWarning($"<color=yellow>[Cảnh báo]</color> Không tìm thấy đoạn Animation tên là: {name}");
            return null;
        }
    }
}

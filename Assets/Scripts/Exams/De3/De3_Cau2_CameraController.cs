// Gắn script này vào: Một GameObject trống đóng vai trò quản lý Camera (CameraManager)
using System.Collections;
using UnityEngine;
using Unity.Cinemachine;

public class De3_Cau2_CameraController : MonoBehaviour
{
    public CinemachineCamera vcam;
    public Transform player;

    private Coroutine cutsceneCoroutine;

    void Start()
    {
        if (vcam != null && player != null)
        {
            vcam.Follow = player;
            vcam.LookAt = player;
        }
    }

    public void PlayItemCutscene(Transform itemTransform)
    {
        if (vcam == null) return;

        if (cutsceneCoroutine != null)
            StopCoroutine(cutsceneCoroutine);
            
        cutsceneCoroutine = StartCoroutine(CutsceneRoutine(itemTransform));
    }

    private IEnumerator CutsceneRoutine(Transform itemTransform)
    {
        vcam.Follow = itemTransform;
        vcam.LookAt = itemTransform;
        
        yield return new WaitForSeconds(2f);
        
        vcam.Follow = player;
        vcam.LookAt = player;
    }
}

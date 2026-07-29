// Gắn script này vào: GameObject bất kỳ mà bạn muốn di chuyển (Ví dụ: Cube, Sphere, Character...)
using System.Collections;
using UnityEngine;

public class De1_Cau1_Coroutine : MonoBehaviour
{
    public Transform pointA;
    public Transform pointB;
    public float moveDuration = 2f;
    public float rotateDuration = 2f;

    void Start()
    {
        if (pointA != null && pointB != null)
        {
            StartCoroutine(MoveAndRotateRoutine());
        }
    }

    private IEnumerator MoveAndRotateRoutine()
    {
        // 1. Move from A to B
        float t = 0;
        transform.position = pointA.position;
        Vector3 startPos = transform.position;

        while (t < moveDuration)
        {
            t += Time.deltaTime;
            transform.position = Vector3.Lerp(startPos, pointB.position, t / moveDuration);
            yield return null;
        }
        transform.position = pointB.position;

        // 2. Wait 1 second
        yield return new WaitForSeconds(1f);

        // 3. Rotate 180 degrees over 2 seconds
        t = 0;
        Quaternion startRot = transform.rotation;
        // Xoay liên tục 180 độ
        Quaternion targetRot = startRot * Quaternion.Euler(0, 180, 0);

        while (t < rotateDuration)
        {
            t += Time.deltaTime;
            transform.rotation = Quaternion.Slerp(startRot, targetRot, t / rotateDuration);
            yield return null;
        }
        transform.rotation = targetRot;

        // 4. Print Completed
        Debug.Log("Completed");
    }
}

// Gắn script này vào: GameObject mà bạn muốn nó thực hiện chuỗi hành động di chuyển (Ví dụ: Cube)
using System.Collections;
using UnityEngine;

public class De3_Cau1_CoroutineSequence : MonoBehaviour
{
    public Transform pointA;
    public Transform pointB;
    public Transform pointC;
    public float moveDuration = 2f;
    
    private Renderer objRenderer;

    void Start()
    {
        objRenderer = GetComponent<Renderer>();
        if (pointA != null && pointB != null && pointC != null)
        {
            StartCoroutine(SequenceRoutine());
        }
    }

    private IEnumerator SequenceRoutine()
    {
        // 1. Move A -> B
        yield return MoveTo(pointA.position, pointB.position);
        
        // 2. Wait 1 second
        yield return new WaitForSeconds(1f);
        
        // 3. Move B -> C
        yield return MoveTo(pointB.position, pointC.position);
        
        // 4. Wait 1 second
        yield return new WaitForSeconds(1f);
        
        // 5. Change color to Red
        if (objRenderer != null)
        {
            objRenderer.material.color = Color.red;
        }

        // 6. Print Action Done
        Debug.Log("Action Done");
    }

    private IEnumerator MoveTo(Vector3 start, Vector3 end)
    {
        float t = 0;
        transform.position = start;
        while (t < moveDuration)
        {
            t += Time.deltaTime;
            transform.position = Vector3.Lerp(start, end, t / moveDuration);
            yield return null;
        }
        transform.position = end;
    }
}

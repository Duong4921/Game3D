using System.Collections;
using UnityEngine;

public class Lab1_Ex3_SequentialMove : MonoBehaviour
{
    public GameObject[] objectsToMove;
    public Vector3 moveOffset = new Vector3(0, 5, 0); // Di chuyển lên trên 5 đơn vị
    public float moveDuration = 1f;

    void Start()
    {
        StartCoroutine(MoveSequenceRoutine());
    }

    IEnumerator MoveSequenceRoutine()
    {
        for (int i = 0; i < objectsToMove.Length; i++)
        {
            if (objectsToMove[i] == null) continue;

            Vector3 startPos = objectsToMove[i].transform.position;
            Vector3 endPos = startPos + moveOffset;
            float timeElapsed = 0f;

            // Di chuyển từ từ mượt mà
            while (timeElapsed < moveDuration)
            {
                objectsToMove[i].transform.position = Vector3.Lerp(startPos, endPos, timeElapsed / moveDuration);
                timeElapsed += Time.deltaTime;
                yield return null;
            }
            
            // Đảm bảo đối tượng nằm đúng đích cuối
            objectsToMove[i].transform.position = endPos;

            // Chờ 1 giây trước khi di chuyển đối tượng tiếp theo
            yield return new WaitForSeconds(1f);
        }
    }
}

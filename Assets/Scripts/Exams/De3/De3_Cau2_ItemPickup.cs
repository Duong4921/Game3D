// Gắn script này vào: Vật phẩm (Item) nhặt được. Đảm bảo có Collider đánh dấu 'Is Trigger'
using UnityEngine;

public class De3_Cau2_ItemPickup : MonoBehaviour
{
    public De3_Cau2_CameraController cameraController;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (cameraController != null)
            {
                cameraController.PlayItemCutscene(transform);
            }
            
            // Xóa model của item sau khi nhặt, nhưng không phá hủy object ngay 
            // để Camera vẫn có thể nhìn vào vị trí này trong 2s
            MeshRenderer mesh = GetComponent<MeshRenderer>();
            if (mesh != null) mesh.enabled = false;
            
            Collider col = GetComponent<Collider>();
            if (col != null) col.enabled = false;
        }
    }
}

using UnityEngine;
using UnityEngine.Playables;

public class Lab3DoorTrigger : MonoBehaviour
{
    public Animator doorAnimator;
    public PlayableDirector timelineDirector;

    private bool _hasTriggered = false;

    void OnTriggerEnter(Collider other)
    {
        // Chỉ chạy 1 lần duy nhất khi Player (Unity-Chan) bước vào
        if (!_hasTriggered && other.CompareTag("Player"))
        {
            _hasTriggered = true;
            Debug.Log("<color=green>[Lab 3]</color> Người chơi đã chạm vào Cửa!");

            // 1. Mở cửa
            if (doorAnimator != null)
            {
                doorAnimator.SetTrigger("Open");
            }

            // 2. Kích hoạt Cutscene (Timeline)
            if (timelineDirector != null)
            {
                timelineDirector.Play();
            }
        }
    }
}

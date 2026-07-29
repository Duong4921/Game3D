using UnityEngine;

public class CameraSwitcher : MonoBehaviour
{
    public GameObject firstPersonCamera;
    public GameObject thirdPersonCamera;

    private bool isFirstPerson = false;

    void Start()
    {
        if (firstPersonCamera != null) firstPersonCamera.SetActive(false);
        if (thirdPersonCamera != null) thirdPersonCamera.SetActive(true);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.H))
        {
            isFirstPerson = !isFirstPerson;
            
            if (firstPersonCamera != null) firstPersonCamera.SetActive(isFirstPerson);
            if (thirdPersonCamera != null) thirdPersonCamera.SetActive(!isFirstPerson);
        }
    }
}

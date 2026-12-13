using UnityEngine;

public class CameraMover : MonoBehaviour
{
    private CameraMovement cameraMovement;

    private void Awake()
    {
        cameraMovement = Camera.main.GetComponent<CameraMovement>();
    }

    public void MoveHere()
    {
        cameraMovement.MoveToPosition(transform.position);
    }
}

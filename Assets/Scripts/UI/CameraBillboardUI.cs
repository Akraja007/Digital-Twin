using UnityEngine;

public class CameraBillboardUI : MonoBehaviour
{
    private Transform mainCamera;
    [SerializeField] private GameObject[] uiElements;

    private void Start()
    {
        mainCamera = Camera.main.transform;
    }
    void Update()
    {
        foreach (GameObject element in uiElements)
        {
            if (element == null) continue;

            Vector3 direction = element.transform.position - mainCamera.position;

            if (direction.sqrMagnitude > Mathf.Epsilon)
            {
                element.transform.rotation = Quaternion.LookRotation(direction);
            }
        }
    }
}

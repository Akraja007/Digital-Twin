using System.Collections;
using UnityEngine;

public class CameraMovement : MonoBehaviour
{
    [SerializeField] private InputSender inputSender;
    [Header("Setting")]
    [SerializeField] float speed = 5;
    [SerializeField] float turnSpeed = 120f;
    [SerializeField] float minPitch = -80f;
    [SerializeField] float maxPitch = 80f;

    float yaw;
    float pitch;

    void Start()
    {
        Vector3 angles = transform.eulerAngles;
        yaw = angles.y;
        pitch = Mathf.Clamp(Mathf.DeltaAngle(0f, angles.x), minPitch, maxPitch);
    }

    void Update()
    {   
        if (!AppManager.Instance.CanMoveCamera()) return;
        
        Vector2 moveInput = Vector2.ClampMagnitude(inputSender.MoveValue, 1f);
        Vector2 rotateInput = inputSender.RotateValue;

        float lookScale = turnSpeed * Time.deltaTime;

        yaw = Mathf.Repeat(yaw + rotateInput.x * lookScale, 360f);
        pitch = Mathf.Clamp(pitch - rotateInput.y * lookScale, minPitch, maxPitch);

        transform.rotation = Quaternion.Euler(pitch, yaw, 0f);

        Vector3 movement = transform.forward * moveInput.y + transform.right * moveInput.x;

        transform.position += speed * Time.deltaTime * movement;
    }


    public void MoveToPosition(Vector3 targetPosition)
    {   
        if (!AppManager.Instance.CanMoveCamera()) return;
        StartCoroutine(MoveToPosition(targetPosition, 1f));
    }
    private IEnumerator MoveToPosition(Vector3 targetPosition, float duration)
    {
        Vector3 startPosition = transform.position;
        float elapsedTime = 0f;

        AppManager.Instance.SetState(AppState.Busy);

        while (elapsedTime < duration)
        {
            float t = elapsedTime / duration;
            transform.position = Vector3.Lerp(startPosition, targetPosition, t);
            elapsedTime += Time.deltaTime;
            yield return null;
        }

        transform.position = targetPosition;
        AppManager.Instance.SetState(AppState.Idle);
    }
}

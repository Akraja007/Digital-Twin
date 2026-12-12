using UnityEngine;
using UnityEngine.InputSystem;

public class InputSender : MonoBehaviour
{
    private InputAction rotateInput;
    private InputAction moveInput;

    public Vector2 RotateValue => rotateInput.ReadValue<Vector2>();
    public Vector2 MoveValue => moveInput.ReadValue<Vector2>();
    
    void Start()
    {
        moveInput = InputSystem.actions.FindAction("Move");
        rotateInput = InputSystem.actions.FindAction("Look");
    }

    // Update is called once per frame
    void Update()
    {

    }
}

using System;
using UnityEngine;
[RequireComponent(typeof(Interaction))]

[RequireComponent(typeof(Animator))]
public class RoofTopInteraction : MonoBehaviour
{
    [SerializeField] private GameObject inDoorLights;
    [SerializeField] private CameraMover roofTopCameraMover;
    private Interaction interaction;
    private Animator animator;
    private bool isRoofLifted;

    public Action<bool> OnRoofLiftedChanged;
    void Awake()
    {
        interaction = GetComponent<Interaction>();
        animator = GetComponent<Animator>();

        if (inDoorLights == null)
        {
            Debug.LogError("Indoor lights not assigned");
        }
    }
    void OnEnable()
    {
        interaction.OnInteract.AddListener(Interact);
    }
    void OnDisable()
    {
        interaction.OnInteract.RemoveListener(Interact);

    }
    private void Interact()
    {
        SetRoofLifted(true);
    }

    public void SetRoofLifted(bool lifted)
    {
        if (!AppManager.Instance.CanInteract()) return;
        if (isRoofLifted == lifted) return;

        if (!lifted)
        {
            inDoorLights.SetActive(false);
            roofTopCameraMover.MoveHere();
        }
        AppManager.Instance.SetState(AppState.Busy);
        isRoofLifted = lifted;
        animator.SetBool("isRoofLifted", isRoofLifted);
    }

    public void LightsOn()
    {
        inDoorLights.SetActive(true);
    }
    public void OnAnimationComplete()
    {
        AppManager.Instance.SetState(AppState.Idle);
        OnRoofLiftedChanged?.Invoke(isRoofLifted);
    }
}

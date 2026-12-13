using System;
using UnityEngine;
using UnityEngine.Events;

public class Interaction : MonoBehaviour
{
    public UnityEvent OnInteract;
    private void OnMouseDown()
    {
        Interact();
    }

    public void Interact()
    {
        if (AppManager.Instance.CanInteract())
            OnInteract?.Invoke();
    }
}

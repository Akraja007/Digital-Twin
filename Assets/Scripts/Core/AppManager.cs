using UnityEngine;

public enum AppState
{
    Idle,
    Busy
}
public class AppManager : MonoBehaviour
{
    public static AppManager Instance;
    public AppState CurrentState { get; private set; } = AppState.Idle;
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public bool CanInteract() => CurrentState == AppState.Idle;
    public bool CanMoveCamera() => CurrentState == AppState.Idle;
    public void SetState(AppState state) => CurrentState = state;
}

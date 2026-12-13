using UnityEngine;

public class CCTVSteam : MonoBehaviour
{
    [SerializeField] private GameObject cctvView;
    [SerializeField] private GameObject noSignalView;
    [SerializeField] private GameObject cctvCamera;
    private bool on;
    public void Toggle()
    {
        on = !on;
        SetCCTVViewActive(on);
    }

    private void SetCCTVViewActive(bool active)
    {
        cctvCamera.SetActive(active);
        cctvView.SetActive(active);
        noSignalView.SetActive(!active);
    }

    private void OnEnable()
    {   
        on = false;
        SetCCTVViewActive(on);
        cctvCamera.SetActive(false);
    }
}

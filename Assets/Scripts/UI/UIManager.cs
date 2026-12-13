using UnityEngine;

public class UIManager : MonoBehaviour
{
    [SerializeField] private GameObject factoryOverviewPanel;
    [SerializeField] private GameObject inDoorUiCanvas;
    [SerializeField] private GameObject inDoorUiPanel;
    [SerializeField] private GameObject cctvPanel;
    [SerializeField] private GameObject assemblyLinePanel;
    [SerializeField] private RoofTopInteraction roofTopInteraction;

    private void Start()
    {
        UpdateUI(false);
    }
    private void OnEnable()
    {
        roofTopInteraction.OnRoofLiftedChanged += UpdateUI;
    }
    private void OnDisable()
    {
        roofTopInteraction.OnRoofLiftedChanged -= UpdateUI;
    }
    public void UpdateUI(bool isInDoor)
    {
        factoryOverviewPanel.SetActive(!isInDoor);
        inDoorUiCanvas.SetActive(isInDoor);
        inDoorUiPanel.SetActive(isInDoor);
        cctvPanel.SetActive(false);
        assemblyLinePanel.SetActive(false);
    }

    public void ShowCCTVPanel()
    {
        cctvPanel.SetActive(true);
        assemblyLinePanel.SetActive(false);
    }

    public void ShowAssemblyLinePanel()
    {
        assemblyLinePanel.SetActive(true);
        cctvPanel.SetActive(false);
    }
}

using TMPro;
using UnityEngine;

public class MainMenu : UIPanel
{
    public ClientRrequestSO Request;
    
    [Header("UI Elements")]
    [SerializeField] public TextMeshProUGUI FameReward;
    [SerializeField] private GameObject ItemsPanel;
        
    private ScoreManager ScoreManager;

    void Start()
    {
        SetFameReward();
    }
    
    void OnItemsClicked()
    {
        ToogleItemsPanel();
    }
    
    void SetFameReward()
    {
        FameReward.text = "Fame Reward : " + Request.FameReward.ToString();
    }
    
    void ToogleItemsPanel()
    {
        ItemsPanel.SetActive(!ItemsPanel.activeSelf);
    }
    

}

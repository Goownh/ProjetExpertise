using System;
using TMPro;
using UnityEngine;

public class HudMenu : MonoBehaviour
{
    [Header("UI Elements")]
    [SerializeField] public TextMeshProUGUI Fame;
    [SerializeField] public TextMeshProUGUI Coins;
    [SerializeField] private GameObject ItemsShop;
    [SerializeField] private GameObject ItemList;
    [SerializeField] private GameObject BtnOpenShop;
    [SerializeField] private GameObject BtnCloseShop;
    
    [Header("Managers")]
    [SerializeField] private ScoreManager ScoreManager;
    

    private void Start()
    {
        UpdateColectible();
    }

    public void OpenShop()
    {
        InitShop();
        ItemsShop.SetActive(true);
        BtnOpenShop.SetActive(false);
        BtnCloseShop.SetActive(true);
    }

    public  void CloseShop()
    {
        ItemsShop.SetActive(false);
        BtnOpenShop.SetActive(true);    
        BtnCloseShop.SetActive(false);
    }

    public void UpdateColectible()
    {
        Fame.text = "Fame : " + ScoreManager.Fame.ToString();
        Coins.text = "Coins : " + ScoreManager.Coins.ToString();
    }

    void InitShop()
    {
        Transform parent = ItemList.transform;
        for (int i = parent.childCount - 1; i >= 0; i--)
        {
            Destroy(parent.GetChild(i).gameObject);
        }
    }
}
using System;
using UnityEngine;
using UnityEngine.UIElements;

public class UIPanel : MonoBehaviour
{

    [SerializeField] private PanelType Type;
    [SerializeField] private bool IsVisible;

    private void Start()
    {
        Init(true);
    }
    void Init(bool visibility)
    {
        IsVisible = visibility;
        this.gameObject.SetActive(IsVisible);
    }
    void Show()
    {
        gameObject.SetActive(true);
        IsVisible =  true;
        OnShow();
    }
    void Hide()
    {
        gameObject.SetActive(false);
        IsVisible = false;
        OnHide();
    }
    void OnShow()
    {
        
    }
    void OnHide()
    {
        
    }
}

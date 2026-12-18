using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class InputManager : MonoBehaviour
{
    public Action<Vector2> onSwipe;
    public Action<Vector2> onTap;
    public Action<float> onPinch;
    public Action onBackPressed;
    
    private InputActionAsset actions;

    public void SetInputEnabled(bool enabled)
    {
        switch (enabled)
        {
            case true: actions.Enable(); break;
            case false: actions.Disable(); break;
        }
    }
    
    private void OnEnable()
    {
        return;
    }

    private void OnDisable()
    {
        return;
    }

    private void HandleTouchSrarted(PointerEventData eventData)
    {
        return;
    }

    private void HandleTouchEnded(PointerEventData eventData)
    {
        return;
    }

    private void HandleBack()
    {
        return;
    }

    private void HandlePinch()
    {
        return;
    }
}

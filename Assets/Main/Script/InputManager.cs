using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class InputManager : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 15f;
    [SerializeField] private float zoomSpeed = 2f;
    [SerializeField] private GameObject ground;

    [Header("Phone")] 
    [SerializeField] private float pinchSpeed = 25f;
    
    private bool bIsPinching = false;
    private float lastPinchDistance = 0f;
    private Vector2 dragOrigin;
    private Vector3 dropPosition;
    private Vector2 mousePos;
    private float groundSize;

    public bool IsPinching()
    {
        return bIsPinching;
    }

    public void Start()
    {
        
    }

    private void Update()
    {
        Vector3 direction =  Vector3.zero;
        float zoom = 0f;
        
        Keyboard keyboard = Keyboard.current;
        if (keyboard != null)
        {
            if (keyboard.wKey.isPressed || keyboard.upArrowKey.isPressed) direction.z += 1f;
            if (keyboard.sKey.isPressed || keyboard.downArrowKey.isPressed) direction.z -= 1f;
            if (keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed) direction.x -= 1f;
            if (keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed) direction.x += 1f;
        }
        
        Mouse mouse = Mouse.current;

        if (mouse != null)
        {
            // 
            if (mouse.leftButton.wasPressedThisFrame)
            {
                dragOrigin = mouse.position.ReadValue();
            }

            
            if (mouse.leftButton.IsPressed())
            {
                if (dragOrigin != mouse.position.ReadValue())
                {
                    float diffX = Mathf.Clamp(dragOrigin.x - mouse.position.ReadValue().x, -1f, 1f);
                    float diffY = Mathf.Clamp(dragOrigin.y - mouse.position.ReadValue().y, -1f ,1f);
                    transform.position += new Vector3(diffX, 0,  diffY);
                }
                dragOrigin = mouse.position.ReadValue();
            }

            float scroll = mouse.scroll.ReadValue().y;
            if (scroll > 0) zoom += zoomSpeed;
            if (scroll < 0) zoom -= zoomSpeed;
        }
        

        //zoom += ReadPinch();
        
        /*Vector3 position = transform.position + Vector3.ClampMagnitude(direction, 1f) * (moveSpeed * Time.unscaledDeltaTime);
        
        position.x = Mathf.Clamp(position.x, -limitX, limitX);
        position.y = Mathf.Clamp(position.y, minHeight, maxHeight);
        position.z = Mathf.Clamp(position.z, minZ, maxZ);
        transform.position = position;*/
    }

    /*private float ReadPinch()
    {
        Touchscreen touchscreen = Touchscreen.current;

        if (touchscreen == null || !touchscreen.touches[0].isInProgress || !touchscreen.touches[1].isInProgress)
        {
            isPinching = false;
            return 0f;
        }

        if (joystick != null && joystick.IsPressed())
        {
            isPinching = false;
            return 0f;
        }
        
        Vector2 finger0 = touchscreen.touches[0].position.ReadValue();
        Vector2 finger1 = touchscreen.touches[1].position.ReadValue();
        float distance = Vector2.Distance(finger0,finger1);

        if (!isPinching)
        {
            isPinching = true;
            lastPinchDistance = distance;
            return 0f;
        }
        
        float zoom = (distance - lastPinchDistance) / Screen.height * pinchSpeed;
        lastPinchDistance = distance;
        return zoom;
    }*/
}

using UnityEngine;
using UnityEngine.InputSystem;

public class InputTestManager : MonoBehaviour
{
    //[SerializeField] private float moveSpeed = 15f;
    [SerializeField] private float zoomSpeed = 2f;
    [SerializeField] private GameObject ground;

    [Header("Phone")] 
    [SerializeField] private float pinchSpeed = 25f;
    
    private bool bIsPinching = false;
    private float lastPinchDistance = 0f;
    private Vector2 dragOrigin;
    private Vector3 dropPosition;
    private Vector2 mousePos;
    private Vector2 groundSize;

    public bool IsPinching()
    {
        return bIsPinching;
    }

    public void Start()
    {
        groundSize = new Vector2(ground.GetComponent<MeshFilter>().sharedMesh.bounds.extents.x * ground.transform.localScale.x
            ,  ground.GetComponent<MeshFilter>().sharedMesh.bounds.extents.z * ground.transform.localScale.z);
    }

    private void Update()
    {
        float zoom = 0f;
        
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
                    Move(diffX, diffY);
                }
                dragOrigin = mouse.position.ReadValue();
            }

            float scroll = mouse.scroll.ReadValue().y;
            if (scroll > 0) zoom += zoomSpeed;
            if (scroll < 0) zoom -= zoomSpeed;
        }
            
        Pointer pointer = Pointer.current;

        if (pointer != null)
        {
            if (pointer.press.wasPressedThisFrame)
            {
                dragOrigin = pointer.position.ReadValue();
            }
            
            if (pointer.press.IsPressed())
            {
                if (dragOrigin != pointer.position.ReadValue())
                {
                    float diffX = Mathf.Clamp(dragOrigin.x - pointer.position.ReadValue().x, -1f, 1f);
                    float diffY = Mathf.Clamp(dragOrigin.y - pointer.position.ReadValue().y, -1f ,1f);
                    Move(diffX, diffY);
                }
                dragOrigin = pointer.position.ReadValue();
            }
        }
        

        zoom += ReadPinch();
    }

    private void Move(float x, float y)
    {
        if ((transform.position.x <= -groundSize.x && x < 0) ||  (transform.position.x >= groundSize.x && x > 0) || (transform.position.z <= -groundSize.y && y < 0) || (transform.position.z >= groundSize.y && y > 0))
        {
            return;
        }
        transform.position += new Vector3(x, 0,  y);
    }

    private float ReadPinch()
    {
        Touchscreen touchscreen = Touchscreen.current;

        if (touchscreen == null || !touchscreen.touches[0].isInProgress || !touchscreen.touches[1].isInProgress)
        {
            bIsPinching = false;
            return 0f;
        }
        
        Vector2 finger0 = touchscreen.touches[0].position.ReadValue();
        Vector2 finger1 = touchscreen.touches[1].position.ReadValue();
        float distance = Vector2.Distance(finger0,finger1);

        if (!bIsPinching)
        {
            bIsPinching = true;
            lastPinchDistance = distance;
            return 0f;
        }
        
        float zoom = (distance - lastPinchDistance) / Screen.height * pinchSpeed;
        lastPinchDistance = distance;
        return zoom;
    }
}

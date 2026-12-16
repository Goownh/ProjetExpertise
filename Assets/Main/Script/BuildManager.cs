using UnityEngine;
using UnityEngine.InputSystem;

public class BuildManager : MonoBehaviour
{
    [SerializeField] private BuildPartSO[] PartsAvailable; //List of parts available in the level
    private BuildPartSO selectedBuildPart; //Current selection 
    private Pointer pointer; //Where the cursor is
    private bool snap = false; //Does it snaps to grid 
    private int listIndex = 0; //Temp
    //Rays
    private Ray ray;
    private RaycastHit hit;

    private void Update()
    {
        //Create a ray in cursor position
        if (Pointer.current == null) return;
        ray = Camera.main.ScreenPointToRay(pointer.position.ReadValue());
        
        if (Physics.Raycast(ray, out hit))
        {
            //If click on the ground place build parts
            if (pointer.press.wasReleasedThisFrame && hit.transform.name == "ground" && selectedBuildPart != null)
            {
                Place(selectedBuildPart);
            }
            //If click on build already placed save the build
            else if (pointer.press.wasReleasedThisFrame)
            {
                selectedBuildPart = hit.transform.parent.GetComponent<BuildPartSO>();
            }
        }
        
        //Temp (Swap between selections to build) to get replace by selection in ui
        if (Keyboard.current.eKey.wasPressedThisFrame)
        {
            listIndex = (listIndex + 1) % 3;
            selectedBuildPart = PartsAvailable[listIndex];
            Debug.Log("Item select: " + selectedBuildPart);
        }

        if (Keyboard.current.eKey.wasPressedThisFrame)
        {
            
        }
    }

    private void Place(BuildPartSO selectedBuildPart)
    {
        if (Physics.Raycast(ray, out hit))
        {
            if (snap)
            {
                return;
            }
            else
            {
                Debug.Log("Clicked on: " + hit.transform.name);
                Vector3 position = new Vector3(hit.point.x, 0, hit.point.z);
                Instantiate(selectedBuildPart.Prefab, position, selectedBuildPart.Prefab.transform.rotation);
            }
        }
    }   
}
using UnityEngine;


[CreateAssetMenu(fileName = "Material_",  menuName = "Data/Building Material", order = 4)]
public class BuildingMaterailSO : ScriptableObject
{
    //Possibilité de rajouté des variables, celon les besoins future
    [Min(0f)] public float density = 1f;
    [Min(0f)] public float strength = 1f;
    [Range(0f,1f)] public float windSensitivity = .5f;
}

using UnityEngine;


[CreateAssetMenu(fileName = "Part_", menuName = "Data/BuildParts", order = 1)]
public class BuildPartSO : ScriptableObject
{
    //Variable modifiable dans l'inspector :
    [Header("Identity")]
    [SerializeField] private string partId;
    [SerializeField] private BuildingType type;
    
    [Header("Gameplay")]
    [SerializeField, Min(0)] private int prince;
    [SerializeField] private BuildingMaterailSO  materail;
    [SerializeField] private bool isUnlockedByDefault;
    
    [Header("Visuel")]
    [SerializeField] private GameObject prefab;
    
    //Getter -- PAS DE SETTER
    public string PartId => partId;
    public BuildingType Type => type;
    public int Prince => prince;
    public BuildingMaterailSO Materail => materail;
    public bool IsUnlockedByDefault => isUnlockedByDefault;
    public GameObject Prefab => prefab;

}
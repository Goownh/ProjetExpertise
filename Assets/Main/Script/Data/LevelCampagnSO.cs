using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "LevelCampagn_", menuName = "Data/LevelCampagn", order = 2)]
public class LevelCampagnSO : ScriptableObject
{
    [Header("Level")]
    [SerializeField] public List<BuildPartSO> BuildPartsAvailable;
    [SerializeField] public List<WeatherType>  Weathers;
    
    [Header("Details")]
    [SerializeField] public float AmountRankMax;
    
    [Header("Request")]
    [SerializeField] public ClientRrequestSO ClientRequest;
}

using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "ClientRrequest_",menuName = "Data/ClientRrequest", order = 3)]
public class ClientRrequestSO : ScriptableObject
{
    [Header("Request")]
    [SerializeField] public int MinParts;
    [SerializeField] public int MaxParts;

    [Header("Constraints")] 
    [SerializeField] private List<WeatherType> EnvironmentalConstraints;
    
    [Header("Rewards")]
    [SerializeField] public float CoinsReward;
    [SerializeField] public float FameReward;
    

}

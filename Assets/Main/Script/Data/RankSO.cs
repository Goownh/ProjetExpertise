using UnityEngine;

[CreateAssetMenu(fileName = "Rank_", menuName = "Data/Rank", order = 6)]
public class RankSO : ScriptableObject
{
    [Header("Visuel")]
    [SerializeField] private string name;
    [SerializeField] private string description;
    [SerializeField] private Texture2D icon;
    [SerializeField] private Mesh mesh;
}

using System;
using System.Collections.Generic;
using UnityEngine;

#if UNITY_EDITOR
using UnityEditor;
#endif

[CreateAssetMenu(fileName = "ListeRank", menuName = "Data/ListeRank", order = 5)]
public class ListeRankSO : ScriptableObject
{
    private static ListeRankSO _instance;
    public static ListeRankSO Instance
    {
        get
        {
            if (_instance == null)
            {
                // Charge l'unique fichier situé dans Assets/Resources/ListeRank.asset
                _instance = Resources.Load<ListeRankSO>("ListeRank");
                if (_instance == null)
                {
                    Debug.LogError("Aucun fichier 'ListeRank' trouvé dans un dossier Resources !");
                }
            }
            return _instance;
        }
    }

    [Serializable]
    public struct RankEntry
    {
        [Range(0f, 1f)]
        public float percentage;
        public RankSO rank;
    }

    public List<RankEntry> ranks = new List<RankEntry>();

#if UNITY_EDITOR
    // Alerte automatiquement dans la console si un deuxième asset est créé par erreur
    private void OnValidate()
    {
        string[] ListeRank = AssetDatabase.FindAssets($"t:{nameof(ListeRankSO)}");
        if (ListeRank.Length > 1)
        {
            Debug.LogWarning($"Attention : Il existe {ListeRank.Length} list de Rank (ListeRankSO) dans le projet. Il ne devrait y en avoir qu'un seul !!!!");
        }
    }
#endif
}
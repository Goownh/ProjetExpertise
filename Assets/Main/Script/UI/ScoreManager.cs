using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    [Header("Scoring")]
    [SerializeField] public int Coins;
    [SerializeField] public int Fame;

    public void AddFame(int Amount)
    {
        if (Amount > 0) Fame += Amount;
    }

    public void UpdateCoin(int Amount)
    {
        Coins += Amount;
    }

    void Reset()
    {
        Coins = 0;
        Fame = 0;
    }
}

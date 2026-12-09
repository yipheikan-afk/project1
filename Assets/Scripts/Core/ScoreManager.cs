using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    [Header("Runtime Status")]
    [SerializeField] private int availablePoints = 0;
    [SerializeField] private int totalScore = 0;
    [SerializeField] private int deliveredCrops = 0;
    public int AvailablePoints => availablePoints;
    public int TotalScore => totalScore;
    public int DeliveredCrops => deliveredCrops;

    public void AddScore(int amount)
    {
        if (amount <= 0)
            return;

        availablePoints += amount;
        totalScore += amount;

        Debug.Log("Score added: " + amount);
    }

    public bool TrySpendPoints(int cost)
    {
        if (cost <= 0 || availablePoints < cost)
            return false;

        availablePoints -= cost;

        Debug.Log("Points spent: " + cost);

        return true;
    }

    [ContextMenu("Test Add 100 Points")]
    private void TestAddScore()
    {
        if (Application.isPlaying)
            AddScore(100);
    }

    [ContextMenu("Test Spend 40 Points")]
    private void TestSpendPoints()
    {
        if (Application.isPlaying)
            TrySpendPoints(40);
    }

    public void RegisterDelivery(int count, int pointsEach)
    {
        if (count <= 0) return;
        deliveredCrops += count;
        AddScore(count * pointsEach);
    }
}
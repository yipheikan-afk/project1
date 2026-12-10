
using UnityEngine;

public class UpgradeManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameManager gameManager;
    [SerializeField] private ScoreManager scoreManager;
    [SerializeField] private WaterSprayer waterSprayer;
    [SerializeField] private FirstPersonMovement playerMovement;

    [Header("Upgrade Settings")]
    [SerializeField] private int maxUpgradeLevel = 3;

    [Header("Water Capacity")]
    [SerializeField] private int capacityCost = 30;
    [SerializeField] private float capacityIncrease = 50f;
    [SerializeField] private int capacityLevel = 0;

    [Header("Refill Speed")]
    [SerializeField] private int refillCost = 20;
    [SerializeField] private float refillIncrease = 20f;
    [SerializeField] private int refillLevel = 0;

    [Header("Movement Speed")]
    [SerializeField] private int movementCost = 40;
    [SerializeField] private float movementIncrease = 3f;
    [SerializeField] private int movementLevel = 0;

    [SerializeField] private CropCarrier cropCarrier;

    [Header("Carry Capacity")]
    [SerializeField] private int carryCost = 30;
    [SerializeField] private int carryIncrease = 2;
    [SerializeField] private int carryLevel = 0;

    public int CarryLevel => carryLevel;
    public int CarryCost => carryCost;
    public float CurrentCarry => cropCarrier.Capacity;
    public float CarryIncrease => carryIncrease;
    public int MaxUpgradeLevel => maxUpgradeLevel;

    public int CapacityLevel => capacityLevel;
    public int RefillLevel => refillLevel;
    public int MovementLevel => movementLevel;

    public int CapacityCost => capacityCost;
    public int RefillCost => refillCost;
    public int MovementCost => movementCost;

    public float CurrentCapacity => waterSprayer.maxWater;
    public float CurrentRefill => waterSprayer.refillPerSecond;
    public float CurrentMovement => playerMovement.speed;

    public float CapacityIncrease => capacityIncrease;
    public float RefillIncrease => refillIncrease;
    public float MovementIncrease => movementIncrease;

    private bool CanUpgrade =>
        Application.isPlaying &&
        gameManager != null &&
        scoreManager != null &&
        gameManager.CurrentState == GameManager.GameState.Upgrading;

    public void UpgradeCapacity()
    {
        if (!CanUpgrade || waterSprayer == null)
            return;

        if (capacityLevel >= maxUpgradeLevel)
            return;

        if (!scoreManager.TrySpendPoints(capacityCost))
            return;

        waterSprayer.maxWater += capacityIncrease;
        capacityLevel++;
        AudioManager.Instance?.PlayUpgrade();

        Debug.Log("Water capacity upgraded: "
            + waterSprayer.maxWater);
    }

    public void UpgradeRefill()
    {
        if (!CanUpgrade || waterSprayer == null)
            return;

        if (refillLevel >= maxUpgradeLevel)
            return;

        if (!scoreManager.TrySpendPoints(refillCost))
            return;

        waterSprayer.refillPerSecond += refillIncrease;
        refillLevel++;
        AudioManager.Instance?.PlayUpgrade();

        Debug.Log("Refill speed upgraded: "
            + waterSprayer.refillPerSecond);
    }

    public void UpgradeMovement()
    {
        if (!CanUpgrade || playerMovement == null)
            return;

        if (movementLevel >= maxUpgradeLevel)
            return;

        if (!scoreManager.TrySpendPoints(movementCost))
            return;

        playerMovement.speed += movementIncrease;
        playerMovement.runSpeed += movementIncrease;

        movementLevel++;
        AudioManager.Instance?.PlayUpgrade();

        Debug.Log("Movement speed upgraded: "
            + playerMovement.speed);
    }


    public void UpgradeCarry()
    {
        if (!CanUpgrade || cropCarrier == null)
            return;

        if (carryLevel >= maxUpgradeLevel)
            return;

        if (!scoreManager.TrySpendPoints(carryCost))
            return;

        cropCarrier.AddCapacity(carryIncrease);
        carryLevel++;
        AudioManager.Instance?.PlayUpgrade();
    }
}

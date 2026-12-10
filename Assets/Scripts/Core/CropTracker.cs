using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CropTracker : MonoBehaviour
{
    public enum CropState
    {
        Healthy,
        Burning,
        Destroyed,
        Harvested
    }

    [Header("Runtime Status")]
    [SerializeField] private int totalCrops;
    [SerializeField] private int healthyCrops;
    [SerializeField] private int burningCrops;
    [SerializeField] private int destroyedCrops;
    [SerializeField] private int savedCount;
    [SerializeField] private int harvestedCrops;

    private Dictionary<GameObject, CropState> cropStates
        = new Dictionary<GameObject, CropState>();

    public int TotalCrops => totalCrops;
    public int HealthyCrops => healthyCrops;
    public int BurningCrops => burningCrops;
    public int DestroyedCrops => destroyedCrops;
    public int SavedCount => savedCount;
    public int HarvestedCrops => harvestedCrops;

    public bool IsInitialized { get; private set; }

    public float HealthyRate => totalCrops > 0
     ? (float)(healthyCrops + harvestedCrops) / totalCrops * 100f
     : 0f;

    private IEnumerator Start()
    {
        // Wait for CropSpawner to finish spawning crops.
        yield return null;

        GameObject[] crops =
            GameObject.FindGameObjectsWithTag("Crop");

        cropStates.Clear();

        foreach (GameObject crop in crops)
        {
            cropStates.Add(crop, CropState.Healthy);
        }

        totalCrops = crops.Length;
        healthyCrops = totalCrops;
        burningCrops = 0;
        destroyedCrops = 0;
        harvestedCrops = 0;
        savedCount = 0;

        IsInitialized = true;

        Debug.Log("Total crops: " + totalCrops);
    }

    public bool MarkBurning(GameObject crop)
    {
        if (!HasState(crop, CropState.Healthy))
            return false;

        cropStates[crop] = CropState.Burning;

        healthyCrops--;
        burningCrops++;

        return true;
    }

    public bool MarkSaved(GameObject crop)
    {
        if (!HasState(crop, CropState.Burning))
            return false;

        cropStates[crop] = CropState.Healthy;

        burningCrops--;
        healthyCrops++;
        savedCount++;

        return true;
    }

    public bool MarkDestroyed(GameObject crop)
    {
        if (!HasState(crop, CropState.Burning))
            return false;

        cropStates[crop] = CropState.Destroyed;

        burningCrops--;
        destroyedCrops++;

        return true;
    }

    private bool HasState(GameObject crop, CropState state)
    {
        return IsInitialized
            && crop != null
            && cropStates.TryGetValue(crop, out CropState current)
            && current == state;
    }

    private GameObject FindCrop(CropState state)
    {
        foreach (var entry in cropStates)
        {
            if (entry.Key != null && entry.Value == state)
                return entry.Key;
        }

        return null;
    }

    [ContextMenu("Test Burn One Crop")]
    private void TestBurn()
    {
        if (Application.isPlaying)
            MarkBurning(FindCrop(CropState.Healthy));
    }

    [ContextMenu("Test Save One Crop")]
    private void TestSave()
    {
        if (Application.isPlaying)
            MarkSaved(FindCrop(CropState.Burning));
    }

    [ContextMenu("Test Destroy One Crop")]
    private void TestDestroy()
    {
        if (Application.isPlaying)
            MarkDestroyed(FindCrop(CropState.Burning));
    }


    public bool MarkHarvested(GameObject crop)
    {
        if (!HasState(crop, CropState.Healthy))
            return false;

        cropStates[crop] = CropState.Harvested;
        healthyCrops--;
        harvestedCrops++;
        return true;
    }

    public bool AllCropsBurnt =>
    IsInitialized
    && totalCrops > 0
    && healthyCrops == 0
    && burningCrops == 0
    && destroyedCrops > 0;

}
using UnityEngine;

public class ClimateTerrain : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private ClimateManager climateManager;
    [SerializeField] private Terrain targetTerrain;

    [Header("Terrain Layers")]
    [SerializeField] private TerrainLayer normalGrass;
    [SerializeField] private TerrainLayer heatwaveGrass;

    [Header("Vegetation Settings")]
    [SerializeField] private bool hideDetailsInHeatwave = true;
    [SerializeField] private bool hideTreesInHeatwave = true;

    private TerrainData originalData;
    private TerrainData runtimeData;

    private TerrainCollider terrainCollider;
    private TerrainData originalColliderData;

    private TerrainLayer[] normalLayers;
    private TerrainLayer[] heatwaveLayers;

    private TreeInstance[] originalTrees;

    private float originalDetailDensity;
    private float originalDetailDistance;

    private bool isHeatwaveApplied;

    private void Start()
    {
        if (climateManager == null)
            climateManager = FindFirstObjectByType<ClimateManager>();

        if (climateManager == null ||
            targetTerrain == null ||
            normalGrass == null ||
            heatwaveGrass == null)
        {
            Debug.LogError("ClimateTerrain: Missing references.");
            enabled = false;
            return;
        }

        originalData = targetTerrain.terrainData;
        normalLayers = originalData.terrainLayers;

        int grassIndex = System.Array.IndexOf(
            normalLayers, normalGrass
        );

        if (grassIndex < 0)
        {
            Debug.LogError("ClimateTerrain: Grass layer not found.");
            enabled = false;
            return;
        }

        heatwaveLayers = (TerrainLayer[])normalLayers.Clone();
        heatwaveLayers[grassIndex] = heatwaveGrass;

        // Save original vegetation settings
        originalDetailDensity = targetTerrain.detailObjectDensity;
        originalDetailDistance = targetTerrain.detailObjectDistance;

        // Save original tree positions
        originalTrees = originalData.treeInstances;

        // Create runtime terrain copy
        runtimeData = Instantiate(originalData);
        runtimeData.name = "Runtime Climate Terrain";

        targetTerrain.terrainData = runtimeData;

        terrainCollider = targetTerrain.GetComponent<TerrainCollider>();

        if (terrainCollider != null)
        {
            originalColliderData = terrainCollider.terrainData;
            terrainCollider.terrainData = runtimeData;
        }

        isHeatwaveApplied = false;
    }

    private void LateUpdate()
    {
        if (runtimeData == null || climateManager == null)
            return;

        bool shouldApplyHeatwave =
            climateManager.ClimateSeverity >= 0.5f;

        if (shouldApplyHeatwave == isHeatwaveApplied)
            return;

        isHeatwaveApplied = shouldApplyHeatwave;

        ApplyTerrain();
        ApplyVegetation();
        ApplyTrees();
    }

    private void ApplyTerrain()
    {
        runtimeData.terrainLayers = isHeatwaveApplied
            ? heatwaveLayers
            : normalLayers;

        runtimeData.SetBaseMapDirty();
        targetTerrain.Flush();
    }

    private void ApplyVegetation()
    {
        if (isHeatwaveApplied && hideDetailsInHeatwave)
        {
            targetTerrain.detailObjectDensity = 0f;
            targetTerrain.detailObjectDistance = 0f;
        }
        else
        {
            targetTerrain.detailObjectDensity =
                originalDetailDensity;

            targetTerrain.detailObjectDistance =
                originalDetailDistance;
        }
    }

    private void ApplyTrees()
    {
        if (isHeatwaveApplied && hideTreesInHeatwave)
        {
            // Remove terrain trees during heatwave
            runtimeData.SetTreeInstances(
                System.Array.Empty<TreeInstance>(),
                false
            );
        }
        else
        {
            // Restore original trees
            runtimeData.SetTreeInstances(
                originalTrees,
                false
            );
        }

        targetTerrain.Flush();
    }

    private void OnDestroy()
    {
        if (runtimeData == null)
            return;

        if (targetTerrain != null)
        {
            targetTerrain.detailObjectDensity =
                originalDetailDensity;

            targetTerrain.detailObjectDistance =
                originalDetailDistance;

            if (targetTerrain.terrainData == runtimeData)
                targetTerrain.terrainData = originalData;
        }

        if (terrainCollider != null &&
            terrainCollider.terrainData == runtimeData)
        {
            terrainCollider.terrainData = originalColliderData;
        }

        Destroy(runtimeData);
    }
}
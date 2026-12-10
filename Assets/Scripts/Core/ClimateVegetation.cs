using System.Collections.Generic;
using UnityEngine;

public class ClimateVegetation : MonoBehaviour
{
    [System.Serializable]
    public class MaterialPair
    {
        public Material normal;
        public Material heatwave;
    }

    [Header("References")]
    [SerializeField] private ClimateManager climateManager;

    [Header("Vegetation Materials")]
    [SerializeField] private MaterialPair[] materialPairs;

    private class RendererEntry
    {
        public Renderer renderer;
        public Material[] normalMaterials;
        public Material[] heatwaveMaterials;
    }

    private readonly List<RendererEntry> entries = new();

    private bool heatwaveApplied;

    private void Start()
    {
        if (climateManager == null)
            climateManager =
                FindFirstObjectByType<ClimateManager>();

        if (climateManager == null)
        {
            Debug.LogError(
                "ClimateVegetation: Missing ClimateManager."
            );

            enabled = false;
            return;
        }

        Renderer[] renderers = FindObjectsByType<Renderer>(
            FindObjectsInactive.Include,
            FindObjectsSortMode.None
        );

        foreach (Renderer renderer in renderers)
        {
            Material[] normal = renderer.sharedMaterials;
            Material[] heatwave =
                (Material[])normal.Clone();

            bool changed = false;

            for (int i = 0; i < normal.Length; i++)
            {
                foreach (MaterialPair pair in materialPairs)
                {
                    if (pair == null ||
                        pair.normal == null ||
                        pair.heatwave == null)
                        continue;

                    if (normal[i] != pair.normal)
                        continue;

                    heatwave[i] = pair.heatwave;
                    changed = true;
                    break;
                }
            }

            if (changed)
            {
                entries.Add(new RendererEntry
                {
                    renderer = renderer,
                    normalMaterials = normal,
                    heatwaveMaterials = heatwave
                });
            }
        }

        Debug.Log(
            $"ClimateVegetation: {entries.Count} renderers registered."
        );
    }

    private void LateUpdate()
    {
        if (climateManager == null)
            return;

        bool shouldApply =
            climateManager.ClimateSeverity >= 0.5f;

        if (shouldApply == heatwaveApplied)
            return;

        heatwaveApplied = shouldApply;

        ApplyVegetation(heatwaveApplied);
    }

    private void ApplyVegetation(bool heatwave)
    {
        foreach (RendererEntry entry in entries)
        {
            if (entry.renderer == null)
                continue;

            entry.renderer.sharedMaterials = heatwave
                ? entry.heatwaveMaterials
                : entry.normalMaterials;
        }
    }

    private void OnDestroy()
    {
        ApplyVegetation(false);
    }
}
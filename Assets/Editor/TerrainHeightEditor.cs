
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;

public static class TerrainHeightEditor
{
    [MenuItem("Tools/Terrain/Add River Depth")]
    public static void AddRiverDepth()
    {
        Terrain terrain =
            Selection.activeGameObject?.GetComponent<Terrain>();

        if (terrain == null)
        {
            Debug.LogWarning("Select the Terrain first.");
            return;
        }

        TerrainData data = terrain.terrainData;
        int resolution = data.heightmapResolution;

        float[,] heights = data.GetHeights(
            0, 0, resolution, resolution);

        float offset = 3f / data.size.y;

        // Check that existing hills will not be clipped.
        foreach (float height in heights)
        {
            if (height + offset > 1f)
            {
                Debug.LogWarning("Terrain height limit exceeded.");
                return;
            }
        }

        Undo.RegisterCompleteObjectUndo(data, "Add River Depth");
        Undo.RecordObject(terrain.transform, "Move Terrain");

        for (int z = 0; z < resolution; z++)
        {
            for (int x = 0; x < resolution; x++)
            {
                heights[z, x] += offset;
            }
        }

        data.SetHeights(0, 0, heights);

        Vector3 position = terrain.transform.position;
        position.y = -3f;
        terrain.transform.position = position;

        EditorUtility.SetDirty(data);
        EditorSceneManager.MarkSceneDirty(
            terrain.gameObject.scene);

        Debug.Log("Terrain height adjustment complete.");
    }
}


using UnityEngine;
using UnityEditor;

public class FarmTexturePainter : EditorWindow
{
    private Terrain terrain;
    private int layerIndex = 0;

    [MenuItem("Tools/Terrain/Paint Farm Areas")]
    public static void Open()
    {
        GetWindow<FarmTexturePainter>("Farm Painter");
    }

    private void OnGUI()
    {
        terrain = (Terrain)EditorGUILayout.ObjectField(
            "Terrain", terrain, typeof(Terrain), true);

        if (terrain == null) return;

        TerrainLayer[] layers = terrain.terrainData.terrainLayers;

        if (layers.Length == 0) return;

        string[] names = new string[layers.Length];

        for (int i = 0; i < layers.Length; i++)
            names[i] = layers[i].name;

        layerIndex = Mathf.Clamp(layerIndex, 0, layers.Length - 1);

        layerIndex = EditorGUILayout.Popup(
            "Texture Layer", layerIndex, names);

        EditorGUILayout.HelpBox(
            "Select the four farm cubes in the Hierarchy.",
            MessageType.Info);

        if (GUILayout.Button("Paint Selected Farms"))
            PaintFarms();
    }

    private void PaintFarms()
    {
        TerrainData data = terrain.terrainData;
        Vector3 origin = terrain.transform.position;
        GameObject[] farms = Selection.gameObjects;

        if (farms.Length != 4)
        {
            Debug.LogWarning("Select exactly four farm cubes.");
            return;
        }

        Bounds[] bounds = new Bounds[farms.Length];

        for (int i = 0; i < farms.Length; i++)
        {
            Renderer renderer = farms[i].GetComponent<MeshRenderer>();

            if (renderer == null)
            {
                Debug.LogWarning("Invalid farm cube.");
                return;
            }

            bounds[i] = renderer.bounds;
        }

        int width = data.alphamapWidth;
        int height = data.alphamapHeight;

        float[,,] maps = data.GetAlphamaps(
            0, 0, width, height);

        Undo.RegisterCompleteObjectUndo(
            data, "Paint Farms");

        Undo.RegisterCompleteObjectUndo(
            data.alphamapTextures, "Paint Farm Textures");

        for (int z = 0; z < height; z++)
        {
            for (int x = 0; x < width; x++)
            {
                float worldX = origin.x +
                    (float)x / (width - 1) * data.size.x;

                float worldZ = origin.z +
                    (float)z / (height - 1) * data.size.z;

                foreach (Bounds b in bounds)
                {
                    if (worldX >= b.min.x &&
                        worldX <= b.max.x &&
                        worldZ >= b.min.z &&
                        worldZ <= b.max.z)
                    {
                        for (int l = 0; l < data.alphamapLayers; l++)
                        {
                            maps[z, x, l] =
                                l == layerIndex ? 1f : 0f;
                        }

                        break;
                    }
                }
            }
        }

        data.SetAlphamaps(0, 0, maps);
        EditorUtility.SetDirty(data);

        Debug.Log("Four farm areas painted successfully!");
    }
}

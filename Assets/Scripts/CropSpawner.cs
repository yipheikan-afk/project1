using System.Collections.Generic;
using UnityEngine;

public class CropSpawner : MonoBehaviour
{
    public enum MixMode { PerRow, PerPlant, PerPlot }

    [Header("Crops")]
    public GameObject cropPrefab;
    public GameObject[] moreCrops;
    public MixMode mixMode = MixMode.PerRow;

    [Header("Plot size in metres (green box in the Scene view)")]
    public Vector2 fieldSize = new Vector2(21f, 21f);
    public float edgeMargin = 1f;

    [Header("Random amount, different for each plot")]
    public Vector2Int rowsRange = new Vector2Int(6, 9);
    public Vector2Int columnsRange = new Vector2Int(8, 14);
    [Range(0f, 0.5f)] public float maxMissingChance = 0.15f;

    [Header("Look")]
    public float jitter = 0.25f;
    public Vector2 scaleRange = new Vector2(0.85f, 1.15f);
    public bool randomRotation = true;

    void Start()
    {
        List<GameObject> pool = new List<GameObject>();
        if (cropPrefab != null) pool.Add(cropPrefab);
        if (moreCrops != null)
            foreach (GameObject g in moreCrops)
                if (g != null) pool.Add(g);

        if (pool.Count == 0)
        {
            Debug.LogError("CropSpawner has no crop prefabs assigned.", this);
            return;
        }

        int rows = Mathf.Max(2, Random.Range(rowsRange.x, rowsRange.y + 1));
        int columns = Mathf.Max(2, Random.Range(columnsRange.x, columnsRange.y + 1));
        float missing = Random.Range(0f, maxMissingChance);

        float usableX = Mathf.Max(0f, fieldSize.x - edgeMargin * 2f);
        float usableZ = Mathf.Max(0f, fieldSize.y - edgeMargin * 2f);
        float rowStep = usableX / (rows - 1);
        float colStep = usableZ / (columns - 1);

        GameObject plotCrop = pool[Random.Range(0, pool.Count)];

        for (int x = 0; x < rows; x++)
        {
            GameObject rowCrop = pool[Random.Range(0, pool.Count)];

            for (int z = 0; z < columns; z++)
            {
                if (Random.value < missing) continue;

                GameObject prefab;
                if (mixMode == MixMode.PerPlot) prefab = plotCrop;
                else if (mixMode == MixMode.PerRow) prefab = rowCrop;
                else prefab = pool[Random.Range(0, pool.Count)];

                Vector3 local = new Vector3(
                    -usableX / 2f + x * rowStep + Random.Range(-jitter, jitter),
                    0f,
                    -usableZ / 2f + z * colStep + Random.Range(-jitter, jitter)
                );

                Quaternion rot = randomRotation
                    ? Quaternion.Euler(0f, Random.Range(0f, 360f), 0f)
                    : Quaternion.identity;

                GameObject crop = Instantiate(prefab, transform.TransformPoint(local), rot, transform);
                crop.transform.localScale *= Random.Range(scaleRange.x, scaleRange.y);
            }
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.matrix = transform.localToWorldMatrix;
        Gizmos.color = Color.green;
        Gizmos.DrawWireCube(Vector3.up * 0.1f, new Vector3(fieldSize.x, 0.2f, fieldSize.y));
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireCube(Vector3.up * 0.1f, new Vector3(
            Mathf.Max(0f, fieldSize.x - edgeMargin * 2f), 0.2f,
            Mathf.Max(0f, fieldSize.y - edgeMargin * 2f)));
    }
}
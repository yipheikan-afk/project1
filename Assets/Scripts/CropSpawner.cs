using UnityEngine;

public class CropSpawner : MonoBehaviour
{
    public GameObject cropPrefab;
    public int rows = 5;
    public int columns = 6;
    public float spacing = 3f;

    void Start()
    {
        for (int x = 0; x < rows; x++)  
        {
            for (int z = 0; z < columns; z++)
            {
                Vector3 pos = transform.position + new Vector3(
                    (x - (rows - 1) / 2f) * spacing,
                    0f,
                    (z - (columns - 1) / 2f) * spacing
                );

                Instantiate(cropPrefab, pos, Quaternion.identity);
            }
        }
    }
}
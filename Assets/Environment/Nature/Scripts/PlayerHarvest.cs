using UnityEngine;
using TMPro;

public class PlayerHarvest : MonoBehaviour
{
    [Header("Harvest & Deposit Settings")]
    public Camera playerCamera;
    public float interactDistance = 3.5f;
    public KeyCode interactKey = KeyCode.E;

    [Header("UI")]
    public TMP_Text counterText; 
    public FruitBox fruitBox;    

    [Header("Inventory")]
    public int carriedFruit = 0;

    void Start()
    {
        RefreshUI();
    }

    void Update()
    {
        if (Input.GetKeyDown(interactKey))
        {
            TryInteract();
        }
    }

    void TryInteract()
    {
        if (playerCamera == null) playerCamera = Camera.main;

        Ray ray = new Ray(playerCamera.transform.position, playerCamera.transform.forward);
        if (Physics.Raycast(ray, out RaycastHit hit, interactDistance))
        {
           
            CropFruit crop = hit.collider.GetComponentInParent<CropFruit>();
            if (crop != null)
            {
                if (crop.isBurnt) return;

                int collected = crop.Harvest();
                if (collected > 0)
                {
                    carriedFruit += collected;
                    RefreshUI();
                }
                return;
            }

            
            FruitBox box = hit.collider.GetComponentInParent<FruitBox>();
            if (box != null && carriedFruit > 0)
            {
                fruitBox = box;
                box.DepositFruit(carriedFruit);
                carriedFruit = 0;
                RefreshUI();
            }
        }
    }

    void RefreshUI()
    {
        int stored = fruitBox != null ? fruitBox.totalFruitInBox : 0;
        if (counterText != null)
        {
            counterText.text = $"Carrying Corn: {carriedFruit}    Stored in Box: {stored}";
        }
    }
}
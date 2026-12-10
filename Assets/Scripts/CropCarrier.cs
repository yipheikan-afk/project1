using UnityEngine;
using TMPro;

public class CropCarrier : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform dropOffPoint;
    [SerializeField] private TMP_Text carryText;

    [Header("Settings")]
    [SerializeField] private KeyCode harvestKey = KeyCode.F;
    [SerializeField] private int capacity = 5;
    [SerializeField] private float reach = 2.5f;
    [SerializeField] private float harvestTime = 0.35f;
    [SerializeField] private float dropOffRadius = 5f;
    [SerializeField] private int pointsPerCrop = 5;
    [SerializeField] private TMP_Text promptText;
    public int Carried { get; private set; }
    public int Capacity => capacity;

    float harvestTimer;
    string message;
    float messageUntil;

    public void AddCapacity(int amount) { capacity += amount; }

    void Update()
    {
        GameManager gm = GameManager.Instance;
        if (gm == null || !gm.IsPlaying) return;

        if (Carried > 0 && dropOffPoint != null && FlatDistance(dropOffPoint.position) <= dropOffRadius)
            Deliver(gm);

        Burnable target = FindNearestHarvestable();
        bool full = Carried >= capacity;

        if (target != null && !full && Input.GetKey(harvestKey))
        {
            harvestTimer += Time.deltaTime;
            if (harvestTimer >= harvestTime)
            {
                harvestTimer = 0f;
                int got = target.HarvestFruit();
                if (got > 0) Carried = Mathf.Min(capacity, Carried + got);
            }
        }
        else harvestTimer = 0f;

        UpdateText(target != null, full);
    }

    void Deliver(GameManager gm)
    {
        if (gm.Score != null)
            gm.Score.RegisterDelivery(Carried, pointsPerCrop);
        message = "Delivered " + Carried + " crops!";
        messageUntil = Time.time + 2f;
        Carried = 0;
    }

    Burnable FindNearestHarvestable()
    {
        Burnable best = null;
        float bestDist = reach;
        foreach (Burnable b in Burnable.All)
        {
            if (!b.CanHarvest) continue;
            float d = FlatDistance(b.transform.position);
            if (d <= bestDist) { bestDist = d; best = b; }
        }
        return best;
    }

    float FlatDistance(Vector3 p)
    {
        Vector3 d = p - transform.position;
        d.y = 0f;
        return d.magnitude;
    }

    void UpdateText(bool canHarvest, bool full)
    {
        string status = "";
        if (Time.time < messageUntil) status = message;
        else if (full) status = "Full! Take them to the house";
        else if (canHarvest) status = "Hold F to harvest";

        string t = "Carrying:    " + Carried + " / " + capacity;

        if (promptText != null) promptText.text = status;
        else if (status != "") t += "\n" + status;

        if (carryText != null) carryText.text = t;
    }
}
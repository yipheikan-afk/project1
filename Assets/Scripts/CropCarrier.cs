using UnityEngine;
using TMPro;

public class CropCarrier : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform dropOffPoint;
    [SerializeField] private GameObject boxPromptObject;
    [SerializeField] private TMP_Text carryText;
    [SerializeField] private TMP_Text promptText;

    [Header("Settings")]
    [SerializeField] private KeyCode harvestKey = KeyCode.F;
    [SerializeField] private KeyCode deliverKey = KeyCode.E;
    [SerializeField] private int capacity = 5;
    [SerializeField] private float reach = 2.5f;
    [SerializeField] private float harvestTime = 0.35f;
    [SerializeField] private float dropOffRadius = 3f;
    [SerializeField] private int pointsPerCrop = 5;

    public int Carried { get; private set; }
    public int Capacity => capacity;

    public bool HasStorePriority =>
        lastDeliverFrame == Time.frameCount || IsInStoreRange();

    private float harvestTimer;
    private string message;
    private float messageUntil;
    private int lastDeliverFrame = -1;

    private void Start()
    {
        SetBoxPrompt(false);
    }

    public void AddCapacity(int amount)
    {
        capacity += amount;
    }

    private void Update()
    {
        GameManager gm = GameManager.Instance;
        if (gm == null || !gm.IsPlaying)
        {
            SetBoxPrompt(false);
            return;
        }

        bool canStore = IsInStoreRange();
        SetBoxPrompt(canStore);

        if (canStore && Input.GetKeyDown(deliverKey))
        {
            lastDeliverFrame = Time.frameCount;
            Deliver(gm);
            canStore = false;
            SetBoxPrompt(false);
        }

        Burnable target = FindNearestHarvestable();
        bool full = Carried >= capacity;

        if (target != null && !full && Input.GetKey(harvestKey))
        {
            harvestTimer += Time.deltaTime;
            if (harvestTimer >= harvestTime)
            {
                harvestTimer = 0f;
                int got = target.HarvestFruit();
                if (got > 0)
                {
                    Carried = Mathf.Min(capacity, Carried + got);
                    AudioManager.Instance?.PlayGather();
                }
            }
        }
        else
        {
            harvestTimer = 0f;
        }
        UpdateText(target != null, full, canStore);

    }

    private bool IsInStoreRange()
    {
        return Carried > 0
            && dropOffPoint != null
            && FlatDistance(dropOffPoint.position) <= dropOffRadius;
    }

    private void Deliver(GameManager gm)
    {
        int deliveredNow = Carried;
        if (gm.Score != null)
            gm.Score.RegisterDelivery(deliveredNow, pointsPerCrop);
        AudioManager.Instance?.PlayDeliver();
        message = $"Stored {deliveredNow} crops!";
        messageUntil = Time.time + 2f;
        Carried = 0;
    }

    private Burnable FindNearestHarvestable()
    {
        Burnable best = null;
        float bestDist = reach;

        foreach (Burnable b in Burnable.All)
        {
            if (!b.CanHarvest) continue;
            float d = FlatDistance(b.transform.position);
            if (d <= bestDist)
            {
                bestDist = d;
                best = b;
            }
        }
        return best;
    }

    private float FlatDistance(Vector3 p)
    {
        Vector3 d = p - transform.position;
        d.y = 0f;
        return d.magnitude;
    }

    private void SetBoxPrompt(bool visible)
    {
        if (boxPromptObject != null && boxPromptObject.activeSelf != visible)
            boxPromptObject.SetActive(visible);
    }

    private void UpdateText(bool canHarvest, bool full, bool canStore)
    {
        string status = "";

        if (Time.time < messageUntil)
            status = message;
        else if (canStore && boxPromptObject == null)
            status = "Press E to store crops";
        else if (full)
            status = "Full! Store crops in the chest";
        else if (canHarvest)
            status = "Hold E to harvest";

        string t = $"Carrying:    {Carried} / {capacity}";

        if (promptText != null) promptText.text = status;
        else if (status != "") t += "\n" + status;

        if (carryText != null) carryText.text = t;
    }

    private void OnDrawGizmosSelected()
    {
        if (dropOffPoint == null) return;
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(dropOffPoint.position, dropOffRadius);
    }
}
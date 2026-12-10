using System.Collections.Generic;
using UnityEngine;

public class Burnable : MonoBehaviour
{
    public static List<Burnable> All = new List<Burnable>();
    public static GameObject sharedFirePrefab;

    public enum State { Healthy, Burning, Burnt, Harvested }
    public State state = State.Healthy;

    public float burnTime = 14f;
    public float spreadRadius = 3.5f;
    public int rescuePoints = 10;
    public float spreadInterval = 2.5f;
    public float spreadChance = 0.12f;
    public float waterNeeded = 1.5f;
    public float immuneTime = 6f;
    public Color burntColor = new Color(0.12f, 0.08f, 0.06f);
    public static GameObject steamPrefab;

    public static float spreadScale = 1f;
    public static float burnTimeScale = 1f;

    float burnTimer, nextSpread, wet, immuneUntil;
    GameObject fireInstance;

    void OnEnable() { All.Add(this); }
    void OnDisable() { All.Remove(this); }

    public void Ignite()
    {
        if (state != State.Healthy || Time.time < immuneUntil) return;
        state = State.Burning;
        GameManager.Instance?.Crops?.MarkBurning(gameObject);
        burnTimer = 0f;
        wet = 0f;
        nextSpread = Time.time + spreadInterval;
        if (sharedFirePrefab != null)
            fireInstance = Instantiate(sharedFirePrefab, transform.position, Quaternion.identity);
    }

    public void Douse(float seconds)
    {
        if (state != State.Burning) return;
        wet += seconds;
        if (wet >= waterNeeded) Extinguish();
    }

    void Extinguish()
    {
        state = State.Healthy;
        if (GameManager.Instance?.Crops?.MarkSaved(gameObject) == true)
        {
            GameManager.Instance.Score?.AddScore(rescuePoints);
            AudioManager.Instance?.PlayExtinguish();
        }
        immuneUntil = Time.time + immuneTime;
        wet = 0f;
        if (fireInstance != null) Destroy(fireInstance);
        if (steamPrefab != null) Destroy(Instantiate(steamPrefab, transform.position, Quaternion.identity), 3f);
    }

    void Update()
    {
        if (state != State.Burning) return;
        burnTimer += Time.deltaTime;
        if (Time.time >= nextSpread)
        {
            nextSpread = Time.time + spreadInterval;
            Spread();
        }
        if (burnTimer >= burnTime * burnTimeScale) BurnOut();
    }

    void Spread()
    {
        float r2 = spreadRadius * spreadRadius;
        for (int i = 0; i < All.Count; i++)
        {
            Burnable b = All[i];
            if (b == this || b.state != State.Healthy) continue;
            if ((b.transform.position - transform.position).sqrMagnitude > r2) continue;
            if (Random.value < spreadChance * spreadScale) b.Ignite();
        }
    }

    void BurnOut()
    {
        state = State.Burnt;
        GetComponent<CropFruit>()?.BurnCrop();
        GameManager.Instance?.Crops?.MarkDestroyed(gameObject);
        if (fireInstance != null) Destroy(fireInstance);
        Vector3 s = transform.localScale;
        transform.localScale = new Vector3(s.x, s.y * 0.15f, s.z);
        foreach (Renderer r in GetComponentsInChildren<Renderer>())
        {
            Material m = r.material;
            if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", burntColor);
            else if (m.HasProperty("_Color")) m.SetColor("_Color", burntColor);
        }
    }

    public bool Harvest()
    {
        if (state != State.Healthy) return false;
        state = State.Harvested;
        GameManager.Instance?.Crops?.MarkHarvested(gameObject);
        gameObject.SetActive(false);
        return true;
    }

    CropFruit fruit;

    void Awake()
    {
        fruit = GetComponent<CropFruit>();
    }

    public bool CanHarvest
    {
        get
        {
            return state == State.Healthy &&
                   (fruit == null || (fruit.hasFruit && !fruit.isBurnt));
        }
    }

    public int HarvestFruit()
    {
        if (!CanHarvest) return 0;
        if (fruit != null) return fruit.Harvest();
        return Harvest() ? 1 : 0;   // prefab with no CropFruit: take the whole plant once
    }

    public void ForceBurnOut()
    {
        if (state == State.Burnt || state == State.Harvested)
            return;

        if (state == State.Healthy)
        {
            state = State.Burning;
            GameManager.Instance?.Crops?.MarkBurning(gameObject);
        }

        BurnOut();
    }

}
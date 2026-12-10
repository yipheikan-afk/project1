using UnityEngine;

public class WaterSprayer : MonoBehaviour
{
    public float maxWater = 100f;
    public float drainPerSecond = 15f;
    public float refillPerSecond = 40f;
    public float maxRange = 12f;
    public float sprayRadius = 2.5f;
    public Transform[] refillPoints;
    public float refillRadius = 6f;
    public ParticleSystem sprayEffect;
    public AudioSource spraySound;
    public float sprayVolume = 0.6f;
    public float minWater = 0f;
    public float Water { get; private set; }
    public float WaterPercent { get { return Water / maxWater; } }
    public bool Spraying { get; private set; }
    public bool NearWater { get; private set; }

    Camera cam;
    Vector3 aimPoint;

    void Start()
    {
        Water = maxWater;
        cam = Camera.main != null ? Camera.main : GetComponentInChildren<Camera>();
    }

    void Update()
    {
        if (GameManager.Instance == null || !GameManager.Instance.IsPlaying)
        {
            Spraying = false;
            SetEffect(false);
            AudioManager.Instance?.SetRefilling(false);
            return;
        }

        if (Water < minWater) Water = minWater;

        NearWater = IsNearWater();
        Spraying = Input.GetMouseButton(0) && Water > 0f;

        bool isRefilling = false;

        if (Spraying)
        {
            Water = Mathf.Max(minWater, Water - drainPerSecond * Time.deltaTime);
            aimPoint = GetAimPoint();
            AimEffect();
            DouseFires();
        }
        else if (NearWater && Water < maxWater)
        {
            Water = Mathf.Min(maxWater, Water + refillPerSecond * Time.deltaTime);
            isRefilling = true;
        }
        SetEffect(Spraying);
        AudioManager.Instance?.SetRefilling(isRefilling);
    }

    Vector3 SprayOrigin()
    {
        return sprayEffect != null ? sprayEffect.transform.position : transform.position + Vector3.up * 1.1f;
    }

    Vector3 GetAimPoint()
    {
        Ray ray = cam.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
        RaycastHit[] hits = Physics.RaycastAll(ray, 200f, ~0, QueryTriggerInteraction.Ignore);

        float best = float.MaxValue;
        Vector3 point = ray.GetPoint(maxRange + 10f);
        foreach (RaycastHit h in hits)
        {
            if (h.transform.IsChildOf(transform)) continue;
            if (h.distance < best)
            {
                best = h.distance;
                point = h.point;
            }
        }

        Vector3 origin = SprayOrigin();
        Vector3 d = point - origin;
        if (d.magnitude > maxRange) point = origin + d.normalized * maxRange;
        return point;
    }

    void AimEffect()
    {
        if (sprayEffect == null) return;


        Transform t = sprayEffect.transform;
        Vector3 dir = aimPoint - t.position;
        float dist = dir.magnitude;
        if (dist < 0.3f) return;

        t.rotation = Quaternion.LookRotation(dir);

        var main = sprayEffect.main;
        main.gravityModifier = 0f;
        float life = main.startLifetime.constant;
        main.startSpeed = dist / life;
    }

    void DouseFires()
    {
        float r2 = sprayRadius * sprayRadius;
        foreach (Burnable b in Burnable.All)
        {
            if (b.state != Burnable.State.Burning) continue;
            Vector3 d = b.transform.position - aimPoint;
            d.y = 0f;
            if (d.sqrMagnitude > r2) continue;
            b.Douse(Time.deltaTime);
        }
    }

    bool IsNearWater()
    {
        foreach (Transform p in refillPoints)
            if (p != null && Vector3.Distance(transform.position, p.position) <= refillRadius) return true;
        return false;
    }

    void SetEffect(bool on)
    {
        if (sprayEffect != null)
        {
            if (on && !sprayEffect.isPlaying) sprayEffect.Play();
            if (!on && sprayEffect.isPlaying) sprayEffect.Stop();
        }
        if (spraySound != null)
        {
            if (on && !spraySound.isPlaying) spraySound.Play();
            float target = on ? sprayVolume : 0f;
            spraySound.volume = Mathf.MoveTowards(spraySound.volume, target, 4f * Time.unscaledDeltaTime);
            if (!on && spraySound.volume <= 0f) spraySound.Pause();
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        if (refillPoints != null)
        {
            foreach (Transform p in refillPoints)
                if (p != null) Gizmos.DrawWireSphere(p.position, refillRadius);
        }
        if (Application.isPlaying && Spraying)
        {
            Gizmos.color = Color.blue;
            Gizmos.DrawWireSphere(aimPoint, sprayRadius);
        }
    }
}
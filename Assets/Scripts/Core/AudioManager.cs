using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Header("Background Music")]
    [SerializeField] private AudioClip backgroundMusic;
    [Range(0f, 1f)][SerializeField] private float musicVolume = 0.35f;
    [SerializeField] private bool stopMusicOnGameEnd = true;

    [Header("One-Shot Sound Effects")]
    [SerializeField] private AudioClip gatherClip;
    [SerializeField] private AudioClip deliverClip;
    [SerializeField] private AudioClip upgradeClip;
    [SerializeField] private AudioClip extinguishClip;
    [SerializeField] private AudioClip victoryClip;
    [SerializeField] private AudioClip defeatClip;
    [Range(0f, 1f)][SerializeField] private float sfxVolume = 0.8f;

    [Header("Looping Sound Effects")]
    [SerializeField] private AudioClip waterRefillClip;
    [Range(0f, 1f)][SerializeField] private float refillVolume = 0.6f;

    private AudioSource bgmSource;
    private AudioSource sfxSource;
    private AudioSource refillSource;
    private bool isRefilling;

    private void Awake()
    {
        Instance = this;

        bgmSource = CreateSource(loop: true);
        sfxSource = CreateSource(loop: false);
        refillSource = CreateSource(loop: true);
        refillSource.volume = 0f;
    }

    private void Start()
    {
        if (backgroundMusic != null)
        {
            bgmSource.clip = backgroundMusic;
            bgmSource.volume = musicVolume;
            bgmSource.Play();
        }
    }

    private void Update()
    {
        if (bgmSource != null && bgmSource.isPlaying)
            bgmSource.volume = musicVolume;

        UpdateRefillLoop();
    }

    private AudioSource CreateSource(bool loop)
    {
        AudioSource src = gameObject.AddComponent<AudioSource>();
        src.playOnAwake = false;
        src.loop = loop;
        src.spatialBlend = 0f; // 2D sound so volume does not fade with player distance
        return src;
    }

    private void PlaySfx(AudioClip clip, float volumeScale = 1f)
    {
        if (clip != null && sfxSource != null)
            sfxSource.PlayOneShot(clip, sfxVolume * volumeScale);
    }

    public void PlayGather() => PlaySfx(gatherClip);
    public void PlayDeliver() => PlaySfx(deliverClip);
    public void PlayUpgrade() => PlaySfx(upgradeClip);
    public void PlayExtinguish() => PlaySfx(extinguishClip);

    public void PlayVictory()
    {
        if (stopMusicOnGameEnd && bgmSource != null) bgmSource.Stop();
        SetRefilling(false);
        PlaySfx(victoryClip);
    }

    public void PlayDefeat()
    {
        if (stopMusicOnGameEnd && bgmSource != null) bgmSource.Stop();
        SetRefilling(false);
        PlaySfx(defeatClip);
    }

    public void SetRefilling(bool active)
    {
        isRefilling = active && waterRefillClip != null;
    }

    private void UpdateRefillLoop()
    {
        if (refillSource == null || waterRefillClip == null)
            return;

        if (refillSource.clip != waterRefillClip)
            refillSource.clip = waterRefillClip;

        if (isRefilling && !refillSource.isPlaying)
            refillSource.Play();

        float target = isRefilling ? refillVolume : 0f;
        refillSource.volume = Mathf.MoveTowards(
            refillSource.volume,
            target,
            4f * Time.unscaledDeltaTime
        );

        if (!isRefilling && refillSource.volume <= 0.001f && refillSource.isPlaying)
            refillSource.Pause();
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }
}
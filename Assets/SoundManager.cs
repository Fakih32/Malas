using UnityEngine;
using TMPro;

public class SoundManager : MonoBehaviour
{
    private const string MutedPrefKey = "SoundMuted";

    public static SoundManager instance;

    [Header("Audio Sources")]
    public AudioSource sfxSource;
    public AudioSource bgmSource;

    [Header("Audio Clips")]
    public AudioClip starCatchClip;
    public AudioClip starMissClip;
    public AudioClip newHighScoreClip;
    public AudioClip buttonClickClip;
    public AudioClip bgmClip;

    [Header("Volumes")]
    [Range(0f, 1f)] public float sfxVolume = 0.85f;
    [Range(0f, 1f)] public float missVolume = 0.35f;
    [Range(0f, 1f)] public float bgmVolume = 0.25f;

    [Header("Optional UI")]
    public TextMeshProUGUI muteButtonText;

    public bool isMuted { get; private set; }

    void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        EnsureAudioSources();
        isMuted = PlayerPrefs.GetInt(MutedPrefKey, 0) == 1;
    }

    void Start()
    {
        ApplyMuteState();
    }

    public void PlayStarCatch()
    {
        PlaySfx(starCatchClip, sfxVolume);
    }

    public void PlayStarMiss()
    {
        PlaySfx(starMissClip, missVolume);
    }

    public void PlayNewHighScore()
    {
        PlaySfx(newHighScoreClip, sfxVolume);
    }

    public void PlayButtonClick()
    {
        PlaySfx(buttonClickClip, sfxVolume * 0.8f);
    }

    public void ToggleMute()
    {
        SetMuted(!isMuted);
        if (!isMuted)
        {
            PlayButtonClick();
        }
    }

    public void SetMuted(bool muted)
    {
        isMuted = muted;
        PlayerPrefs.SetInt(MutedPrefKey, isMuted ? 1 : 0);
        PlayerPrefs.Save();
        ApplyMuteState();
    }

    private void EnsureAudioSources()
    {
        if (sfxSource == null || bgmSource == null)
        {
            AudioSource[] sources = GetComponents<AudioSource>();
            if (sfxSource == null && sources.Length > 0)
            {
                sfxSource = sources[0];
            }
            if (bgmSource == null && sources.Length > 1)
            {
                bgmSource = sources[1];
            }
        }

        if (sfxSource == null)
        {
            sfxSource = gameObject.AddComponent<AudioSource>();
        }
        sfxSource.playOnAwake = false;
        sfxSource.loop = false;

        if (bgmSource == null)
        {
            bgmSource = gameObject.AddComponent<AudioSource>();
        }
        bgmSource.playOnAwake = false;
        bgmSource.loop = true;
        bgmSource.volume = bgmVolume;
    }

    private void ApplyMuteState()
    {
        if (sfxSource != null)
        {
            sfxSource.mute = isMuted;
        }

        if (bgmSource != null)
        {
            bgmSource.volume = bgmVolume;
            bgmSource.mute = isMuted;

            if (!isMuted && bgmClip != null && !bgmSource.isPlaying)
            {
                bgmSource.clip = bgmClip;
                bgmSource.Play();
            }
        }

        if (muteButtonText != null)
        {
            muteButtonText.text = isMuted ? "Sound: OFF" : "Sound: ON";
        }
    }

    private void PlaySfx(AudioClip clip, float volume)
    {
        if (isMuted || clip == null || sfxSource == null)
        {
            return;
        }

        sfxSource.PlayOneShot(clip, volume);
    }
}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;

public class AudioManager : Singleton<AudioManager>
{
    private const int SfxSourceCount = 8;
    private const float MinimumPitch = 0.96f;
    private const float MaximumPitch = 1.04f;

    [System.Serializable]
    public struct SoundEffectEntry
    {
        public SoundEffect effect;
        public AudioClip[] clips;
        [Range(0f, 1f)] public float volume;
    }

    [SerializeField] private AudioMixerGroup _musicMixerGroup;
    [SerializeField] private AudioMixerGroup _sfxMixerGroup;
    [SerializeField] private AudioClip _menuMusic;
    [SerializeField] private AudioClip _gameplayMusic;
    [SerializeField] private float _musicFadeSeconds = 0.8f;
    [SerializeField] private float _musicVolume = 0.7f;
    [SerializeField] private SoundEffectEntry[] _soundEffects;

    private readonly Dictionary<SoundEffect, SoundEffectEntry> _soundEffectLookup = new Dictionary<SoundEffect, SoundEffectEntry>();

    private AudioSource _musicSource;
    private AudioSource[] _sfxSources;
    private Coroutine _musicFadeCoroutine;
    private int _nextSfxSourceIndex;

    protected override bool PersistAcrossScenes => true;

    protected override void OnSingletonAwake()
    {
        CreateMusicSource();
        CreateSfxSources();
        BuildSoundEffectLookup();
    }

    public void HandleGameStateChanged(GameState newState)
    {
        switch (newState)
        {
            case GameState.MainMenu:
            case GameState.SaveMenu:
            case GameState.LevelSelection:
                PlayMusic(_menuMusic);
                break;
            case GameState.Playing:
            case GameState.Tutorial:
                PlayMusic(_gameplayMusic);
                break;
            case GameState.Victory:
                PlaySoundEffect(SoundEffect.Victory);
                break;
            case GameState.Defeat:
                PlaySoundEffect(SoundEffect.Defeat);
                break;
        }
    }

    public void PlayMusic(AudioClip musicClip)
    {
        if (musicClip == null || (_musicSource.clip == musicClip && _musicSource.isPlaying))
            return;

        if (_musicFadeCoroutine != null)
        {
            StopCoroutine(_musicFadeCoroutine);
        }

        _musicFadeCoroutine = StartCoroutine(CrossFadeMusicRoutine(musicClip));
    }

    public void PlaySoundEffect(SoundEffect effect)
    {
        if (!_soundEffectLookup.TryGetValue(effect, out SoundEffectEntry entry))
            return;

        if (entry.clips == null || entry.clips.Length == 0)
            return;

        AudioClip clip = entry.clips[Random.Range(0, entry.clips.Length)];

        if (clip == null)
            return;

        AudioSource source = _sfxSources[_nextSfxSourceIndex];
        _nextSfxSourceIndex = (_nextSfxSourceIndex + 1) % _sfxSources.Length;

        source.pitch = Random.Range(MinimumPitch, MaximumPitch);
        source.PlayOneShot(clip, entry.volume <= 0f ? 1f : entry.volume);
    }

    private void CreateMusicSource()
    {
        _musicSource = gameObject.AddComponent<AudioSource>();
        _musicSource.loop = true;
        _musicSource.playOnAwake = false;
        _musicSource.volume = 0f;
        _musicSource.outputAudioMixerGroup = _musicMixerGroup;
    }

    private void CreateSfxSources()
    {
        _sfxSources = new AudioSource[SfxSourceCount];

        for (int i = 0; i < SfxSourceCount; i++)
        {
            AudioSource source = gameObject.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.loop = false;
            source.outputAudioMixerGroup = _sfxMixerGroup;
            _sfxSources[i] = source;
        }
    }

    private void BuildSoundEffectLookup()
    {
        _soundEffectLookup.Clear();

        if (_soundEffects == null)
            return;

        foreach (SoundEffectEntry entry in _soundEffects)
        {
            _soundEffectLookup[entry.effect] = entry;
        }
    }

    private IEnumerator CrossFadeMusicRoutine(AudioClip nextClip)
    {
        float startVolume = _musicSource.volume;
        float elapsedSeconds = 0f;

        while (_musicSource.isPlaying && elapsedSeconds < _musicFadeSeconds)
        {
            elapsedSeconds += Time.unscaledDeltaTime;
            _musicSource.volume = Mathf.Lerp(startVolume, 0f, elapsedSeconds / _musicFadeSeconds);
            yield return null;
        }

        _musicSource.clip = nextClip;
        _musicSource.Play();

        elapsedSeconds = 0f;

        while (elapsedSeconds < _musicFadeSeconds)
        {
            elapsedSeconds += Time.unscaledDeltaTime;
            _musicSource.volume = Mathf.Lerp(0f, _musicVolume, elapsedSeconds / _musicFadeSeconds);
            yield return null;
        }

        _musicSource.volume = _musicVolume;
        _musicFadeCoroutine = null;
    }
}

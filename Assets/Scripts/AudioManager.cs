using UnityEngine;
using UnityEngine.SceneManagement;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Header("Audio Sources")]
    [SerializeField] private AudioSource musicSource;
    [SerializeField] private AudioSource sfxSource;

    [Header("Music Clips")]
    [SerializeField] private AudioClip menuMusic;
    [SerializeField] private AudioClip gameMusic;
    [SerializeField] private string menuSceneName = "MainMenu";
    [SerializeField] private string gameSceneName = "SpaceShooter2D";

    [Header("Gameplay SFX")]
    [SerializeField] private AudioClip shootClip;
    [SerializeField] private AudioClip explosionClip;
    [SerializeField] private AudioClip playerHitClip;
    [SerializeField] private AudioClip powerUpClip;
    [SerializeField] private AudioClip bombClip;
    [SerializeField] private AudioClip reloadClip;

    [Header("UI SFX")]
    [SerializeField] private AudioClip startGameClip;
    [SerializeField] private AudioClip uiClickClip;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void Start()
    {
        PlayMusicForScene(SceneManager.GetActiveScene().name);
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        PlayMusicForScene(scene.name);
    }

    private void PlayMusicForScene(string sceneName)
    {
        if (sceneName == menuSceneName) PlayMusic(menuMusic);
        else if (sceneName == gameSceneName) PlayMusic(gameMusic);
    }

    public void PlayMusic(AudioClip clip)
    {
        if (musicSource == null || clip == null) return;
        if (musicSource.clip == clip && musicSource.isPlaying) return;

        musicSource.clip = clip;
        musicSource.loop = true;
        musicSource.Play();
    }

    public void PlayShoot() => PlaySFX(shootClip, 0.5f);
    public void PlayExplosion() => PlaySFX(explosionClip, 0.8f);
    public void PlayPlayerHit() => PlaySFX(playerHitClip, 1f);
    public void PlayPowerUp() => PlaySFX(powerUpClip, 0.8f);
    public void PlayBomb() => PlaySFX(bombClip, 1f);
    public void PlayStartGame() => PlaySFX(startGameClip, 1f);
    public void PlayUIClick() => PlaySFX(uiClickClip, 0.8f);
    public void PlayReload() => PlaySFX(reloadClip, 0.9f);

    private void PlaySFX(AudioClip clip, float volume = 1f)
    {
        if (clip != null && sfxSource != null)
        {
            sfxSource.PlayOneShot(clip, volume);
        }
    }
}
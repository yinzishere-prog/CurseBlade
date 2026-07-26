using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Music")]
    [SerializeField]private AudioClip awakeningMusic;
    private AudioSource musicSource;

    [Header("Persisted Player Data")]
    public int savedCurrentHealth = -1;
    public int savedMaxHealth = 20;

    [Header("Scene Transition Settings")]
    [SerializeField] private CanvasGroup transitionCanvasGroup;
    [SerializeField] private float fadeDuration = 0.5f;

    private bool isTransitioning;

    // ---------------- UNITY LIFECYCLE ----------------

    private void Awake()
    {
        musicSource = GetComponent<AudioSource>();
        
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        InitializeTransitionCanvas();
    }

    private void Start()
    {
        InitializeTransitionCanvas();
    }

    // ---------------- INITIALIZE UI STATE ----------------

    private void InitializeTransitionCanvas()
    {
        if (transitionCanvasGroup == null) return;

        transitionCanvasGroup.alpha = 0f;
        transitionCanvasGroup.blocksRaycasts = false;
    }

    // ---------------- SCENE LOADER ----------------

    public void LoadSceneWithTransition(string sceneName)
    {
        if (isTransitioning) return;

        StartCoroutine(TransitionRoutine(sceneName));
    }

    public void ToAwakeningScene()
    {
        SavePlayerFromScene();
        LoadSceneWithTransition("Awakening");
        PlayAwakeningmusic();
    }
    
    public void ToDeathScene()
    {
        if (isTransitioning) return;

        LoadSceneWithTransition("DeathScene");
    }

    public void ToBossRoom()
    {
        SavePlayerFromScene();
        LoadSceneWithTransition("Boss");
    }

    public void ToForgottenSeal()
    {
        SavePlayerFromScene();
        LoadSceneWithTransition("ForgottenSeal");
    }

    public void ToBrokenShrine()
    {
        SavePlayerFromScene();
        LoadSceneWithTransition("BrokenShrine");
    }

    public void ToSilentHall()
    {
        SavePlayerFromScene();
        LoadSceneWithTransition("TheSilentHall");
    }

    // ---------------- SAVE SYSTEM ----------------

    public void SavePlayerData(Player player)
    {
        savedCurrentHealth = player.GetCurrentHealth();
        savedMaxHealth = player.GetMaxHealth();
    }

    private void SavePlayerFromScene()
    {
        Player activePlayer = FindObjectOfType<Player>();

        if (activePlayer != null)
        {
            SavePlayerData(activePlayer);
        }
    }

    // ---------------- TRANSITION ----------------

    private IEnumerator TransitionRoutine(string sceneName)
    {
        isTransitioning = true;

        if (transitionCanvasGroup == null)
        {
            SceneManager.LoadScene(sceneName);
            isTransitioning = false;
            yield break;
        }

        transitionCanvasGroup.blocksRaycasts = true;

        float t = 0f;

        // FADE OUT
        while (t < fadeDuration)
        {
            t += Time.deltaTime;
            transitionCanvasGroup.alpha = Mathf.Clamp01(t / fadeDuration);
            yield return null;
        }

        transitionCanvasGroup.alpha = 1f;

        AsyncOperation load = SceneManager.LoadSceneAsync(sceneName);

        while (!load.isDone)
        {
            yield return null;
        }

        yield return new WaitForSeconds(0.1f);

        // FADE IN
        t = fadeDuration;

        while (t > 0f)
        {
            t -= Time.deltaTime;
            transitionCanvasGroup.alpha = Mathf.Clamp01(t / fadeDuration);
            yield return null;
        }

        transitionCanvasGroup.alpha = 0f;
        transitionCanvasGroup.blocksRaycasts = false;

        isTransitioning = false;
    }

        // ---------------- MUSIC ----------------
        public void PlayAwakeningmusic(){
            if(musicSource == null){
                return;
            }

            if(musicSource.clip == awakeningMusic && musicSource.isPlaying){
                return;
            }

            musicSource.clip = awakeningMusic;
            musicSource.Play();
        }

        public void StopMusic(){
            musicSource.Stop();
        }
}
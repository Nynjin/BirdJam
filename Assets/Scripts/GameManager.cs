using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{

    private static GameManager instance = null;
    public static GameManager Instance => instance;

    private BirdController birdController;
    private int score;

    private Timer timer;
    [SerializeField]
    private float gameDuration = 60f;//Time in seconds

    [SerializeField]
    private int numberOfRessourcesToSpawn = 10;

    private Spawner[] spawners;
    private readonly List<Spawner> freeSpawners = new List<Spawner>();

    // Ressources still waiting to be picked up in the level
    private readonly List<GameObject> availableRessources = new List<GameObject>();
    public IReadOnlyList<GameObject> AvailableRessources => availableRessources;

    private TextMeshProUGUI timerUI;

    [SerializeField, Tooltip("Plays from the main menu until the bird is launched")]
    private AudioSource menuMusic;

    // False until the bird is launched for the first time
    public bool HasStarted { get; private set; }

    private bool _isLoading;
    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(this.gameObject);
            return;
        }
        else
        {
            instance = this;
        }
        DontDestroyOnLoad(this.gameObject);
        score = 0;
        SceneManager.sceneLoaded += PlayMenuMusic;
    }

    private void OnDestroy()
    {
        SceneManager.sceneLoaded -= PlayMenuMusic;
    }

    // Goes on without a cut when the level is started from the menu
    private void PlayMenuMusic(Scene scene, LoadSceneMode mode)
    {
        if ((scene.name == "MainMenu" || scene.name == "Level") && !menuMusic.isPlaying)
            menuMusic.Play();
    }

    // Start is called before the first frame update
    void Start()
    {
        birdController = GameObject.FindFirstObjectByType<BirdController>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void StartGame()
    {
        if (_isLoading)
            return;
        _isLoading = true;
        SceneManager.sceneLoaded += OnSceneLoaded;
        SceneManager.LoadSceneAsync(1);
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.name != "Level")
            return;
        _isLoading = false;
        Cursor.lockState = CursorLockMode.Locked;
        availableRessources.Clear();
        spawners = GameObject.FindObjectsOfType<Spawner>();
        for (int i = 0; i < numberOfRessourcesToSpawn; i++)
            SpawnRessource();

        timerUI = GameObject.FindGameObjectWithTag("TimerUI").GetComponent<TextMeshProUGUI>();
        timerUI.text = Mathf.FloorToInt(gameDuration).ToString();
        HasStarted = false;

        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    public void OnBirdLaunched()
    {
        // The bird is launched again after each crash, the timer keeps running
        if (HasStarted)
            return;
        HasStarted = true;

        menuMusic.Stop();
        LevelMusic levelMusic = FindAnyObjectByType<LevelMusic>();
        if (levelMusic != null)
            levelMusic.Play();

        // No timer when the level is played directly from the editor
        if (timerUI == null)
            return;
        timer = Timer.Register(gameDuration,
            onUpdate: OnTimerUpdate,
            onComplete: OnTimerCompleted);
    }

    public void AddPoints(int points)
    {
        score += points;
        SpawnRessource();
        Debug.Log("Actual Score: " + score);
    }

    public void SaveScores() 
    {
        int[] top10 = new int[10];

        for (int i = 0; i < top10.Length; i++)
        {
            if(score > PlayerPrefs.GetInt("Top" + i))
            {
                PlayerPrefs.SetInt("Top"+i, score);
                break;
            }
        }
    }

    public bool IsTopScore()
    {
        return score > PlayerPrefs.GetInt("Top0");
    }

    public int[] GetTopScores()
    {
        int[] top10 = new int[10];
        for (int i = 0; i < top10.Length; i++)
        {
            top10[i] = PlayerPrefs.GetInt("Top" + i);
        }
        return top10;
    }

    private void OnTimerCompleted()
    {
        Debug.Log("Game stop");
        Cursor.lockState = CursorLockMode.Confined;
        SceneManager.LoadScene(2);
    }

    private void OnTimerUpdate(float obj)
    {
        int timeLeft = Mathf.FloorToInt(gameDuration - obj);
        timerUI.text = timeLeft.ToString();
        if (timeLeft<=20)
            timerUI.color = Color.red;
    }
    public int GetScore() { 
        return score;
    }

    public void Replay()
    {
        score = 0;
        Cursor.lockState = CursorLockMode.Locked;
        StartGame();
    }

    public void ReturnToMenu()
    {
        score = 0;
        Cursor.lockState = CursorLockMode.Confined;
        SceneManager.LoadScene(0);
    }

    public void OnReturnToMenu()
    {
        if(SceneManager.GetActiveScene().name == "Level")
               ReturnToMenu();
    }

    public void OnRestart()
    {
        if (SceneManager.GetActiveScene().name == "Level")
            Replay();
    }

    public void SpawnRessource()
    {
        // Two ressources on the same spawner would look like a single one
        freeSpawners.Clear();
        foreach (Spawner spawner in spawners)
        {
            if (!IsOccupied(spawner))
                freeSpawners.Add(spawner);
        }

        Spawner chosen = freeSpawners.Count > 0
            ? freeSpawners[Random.Range(0, freeSpawners.Count)]
            : spawners[Random.Range(0, spawners.Length)];
        availableRessources.Add(chosen.SpwanItem());
    }

    private bool IsOccupied(Spawner spawner)
    {
        foreach (GameObject ressource in availableRessources)
        {
            if (ressource != null && (ressource.transform.position - spawner.transform.position).sqrMagnitude < 1f)
                return true;
        }
        return false;
    }

    public void OnRessourceGrabbed(GameObject ressource)
    {
        availableRessources.Remove(ressource);
    }
}

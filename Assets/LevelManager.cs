// Lesson – Step 3: loads levels in the order set in a LevelSequence asset.
// Put it on the GameSession prefab (next to GameSession), so it survives scene loads with it.
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelManager : MonoBehaviour
{
    public static LevelManager Instance { get; private set; }

    [Tooltip("The designer's list of levels (Assets > Create > Game > Level Sequence).")]
    public LevelSequence sequence;

    // Which level from the list we are on. -1 = the current scene is not in the list.
    public int CurrentIndex { get; private set; } = -1;

    private bool isLoading;

    private void Awake()
    {
        // GameSession already removed duplicate sessions, but stay safe
        // in case LevelManager is used on its own.
        if (Instance != null && Instance != this)
        {
            Destroy(this);
            return;
        }
        Instance = this;
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    // Called after every scene load, including the first scene when you press Play,
    // so you can start testing from any level.
    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        isLoading = false;
        UpdateCurrentIndex(scene);
    }

    private void UpdateCurrentIndex(Scene scene)
    {
        if (sequence == null)
        {
            Debug.LogError("LevelManager: no LevelSequence assigned.", this);
            return;
        }

        CurrentIndex = sequence.IndexOf(scene.path);
        if (CurrentIndex < 0)
        {
            Debug.LogWarning($"LevelManager: scene '{scene.name}' is not in the LevelSequence. 'Next level' will load the first level.", this);
        }
    }

    public void LoadNextLevel()
    {
        if (sequence == null || sequence.Count == 0)
        {
            Debug.LogError("LevelManager: the LevelSequence is empty.", this);
            return;
        }

        int next = CurrentIndex + 1;
        if (next >= sequence.Count)
        {
            if (!sequence.loopToFirstLevel)
            {
                Debug.Log("LevelManager: last level finished!");
                return;
            }
            next = 0;
        }
        LoadLevel(next);
    }

    public void ReloadCurrentLevel()
    {
        LoadLevel(Mathf.Max(CurrentIndex, 0));
    }

    public void LoadLevel(int index)
    {
        // Several colliders can touch the EndPoint in one frame, so load only once.
        if (isLoading)
        {
            return;
        }

        if (index < 0 || index >= sequence.Count)
        {
            Debug.LogError($"LevelManager: no level at index {index}.", this);
            return;
        }

        isLoading = true;
        // Single mode unloads the current scene. Objects in DontDestroyOnLoad stay.
        SceneManager.LoadScene(sequence.levels[index], LoadSceneMode.Single);
    }
}

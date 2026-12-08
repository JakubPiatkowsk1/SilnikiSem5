// Lesson – Step 3: DontDestroyOnLoad
//
// Put this on the ROOT of a "GameSession" prefab that holds everything that must
// survive a scene change: Player, UI Canvas, EventSystem, LevelManager.
//
// Drop the same prefab into EVERY level, so each level can be tested with Play.
// - Press Play in Level 2 -> that copy becomes the session.
// - Walk from Level 1 to Level 2 -> the Level 1 session already exists,
//   so the Level 2 copy removes itself in Awake.
using UnityEngine;

// Run Awake before every other script, so a duplicate is switched off
// before its children (UI, Player...) get their own Awake.
[DefaultExecutionOrder(-1000)]
public class GameSession : MonoBehaviour
{
    public static GameSession Instance { get; private set; }

    [Tooltip("The player object inside this prefab.")]
    public GameObject player;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            // We are a duplicate from the newly loaded scene.
            // Destroy happens at the end of the frame, so switch off now:
            // inactive objects get no Awake/Start/Update and Find() skips them.
            gameObject.SetActive(false);
            Destroy(gameObject);
            return;
        }

        Instance = this;

        // DontDestroyOnLoad works only on ROOT objects.
        // The object is moved to a special "DontDestroyOnLoad" scene
        // (look at the Hierarchy while the game runs).
        transform.SetParent(null);
        DontDestroyOnLoad(gameObject);
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }
}

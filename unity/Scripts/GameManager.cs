// GameManager.cs v1.0
// Changelog: Initial script for game state management, level loading, and state transitions.
using UnityEngine;
using System.IO;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Level Management")]
    public int currentLevelId = 1;
    private string levelFileDirectory = "Levels"; // Should be in a Resources folder

    // --- Add references to other managers ---
    // public UIManager uiManager;
    // public AudioManager audioManager;
    public PlayerController player;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        LoadLevel(currentLevelId);
    }

    public void LoadLevel(int levelId)
    {
        // --- Clear existing level objects ---
        // (Implementation depends on how you instantiate level objects)

        string path = Path.Combine(levelFileDirectory, $"level_{levelId:D3}");
        TextAsset jsonFile = Resources.Load<TextAsset>(path);

        if (jsonFile == null)
        {
            Debug.LogError($"Level file not found at: Resources/{path}.json");
            return;
        }

        // --- Parse JSON and instantiate level objects ---
        // LevelData levelData = JsonUtility.FromJson<LevelData>(jsonFile.text);
        // foreach (var objData in levelData.game_objects) {
        //     InstantiateObject(objData);
        // }

        Debug.Log($"Level {levelId} loaded.");
        // uiManager.UpdateLevelText(levelId);
    }

    public void PlayerFailed()
    {
        Debug.Log("Player failed the level.");
        // audioManager.PlaySound("PLAYER_FAILURE");
        // player.Die(); // Optional: trigger death animation before restart

        // Restart after a short delay to allow sound to play
        Invoke(nameof(RestartLevel), 0.5f); // 500ms delay
    }

    public void PlayerSucceeded()
    {
        Debug.Log("Player completed the level!");
        // audioManager.PlaySound("LEVEL_SUCCESS");

        // --- Load next level ---
        // Get next_level_id from the current level's data
        // LoadLevel(nextLevelId);
    }

    public void RestartLevel()
    {
        Debug.Log("Restarting level.");
        // Reload the current scene or reset player position and level state
        UnityEngine.SceneManagement.SceneManager.LoadScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex);
    }

    // --- Placeholder for a LevelData structure ---
    // [System.Serializable]
    // public class LevelData { ... }
}
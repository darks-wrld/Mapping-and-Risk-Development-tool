// TrapController.cs v1.0
// Changelog: Initial script to handle generic trap and trigger logic.
using UnityEngine;

public class TrapController : MonoBehaviour
{
    // --- This data would be populated from the level's JSON file ---
    public TriggerData[] triggers;

    [Header("State")]
    public bool isHidden; // Example property

    void Start()
    {
        if (isHidden)
        {
            gameObject.SetActive(false);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            ProcessTriggers("ON_PLAYER_COLLISION_ENTER");
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            ProcessTriggers("ON_PLAYER_COLLISION_ENTER");
        }
    }

    // This would be called by a proximity checker script
    public void OnPlayerProximity()
    {
        ProcessTriggers("ON_PLAYER_PROXIMITY");
    }

    private void ProcessTriggers(string eventType)
    {
        foreach (var trigger in triggers)
        {
            if (trigger.eventType == eventType)
            {
                // Find the target object if specified, otherwise target self
                GameObject target = (trigger.targetId == gameObject.name || string.IsNullOrEmpty(trigger.targetId))
                    ? gameObject
                    : GameObject.Find(trigger.targetId);

                if (target != null)
                {
                    // Execute the action after a delay
                    Invoke(nameof(ExecuteAction), trigger.delayMs / 1000f);
                }
            }
        }
    }

    private void ExecuteAction()
    {
        // This is a simplified version. A real implementation might use a dictionary or a switch statement.
        string action = triggers[0].action; // Assuming one action for simplicity here

        Debug.Log($"Executing action '{action}' on {gameObject.name}");

        if (action == "DISAPPEAR")
        {
            gameObject.SetActive(false);
        }
        else if (action == "APPEAR")
        {
            gameObject.SetActive(true);
            // Optional: Play an alert sound
            // AudioManager.Instance.PlaySound("SPECIAL_ALERT");
        }
        else if (action == "KILL_PLAYER")
        {
            // GameManager.Instance.PlayerFailed();
        }
        // ... add other actions like REVERSE_GRAVITY, etc.
    }
}

// --- Helper class to hold trigger data from JSON ---
// This would ideally be in its own file and match the JSON structure.
[System.Serializable]
public class TriggerData
{
    public string eventType; // e.g., "ON_PLAYER_COLLISION_ENTER"
    public string action;    // e.g., "DISAPPEAR"
    public string targetId;
    public float delayMs;
}
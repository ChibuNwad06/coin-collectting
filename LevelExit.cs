using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelExit : MonoBehaviour
{
    [SerializeField] private GameObject[] enemiesToDefeat;
    [SerializeField] private string nextSceneName;
    // NEW: Victory message
    [SerializeField] private GameObject levelCompleteText;

    private bool levelCompleted = false;
    void LoadNext()
    {
        SceneManager.LoadScene(nextSceneName);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (levelCompleted)
            return;

        // Only the player can activate the exit
        if (other.GetComponentInParent<PlayerMovement>() == null)
            return;

        // Make sure enemies have been assigned
        if (enemiesToDefeat.Length == 0)
        {
            Debug.LogWarning("No enemies assigned to LevelExit!");
            return;
        }

        // Check whether every enemy is defeated
        foreach (GameObject enemy in enemiesToDefeat)
        {
            if (enemy == null || enemy.activeInHierarchy)
            {
                Debug.Log("Defeat all enemies before exiting!");
                return;
            }
        }

        // Complete the level
        levelCompleted = true;

        Debug.Log("LEVEL 1 COMPLETE!");

        // NEW: Show victory message
        if (levelCompleteText != null)
        {
            levelCompleteText.SetActive(true);
        }
        if (!string.IsNullOrEmpty(nextSceneName))
            Invoke(nameof(LoadNext), 2f);
    }
}
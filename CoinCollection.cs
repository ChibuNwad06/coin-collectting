using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

public class CoinCollection : MonoBehaviour
{
    public int pointsPerCoin = 10;
    public AudioClip pickupSound;

    int score;
    int coinsRemaining;
    bool won;
    GUIStyle hud;
    GUIStyle bigText;

    void Start()
    {
        coinsRemaining = GameObject.FindGameObjectsWithTag("Coin").Length;
    }

    void Update()
    {
        // R to restart after winning
        if (won && Keyboard.current.rKey.wasPressedThisFrame)
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Coin")) return;

        score += pointsPerCoin;
        coinsRemaining--;
        Destroy(other.gameObject);

        AudioSource.PlayClipAtPoint(pickupSound, Camera.main.transform.position);

        if (coinsRemaining == 0)
        {
            won = true;
            Time.timeScale = 0f;
        }
    }

    void OnGUI()
    {
        // build styles once, not every frame
        if (hud == null)
        {
            hud = new GUIStyle(GUI.skin.label) { fontSize = 28, alignment = TextAnchor.UpperRight };
            bigText = new GUIStyle(hud) { fontSize = 56, alignment = TextAnchor.MiddleCenter };
        }

        GUI.Label(new Rect(Screen.width - 320, 20, 300, 40), "Score: " + score, hud);
        GUI.Label(new Rect(Screen.width - 320, 60, 300, 40), "Left: " + coinsRemaining, hud);

        if (won)
            GUI.Label(new Rect(0, 0, Screen.width, Screen.height), "LEVEL COMPLETE!\nPress R", bigText);
    }
}

using UnityEngine;
using UnityEngine.SceneManagement;

public class next_level : MonoBehaviour
{
    public void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player")) {
            int currentLevel = SceneManager.GetActiveScene().buildIndex;

            SceneManager.LoadScene(currentLevel + 1);
        }
    }
}



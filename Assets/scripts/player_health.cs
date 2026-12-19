using UnityEngine;
using UnityEngine.SceneManagement;

public class player_health : MonoBehaviour
{
    public int health = 3;

    private bool isDeath;
    private Animator animator;

    public GameObject panelReiniciar;


    void Start()
    {
        animator = GetComponent<Animator>();
    }

    public void TakeDamage(int damage)
    {
        if (isDeath) {
            return;
        }

        health -= damage;

        Debug.Log("Health: " + health);

        if (health <= 0) {
            isDeath = true;
            animator.SetTrigger("Death");

            GetComponent<Rigidbody2D>().linearVelocity                 = Vector2.zero;
            GetComponent<player_movement>().enabled                     = false;
            GetComponent<UnityEngine.InputSystem.PlayerInput>().enabled = false;

            panelReiniciar.SetActive(true);
        }
        else {
            animator.SetTrigger("Hurt");
        }
    }

    public void ReiniciarNivel() {
        int currentLevel = SceneManager.GetActiveScene().buildIndex;
        SceneManager.LoadScene(currentLevel);
        panelReiniciar.SetActive(false);
    }
}

using UnityEngine;

public class damage_zone : MonoBehaviour
{
    public int damage = 1;

    public void OnTriggerEnter2D(Collider2D other)
    {
        player_health player = other.GetComponent<player_health>();

        if (player != null) {
            player.TakeDamage(damage);
        }
    }
}

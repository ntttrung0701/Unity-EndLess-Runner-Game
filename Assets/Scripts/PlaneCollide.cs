using UnityEngine;

public class PlaneCollide : MonoBehaviour
{
    private GameObject player;
    private bool hasExploded = false; // Ensure explosion happens only once
    public GameObject explosionPrefab;
    public static bool isPlayerCollided = false;

    private void Awake()
    {
        // Reference to the Player
        player = GameObject.FindGameObjectWithTag("Player");
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Destroy obstacle if it hits the Border
        if (collision.tag == "Border")
        {
            Destroy(this.gameObject);
        }

        // Handle collision with Player
        if (collision.CompareTag("Player") && !hasExploded && GameManager.Instance.isPlaying && Health.instance.canCollide)
        {
            isPlayerCollided = true;
            hasExploded = true;

            // Trigger explosion at the player's position
            GameObject explosion = Instantiate(explosionPrefab, player.transform.position, Quaternion.identity);

            // Play death sound
            Controller controller = player.GetComponent<Controller>();
            if (controller != null)
            {
                controller.PlayDeathSound();
            }

            // Take damage and respawn player if there are lives left
            Health.instance.TakeDamage();

            // Destroy obstacle after collision
            Destroy(gameObject);
        }
    }
}

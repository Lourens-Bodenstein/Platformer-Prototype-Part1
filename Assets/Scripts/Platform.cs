using UnityEngine;

public class Platform : MonoBehaviour
{
    private void OnCollisionEnter2D(Collision2D collision)
    {
        // Check if what hit us is the Player
        if (collision.gameObject.CompareTag("Player"))
        {
            // Make the player a child so they move with the platform
            collision.transform.SetParent(transform);
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            // Remove the player from the platform when they jump/walk off
            collision.transform.SetParent(null);
        }
    }
}

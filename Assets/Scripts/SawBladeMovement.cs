using UnityEngine;

public class SawBladeMovement : MonoBehaviour
{
    public Transform[] waypoints;
    public float speed = 2f;
    private int currentPointIndex = 0;

    void Update()
    {
        // Move towards the current target waypoint
        transform.position = Vector2.MoveTowards(transform.position, waypoints[currentPointIndex].position, speed * Time.deltaTime);

        // Check if the saw has reached the waypoint
        if (Vector2.Distance(transform.position, waypoints[currentPointIndex].position) < 0.1f)
        {
            // Switch to the next waypoint
            currentPointIndex++;
            if (currentPointIndex >= waypoints.Length)
            {
                currentPointIndex = 0; // Loop back to the first point
            }
        }
    }
}

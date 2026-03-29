using UnityEngine;

public class PipeMove : MonoBehaviour
{
    public float speed = 3f; // Same speed as your Ground speed

    void Update()
    {
        // If Game Over, stop moving
        if (Time.timeScale == 0) return;

        // Move Left
        transform.position += Vector3.left * speed * Time.deltaTime;

        // Clean up: If pipe goes way off screen to the left (-10), delete it
        if (transform.position.x < -15)
        {
            Destroy(gameObject);
        }
    }
}
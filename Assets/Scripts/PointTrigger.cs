using UnityEngine;

public class PointTrigger : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Check if the object passing through has the "Player" tag
        if (collision.CompareTag("Player"))
        {
            Debug.Log("Score!"); // Debug message to prove it works
            GameManager.instance.AddScore();
        }
    }
}
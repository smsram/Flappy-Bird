using UnityEngine;
using UnityEngine.InputSystem;

public class BirdScript : MonoBehaviour
{
    [Header("Adjust These in Inspector")]
    public float jumpStrength = 8f; 
    public float topBoundary = 4.5f; // NEW: The maximum height the bird can fly (Ceiling)

    private Rigidbody2D rb;
    private bool isDead = false; 

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        if (Time.timeScale == 0 || isDead) return;

        // --- INPUT ---
        // Only allow jump if we are below the ceiling
        if (Mouse.current.leftButton.wasPressedThisFrame || Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            if (transform.position.y < topBoundary) // Check height before jumping
            {
                Jump();
            }
        }

        // --- CEILING CLAMP (The Fix) ---
        // If physics pushed the bird too high, force it back down
        if (transform.position.y > topBoundary)
        {
            transform.position = new Vector3(transform.position.x, topBoundary, 0);
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0); // Stop upward speed instantly
        }

        // --- ROTATION ---
        if (rb.linearVelocity.y > 0.1f)
        {
            transform.rotation = Quaternion.Euler(0, 0, 30);
        }
        else
        {
            float targetAngle = Mathf.Lerp(0, -90, -rb.linearVelocity.y / 8f);
            transform.rotation = Quaternion.Euler(0, 0, targetAngle);
        }
    }

    void Jump()
    {
        rb.linearVelocity = Vector2.zero; 
        rb.linearVelocity = Vector2.up * jumpStrength;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (isDead) return;
        
        isDead = true;

        if (GameManager.instance != null)
        {
            GameManager.instance.GameOver();
        }
        else
        {
            Debug.LogError("GameManager not found!");
            Time.timeScale = 0; 
        }
    }
}
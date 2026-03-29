using UnityEngine;

public class ScrollTexture : MonoBehaviour
{
    public float speed = 0.5f;
    private Renderer rend;

    void Start()
    {
        rend = GetComponent<Renderer>();
    }

    void Update()
    {
        // This calculates the new offset based on time and speed
        float offset = Time.time * speed;
        
        // This moves the texture image itself
        rend.material.mainTextureOffset = new Vector2(offset, 0);
    }
}
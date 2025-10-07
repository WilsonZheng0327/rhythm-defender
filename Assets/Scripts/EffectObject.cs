using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EffectObject : MonoBehaviour
{
    public float lifetime = 1.5f;
    public Vector2 initialVelocity = new Vector2(-1f, 2f); // Top-left direction
    public float decelerationRate = 3f; // How quickly it slows down

    private Vector2 currentVelocity;
    private float elapsedTime = 0f;
    private SpriteRenderer spriteRenderer;
    private Color initialColor;
    
    // Start is called before the first frame update
    void Start()
    {
        currentVelocity = initialVelocity;
        spriteRenderer = GetComponent<SpriteRenderer>();
        
        if (spriteRenderer == null)
        {
            // If no SpriteRenderer found, check for child sprites
            spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        }
        
        if (spriteRenderer != null)
        {
            initialColor = spriteRenderer.color;
        }
        
        Destroy(gameObject, lifetime);
    }

    // Update is called once per frame
    void Update()
    {
        elapsedTime += Time.deltaTime;
        float lifetimeProgress = elapsedTime / lifetime;
        
        // Calculate deceleration factor (decreases over time)
        float decelerationFactor = Mathf.Max(0, 1 - lifetimeProgress * decelerationRate);
        
        // Apply decelerated velocity to position
        transform.position += new Vector3(
            currentVelocity.x * decelerationFactor * Time.deltaTime,
            currentVelocity.y * decelerationFactor * Time.deltaTime,
            0
        );
        
        // Handle fade out effect
        // Calculate alpha based on remaining lifetime
        float alpha = initialColor.a * (1 - lifetimeProgress);
        
        // Apply new alpha to sprite
        Color newColor = initialColor;
        newColor.a = alpha;
        spriteRenderer.color = newColor;
    }
}
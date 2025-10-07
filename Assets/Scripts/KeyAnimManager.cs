using UnityEngine;

public class KeyAnimSwitcher : MonoBehaviour
{
    public KeyCode keyToWatch = KeyCode.Q; // Key to listen for
    public Sprite defaultSprite;
    public Sprite pressedSprite;

    private SpriteRenderer spriteRenderer;

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer == null)
        {
            Debug.LogError("KeySpriteSwitcher: No SpriteRenderer found!");
        }

        spriteRenderer.sprite = defaultSprite;
    }

    void Update()
    {
        if (Input.GetKeyDown(keyToWatch))
        {
            spriteRenderer.sprite = pressedSprite;
        }
        else if (Input.GetKeyUp(keyToWatch))
        {
            spriteRenderer.sprite = defaultSprite;
        }
    }
}

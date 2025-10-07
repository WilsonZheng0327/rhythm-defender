using UnityEngine;

public class Teleport : MonoBehaviour
{
    public Transform teleportTarget; // Assign in Inspector
    public KeyCode interactKey = KeyCode.E; // Or whatever your interaction key is
    private bool playerInRange = false;
    private Transform player;
    public GameObject ePrompt;
    public AudioSource teleportSFX;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = true;
            player = other.transform;
            if (ePrompt != null) {
                ePrompt.SetActive(true);
            }
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = false;
            player = null;
        }
        if (ePrompt != null)
        {
            ePrompt.SetActive(false);
        }
    }

    void Update()
    {
        if (playerInRange && Input.GetKeyDown(interactKey))
        {
            if (teleportSFX != null)
            {
                teleportSFX.Play();
            }
            player.position = teleportTarget.position;
        }
    }
}

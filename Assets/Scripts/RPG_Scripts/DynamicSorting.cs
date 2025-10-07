using UnityEngine;
using UnityEngine.Rendering; // For SortingGroup

public class DynamicTileSorting : MonoBehaviour
{
    public Transform playerTransform; // Assign the player's transform in Inspector
    private SortingGroup sortingGroup;

    // Offset to fine-tune sorting order difference
    public int orderOffset = 0;

    void Start()
    {
        sortingGroup = GetComponent<SortingGroup>();

        if (playerTransform == null)
        {
            Debug.LogError("Player Transform is not assigned!");
        }
    }

    void LateUpdate()
    {
        if (playerTransform == null) return;

        // Compare Y position between tile and player
        float playerY = playerTransform.position.y;
        float tileY = transform.position.y;

        int sortingOrder;

        if (tileY > playerY)
        {
            // Tile is higher than player, render behind
            sortingOrder = 0; // One step behind
        }
        else
        {
            // Tile is lower than or at the same level as player, render in front
            sortingOrder = 10; // One step in front
        }

        // Optional fine-tune offset
        sortingGroup.sortingOrder = sortingOrder + orderOffset;
    }
}

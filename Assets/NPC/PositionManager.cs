using UnityEngine;
using UnityEngine.SceneManagement;

public class PositionManager : MonoBehaviour
{
    public static bool shouldRestorePosition = false;
    public static Vector3 positionToRestore;
    
    public GameObject player;
    
    private void Start()
    {
        if (shouldRestorePosition)
        {
            shouldRestorePosition = false;
            
            player = GameObject.FindGameObjectWithTag("Player");
            player.transform.position = positionToRestore;
        }
    }
    
    public void SavePlayerPosition()
    {
        player = GameObject.FindGameObjectWithTag("Player");

        positionToRestore = player.transform.position;
        shouldRestorePosition = true;
    }
}
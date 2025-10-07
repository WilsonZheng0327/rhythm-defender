using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class SceneTransitionManager : MonoBehaviour
{
    public static SceneTransitionManager instance;

    public static string previousScene = "";
    public static string targetNpcId = "";
    public static bool returningFromScene = false;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void LoadBattleScene(string battleSceneName, string npcIdToReturnTo)
    {
        previousScene = SceneManager.GetActiveScene().name;
        targetNpcId = npcIdToReturnTo;
        returningFromScene = true;

        SceneManager.LoadScene(battleSceneName, LoadSceneMode.Single);
    }

    public void ReturnFromBattle(string sceneToReturnTo)
    {
        returningFromScene = true;
        SceneManager.LoadScene(sceneToReturnTo, LoadSceneMode.Single);
    }

    public void LoadSimpleScene(string sceneToLoad)
    {
        PositionManager positionManager = FindObjectOfType<PositionManager>();
        if (positionManager != null)
        {
            positionManager.SavePlayerPosition();
        }

        SceneManager.LoadScene(sceneToLoad, LoadSceneMode.Single);
    }

    public void LoadSimpleScene_Default()
    {
        LoadSimpleScene("RhythmGame");
    }
}

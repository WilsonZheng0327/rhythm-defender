using UnityEngine;

public class DialogueVariableManager : MonoBehaviour
{
    public static DialogueVariableManager Instance { get; private set; }

    public bool finishB2 = false;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }
}
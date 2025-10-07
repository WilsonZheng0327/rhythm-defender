using System.Collections.Generic;
using UnityEngine;
using DialogueEditor;
using UnityEngine.SceneManagement;
using System.Collections;

public class QuestManager : MonoBehaviour
{
    public static QuestManager Instance;
    private ConversationManager dialogueManager; // Added this declaration
    private HashSet<string> hiddenNPCs = new();

    [System.Serializable]
    public class DialogueStage
    {
        public int questStage;
        public NPCConversation conversation;
    }

    [System.Serializable]
    public class NPCDialogueData
    {
        public string npcName;
        public List<DialogueStage> dialogueStages;
    }

    public List<NPCDialogueData> allNPCDialogues;

    private Dictionary<string, int> npcQuestProgress = new();

    private HashSet<string> unlockedNPCs = new();

    public void UnlockNPCDialogue(string npcName)
    {
        if (!unlockedNPCs.Contains(npcName))
            unlockedNPCs.Add(npcName);
    }
    public void LockNPCDialogue(string npcName)
    {
        if (unlockedNPCs.Contains(npcName))
            unlockedNPCs.Remove(npcName);
    }

    public bool IsNPCUnlocked(string npcName)
    {
        return unlockedNPCs.Contains(npcName);
    }
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            UnlockNPCDialogue("Headman");
            UnlockNPCDialogue("Huntress");
            
            hiddenNPCs.Add("Cadenzar");
        }
        else
        {
            Destroy(gameObject);
        }
    }
    
    private void Start()
    {
        dialogueManager = ConversationManager.Instance;

        // foreach (var npcName in hiddenNPCs)
        // {
        //     HideNPC(npcName);
        // }
    }
    
    private void Update() 
    {
        if (npcQuestProgress.ContainsKey("Huntress") && npcQuestProgress["Huntress"] == 1) 
        {
            if (dialogueManager != null)
            {
                dialogueManager.SetBool("finishB2", true);
            }
        }
    }

    public NPCConversation GetConversationForNPC(string npcName)
    {
        if (!npcQuestProgress.ContainsKey(npcName))
            npcQuestProgress[npcName] = 0;

        int currentStage = npcQuestProgress[npcName];

        foreach (var npcData in allNPCDialogues)
        {
            if (npcData.npcName == npcName)
            {
                foreach (var stage in npcData.dialogueStages)
                {
                    if (stage.questStage == currentStage)
                    {
                        if (stage.conversation != null)
                            return stage.conversation;
                        else
                            return null;
                    }
                }

                Debug.LogWarning($"[QuestManager] No conversation for {npcName} at stage {currentStage}.");
                return null;
            }
        }

        Debug.LogError($"[QuestManager] NPC {npcName} not found in allNPCDialogues.");
        return null;
    }

    public void AdvanceQuest(string npcName)
    {
        if (!npcQuestProgress.ContainsKey(npcName))
            npcQuestProgress[npcName] = 0;

        npcQuestProgress[npcName]++;
        
        if (npcName == "Headman" && npcQuestProgress[npcName] == 1)
        {
            GameSettings.selectedSongFile = "tutorial.csv";
            GameSettings.songBackgroundID = 0;
        } else if (npcName == "Ainz" && npcQuestProgress[npcName] == 1)
        {
            GameSettings.selectedSongFile = "requiem.csv";
            GameSettings.songBackgroundID = 2;
        } else if (npcName == "Huntress" && npcQuestProgress[npcName] == 1)
        {
            GameSettings.selectedSongFile = "codex.csv";
            GameSettings.songBackgroundID = 3;
        } else if (npcName == "Ainz" && npcQuestProgress[npcName] == 3)
        {
            GameSettings.selectedSongFile = "vanguard.csv";
            GameSettings.songBackgroundID = 2;
        } else if (npcName == "Ainz" && npcQuestProgress[npcName] == 5)
        {
            GameSettings.selectedSongFile = "herald.csv";
            GameSettings.songBackgroundID = 1;
        }
    }
    public void SetNpcToAutoTalkTo(string npcName)
    {
        SceneTransitionManager.targetNpcId = npcName;
    }

    public void SetQuestStage(string npcName, int stage)
    {
        npcQuestProgress[npcName] = stage;
    }

    public int GetQuestStage(string npcName)
    {
        if (!npcQuestProgress.ContainsKey(npcName))
            npcQuestProgress[npcName] = 0;

        return npcQuestProgress[npcName];
    }
    public void SetQuestStage(string npcName)
    {
        if (!npcQuestProgress.ContainsKey(npcName))
            npcQuestProgress[npcName] = 0;

        npcQuestProgress[npcName] = 7;
    }

    public void HideNPC(string npcName)
    {
        GameObject npcParent = GameObject.Find("NPC");
        if (npcParent == null)
        {
            return;
        }
        
        Transform npcTransform = npcParent.transform.Find(npcName);
        if (npcTransform == null)
        {
            return;
        }
        
        npcTransform.gameObject.SetActive(false);
        
        if (!hiddenNPCs.Contains(npcName))
            hiddenNPCs.Add(npcName);
    }

    public void ShowNPC(string npcName)
    {
        GameObject npcParent = GameObject.Find("NPC");
        if (npcParent == null)
        {
            return;
        }
        
        Transform npcTransform = npcParent.transform.Find(npcName);
        if (npcTransform == null)
        {
            return;
        }
        
        npcTransform.gameObject.SetActive(true);
        
        if (hiddenNPCs.Contains(npcName))
            hiddenNPCs.Remove(npcName);
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        StartCoroutine(SetupNPCsAfterSceneLoad());
    }

    private IEnumerator SetupNPCsAfterSceneLoad()
    {
        yield return null;
    
        if (!hiddenNPCs.Contains("Cadenzar"))
        {
            ShowNPC("Cadenzar");
        }
        else
        {
            HideNPC("Cadenzar");
        }
        
        foreach (var npcName in hiddenNPCs)
        {
            HideNPC(npcName);
        }
    }

}
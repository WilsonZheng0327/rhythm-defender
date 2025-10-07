using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI; 
using TMPro; 

public class NPC : MonoBehaviour
{
    public GameObject dialoguePanel;
    public TextMeshProUGUI dialogueText;
    public Sprite npcPortrait;
    public GameObject continueArrow; // Reference to the arrow indicator
    public string[] dialogue;
    [SerializeField] private AudioClip interactionSound;
    [SerializeField] private AudioClip typingSound;
    [SerializeField] private int playFrequency = 5;
    private int index;
    private bool isTyping = false;

    public float wordSpeed;
    public bool playerIsClose;
    
    // Add a static reference to track which NPC is currently active
    private static NPC currentlyTalking = null;
    
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.E) && playerIsClose)
        {
            // If player is already talking to another NPC, end that conversation first
            if (currentlyTalking != null && currentlyTalking != this)
            {
                currentlyTalking.zeroText();
            }
            
            if (dialoguePanel.activeInHierarchy && currentlyTalking == this)
            {
                zeroText();
            }
            else
            {
                if (interactionSound != null)
                    SoundManager.instance.PlaySound(interactionSound);
                
                // Set this NPC as the currently talking one
                currentlyTalking = this;
                
                dialoguePanel.SetActive(true);
                
                // Find the portrait image in the dialogue panel and set it to this NPC's portrait
                Image portraitImage = dialoguePanel.transform.Find("Image").GetComponent<Image>();
                if (portraitImage != null && npcPortrait != null)
                {
                    portraitImage.sprite = npcPortrait;
                }
                
                index = 0;
                StopAllCoroutines();
                StartCoroutine(Typing());
            }
        }

        // Check for space bar OR mouse click to continue dialogue
        if ((Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(0)) && 
            dialoguePanel.activeInHierarchy && currentlyTalking == this)
        {
            if (isTyping)
            {
                // If text is still typing, complete it immediately
                StopAllCoroutines();
                dialogueText.text = dialogue[index];
                isTyping = false;
                
                // Show continue arrow when text is completed
                if (continueArrow != null)
                    continueArrow.SetActive(true);
            }
            else
            {
                // If text is fully displayed, go to next line
                NextLine();
            }
        }
    }

    public void zeroText()
    {
        StopAllCoroutines();
        dialogueText.text = "";
        index = 0;
        dialoguePanel.SetActive(false);
        isTyping = false;
        
        // Hide the continue arrow
        if (continueArrow != null)
            continueArrow.SetActive(false);
        
        // Clear the current talking reference if it's this NPC
        if (currentlyTalking == this)
            currentlyTalking = null;
    }

    IEnumerator Typing()
    {
        dialogueText.text = ""; 
        isTyping = true;
        
        // Hide arrow while typing
        if (continueArrow != null)
            continueArrow.SetActive(false);
        
        foreach(char letter in dialogue[index].ToCharArray())
        {
            dialogueText.text += letter;
            
            if (typingSound != null && Random.Range(0, playFrequency) == 0)
            {
                SoundManager.instance.PlaySound(typingSound);
            }
            
            yield return new WaitForSeconds(wordSpeed);
        }
        
        isTyping = false;
        
        // Show continue arrow when text is completed
        if (continueArrow != null)
            continueArrow.SetActive(true);
    }

    public void NextLine()
    {
        if (index < dialogue.Length - 1)
        {
            index++;
            StopAllCoroutines();
            StartCoroutine(Typing());
        }
        else 
        {
            zeroText();
        }
    }
    
    private void OnTriggerEnter2D(Collider2D other) 
    {
        if (other.CompareTag("Player")) 
        {
            playerIsClose = true;
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerIsClose = false;
            
            // Only reset dialogue if this is the active NPC
            if (currentlyTalking == this)
            {
                zeroText();
            }
        }
    }
}
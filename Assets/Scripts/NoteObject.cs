using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NoteObject : NoteParentObj
{
    [Header("Pressing Related")]
    public int laneIndex;
    public bool earlyMiss = false;
    public bool withinHoldNote = false;
    public bool canBePressed;
    private bool wasPressed = false;
    public KeyCode keyToPress;
    
    [Header("Rating Thresholds")]
    public float badThreshold;
    public float goodThreshold;
    public float perfectThreshold;

    [Header("Sprite")]
    public Sprite missedNoteSprite;

    // Update is called once per frame
    void Update()
    {
        // if (Input.GetKeyDown(keyToPress))
        // {

        // }
    }

    public bool TryHitNote()
    {
        if (canBePressed && !earlyMiss)
        {
            gameObject.SetActive(false); 
            wasPressed = true;

            float hitDiff = transform.position.x - GameManager.instance.rhythmButtons_x;

            Debug.Log(hitDiff);

            if (hitDiff <= perfectThreshold)
                GameManager.instance.PerfectHit(laneIndex);
            else if (hitDiff <= goodThreshold)
                GameManager.instance.GoodHit(laneIndex);
            else   
                GameManager.instance.BadHit(laneIndex);

            return true;
        }
        return false;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "Activator")
        {
            canBePressed = true;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.tag == "Activator")
        {
            canBePressed = false;

            if (!wasPressed && gameObject.activeInHierarchy && !earlyMiss)
            {
                GameManager.instance.NoteMissed(laneIndex, 0, transform, !earlyMiss);
                // Note: The dequeue now happens in NoteMissed
            }
        }
    }
}

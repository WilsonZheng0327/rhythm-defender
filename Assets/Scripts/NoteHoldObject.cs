using System;
using UnityEngine;

public class NoteHoldObject : NoteParentObj
{
    [Header("Pressing Related")]
    
    public int laneIndex;
    public bool canBePressed;
    public KeyCode keyToPress;

    [Header("Hold Note Properties")]
    public float timePerBeat;
    public float holdDuration;
    public float requiredHoldTime;
    public bool isHolding { get; private set; } = false;
    private float holdStartTime;        // when the player starts holding
    private float requiredHoldEndTime;  // earliest supposed time to stop
    private float actualHoldEndTime; 
    public bool earlyMiss = false;

    [Header("Rating Thresholds")]
    public float badThreshold;
    public float goodThreshold;
    public float perfectThreshold;
    private int maxRating = 3;          // initial accuracy will cap rating

    [Header("Sprite Related")]
    public Sprite holdingNoteSprite;
    public Sprite missedNoteSprite;
    public Sprite missedMiddleSprite;   // NOT USED right now, just changing colors

    [Header("Holding VFX")]
    public GameObject holdingVFXPrefab;
    public GameObject holdingVFXObj;
    public GameObject holdingMiddleEffect;

    [Header("Children References")]
    public Transform start;
    public Transform middle;
    public Transform end;

    private Transform particleObj;
    private ParticleSystem particles;
    private ParticleSystem.MainModule mainModule;
    private ParticleSystem.ShapeModule shapeModule;
    private ParticleSystem.EmissionModule emmisionModule;

    private SpriteRenderer startRenderer;
    private SpriteRenderer middleRenderer;
    private SpriteRenderer endRenderer;
    private float holdProgress = 0f;

    private void Start()
    {
        startRenderer = start.GetComponent<SpriteRenderer>();
        middleRenderer = middle.GetComponent<SpriteRenderer>();
        endRenderer = end.GetComponent<SpriteRenderer>();

        particleObj = middle.Find("ParticleSystem");
        holdingMiddleEffect = particleObj.gameObject;
        particles = particleObj.GetComponent<ParticleSystem>();
    }

    private void Update()
    {
        // if (Input.GetKeyDown(keyToPress) && canBePressed && !isHolding)
        //     StartHolding();
        
        if ((Input.GetKeyUp(keyToPress) && isHolding) || 
            !GameManager.instance.startPlaying)
            StopHolding();

        if (isHolding)
        {
            holdProgress = Mathf.Clamp01((Time.time - holdStartTime) / (holdDuration * timePerBeat));

            UpdateNoteShrinking();
        }
    }

    public bool TryStartHolding()
    {
        if (canBePressed && !isHolding)
        {
            StartHolding();
            return true;
        }
        return false;
    }

    private void StartHolding()
    {
        isHolding = true;
        holdStartTime = Time.time;
        requiredHoldEndTime = holdStartTime + holdDuration * timePerBeat;

        // Debug.Log(holdStartTime);
        // Debug.Log(requiredHoldEndTime);

        holdingVFXObj = Instantiate(
            holdingVFXPrefab,
            GameManager.instance.buttonPositions[laneIndex],
            Quaternion.identity
        );

        // change start and end sprite
        start.gameObject.SetActive(false);
        end.GetComponent<SpriteRenderer>().sprite = holdingNoteSprite;

        // change middle part color
        middle.GetComponent<SpriteRenderer>().color = new Color(1f, 0.99f, 0.60f);
        
        // set up particle effect for the holding part
        shapeModule = particles.shape;
        shapeModule.scale = new Vector3(middle.localScale.x-0.2f, 0.8f, 1);
        mainModule = particles.main;
        mainModule.maxParticles = (int) middle.localScale.x / 4 * 100;
        emmisionModule = particles.emission;
        emmisionModule.rateOverTime = (int) middle.localScale.x / 4 * 10;

        particleObj.gameObject.SetActive(true);

        // initial rating check
        float hitDiff = Math.Abs(transform.position.x - GameManager.instance.rhythmButtons_x);
        if (hitDiff > perfectThreshold) maxRating = 2;

        // Debug.Log("NoteHoldObject: Holding note w/ accuracy: " + hitDiff);
    }

    public void StopHolding()
    {
        if (!isHolding || earlyMiss) return;

        isHolding = false;
        actualHoldEndTime = Time.time;
        
        Destroy(holdingVFXObj);
        holdingMiddleEffect.SetActive(false);

        float timeHeld = Math.Min(actualHoldEndTime, requiredHoldEndTime) - holdStartTime;
        // Debug.Log("NoteHoldObject: Released note w/ holding time: " + timeHeld);

        float timeDiff = requiredHoldTime - timeHeld;

        if (timeDiff <= 0.1f)
        {
            gameObject.SetActive(false);   
            if (maxRating == 3)
                GameManager.instance.PerfectHit(laneIndex);
            else
                GameManager.instance.GoodHit(laneIndex);

            GameManager.instance.RemoveHoldNoteFromQueue(laneIndex);
        }
        else if (timeDiff <= 0.2f)
        {
            GameManager.instance.GoodHit(laneIndex);
            gameObject.SetActive(false);   

            GameManager.instance.RemoveHoldNoteFromQueue(laneIndex);
        }
        else if (timeDiff <= 0.3f)
        {
            // Debug.Log("NoteHoldObject: BadHit() called from note hold");
            GameManager.instance.BadHit(laneIndex);
            gameObject.SetActive(false);

            GameManager.instance.RemoveHoldNoteFromQueue(laneIndex);
        }
        else
        {
            HandleRelease();
        }
    }

    private void UpdateNoteShrinking()
    {
        // The remaining visible portion of the note
        float visiblePortion = 1.0f - holdProgress;
        
        // Calculate new middle scale and position
        Vector3 middleScale = middle.localScale;
        float originalWidth = holdDuration * GameManager.instance._widthPerBeat;

        middleScale.x = originalWidth * visiblePortion;
        middle.localScale = middleScale;
        
        float startX = start.localPosition.x;
        float offset = originalWidth * holdProgress;
        float halfOfRemaining = originalWidth * visiblePortion / 2f;
        middle.localPosition = new Vector3(startX + offset + halfOfRemaining, middle.localPosition.y, middle.localPosition.z);
    
        Vector3 currentScale = shapeModule.scale;
        currentScale.x = middleScale.x - 3f;
        shapeModule.scale = currentScale;
        mainModule.maxParticles = (int) currentScale.x / 4 * 100;
        emmisionModule.rateOverTime = (int) currentScale.x / 4 * 10;
    }

    /// <summary>
    /// Public function called by NoteHoldStartObject
    /// </summary>
    public void HandleRelease()
    {
        if (!isHolding && !earlyMiss)
        {
            MissNote();
            earlyMiss = true;
        }
    }

    /// <summary>
    /// Just a wrapper function 
    /// </summary>
    private void MissNote()
    {
        GameManager.instance.NoteMissed(laneIndex, 1, transform, false);
        GameManager.instance.RemoveHoldNoteFromQueue(laneIndex);
    }
}
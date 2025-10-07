using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Security.Cryptography;
using DialogueEditor;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;


    [Header("Audio Effects")]
    public AudioSource noteHitSound;

    [Header("Song Loading")]
    public string curSongFile;
    public string currentSongName;
    private SongData curSong;
    // private bool songEnded = false;

    [Header("Audio Related")]
    public AudioSource _music;
    public float _bpm;
    [Tooltip("Song length in seconds")]


    public float _songLength;   // in seconds
    public bool startPlaying;
    public int _beatsBeforeSong = 4;
    public float audioPrewarmTime = 0.2f;
    public float _bpmToScrollerSpeedRatio = 15f; // tweak this?
    public float _scrollSpeed;
    public float _widthPerBeat = 4f;
    public float _scrollerOffset = 296f; // 296/bpm just happens to work

    // Calibration related
    public bool isCalibrating = false; // during calibration process
    private bool hasRealGameStarted = false;    // game after calibration
    private float timeDiff;
    public float scrollerStartTime = -1f;


    [Header("Key Press Configurations")]
    public List<KeyCode> _keys;

    [Header("GameObject References")]
    public NoteScroller _noteScroller;
    public GameObject _songsFolder;
    public Transform rhythmButtons;
    public GameObject missEffect, badEffect, goodEffect, perfectEffect;
    public GameObject hitVisualEffect;

    [Header("UI References")]
    public List<GameObject> themedUIs;
    private int _themeID;
    public GameObject loadingUI;
    private bool loading = true;
    public GameObject endingUI;

    [Header("Positions")]
    public float rhythmButtons_x;           // calculated at runtime
    public Vector3 noteHolderInitialPosition;   // to reset after calibration
    public List<Vector3> buttonPositions;   // calculated at runtime
    public List<Vector3> effectPositions;   // calculated at runtime

    [Header("Script Object References")]
    [SerializeField] private BeatController _beatController;
    [SerializeField] private SongLoader _songLoader;
    [SerializeField] private NotesGenerator _notesGenerator;

    [Header("Rating Thresholds")]
    public float badThreshold = 1.2f;
    public float goodThreshold = 1f;
    public float perfectThreshold = 0.8f;

    [Header("UI Buttons")]
    public Button returnButton;
    
    // Start is called before the first frame update
    void Start()
    {
        instance = this;

        if (loadingUI == null)
            Debug.LogWarning("GameManager: loading UI missing");
        loadingUI.SetActive(true);
        SetLoadScreen("load");
        
        if (!string.IsNullOrEmpty(GameSettings.selectedSongFile))
        {
            curSongFile = GameSettings.selectedSongFile;
        }

        if (_noteScroller == null || rhythmButtons == null) 
            Debug.LogWarning("GameManager: references missing...");
        noteHolderInitialPosition = _noteScroller.transform.position;

        if (_beatController == null)
            _beatController = FindObjectOfType<BeatController>();

        if (_songLoader == null)
            _songLoader = FindObjectOfType<SongLoader>();

        if (_notesGenerator == null)
            _notesGenerator = FindObjectOfType<NotesGenerator>();

        if (_keys.Count != 4)
            Debug.LogWarning("GameManager: keys not configured properly...");

        if (themedUIs.Count == 0)
            Debug.LogWarning("GameManager: themes UI missing");

        if (endingUI == null)
            Debug.LogWarning("GameManager: ending UI missing");
        foreach (Transform child in endingUI.transform)
            child.gameObject.SetActive(false);
        endingUI.SetActive(false);

        // get position of buttons
        rhythmButtons_x = rhythmButtons.position.x;

        for (int i = 0; i < 4; i++)
        {
            // button positions
            buttonPositions.Add(rhythmButtons.GetChild(i).transform.position);

            // calculate position of effects
            effectPositions.Add(new Vector3(
                rhythmButtons_x - 0.3f,
                rhythmButtons.GetChild(i).transform.position.y + 0.5f,
                0
            ));

            // assign key configuration
            rhythmButtons.GetChild(i).GetComponent<HitController>().keyToPress = _keys[i];
        }

        _noteScroller.gameObject.SetActive(false);

        StartCoroutine(LoadGameWithDelay());
    }

    private IEnumerator LoadGameWithDelay()
    {    
        // Wait for at least 1 second total loading time
        // Use a timer to make sure the minimum time is 1 second
        float startTime = Time.time;
        float elapsedTime = 0;
        
        // After calibration, ensure we've shown the loading screen for at least 1 second
        elapsedTime = Time.time - startTime;
        if (elapsedTime < 1f)
        {
            yield return new WaitForSeconds(1f - elapsedTime);
        }
        
        // Show the "Press to Start" screen
        SetLoadScreen("start");
        loading = false;
    }

    // Update is called once per frame
    void Update()
    {
        if (!loading && !startPlaying)
        {
            if (Input.GetKeyDown(KeyCode.Space))
            {
                startPlaying = true;
                loadingUI.SetActive(false);

                InitializeRhythmBattle(
                    GameSettings.selectedSongFile, 
                    GameSettings.songBackgroundID
                );
            }
        }

        if (hasRealGameStarted && !isCalibrating && !_music.isPlaying)
        {
            startPlaying = false;
            hasRealGameStarted = false;
            _noteScroller.hasStarted = false;
            ShowEndingUI(true);
            Debug.Log("GameManager: song ended");
        }

        if (startPlaying)
        {
            for (int i = 0; i < _keys.Count; i++) 
            {
                if (Input.GetKeyDown(_keys[i]))
                    ProcessKeyPress(i);
            }
        }
        if (endingUI.activeSelf)
        {
            if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter))
            {
                PositionManager.shouldRestorePosition = true;
                SceneTransitionManager.returningFromScene = true;        
                SceneManager.LoadScene("MainWorld");
            }
        }

    }

    private void ProcessKeyPress(int laneIndex)
    {
        if (!startPlaying) return;

        Queue<GameObject> notesQueue = _notesGenerator.notesByLane[laneIndex];
        
        if (notesQueue.Count == 0)
            return;
        
        // Get object at the front of the queue
        GameObject frontNoteObj = notesQueue.Peek();
        
        // Check if it's a normal note or hold note
        NoteObject normalNote = frontNoteObj.GetComponent<NoteObject>();
        if (normalNote != null)
        {
            // If the note can be pressed, hit it and remove from queue
            if (normalNote.canBePressed)
            {
                normalNote.TryHitNote();
                notesQueue.Dequeue(); // Remove from queue after hitting
                // Debug.Log($"normal note at {frontNoteObj.transform.position.x}dequeued from hit");
                return;
            }

            float distToNote = frontNoteObj.transform.position.x - rhythmButtons_x;
            // Debug.Log(distToNote);
            if ((distToNote < 2f) && (distToNote > 1f))
            {
                // Debug.Log("Too early - marking for miss");
                normalNote.earlyMiss = true;
                NoteMissed(normalNote.laneIndex, 0, frontNoteObj.transform, true);
            }

            return;
        }
        
        // If it's not a normal note, check if it's a hold note
        NoteHoldObject holdNote = frontNoteObj.GetComponent<NoteHoldObject>();
        if (holdNote != null)
        {
            // If the hold note can be pressed, start holding it
            if (holdNote.canBePressed && !holdNote.isHolding)
            {
                holdNote.TryStartHolding();
                // Dequeue happens in StopHolding()
            }
            return;
        }
    }

    /// <summary>
    /// Helper function called by NoteHoldObject.cs:StopHolding()
    /// </summary>
    /// <param name="laneIndex"></param>
    public void RemoveHoldNoteFromQueue(int laneIndex)
    {
        if (_notesGenerator.notesByLane[laneIndex].Count > 0)
        {
            _notesGenerator.notesByLane[laneIndex].Dequeue();
            // Debug.Log("hold note dequeued");
        }
    }

    /// <summary>
    /// CURRENTLY: needs AudioSource, _bpm, and song length set in the inspector
    /// </summary>
    private void InitializeRhythmBattle(string fileName, int themeID)
    {

        // Deactivate any active backdrops
        foreach (GameObject theme in themedUIs) theme.SetActive(false);

        // Activate corresponding themed backdrop and tracks
        _themeID = themeID;
        themedUIs[_themeID].SetActive(true);

        // Load all information about the song
        curSong = _songLoader.LoadSong(fileName);        
        if (curSong == null)
            Debug.LogWarning("GameManager: failed to load song...");

        _bpm = curSong.bpm;
        _songLength = curSong.length;
        currentSongName = curSong.songName;

        // Calculate scroll speed of note holder
        _scrollSpeed = _bpm / _bpmToScrollerSpeedRatio;
        
        /*
        0.6f / _scrollSpeed (tutorial) 70bpm
            0.129
        2.3f / 12f = 
        0.1916666667
        0.7 / 7.333 = 
        0.095
        */

        _music = _songsFolder.transform.Find(currentSongName).GetComponent<AudioSource>();
        _music.PlayScheduled(AudioSettings.dspTime);
        _music.Pause();

        // Initialize health and counters
        HPController.instance.InitializeHP(curSong.notes.Count/2, 1000);
        // HPController.instance.InitializeHP(10, 1000);
        InitializeNoteCount();

        _scrollerOffset = (0.1f + 0.05f * ((_bpm-20)*(_bpm-20) / (160f*160f))) * _scrollSpeed;

        // Position the note scroller at the correct initial position
        _noteScroller.transform.position = new Vector3(
            rhythmButtons_x + _beatsBeforeSong * _widthPerBeat + _scrollerOffset,
            noteHolderInitialPosition.y,
            noteHolderInitialPosition.z
        );

        // Debug.Log(noteScrollerPos);
        // Debug.Log(_noteScroller.transform.position.x);

        // Generate notes based on loaded sheet
        _notesGenerator.Initialize(curSong, _widthPerBeat);
        _notesGenerator.GenerateNotes();

        // Initialize note scroller
        _noteScroller.gameObject.SetActive(true);
        _noteScroller.Initialize(_scrollSpeed);

        StartCoroutine(StartBattleAfterDelay(2f));
    }

    private IEnumerator StartBattleAfterDelay(float delayInSeconds)
    {
        yield return new WaitForSeconds(delayInSeconds);

        // Start audio and note scrolling
        double startTime = AudioSettings.dspTime;
        _music.UnPause();
        _music.SetScheduledStartTime(startTime);
        Debug.Log($"GameManager: music starting now {Time.time:F6}");
        _noteScroller.hasStarted = true;
        hasRealGameStarted = true;
        Debug.Log("GameManager: real game starts now");
    }

    private void ShowEndingUI(bool win)
    {
        endingUI.SetActive(true);

        if (win)
        {
            Transform victory = endingUI.transform.Find("Victory");
            victory.gameObject.SetActive(true);
            Transform returnButtonTransform = endingUI.transform.Find("Return");
            returnButtonTransform.gameObject.SetActive(true);
            returnButton = returnButtonTransform.GetComponent<Button>();
        }
        else
        {
            Transform defeat = endingUI.transform.Find("Defeated");
            defeat.gameObject.SetActive(true);
            Transform retry = endingUI.transform.Find("Retry");
            retry.gameObject.SetActive(true);
        }

        if (returnButton != null)
        {
            returnButton.Select();
        }
    }


    private void SetLoadScreen(string mode)
    {
        if (mode == "load")
        {
            loadingUI.transform.Find("Loading").gameObject.SetActive(true);
            loadingUI.transform.Find("PressToStart").gameObject.SetActive(false);
        }
        else if (mode == "start")
        {
            loadingUI.transform.Find("Loading").gameObject.SetActive(false);
            loadingUI.transform.Find("PressToStart").gameObject.SetActive(true);
        }
    }

    public void Fail()
    {
        startPlaying = false;
        hasRealGameStarted = false;
        _noteScroller.hasStarted = false;
        _music.Stop();
        ShowEndingUI(false);
    }

    public void Restart()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    // public void Return()
    // {
    //     if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter))
    //     {
    //         PositionManager.shouldRestorePosition = true;
    //         SceneTransitionManager.returningFromScene = true;        
    //         SceneManager.LoadScene("MainWorld");
    //     }
    // }



    [Header("Note Hit Related")]
    public TextMeshProUGUI perfectText;
    public TextMeshProUGUI goodText;
    public TextMeshProUGUI badText;
    public TextMeshProUGUI missText;
    public int perfectHits;
    public int goodHits;
    public int badHits;
    public int missHits;

    public void InitializeNoteCount()
    {
        perfectHits = 0;
        goodHits = 0;
        badHits = 0;
        missHits = 0;
        perfectText.text = "Perfect: " + perfectHits;
        goodText.text = "Good: " + goodHits;
        badText.text = "Bad: " + badHits;
        missText.text = "Miss: " + missHits;
    }

    public void BadHit(int laneIndex, int noteType=0)
    {
        badHits++;
        badText.text = "Bad: " + badHits;

        if (noteHitSound != null)
            noteHitSound.Play();

        Instantiate(
            badEffect, 
            effectPositions[laneIndex], 
            badEffect.transform.rotation);

        Instantiate(
            hitVisualEffect,
            buttonPositions[laneIndex],
            Quaternion.identity);

        HPController.instance.TakeDamage(1, 5);
    }

    public void GoodHit(int laneIndex, int noteType=0)
    {
        goodHits++;
        goodText.text = "Good: " + goodHits;

        if (noteHitSound != null)
            noteHitSound.Play();

        Instantiate(
            goodEffect, 
            effectPositions[laneIndex], 
            goodEffect.transform.rotation);

        Instantiate(
            hitVisualEffect,
            buttonPositions[laneIndex],
            Quaternion.identity);

        HPController.instance.TakeDamage(1, 5);
    }

    public void PerfectHit(int laneIndex, int noteType=0)
    {
        perfectHits++;
        perfectText.text = "Perfect: " + perfectHits;

        if (noteHitSound != null)
            noteHitSound.Play();

        Instantiate(
            perfectEffect, 
            effectPositions[laneIndex], 
            perfectEffect.transform.rotation);
        
        Instantiate(
            hitVisualEffect,
            buttonPositions[laneIndex],
            Quaternion.identity);

        HPController.instance.TakeDamage(1, 5);
    }

    public void NoteMissed(int laneIndex, int noteType, Transform note, bool dequeue)
    {
        missHits++;
        missText.text = "Miss: " + missHits;

        Instantiate(
            missEffect, 
            effectPositions[laneIndex], 
            missEffect.transform.rotation);

        if (noteType == 0)
        {
            NoteObject noteScript = note.GetComponent<NoteObject>();
            note.GetComponent<SpriteRenderer>().sprite = noteScript.missedNoteSprite;
            // Debug.Log("normal note dequeued from miss");
        }
        else if (noteType == 1)
        {
            NoteHoldObject noteScript = note.GetComponent<NoteHoldObject>();
            noteScript.start.GetComponent<SpriteRenderer>().sprite = noteScript.missedNoteSprite;
            noteScript.middle.GetComponent<SpriteRenderer>().color = new Color(0.46f, 0.25f, 0.25f);
            noteScript.end.GetComponent<SpriteRenderer>().sprite = noteScript.missedNoteSprite;
        }

        if (dequeue)
            _notesGenerator.notesByLane[laneIndex].Dequeue();

        HPController.instance.TakeDamage(0, 1);
    }
}
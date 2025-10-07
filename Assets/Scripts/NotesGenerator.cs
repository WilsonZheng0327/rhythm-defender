using System;
using System.Collections;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Animations;

public class NotesGenerator : MonoBehaviour
{
    [Header("Prefabs")]
    public Transform noteParent;
    public GameObject notePrefab;
    public GameObject holdNotePrefab;
    public GameObject beatSeparatorPrefab;

    public Transform[] lanes;
    public KeyCode[] keyCodes;
    public List<Queue<GameObject>> notesByLane;

    private SongData currentSong;
    private float widthPerBeat;

    public void Initialize(SongData songData, float beatWidth)
    {
        currentSong = songData;
        widthPerBeat = beatWidth;

        foreach (Transform child in noteParent)
            Destroy(child.gameObject);
    }

    public void GenerateNotes()
    {
        Debug.Log("NotesGenerator: GenerateNotes() called...");

        // generate parent object for notes in each lane
        notesByLane = new List<Queue<GameObject>>();
        for (int i = 0; i < 4; i++) 
        {
            Queue<GameObject> q = new Queue<GameObject>();
            notesByLane.Add(q);
        }

        // generate notes
        for (int i = 0; i < currentSong.notes.Count; i++)
        {
            NoteData currentNote = currentSong.notes[i];
            GameObject spawned = null;
            if (currentNote.noteType == 0)
                spawned = SpawnNote(currentNote);
            else if (currentNote.noteType == 1)
                spawned = SpawnHoldingNote(currentNote);

            notesByLane[currentNote.lane-1].Enqueue(spawned);
        }

        // generate bar separators
        GameObject separators = new GameObject();
        separators.name = "Separators";
        separators.transform.parent = noteParent;
        separators.transform.localPosition = Vector3.zero;

        int beats = (int) Math.Ceiling(currentSong.length / 60f * currentSong.bpm);
        for (int i = -4; i < beats + 4; i++)
        {
            float xPos = i * widthPerBeat;
            float yPos = (lanes[1].position.y + lanes[2].position.y) / 2f;

            // create game object
            GameObject separatorObj = Instantiate(beatSeparatorPrefab,
                Vector3.zero,
                Quaternion.identity,
                separators.transform
            );

            separatorObj.transform.localPosition = new Vector3(xPos, yPos, 0);
        }
    }

    public GameObject SpawnNote(NoteData note)
    {
        // sanity check
        if (note.lane < 1 || note.lane > lanes.Length)
        {
            Debug.LogWarning("NotesGenerator: Invalid note lane #");
            return null;
        }
        
        // calculate position
        int laneIndex = note.lane - 1;
        float xPos = note.beatNumber * widthPerBeat;
        float yPos = lanes[laneIndex].position.y;

        // create game object
        GameObject noteObj = Instantiate(notePrefab,
            Vector3.zero,
            Quaternion.identity,
            noteParent
        );

        noteObj.transform.localPosition = new Vector3(xPos, yPos, 0);

        // set up NoteObject class of note
        NoteObject noteScript = noteObj.GetComponent<NoteObject>();
        if (noteScript == null)
            Debug.LogWarning("NotesGenerator: note prefab doesn't have NodeObject script attached...");

        noteScript.keyToPress = keyCodes[laneIndex];
        noteScript.badThreshold = GameManager.instance.badThreshold;
        noteScript.goodThreshold = GameManager.instance.goodThreshold;
        noteScript.perfectThreshold = GameManager.instance.perfectThreshold;
        noteScript.laneIndex = note.lane-1;

        return noteObj;
    }

    public GameObject SpawnHoldingNote(NoteData note)
    {
        // sanity check
        if (note.lane < 1 || note.lane > lanes.Length)
        {
            Debug.LogWarning("NotesGenerator: Invalid note lane #");
            return null;
        }
        else if (note.duration < 0.25 || note.duration * 4 % 1 != 0)
        {
            Debug.LogWarning("NotesGenerator: Invalid hold note duration");
            return null;
        }

        // calculate position
        int laneIndex = note.lane - 1;
        float xPos = note.beatNumber * widthPerBeat;
        float yPos = lanes[laneIndex].position.y;

        // create parent
        GameObject noteObj = Instantiate(
            holdNotePrefab,
            Vector3.zero,
            Quaternion.identity,
            noteParent
        );
        noteObj.transform.localPosition = new Vector3(xPos, yPos, 0);
        NoteHoldObject noteScript = noteObj.GetComponent<NoteHoldObject>();

        // set up start part first
        Transform startObj = noteObj.transform.Find("Note_hold_start");
        startObj.localPosition = new Vector3(0, 0, 0);
        noteScript.start = startObj;

        // position calculations
        float endXPos = note.duration * widthPerBeat;
        float midXPos = endXPos / 2;

        // set up middle part
        Transform middleObj = noteObj.transform.Find("Note_hold_middle");
        middleObj.localPosition = new Vector3(midXPos, 0, 0);
        Vector3 middleScale = middleObj.localScale;
        middleScale.x = note.duration * widthPerBeat;
        middleObj.localScale = middleScale;
        noteScript.middle = middleObj;

        // set up end part
        Transform endObj = noteObj.transform.Find("Note_hold_end");
        endObj.localPosition = new Vector3(endXPos, 0, 0);
        noteScript.end = endObj;

        if (noteScript == null)
            Debug.LogWarning("NotesGenerator: hold note start prefab doesn't have NodeHoldObject script attached...");

        noteScript.keyToPress = keyCodes[laneIndex];
        noteScript.holdDuration = note.duration;
        noteScript.timePerBeat = 60f / GameManager.instance._bpm;
        noteScript.requiredHoldTime = 60f / GameManager.instance._bpm * note.duration;
        noteScript.badThreshold = GameManager.instance.badThreshold;
        noteScript.goodThreshold = GameManager.instance.goodThreshold;
        noteScript.perfectThreshold = GameManager.instance.perfectThreshold;
        noteScript.laneIndex = note.lane-1;

        return noteObj;
    }
}
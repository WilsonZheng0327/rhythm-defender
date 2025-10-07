using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Net.WebSockets;
using UnityEngine;

[System.Serializable]
public class NoteData
{
    public float beatNumber;   // When the note appears (in beats)
    public int lane;           // Which lane/button (1, 2, 3, 4)
    public int noteType;       // 0 = normal, 1 = hold, etc.
    public float duration;     // For hold notes, how many beats to hold

    public NoteData(float beat, int laneNumber, int type, float noteDuration)
    {
        beatNumber = beat;
        lane = laneNumber;
        noteType = type;
        duration = noteDuration;
    }
}

[System.Serializable]
public class SongData
{
    public string songName;
    public float bpm;
    public List<NoteData> notes = new List<NoteData>();
    /// <summary>
    /// in seconds
    /// </summary>
    public float length;
}

public class SongLoader : MonoBehaviour
{
    public static SongLoader instance;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    /// <summary>
    /// Loads a song's note data from a CSV file
    /// </summary>
    /// <param name="filePath">Path to the CSV file (within the StreamingAssets folder)</param>
    /// <returns>SongData object containing all note information</returns>
    public SongData LoadSong(string filePath)
    {
        SongData songData = new SongData();

        string fullPath = Path.Combine(Application.streamingAssetsPath, filePath);

        if (File.Exists(fullPath))
        {
            string[] lines = File.ReadAllLines(fullPath);
            
            bool firstLine = true;

            foreach (string line in lines)
            {
                // Skip empty lines or comments (lines starting with #)
                if (string.IsNullOrWhiteSpace(line) || line.StartsWith("#"))
                    continue;

                // First line contains song information
                if (firstLine)
                {
                    string[] info = line.Split(',');

                    if (info.Length == 3)
                    {
                        string songName = info[0];
                        int bpm = int.Parse(info[1]);
                        int length = int.Parse(info[2]);

                        songData.songName = songName;
                        songData.bpm = bpm;
                        songData.length = length;

                        Debug.Log($"{songName}, {bpm}, {length}");
                    }
                    else
                    {
                        Debug.LogWarning("SongLoader: info line invalid");
                    }
                    
                    firstLine = false;
                    continue;
                }

                string[] values = line.Split(',');
                // Debug.Log(values[0]);
                if (values.Length >= 4)
                {
                    float beat = float.Parse(values[0]);
                    int lane = int.Parse(values[1]);
                    int type = int.Parse(values[2]);
                    float duration = float.Parse(values[3]);

                    NoteData note = new NoteData(beat, lane, type, duration);
                    songData.notes.Add(note);
                }
                else
                {
                    Debug.LogWarning($"SongLoader: Invalid line in song file: {line}");
                }
            }

            // Sort notes by beat number for easier processing
            songData.notes.Sort((a, b) => a.beatNumber.CompareTo(b.beatNumber));
            
            Debug.Log($"SongLoader: Loaded {songData.notes.Count} notes for song: {songData.songName}");
        }
        else
        {
            Debug.LogError($"SongLoader: Song file not found: {fullPath}");
        }

        return songData;
    }
}
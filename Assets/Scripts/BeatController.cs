using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;

public class BeatController : MonoBehaviour
{
    public bool _hasStarted = false;
    public float _bpm;
    public AudioSource _audioSource;
    [SerializeField] private Interval[] _intervals;

    private void Update()
    {
        if (_hasStarted)
        {
            foreach (Interval interval in _intervals)
            {
                /*
                .timeSamples : current time in samples
                .clip.frequency: samples per second
                .GetIntervalLength(): seconds per interval
                
                => sampledTime  = samples / (samples/second * seconds/interval)
                                = samples / (samples/interval)
                                = interval
                    returns a float representing the current interval
                */
                float sampledTime = _audioSource.timeSamples / (_audioSource.clip.frequency * interval.GetIntervalLength(_bpm));

                interval.CheckForNewInterval(sampledTime);
            }
        }
    }

}

[System.Serializable]
public class Interval
{
    // note duration e.g. 1 = 1 note for whole beat, 2 = 2 notes for a beat
    [SerializeField] private float _steps; 
    [SerializeField] private UnityEvent _trigger;
    private int _lastInterval;

    /// <summary>
    /// Calculates the length of one interval in seconds <br/>
    /// _steps determine # of intervals per beat
    /// </summary>
    /// <param name="bpm"></param>
    /// <returns></returns>
    public float GetIntervalLength(float bpm)
    {
        return 60f / (bpm * _steps);
    }

    /// <summary>
    /// Invokes Interval._trigger if reaches a new integer interval
    /// </summary>
    /// <param name="interval">Current interval</param>
    public void CheckForNewInterval (float interval)
    {
        if (Mathf.FloorToInt(interval) != _lastInterval)
        {
            _lastInterval = Mathf.FloorToInt(interval); 
            // Debug.Log("BeatController: invoking trigger");
            _trigger.Invoke();
        }
    }
}
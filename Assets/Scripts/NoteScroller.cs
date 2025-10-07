using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NoteScroller : MonoBehaviour
{
    private float _scrollSpeed;
    public bool hasStarted;
    public bool inCalibration;

    void Update()
    {
        if (hasStarted)
        {
            // Move the note holder based on speed and time
            Vector3 newPosition = transform.position;
            newPosition.x -= _scrollSpeed * Time.deltaTime;
            transform.position = newPosition;
        }
    }

    // Public method to initialize and start the scroller
    public void Initialize(float speed)
    {
        _scrollSpeed = speed;
    }
}
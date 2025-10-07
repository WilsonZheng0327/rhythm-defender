using UnityEngine;

public class NoteHoldEndObject : MonoBehaviour
{
    /*
    If player holds even after the hold note is over, 
    it will automatically release and calculate the accuracy
    */
    private NoteHoldObject parentObj;

    void Start()
    {
        parentObj = transform.parent.gameObject.GetComponent<NoteHoldObject>();
    }

    void OnTriggerExit2D(Collider2D collision)
    {
        parentObj.StopHolding();
    }
}
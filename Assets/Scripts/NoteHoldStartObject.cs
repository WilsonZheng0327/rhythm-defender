using UnityEngine;

public class NoteHoldStartObject : MonoBehaviour
{
    private NoteHoldObject parentObj;

    void Start()
    {
        parentObj = transform.parent.gameObject.GetComponent<NoteHoldObject>();
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "Activator")
        {
            parentObj.canBePressed = true;
        }
    }

    void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.tag == "Activator")
        {
            parentObj.canBePressed = false;
            parentObj.HandleRelease();
        }
    }
}
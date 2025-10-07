using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
public class TypeWriterEffect : MonoBehaviour
{
    [SerializeField] private float typeWriterSpeed = 50f;
    public Coroutine Run(string textToType, TMP_Text textLabel)
    {
        return StartCoroutine(TypeText(textToType, textLabel));
    }

    private IEnumerator TypeText(string textToType, TMP_Text textLabel)
    {
        textLabel.text = string.Empty;
        float t = 0;
        int charIdx = 0;

        while (charIdx < textToType.Length)
        {
            t += Time.deltaTime * typeWriterSpeed;
            charIdx = Mathf.FloorToInt(t);
            charIdx = Mathf.Clamp(charIdx, 0, textToType.Length);
            textLabel.text = textToType.Substring(0, charIdx);

            yield return null;
        }

        textLabel.text = textToType;
    }
}

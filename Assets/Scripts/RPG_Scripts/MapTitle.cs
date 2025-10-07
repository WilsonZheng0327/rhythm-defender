using System.Collections;
using UnityEngine;
using TMPro;  

public class MapTitleTrigger : MonoBehaviour
{
    public CanvasGroup titleCanvas;
    public TextMeshProUGUI titleText;   
    public string areaName = "Unknown";

    public float fadeInDuration = 1.0f;
    public float stayDuration = 2.0f;
    public float fadeOutDuration = 1.0f;

    private bool isDisplaying = false;

    private void Start()
    {
        if (titleCanvas != null)
        {
            titleCanvas.alpha = 0;
            titleCanvas.gameObject.SetActive(false);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player") && titleCanvas != null && !isDisplaying)
        {
            StartCoroutine(ShowTitle());
        }
    }

    private IEnumerator ShowTitle()
    {
        isDisplaying = true;
        titleCanvas.gameObject.SetActive(true);

        if (titleText != null)
            titleText.text = areaName;

        float elapsedTime = 0;
        titleCanvas.alpha = 0;

        while (elapsedTime < fadeInDuration)
        {
            titleCanvas.alpha = elapsedTime / fadeInDuration;
            elapsedTime += Time.deltaTime;
            yield return null;
        }
        titleCanvas.alpha = 1;

        yield return new WaitForSeconds(stayDuration);

        elapsedTime = 0;
        while (elapsedTime < fadeOutDuration)
        {
            titleCanvas.alpha = 1 - (elapsedTime / fadeOutDuration);
            elapsedTime += Time.deltaTime;
            yield return null;
        }

        titleCanvas.alpha = 0;
        titleCanvas.gameObject.SetActive(false);
        isDisplaying = false;
    }
}

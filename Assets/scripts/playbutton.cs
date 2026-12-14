using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class playbutton : MonoBehaviour, IPointerClickHandler
{
    public string sceneName;

    public Image overlay;
    public float duration = 1f;

    private bool isTransitioning = false;

    public void OnPointerClick(PointerEventData eventData)
    {
        Debug.Log("1. Click registered on: " + gameObject.name);

        if (isTransitioning)
        {
            Debug.Log("2. Blocked: Already transitioning.");
            return;
        }

        if (!string.IsNullOrEmpty(sceneName))
        {
            Debug.Log("3. Starting fade to scene: " + sceneName);
            StartCoroutine(FadeAndLoad());
        }
        else
        {
            Debug.LogWarning("3. Failed: sceneName is empty! Re-drag the Target Scene in the Inspector.");
        }
    }


    private IEnumerator FadeAndLoad()
    {
        isTransitioning = true;

        if (overlay != null)
        {
            overlay.gameObject.SetActive(true);
            Color color = overlay.color;
            float timer = 0f;

            while (timer < duration)
            {
                timer += Time.deltaTime;
                color.a = Mathf.Clamp01(timer / duration);
                overlay.color = color;
                yield return null;
            }
        }

        SceneManager.LoadScene(sceneName);
    }
}

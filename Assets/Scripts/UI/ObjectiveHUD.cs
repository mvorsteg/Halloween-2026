using System.Collections;
using TMPro;
using UnityEngine;

public class ObjectiveHUD : MonoBehaviour
{
    [SerializeField]
    private CanvasGroup objectiveTextGroup;
    [SerializeField]
    private TextMeshProUGUI objectiveText;
    [SerializeField]
    private float fadeInTime = 0.5f, holdTime = 5f, fadeOutTime = 1f;
    private AudioSource audioSource;

    /// <summary>
    /// Awake is called when the script instance is being loaded.
    /// </summary>
    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
    }

    private void Start()
    {
        objectiveTextGroup.alpha = 0f;
    }

    public void AddNewObjective(string text)
    {
        objectiveText.text = text;
        if (audioSource != null)
        {
            audioSource.Play();
        }
        StartCoroutine(ObjectiveFadeInOut());
    }

    public void UpdateObjectiveProgress(string text)
    {
        objectiveText.text = text;
        StartCoroutine(ObjectiveFadeInOut());
    }

    private IEnumerator ObjectiveFadeInOut()
    {
        objectiveTextGroup.alpha = 0f;

        float elapsedTime = 0f;
        while (elapsedTime <= fadeInTime)
        {
            elapsedTime += Time.deltaTime;
            objectiveTextGroup.alpha = Mathf.Lerp(0f, 1f, elapsedTime / fadeInTime);
            yield return null;
        }

        yield return new WaitForSeconds(holdTime);

        elapsedTime = 0f;
        while (elapsedTime <= fadeOutTime)
        {
            elapsedTime += Time.deltaTime;
            objectiveTextGroup.alpha = Mathf.Lerp(1f, 0f, elapsedTime / fadeOutTime);
            yield return null;
        }
    }
}
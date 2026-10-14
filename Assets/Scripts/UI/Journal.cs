using NUnit.Framework.Constraints;
using TMPro;
using UnityEngine;

public class Journal : MonoBehaviour
{
    [SerializeField]
    private Transform objectivesParent, notesParent;

    [SerializeField]
    private GameObject objectivePrefab, notePrefab;

    /// <summary>
    /// Awake is called when the script instance is being loaded.
    /// </summary>
    private void Awake()
    {
        
    }

    /// <summary>
    /// Start is called on the frame when a script is enabled just before
    /// any of the Update methods is called the first time.
    /// </summary>
    private void Start()
    {
        
    }

    public void AddObjective(string text)
    {
        GameObject objectiveObj = Instantiate(objectivePrefab, objectivesParent);
        objectiveObj.transform.SetSiblingIndex(0);
        if (objectiveObj.TryGetComponent(out TextMeshProUGUI objectiveTMP))
        {
            objectiveTMP.text = text;
        }
    }

    public void ClearObjective(string text)
    {
        // could be more efficient
         
    }

    public void AddNote(string text)
    {
        
    }
}
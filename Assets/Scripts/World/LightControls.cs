using UnityEngine;

public class LightControls : MonoBehaviour
{
    private CeilingLight[] lights;
    public bool startingState = false;
    private void Awake()
    {
        lights = GetComponentsInChildren<CeilingLight>();
    }

    /// <summary>
    /// Start is called on the frame when a script is enabled just before
    /// any of the Update methods is called the first time.
    /// </summary>
    private void Start()
    {
        SetLights(startingState);
    }

    public void SetLights(bool active)
    {
        foreach (CeilingLight light in lights)
        {
            light.SetActive(active);
        }
    }
}
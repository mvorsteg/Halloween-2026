using UnityEngine;

public class CeilingLight : MonoBehaviour
{
    private Light lightSource;
    private Material lightMaterial; 

    private bool on = false;

    private void Awake()
    {
        lightSource = GetComponentInChildren<Light>();
        Renderer r = GetComponentInChildren<Renderer>();
        if (r != null)
        {
            lightMaterial = r.material;
        }
    }

    public void SetActive(bool active)
    {
        on = active;
        lightSource.enabled = on;
        if (on)
        {
            lightMaterial.EnableKeyword("_EMISSION");
        }
        else
        {
            lightMaterial.DisableKeyword("_EMISSION");
        }
    }
}
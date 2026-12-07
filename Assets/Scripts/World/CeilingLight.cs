using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;

public class CeilingLight : MonoBehaviour
{
    private Light lightSource;
    private Material lightMaterial; 

    private bool on = false;
    public bool flickering = true;
    public float minTimeBetweenFlickers = 2f, maxTimeBetweenFlickers = 10f, flickerDuration = 0.05f;

    private void Awake()
    {
        lightSource = GetComponentInChildren<Light>();
        Renderer r = GetComponentInChildren<Renderer>();
        if (r != null)
        {
            lightMaterial = r.material;
        }
    }

    private void Start()
    {
        StartCoroutine(FlickerCoroutine());
    }

    public void SetActive(bool active, bool flicker = false)
    {
        if (!flicker)
        {
            on = active;
        }
        lightSource.enabled = active;
        if (active)
        {
            lightMaterial.EnableKeyword("_EMISSION");
        }
        else
        {
            lightMaterial.DisableKeyword("_EMISSION");
        }

        if (on && !flicker)
        {
            StartCoroutine(FlickerCoroutine());
        }
    }

    private IEnumerator FlickerCoroutine()
    {
        while (on)
        {
            yield return new WaitForSeconds(Random.Range(minTimeBetweenFlickers, maxTimeBetweenFlickers));
            if (on)
            {
                SetActive(false, true);
                yield return new WaitForSeconds(flickerDuration);
                if (on)
                {
                    SetActive(true, true);
                }
            }
        }
    }
}
using UnityEngine;

public class PoliceCarLights : MonoBehaviour
{
    [SerializeField]
    private GameObject redLight, blueLight;

    public bool lightsOn;
    public float timePerLight = 0.2f;
    [Range(0.0f, 1.0f)]
    public float lightCycleOffset = 0f;
    private float timeElapsedOnThisLight;

    /// <summary>
    /// Awake is called when the script instance is being loaded.
    /// </summary>
    private void Awake()
    {
        timeElapsedOnThisLight = timePerLight * lightCycleOffset * 2;
        if (timeElapsedOnThisLight > timePerLight)
        {
            timeElapsedOnThisLight -= timePerLight;    
            redLight.SetActive(false);
            blueLight.SetActive(true);
        }
        else
        {
            redLight.SetActive(true);
            blueLight.SetActive(false);
        }
    }

    private void Update()
    {
        if (lightsOn)
        {
            timeElapsedOnThisLight += Time.deltaTime;
            if (timeElapsedOnThisLight >= timePerLight)
            {
                timeElapsedOnThisLight = 0f;
                if (redLight.activeSelf)
                {
                    redLight.SetActive(false);
                    blueLight.SetActive(true);
                }
                else
                {
                    redLight.SetActive(true);
                    blueLight.SetActive(false);
                }
            }
        }
    }
}
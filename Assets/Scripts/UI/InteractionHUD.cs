using TMPro;
using UnityEngine;

public class InteractionHUD : MonoBehaviour
{
    private static InteractionHUD instance;

    [SerializeField]
    private TextMeshProUGUI interactionText;
    private Interaction loadedInteraction;

    /// <summary>
    /// Awake is called when the script instance is being loaded.
    /// </summary>
    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(this.gameObject);
        }
    }

    private void Start()
    {
        interactionText.text = "";
    }

    public static void LoadInteraction(Interaction interaction)
    {
        if (instance.loadedInteraction != interaction)
        {
            if (interaction != null)
            {
                instance.loadedInteraction = interaction;
                instance.interactionText.text = "[E] " + interaction.str;
            }
            else
            {
                Reset();
            }
        }
    }

    public void Go()
    {
        if (loadedInteraction != null)
        {
            loadedInteraction.myEvent.Invoke();
            Reset();
        }
    }

    public static void Reset()
    {
        instance.loadedInteraction = null;
        instance.interactionText.text = "";
    }

    public static bool IsLoaded(Interaction interaction)
    {
        return instance.loadedInteraction == interaction;
    }
}
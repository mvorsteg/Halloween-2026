using UnityEngine;

public class Flashlight : EquippableItem
{
    [SerializeField]
    private Light projectedLight;

    [SerializeField]
    private AudioClip turnOnSound, turnOffSound;

    private bool activated;

    /// <summary>
    /// Awake is called when the script instance is being loaded.
    /// </summary>
    protected override void Awake()
    {
        base.Awake();
        activated = false;
        projectedLight.enabled = activated;
    }

    public override void Equip()
    {
        base.Equip();
        activated = false;
        projectedLight.enabled = activated;
    }

    public override void Shoot()
    {
        base.Shoot();
        // flashlight "shooting" just turns on and off
        activated = !activated;
        projectedLight.enabled = activated;
        if (audioSource != null)
        {
            audioSource.clip = activated ? turnOnSound : turnOffSound;
            audioSource.Play();       
        }
    }
}
using UnityEngine;

public class CheckoutScannerTrigger : MonoBehaviour
{
    private AudioSource audioSource;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent(out GrabbableItem pup))
        {
            ObjectiveManager.ItemScanned(pup.itemQuestId);
            audioSource.Play();
        }
    }
}
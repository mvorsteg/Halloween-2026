using UnityEngine;

public class Player : MonoBehaviour
{
    [SerializeField]
    private EquippableItem equippedItem;

    public Transform head, hips;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {

    }

    // Update is called once per frame
    private void Update()
    {
        
    }

    public void OnShoot()
    {
        if (equippedItem != null)
        {
            equippedItem.Shoot();
        }
    }
}

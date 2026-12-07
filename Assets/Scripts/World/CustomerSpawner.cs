using UnityEngine;

public class CustomerSpawner : MonoBehaviour
{
    public GameObject[] customers;
    public GameObject vampire;
    public Transform customerSpawnPoint;
    
    public Transform vampireSpawnPoint;
    public Transform checkoutWaypoint, exitWaypoint;

    private static CustomerSpawner instance;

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

    public static void SpawnCustomer(int customerIdx)
    {
        Customer customer = Instantiate(instance.customers[customerIdx], instance.customerSpawnPoint.transform.position, instance.customerSpawnPoint.transform.rotation).GetComponent<Customer>();
        customer.checkoutWaypoint = instance.checkoutWaypoint;   
        customer.exitWaypoint = instance.exitWaypoint;   
    }

    public static void SpawnVampire()
    {
        Instantiate(instance.vampire, instance.vampireSpawnPoint.transform.position, instance.vampireSpawnPoint.transform.rotation);   
    }
}
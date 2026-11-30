using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using JetBrains.Annotations;
public class GrocerySpawner : MonoBehaviour
{
    public static GrocerySpawner instance;

    public GameObject[] groceryItems;
    public Transform[] grocerySpawnSlots;
    private int nextSpawnSlot;
    private List<GameObject> spawnedItems = new List<GameObject>();
    private Customer waitingCustomer;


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

    public static void SpawnGroceryItems(Customer customer, int amount)
    {
        instance.waitingCustomer = customer;
        for (int i = 0; i < amount; i++)
        {
            GameObject itemToSpawn = instance.groceryItems[Random.Range(0, instance.groceryItems.Length)];
            Transform parent = instance.grocerySpawnSlots[instance.nextSpawnSlot++];
            instance.nextSpawnSlot %= instance.grocerySpawnSlots.Length;
            instance.spawnedItems.Add(Instantiate(itemToSpawn, parent.position, parent.rotation));
        }
    }

    public IEnumerator ClearSpawnedItemsCoroutine()
    {
        yield return new WaitForSeconds(2f);
        foreach (GameObject i in instance.spawnedItems)
        {
            Destroy(i);
        }
        instance.spawnedItems.Clear();
    }

    public static void NotifyAllItemsScanned()
    {
        if (instance.waitingCustomer != null)
        {
            instance.waitingCustomer.NotifyGroceriesScanned();
        }
        instance.StartCoroutine(instance.ClearSpawnedItemsCoroutine());
    }

}
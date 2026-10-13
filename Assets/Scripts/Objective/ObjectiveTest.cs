using UnityEngine;

public class ObjectiveTest : MonoBehaviour
{
    public Objective objective;
    private void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Player")
        {
            ObjectiveManager.AddNewObjective(objective);
        }
    }
}
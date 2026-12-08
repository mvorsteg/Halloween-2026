using UnityEngine;

public class GameEndZone : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        FindAnyObjectByType<WinMenu>().Activate();
    }
}
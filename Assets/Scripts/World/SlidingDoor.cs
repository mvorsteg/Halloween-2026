using System.Collections;
using UnityEngine;

public class SlidingDoor : MonoBehaviour
{
    public float openCloseTime = 0.5f;
    public bool locked = false;
    public Transform leftDoor, rightDoor;
    public Transform leftOpenTransform, leftClosedTransform, rightOpenTransform, rightClosedTransform;
    private Vector3 leftOpenPos, leftClosedPos, rightOpenPos, rightClosedPos;
    private bool doorOpening = false, doorClosing = false;
    public AudioSource doorSound;


    private void Awake()
    {
        if (leftOpenTransform != null)
        {
            leftOpenPos = leftOpenTransform.position;
        }
        if (leftClosedTransform != null)
        {
            leftClosedPos = leftClosedTransform.position;
        }
        if (rightOpenTransform != null)
        {
            rightOpenPos = rightOpenTransform.position;
        }
        if (rightClosedTransform != null)
        {
            rightClosedPos = rightClosedTransform.position;
        }
        doorSound = GetComponent<AudioSource>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!locked && other.tag == "Player")
        {
            doorClosing = false;
            //doorOpening = true;
            doorSound.Stop();
            doorSound.Play();
            StartCoroutine(OpenCoroutine());
        }   
    }

    private void OnTriggerExit(Collider other)
    {
        if (!locked && other.tag == "Player")
        {
            //doorClosing = true;
            doorOpening = false;
            doorSound.Stop();
            doorSound.Play();
            StartCoroutine(CloseCoroutine());
        }       
    }

    private IEnumerator OpenCoroutine()
    {
        doorOpening = true;
        float elapsedTime = 0f;
        
        Vector3 leftStartPos = leftDoor.transform.position;
        Vector3 rightStartPos = rightDoor.transform.position;

        while (elapsedTime < openCloseTime && doorOpening)
        {
            elapsedTime += Time.deltaTime;
            leftDoor.transform.position = Vector3.Slerp(leftStartPos, leftOpenPos, elapsedTime / openCloseTime);
            rightDoor.transform.position = Vector3.Slerp(rightStartPos, rightOpenPos, elapsedTime / openCloseTime);
            yield return null;
        }
        if (doorOpening)
        {
            leftDoor.transform.position = leftOpenPos;    
            rightDoor.transform.position = rightOpenPos;    
            doorOpening = false;
        }
        else
        {
            StartCoroutine(CloseCoroutine());
        }
    }


    private IEnumerator CloseCoroutine()
    {
        doorClosing = true;
        float elapsedTime = 0f;
        
        Vector3 leftStartPos = leftDoor.transform.position;
        Vector3 rightStartPos = rightDoor.transform.position;

        while (elapsedTime < openCloseTime && doorClosing)
        {
            elapsedTime += Time.deltaTime;
            leftDoor.transform.position = Vector3.Slerp(leftStartPos, leftClosedPos, elapsedTime / openCloseTime);
            rightDoor.transform.position = Vector3.Slerp(rightStartPos, rightClosedPos, elapsedTime / openCloseTime);
            yield return null;
        }
        if (doorClosing)
        {
            leftDoor.transform.position = leftClosedPos;    
            rightDoor.transform.position = rightClosedPos;    
            doorOpening = false;
        }
        else
        {
            StartCoroutine(OpenCoroutine());
        }
    }
}
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.Events;

public class Interaction : MonoBehaviour
{

    public UnityEvent myEvent;
    public string str;
 
    private void Awake()
    {
        
    }
    
    protected virtual void OnTriggerEnter(Collider other)
    {
        if (other.transform.tag == "Player")
        {
            InteractionHUD.LoadInteraction(this);
        }
    }

    protected virtual void OnTriggerExit(Collider other)
    {
        if (other.transform.tag == "Player")
        {
            if (InteractionHUD.IsLoaded(this))
            {
                InteractionHUD.Reset();
            }
        }
    }

    /*void OnDestroy()
    {
        PlayerUI.interactionText.text = "";
        PlayerUI.interactionText.gameObject.SetActive(false);
        loadedInteraction = null;
    }*/
    
}

using UnityEngine;

public class EquippableItem : MonoBehaviour
{
    protected AudioSource audioSource;
    
    protected virtual void Awake()
    {
        audioSource = GetComponent<AudioSource>();
    }

    protected virtual void Start()
    {
        
    }

    protected virtual void Update()
    {
        
    }

    public virtual void Equip()
    {
        
    }

    public virtual void Unequip()
    {
        
    }

    public virtual void Shoot()
    {
        
    }
}
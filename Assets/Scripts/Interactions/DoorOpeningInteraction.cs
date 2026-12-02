using UnityEngine;

public class DoorOpeningInteraction : MonoBehaviour, IInteractable
{
    [SerializeField] private AudioClip interactSound;
    
    private Animator animator;
    private AudioSource audioSource;

    private bool isOpen = false;
    
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        animator = GetComponent<Animator>();
        audioSource = GetComponent<AudioSource>();
    }

    public void Interact()
    {
        isOpen = !isOpen;
        
        audioSource.PlayOneShot(interactSound);

        if (isOpen)
        {
            animator.SetTrigger("Open");}
        else
        {
            animator.SetTrigger("Close");
        }
        
        

    }
    
    public void CancelInteraction()
    {
    }
}

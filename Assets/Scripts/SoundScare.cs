using UnityEngine;

public class SoundScare : MonoBehaviour
{
    [SerializeField] private AudioClip scareSound;
    [SerializeField] private float scareChance = 0.6f;
    
    private AudioSource audioSource;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    void OnTriggerEnter(Collider other)
    {

        if (other.CompareTag("Player") == false)
        {
            return;
        }

        float roll = Random.value;
        
        if (roll < scareChance)
        {
            audioSource.PlayOneShot(scareSound);
            Destroy(this);
        }
    }
}

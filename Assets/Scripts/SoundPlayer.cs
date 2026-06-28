using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class SoundPlayer : MonoBehaviour
{
    private AudioSource audioSource;
    
    [SerializeField] private AudioClip gameWon;
    [SerializeField] private AudioClip gameLost;
    [SerializeField] private AudioClip powerUp;
    [SerializeField] private AudioClip lastSeconds;
    [SerializeField] private AudioClip coinPickup;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    public void PlayGameWon()
    {
        audioSource.PlayOneShot(gameWon);
    }

    public void PlayGameLost()
    {
        audioSource.PlayOneShot(gameLost);
    }

    public void PlayPowerUp()
    {
        audioSource.PlayOneShot(powerUp);
    }
    
    public void PlayLastSeconds()
    {
        audioSource.PlayOneShot(lastSeconds);
    }

    public void PlayCoinPickup()
    {
        audioSource.PlayOneShot(coinPickup);
    }
}

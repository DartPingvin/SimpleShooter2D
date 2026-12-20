using UnityEngine;

public class SoundManager : MonoBehaviour
{
    public static SoundManager instance;

    [SerializeField] private AudioSource prefab;
    [SerializeField] private AudioClip[] clips;

    private void Awake()
    {
        if(instance == null)
        {
            instance = this;
        }
    }
    public void PlaySound(int i, Transform spawnTransform)
    {
        AudioSource audioSource = Instantiate(prefab, spawnTransform.position, Quaternion.identity);
        audioSource.clip = clips[i];
        audioSource.Play();
        float clipLength = audioSource.clip.length;
        Destroy(audioSource.gameObject, clipLength);
    }
}

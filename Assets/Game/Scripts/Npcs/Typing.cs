using UnityEngine;

public class Typing : MonoBehaviour
{
    private AudioSource _audioSource;
    [SerializeField]private AudioClip _audioClip;
    void Start()
    {
        _audioSource = GetComponent<AudioSource>();
        _audioSource.PlayOneShot(_audioClip);
    }

}

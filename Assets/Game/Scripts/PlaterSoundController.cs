using UnityEngine;
using UnityEngine.InputSystem;

public class PlaterSoundController : MonoBehaviour
{
    private AudioSource _audioSource;
    [SerializeField]private AudioClip _audioClip;

    void Awake()
    {
       _audioSource = GetComponent<AudioSource>(); 
    }
    void Update()
    {
        bool isMove = Keyboard.current.wKey.isPressed ||
                      Keyboard.current.sKey.isPressed ||
                      Keyboard.current.aKey.isPressed ||
                      Keyboard.current.dKey.isPressed;

        if (isMove)
        {
           _audioSource.PlayOneShot(_audioClip);
        }
        else
        {
            _audioSource.Stop();
        }
    }
}

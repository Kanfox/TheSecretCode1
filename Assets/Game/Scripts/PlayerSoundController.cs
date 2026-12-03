using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerSoundController : MonoBehaviour
{
    private AudioSource _audioSource;
    [SerializeField]private AudioClip[] _audioClip;
    private int _somAtual = 0;
    private float _walkSpeed = 0.4f;
    private float _runSpeed = 0.3f;
    private float _stepTimer;

    void Awake()
    {
       _audioSource = GetComponent<AudioSource>();
        _stepTimer = _walkSpeed;
    }
    void Update()
    {
        bool isMove = Keyboard.current.wKey.isPressed ||
                      Keyboard.current.sKey.isPressed ||
                      Keyboard.current.aKey.isPressed ||
                      Keyboard.current.dKey.isPressed;

        bool isRun = isMove && Keyboard.current.shiftKey.isPressed;

        if (isMove)
        {
            float currentInterval = isRun? _runSpeed : _walkSpeed;

            _stepTimer -= Time.deltaTime;
            if(_stepTimer <= 0f)
            {
                PlaySound();
                _stepTimer = currentInterval;
            }
        }
        else
        {
            _stepTimer = 0f;
        }
    }

    private void PlaySound()
    {
        _audioSource.PlayOneShot(_audioClip[_somAtual]);
        _somAtual = (_somAtual + 1) % _audioClip.Length;
    }
}

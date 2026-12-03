using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using UnityEngine.UIElements;

public class writer : MonoBehaviour
{
    private AudioSource _audioSource;
    private bool _isSound = false;
    [SerializeField]private AudioClip _audioClip;
    [SerializeField] private Animator _teclaW;
    [SerializeField] private Animator _teclaE;
    [SerializeField] private Animator _teclaQ;
    [SerializeField] private Animator _teclaR;
    [SerializeField] private Animator _teclaT;
    [SerializeField] private Animator _teclaZ;
    [SerializeField] private Animator _teclaU;
    [SerializeField] private Animator _teclaI;
    [SerializeField] private Animator _teclaO;
    [SerializeField] private Animator _teclaP;
    [SerializeField] private Animator _teclaA;
    [SerializeField] private Animator _teclaS;
    [SerializeField] private Animator _teclaD;
    [SerializeField] private Animator _teclaF;
    [SerializeField] private Animator _teclaG;
    [SerializeField] private Animator _teclaH;
    [SerializeField] private Animator _teclaJ;
    [SerializeField] private Animator _teclaK;
    [SerializeField] private Animator _teclaL;
    [SerializeField] private Animator _teclaY;
    [SerializeField] private Animator _teclaX;
    [SerializeField] private Animator _teclaC;
    [SerializeField] private Animator _teclaV;
    [SerializeField] private Animator _teclaB;
    [SerializeField] private Animator _teclaN;
    [SerializeField] private Animator _teclaM;
    [SerializeField] private Animator _teclaSpace;
    [SerializeField] private Animator _teclaBackSpace;
    [SerializeField] private Animator _teclaEnter;
    [SerializeField] private TMP_Text _folha;
    public bool _canStart = false;
    [SerializeField] private Machine2 _machine2;

    void Awake()
    {
        _audioSource = GetComponent<AudioSource>();
    }

    void Update()
    {
        if (_canStart == true)
        {
            if (Keyboard.current.qKey.wasPressedThisFrame)
            {
                write(_teclaQ, "Q");
            }
            if (Keyboard.current.wKey.wasReleasedThisFrame)
            {
                write(_teclaW, "W");
            }
            if (Keyboard.current.eKey.wasReleasedThisFrame)
            {
                write(_teclaE, "E");
            }
            if (Keyboard.current.rKey.wasReleasedThisFrame)
            {
                write(_teclaR, "R");
            }
            if (Keyboard.current.tKey.wasReleasedThisFrame)
            {
                write(_teclaT, "T");
            }
            if (Keyboard.current.zKey.wasReleasedThisFrame)
            {
                write(_teclaZ, "Z");
            }
            if (Keyboard.current.uKey.wasReleasedThisFrame)
            {
                write(_teclaU, "U");
            }
            if (Keyboard.current.iKey.wasReleasedThisFrame)
            {
                write(_teclaI, "I");
            }
            if (Keyboard.current.oKey.wasReleasedThisFrame)
            {
                write(_teclaO, "O");
            }
            if (Keyboard.current.pKey.wasReleasedThisFrame)
            {
                write(_teclaP, "P");
            }
            if (Keyboard.current.aKey.wasReleasedThisFrame)
            {
                write(_teclaA, "A");
            }
            if (Keyboard.current.sKey.wasReleasedThisFrame)
            {
                write(_teclaS, "S");
            }
            if (Keyboard.current.dKey.wasReleasedThisFrame)
            {
                write(_teclaD, "D");
            }
            if (Keyboard.current.fKey.wasReleasedThisFrame)
            {
                write(_teclaF, "F");
            }
            if (Keyboard.current.gKey.wasReleasedThisFrame)
            {
                write(_teclaG, "G");
            }
            if (Keyboard.current.hKey.wasReleasedThisFrame)
            {
                write(_teclaH, "H");
            }
            if (Keyboard.current.jKey.wasReleasedThisFrame)
            {
                write(_teclaJ, "J");
            }
            if (Keyboard.current.kKey.wasReleasedThisFrame)
            {
                write(_teclaK, "K");
            }
            if (Keyboard.current.lKey.wasReleasedThisFrame)
            {
                write(_teclaL, "L");
            }
            if (Keyboard.current.yKey.wasReleasedThisFrame)
            {
                write(_teclaY, "Y");
            }
            if (Keyboard.current.xKey.wasReleasedThisFrame)
            {
                write(_teclaX, "X");
            }
            if (Keyboard.current.cKey.wasReleasedThisFrame)
            {
                write(_teclaC, "C");
            }
            if (Keyboard.current.vKey.wasReleasedThisFrame)
            {
                write(_teclaV, "V");
            }
            if (Keyboard.current.bKey.wasReleasedThisFrame)
            {
                write(_teclaB, "B");
            }
            if (Keyboard.current.nKey.wasReleasedThisFrame)
            {
                write(_teclaN, "N");
            }
            if (Keyboard.current.mKey.wasReleasedThisFrame)
            {
                write(_teclaM, "M");
            }
            if (Keyboard.current.spaceKey.wasPressedThisFrame)
            {
                write(_teclaSpace, " ");
            }
            if (Keyboard.current.backspaceKey.wasPressedThisFrame)
            {
                PlaySound();
                write(_teclaBackSpace, "");
                if (_folha.text.Length > 0)
                {
                    _folha.text = _folha.text.Substring(0, _folha.text.Length - 1);
                }
            }
            if (Keyboard.current.enterKey.wasPressedThisFrame)
            {
                PlaySound();
                _machine2.VerificarResposta(_folha.text);
            }
        }
    }

    private void PlaySound()
    {
        _audioSource.PlayOneShot(_audioClip);
    }

    private void write(Animator tecla, string letra)
    {
        tecla.Play("Pressionado", 0, 0f);
        PlaySound();
        _folha.text += letra;
    }
    public void Cancel()
    {
        _canStart = false;
    }
}

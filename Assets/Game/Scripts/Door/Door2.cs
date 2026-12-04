using UnityEngine;

public class Door2 : MonoBehaviour, Iinteractable
{
    [System.Serializable]
    public class DoorLeaf
    {
        public Transform _transform;
        public float _DoorOpenAngle = -90.0f;
        public float _DoorCloseAngle = 0.0f;
    }

    private bool _open;
    [SerializeField] private float _smooth = 1.0f;
    [SerializeField] private AudioSource _audioSource;
    [SerializeField] private AudioClip _openDoor, _closeDoor;
    [SerializeField] private DoorLeaf[] _doorLeaves;
    private bool _isMove;
    private Outline _outline;
    private Collider _collider;

    void Start()
    {
        if (_audioSource == null)
            _audioSource = GetComponent<AudioSource>();

        _outline = GetComponent<Outline>();
        if (_outline != null)
            _outline.enabled = false;

        _collider = GetComponent<Collider>();
    }

    public void Update()
    {
        if (!_isMove)
            return;

        bool allFinished = true;
        float t = Mathf.Clamp01(Time.deltaTime * 5f * _smooth);

        foreach (var leaf in _doorLeaves)
        {
            if (leaf._transform == null) continue;

            float targetAngleY = _open ? leaf._DoorOpenAngle : leaf._DoorCloseAngle;
            Quaternion target = Quaternion.Euler(0f, targetAngleY, 0f);

            leaf._transform.localRotation = Quaternion.Slerp(leaf._transform.localRotation, target, t);

            if (Quaternion.Angle(leaf._transform.localRotation, target) > 0.5f)
            {
                allFinished = false;
            }
            else
            {
                leaf._transform.localRotation = target;
            }
        }

        if (_collider != null)
            _collider.isTrigger = _open;

        if (allFinished)
            _isMove = false;
    }

    public void Interact()
    {
        if (_isMove)
            return;

        _open = !_open;
        _isMove = true;

        if (_audioSource != null)
        {
            _audioSource.clip = _open ? _openDoor : _closeDoor;
            _audioSource.Play();
        }
    }

    public void ShowOutline()
    {
        if (_outline != null)
            _outline.enabled = true;
    }

    public void HideOutline()
    {
        if (_outline != null)
            _outline.enabled = false;
    }
}
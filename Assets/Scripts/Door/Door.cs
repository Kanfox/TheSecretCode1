using System.Collections;
using System.Collections.Generic;
using UnityEngine;
//namespace DoorScript
//{
    [RequireComponent(typeof(AudioSource))]


    public class Door : MonoBehaviour
    {
        private bool _open;
        [SerializeField] private float _smooth = 1.0f;
        [SerializeField] private float _DoorOpenAngle = -90.0f;
        [SerializeField] private float _DoorCloseAngle = 0.0f;
        [SerializeField] private AudioSource _audioSource;
        [SerializeField] private AudioClip _openDoor, _closeDoor;
        private bool _isMove;
        private PlayerCollect _playerCollect;

        void Start()
        {
            //_playerCollect = GameController2.Instance2.PlayerTrasform.GetComponent<PlayerCollect>();
            _audioSource = GetComponent<AudioSource>();
        }

        void Update()
        {
            Quaternion target;
            if (_open)
            {
                target = Quaternion.Euler(0, _DoorOpenAngle, 0);
                transform.localRotation = Quaternion.Slerp(transform.localRotation, target, Time.deltaTime * 5 * _smooth);
            }
            else
            {
                target = Quaternion.Euler(0, _DoorCloseAngle, 0);
                transform.localRotation = Quaternion.Slerp(transform.localRotation, target, Time.deltaTime * 5 * _smooth);
            }
            if (_isMove && Quaternion.Angle(transform.localRotation, target) < 0.5f)
            {
                transform.localRotation = target;
                _isMove = false;
            }
        }

        public void OpenDoor()
        {
            if (_isMove)
                return;

            _open = !_open;
            _isMove = true;

            _audioSource.clip = _open ? _openDoor : _closeDoor;
            _audioSource.Play();
        }
    }
//}
using System.Collections;
using UnityEngine;

public class NPC : MonoBehaviour
{
    [SerializeField] private Transform[] _points;
    [SerializeField] private float _speed = 3f;
    [SerializeField] private Animator _animator;
    private Rigidbody _rb;

    private int _curentPoints = 0;
    private bool _isWaiting = false;

    [Header("Áudio de Passos")]
    private AudioSource _audioSource;
    [SerializeField] private AudioClip[] _audioClips;
    [SerializeField] private float _stepInterval = 0.5f; // Tempo entre cada passo
    private int _currentClipIndex = 0;
    private Coroutine _footstepCoroutine;

    private void Start()
    {
        _rb = GetComponent<Rigidbody>();
        _audioSource = GetComponent<AudioSource>();

        if (_points == null || _points.Length == 0)
        {
            Debug.LogError("Nenhum ponto de patrulha foi atribuído ao NPC!");
            enabled = false;
            return;
        }

        _animator.SetBool("isWalking", true);

        // Inicia o som de passos já que ele começa andando
        if (_audioClips != null && _audioClips.Length > 0)
        {
            _footstepCoroutine = StartCoroutine(PlayFootstepsRoutine());
        }
    }

    void FixedUpdate()
    {
        if (_isWaiting)
        {
            _rb.linearVelocity = Vector3.zero;
            return;
        }

        Transform target = _points[_curentPoints];

        Vector3 targetPosition = new Vector3(
            target.position.x,
            transform.position.y,
            target.position.z
        );

        Vector3 direction = targetPosition - transform.position;

        // Move o NPC usando Rigidbody
        Vector3 newPosition = _rb.position + direction.normalized * _speed * Time.fixedDeltaTime;
        _rb.MovePosition(newPosition);

        // Rotaciona suavemente para olhar na direção do alvo
        if (direction.sqrMagnitude > 0.001f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, 10f * Time.fixedDeltaTime);
        }

        // Se chegou perto o suficiente do ponto, inicia a espera
        if (direction.magnitude < 0.2f)
        {
            StartCoroutine(WaitAndChooseNewPoint());
        }
    }

    private IEnumerator PlayFootstepsRoutine()
    {
        while (true)
        {
            // Se tiver áudios configurados e não estiver parado/esperando
            if (_audioClips != null && _audioClips.Length > 0 && !_isWaiting)
            {
                // Toca o som atual da lista
                _audioSource.PlayOneShot(_audioClips[_currentClipIndex]);

                // Avança para o próximo som e reseta se chegar ao fim do array
                _currentClipIndex = (_currentClipIndex + 1) % _audioClips.Length;
            }

            // Espera o tempo determinado antes de tocar o próximo passo
            yield return new WaitForSeconds(_stepInterval);
        }
    }

    private IEnumerator WaitAndChooseNewPoint()
    {
        _isWaiting = true;
        _animator.SetBool("isWalking", false);
        _rb.linearVelocity = Vector3.zero; // Garante parada total

        // Para os sons de passos imediatamente quando ele para
        if (_footstepCoroutine != null)
        {
            StopCoroutine(_footstepCoroutine);
        }
        _audioSource.Stop();

        yield return new WaitForSeconds(5f);

        ChooseNewPoint();
        _animator.SetBool("isWalking", true);

        // Retoma os passos quando voltar a andar
        if (_audioClips != null && _audioClips.Length > 0)
        {
            _footstepCoroutine = StartCoroutine(PlayFootstepsRoutine());
        }

        _isWaiting = false;
    }

    private void ChooseNewPoint()
    {
        if (_points.Length <= 1) return;

        int newPoint;
        do
        {
            newPoint = Random.Range(0, _points.Length);
        }
        while (newPoint == _curentPoints);

        _curentPoints = newPoint;
    }
}
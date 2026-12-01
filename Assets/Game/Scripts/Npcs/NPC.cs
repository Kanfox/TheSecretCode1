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

    private void Start()
    {
        _rb = GetComponent<Rigidbody>();

        if (_points == null || _points.Length == 0)
        {
            Debug.LogError("Nenhum ponto de patrulha foi atribuído ao NPC!");
            enabled = false;
            return;
        }

        _animator.SetBool("isWalking", true);
    }

    void FixedUpdate()
    {
        // Se estiver esperando, zera a velocidade e SAI da função imediatamente.
        // Isso impede que o NPC tente se mover ou girar durante a pausa.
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

    private IEnumerator WaitAndChooseNewPoint()
    {
        _isWaiting = true;
        _animator.SetBool("isWalking", false);
        _rb.linearVelocity = Vector3.zero; // Garante parada total

        yield return new WaitForSeconds(5f);

        ChooseNewPoint();
        _animator.SetBool("isWalking", true);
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
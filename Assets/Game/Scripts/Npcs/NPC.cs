using System.Collections;
using UnityEngine;

public class NPC : MonoBehaviour
{

    [SerializeField] private Transform[] _points;
    [SerializeField] private float _speed;
    [SerializeField]private Animator _animator;
    private Rigidbody _rb;

    private int _curentPoints = 0;
    private bool _isWaiting = false;

    private void Start()
    {
        _animator.SetBool("isWalking", true);
        _rb = GetComponent<Rigidbody>();
    }

    void FixedUpdate()
    {
        if( _isWaiting)
        {
            _rb.linearVelocity = Vector3.zero;
        }

       Transform target = _points[_curentPoints];

        Vector3 targetPosition = new Vector3(
            target.position.x,
            transform.position.y,
            target.position.z
        );

        Vector3 direction = targetPosition - transform.position;

        Vector3 newPosition = _rb.position + direction.normalized * _speed * Time.fixedDeltaTime;
        _rb.MovePosition(newPosition);

        if (direction != Vector3.zero)
        {
            Quaternion targetRotation = Quaternion.LookRotation(direction);
            // Suaviza a rotação do NPC para não virar de uma vez só (opcional)
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, 10f * Time.fixedDeltaTime);
        }

        if (direction.magnitude < 0.2f)
        {
            StartCoroutine(WaitAndChooseNewPoint());
        }
    }

    private IEnumerator WaitAndChooseNewPoint()
    {
        _isWaiting = true;
        _animator.SetBool("isWalking", false);
        yield return new WaitForSeconds(5);

        ChooseNewPoint();
        _animator.SetBool("isWalking", true);
        _isWaiting = false;
    }
    private void ChooseNewPoint()
    {
        int newPoint;

        do
        {
            newPoint = Random.Range(0, _points.Length);
        }
        while (newPoint == _curentPoints);

        _curentPoints = newPoint;
    }
}

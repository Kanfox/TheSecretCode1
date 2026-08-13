using UnityEngine;

public enum EnemyMovementPattern
{
    Avancing,
    BackLine
}
public class EnemyMoviment : MonoBehaviour
{
    private EnemyMovementPattern _movimentPattern;
    private Collider _collider;
    [Header("Physics")]
    private Rigidbody2D _rb;
    [Header("Speed")]
    [SerializeField] private float _speed = 3f;
    [SerializeField] private float _speedBacklineForward = 0.4f;
    [Header("Int")]
    [SerializeField] private int _direction = 1;
    private void Awake()
    {
        int _random = Random.Range(0, 4);
        switch (_random)
        {
            case 0:
                SetState(EnemyMovementPattern.Avancing);
                break;
            case 1:
                SetState(EnemyMovementPattern.BackLine);
                break;
            case 2:
                SetState(EnemyMovementPattern.Avancing);
                break;
            case 3:
                SetState(EnemyMovementPattern.BackLine);
                break;
        }
    }
    void Start()
    {
        _collider = GetComponent<Collider>();
        _rb = GetComponent<Rigidbody2D>();
    }
    private void FixedUpdate()
    {
        switch (_movimentPattern)
        {
            case EnemyMovementPattern.Avancing:
                _rb.linearVelocity = Vector2.down * _speed;
                break;
            case EnemyMovementPattern.BackLine:
                _rb.linearVelocity = Vector2.right * _direction * _speed + Vector2.down * _speedBacklineForward;
                break;
        }
    }
    public void SetState(EnemyMovementPattern newState)
    {
        switch (_movimentPattern)
        {
            case EnemyMovementPattern.Avancing:
                break;
            case EnemyMovementPattern.BackLine:
                break;
        }
        _movimentPattern = newState;
        switch (_movimentPattern)
        {
            case EnemyMovementPattern.Avancing:
                break;
            case EnemyMovementPattern.BackLine:
                break;
        }
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.GetComponent<LateralWall>() != null)
        { 
            _direction *= -1;
        }
        if (collision.GetComponent<Enemy>() != null)
        {
            _direction *= -1;
        }
    }
}

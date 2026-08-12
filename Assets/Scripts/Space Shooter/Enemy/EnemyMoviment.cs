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
    [Header("Int")]
    [SerializeField] private int _direction = 1;
    void Start()
    {
        _collider = GetComponent<Collider>();
        int _random = Random.Range(0, 1);
        _rb = GetComponent<Rigidbody2D>();
        switch (1)
        {
            /*case 0:
                SetState(EnemyMovementPattern.Avancing);
                break;*/
            case 1:
                SetState(EnemyMovementPattern.BackLine);
                break;
        }
    }
    private void FixedUpdate()
    {
        switch (_movimentPattern)
        {
            case EnemyMovementPattern.Avancing:
                _rb.linearVelocity = Vector2.down * _speed;
                break;
            case EnemyMovementPattern.BackLine:
                _rb.linearVelocity = Vector2.right * _direction * _speed;
                //_rb.linearVelocity = Vector2.left * _direction * _speed;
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
        if(collision.GetComponent<LateralWall>() == null)
        {
            print("Oque que aconteceu?????");
            _direction *= -1;
        }
    }
}

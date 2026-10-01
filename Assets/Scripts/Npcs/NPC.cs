using System.Collections;
using UnityEngine;

public class NPC : MonoBehaviour
{

    [SerializeField] private Transform[] _points;
    [SerializeField] private float _speed;

    private int _curentPoints = 0;
    private bool _isWaiting = false;


    void Update()
    {
        if( _isWaiting )
            return;

       Transform target = _points[_curentPoints];

        // Ignora o eixo Y
        Vector3 targetPosition = new Vector3(
            target.position.x,
            transform.position.y,
            target.position.z
        );

        //direção até o ponto
        Vector3 direction = targetPosition - transform.position;

        //movimento
        transform.position += direction.normalized * _speed * Time.deltaTime;

        // Faz o NPC olhar para o próximo ponto
        if (direction != Vector3.zero)
        {
            transform.rotation = Quaternion.LookRotation(direction);
        }

        //se chegou
        if (direction.magnitude < 0.2f)
        {
            //Se chegou ao último, volta para o primeiro
            StartCoroutine(WaitAndChooseNewPoint());
        }
    }

    private IEnumerator WaitAndChooseNewPoint()
    {
        _isWaiting = true;
        yield return new WaitForSeconds(2);

        ChooseNewPoint();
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

using System.Collections;
using UnityEngine;

public class InfiniteSpawn : MonoBehaviour
{
    [SerializeField] private GameObject enemyPrefab;
    private int _points;
    private int _enemysAliveValue = 0;
    private Transform[] spawnPrefab;
    [SerializeField] private float cooldownTime = 5f;
    private int _check;

    void Start()
    {
        spawnPrefab = GameController.Instance.SpawnPrefab;
        StartCoroutine(Spawn());
    }
    IEnumerator Spawn()
    {
        print(_points);
        if (_points >= 1000)
            yield return null;
        print(_points);
        yield return  new WaitForSeconds(cooldownTime);
        int _randomTransform = Random.Range(0, spawnPrefab.Length);
        int _randomInt = Random.Range(0, 3);
        yield return new WaitUntil(_enemysAliveValue == 0);
        switch (_randomInt)
        {
            case 0:
                _enemysAliveValue++;
                Instantiate(enemyPrefab, spawnPrefab[_randomTransform]);
                 break;
            case 1:
                _enemysAliveValue++;
                Instantiate(enemyPrefab, spawnPrefab[_randomTransform]);
                if (_randomTransform >= 4)
                {
                    _check = _randomTransform;
                    int _randomNegativeInt = Random.Range(1, 4);
                    _randomTransform -= _randomNegativeInt;
                }
                else
                {
                    if (_randomTransform == 3)
                    {

                    }
                    else
                    {
                        _randomTransform++;
                    }
                }
                if (_randomTransform == _check)
                    break;
                _enemysAliveValue++;
                Instantiate(enemyPrefab, spawnPrefab[_randomTransform]);
                    break;
            case 2:
                _enemysAliveValue++;
                Instantiate(enemyPrefab, spawnPrefab[_randomTransform]);
                if (_randomTransform >= 4)
                {
                    int _randomNegativeInt = Random.Range(1, 4);
                    _check = _randomTransform;
                    _randomTransform -= _randomNegativeInt;
                }
                else
                {
                    if (_randomTransform == 3)
                    {

                    }
                    else
                    {
                        _randomTransform++;
                        if (_randomTransform == _check)
                            break;
                    }
                }
                _enemysAliveValue++;
                Instantiate(enemyPrefab, spawnPrefab[_randomTransform]);
                int _checkSeconmt = 0;
                if ( _randomTransform <= 0)
                {
                    int _randomPositiveInt = Random.Range(1, 5);
                    _checkSeconmt = _randomTransform;
                    _randomTransform += _randomPositiveInt;
                }
                else
                {
                    if ( _randomTransform == 1)
                    {

                    }
                    else
                    {
                        _randomTransform--;
                    }
                }
                if (_randomTransform == _checkSeconmt)
                    break;
                _enemysAliveValue++;
                Instantiate(enemyPrefab, spawnPrefab[_randomTransform]);
                break;
        }
        Instantiate(enemyPrefab, spawnPrefab[_randomTransform]);
        StartCoroutine(Spawn());
    }
    public void GetPointsValue(int convertPoints)
    {
        _points = convertPoints;
    }
    public void VerifyEnemyDeath()
    {
        _enemysAliveValue -= 1;
    }
}

using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class InfiniteSpawn : MonoBehaviour
{
    [SerializeField] private Points pointsCode;
    [SerializeField] private GameObject enemyPrefab;
    [SerializeField] private int _points;
    [SerializeField] private int _enemysAliveValue = 1;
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
        yield return new WaitUntil(() => _enemysAliveValue == 0);
        switch (_randomInt)
        {
            case 0:
                print("case 0");
                _enemysAliveValue++;
                Instantiate(enemyPrefab, spawnPrefab[_randomTransform]);
                pointsCode.GetEnemyQuantity(_enemysAliveValue);
                break;
            case 1:
                print("case 1");
                _enemysAliveValue++;
                Instantiate(enemyPrefab, spawnPrefab[_randomTransform]);
                pointsCode.GetEnemyQuantity(_enemysAliveValue);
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
                pointsCode.GetEnemyQuantity(_enemysAliveValue);
                break;
            case 2:
                print("case 2");
                _enemysAliveValue++;
                Instantiate(enemyPrefab, spawnPrefab[_randomTransform]);
                pointsCode.GetEnemyQuantity(_enemysAliveValue);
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
                pointsCode.GetEnemyQuantity(_enemysAliveValue);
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
                pointsCode.GetEnemyQuantity(_enemysAliveValue);
                break;
        }
        Instantiate(enemyPrefab, spawnPrefab[_randomTransform]);
        StartCoroutine(Spawn());
    }
    public void GetPointsValue(int convertPoints)
    {
        _points = convertPoints;
    }
    public void VerifyEnemyValor(bool dying)
    {
        if(dying == false)
        {
            _enemysAliveValue++;
            pointsCode.GetEnemyQuantity(_enemysAliveValue);
        }
        else
        {
            _enemysAliveValue -= 1;
            pointsCode.GetEnemyQuantity(_enemysAliveValue);
        }
    }
}

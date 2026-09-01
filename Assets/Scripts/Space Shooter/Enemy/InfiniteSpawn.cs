using System.Collections;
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
                int oldRandomTransform = _randomTransform;
                if (_randomTransform >= 4)
                {
                    _check = _randomTransform;
                    int _randomNegativeInt = Random.Range(1, 4);
                    _randomTransform -= _randomNegativeInt;
                }
                else
                {
                    _randomTransform += 2;
                    if(oldRandomTransform == 3)
                    {
                        _randomTransform--;
                    }
                }
                if (_randomTransform == oldRandomTransform)
                    break;
                _enemysAliveValue++;
                Instantiate(enemyPrefab, spawnPrefab[_randomTransform]);
                pointsCode.GetEnemyQuantity(_enemysAliveValue);
                break;
        }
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

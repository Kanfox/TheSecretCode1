using System.Collections;
using UnityEngine;

public class InfiniteSpawn : MonoBehaviour
{
    [SerializeField] private GameObject enemyPrefab;
    private Transform[] spawnPrefab;
    [SerializeField] private float cooldownTime = 5f;

    void Start()
    {
        spawnPrefab = GameController.Instance.SpawnPrefab;
        StartCoroutine(Spawn());
    }
    IEnumerator Spawn()
    {
        yield return  new WaitForSeconds(cooldownTime);
        int _randomTransform = Random.Range(0, spawnPrefab.Length);
        int _randomInt = Random.Range(0, 3);
        switch (_randomInt)
        {
            case 0:
                Instantiate(enemyPrefab, spawnPrefab[_randomTransform]);
                 break;
            case 1:
                Instantiate(enemyPrefab, spawnPrefab[_randomTransform]);
                if (_randomTransform >= 4)
                {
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
                Instantiate(enemyPrefab, spawnPrefab[_randomTransform]);
                    break;
            case 2:
                Instantiate(enemyPrefab, spawnPrefab[_randomTransform]);
                if (_randomTransform >= 4)
                {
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
                Instantiate(enemyPrefab, spawnPrefab[_randomTransform]);
                if ( _randomTransform <= 0)
                {
                    int _randomPositiveInt = Random.Range(1, 5);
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
                Instantiate(enemyPrefab, spawnPrefab[_randomTransform]);
                break;
        }
        Instantiate(enemyPrefab, spawnPrefab[_randomTransform]);
        StartCoroutine(Spawn());
    }
}

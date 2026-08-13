using System.Collections;
using UnityEngine;

public class InfiniteSpawn : MonoBehaviour
{
    [SerializeField] private GameObject enemyPrefab;
    [SerializeField] private Transform spawnPrefab;
    private bool cooldown = false;
    [SerializeField] private float cooldownTime = 5f;
    // Update is called once per frame
    void Start()
    {
        StartCoroutine(Spawn());
    }
    IEnumerator Spawn()
    {
        yield return  new WaitForSeconds(cooldownTime);
        Instantiate(enemyPrefab, spawnPrefab);
        StartCoroutine(Spawn());
    }
}

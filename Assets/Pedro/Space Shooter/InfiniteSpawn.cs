using System.Collections;
using UnityEngine;

public class InfiniteSpawn : MonoBehaviour
{
    [SerializeField] private GameObject enemyPrefab;
    [SerializeField] private Transform spawnPrefab;
    private bool cooldown = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (cooldown != false)
            return;
        cooldown = true;
        StartCoroutine(Spawn());
    }
    IEnumerator Spawn()
    {
        yield return  new WaitForSeconds(5f);
        Instantiate(enemyPrefab, spawnPrefab);
        cooldown = false;
    }
}

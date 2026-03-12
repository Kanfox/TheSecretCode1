using UnityEngine;

public class HeathEnemy : MonoBehaviour
{
    private int maxHeath = 100;
    private int currentHeath = 100;

    public int Health => currentHeath;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        currentHeath = maxHeath;    
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void Damage()
    {
        currentHeath =- 34;
    }
}

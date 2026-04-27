using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Points : MonoBehaviour, IPointble
{
    [SerializeField] private string cena;
    [SerializeField] private int currentpoints;
    [SerializeField] private int maxPoints = 1000;
    [SerializeField] private TMP_Text pointText;
    public void Update()
    {
        pointText.text = currentpoints + "/" + maxPoints;
    }

    public void VictoryThing(int pointsToVictory)
    {
        currentpoints += pointsToVictory;
        if (currentpoints < maxPoints)
            return;
        SceneManager.LoadScene(cena);
    }
}

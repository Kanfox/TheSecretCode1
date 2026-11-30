using UnityEngine;

public class FPScontroller : MonoBehaviour
{

    void Start()
    {
        QualitySettings.vSyncCount = 0;
        Application.targetFrameRate = 60;
    }
}

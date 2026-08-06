using UnityEditor;
using UnityEngine;

public class Exit : MonoBehaviour
{
    public void QuiGame()
    {
#if UNITY_EDITOR
        EditorApplication.isPlaying = false; //Só vai ser lido ser for usar dar jogar no editor da unity
#else
        Application.Quit();
#endif
    }
}

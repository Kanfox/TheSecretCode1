using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;

public class SceneTransition : MonoBehaviour
{
    [SerializeField] private Image _fadeImage;
    [SerializeField] private float _fadeDuration = 1f;

    private void Awake()
    {
        // Garante que o FadeImage está ativo
        _fadeImage.gameObject.SetActive(true);

        // Começa completamente preto
        Color color = _fadeImage.color; //R = vermelho
                                        //G = verde  
                                        //B = azul
                                        //A = Alpha
        color.a = 1f;
        _fadeImage.color = color;
    }

    private void Start()
    {
        // A nova cena já foi carregada neste ponto
        StartCoroutine(FadeIn());
    }

    public void ChangeScene(string sceneName)
    {
        StartCoroutine(LoadScene(sceneName));
    }

    private IEnumerator LoadScene(string sceneName)
    {
        // FADE OUT
        yield return StartCoroutine(Fade(0f, 1f));

        // Começa o carregamento da nova cena
        AsyncOperation operation = SceneManager.LoadSceneAsync(sceneName);

        // Impede que a cena seja ativada imediatamente
        operation.allowSceneActivation = false;

        // Espera a cena terminar de carregar
        while (operation.progress < 0.9f)
        {
            yield return null;
        }

        // Agora a cena está completamente carregada
        operation.allowSceneActivation = true;

        // Espera a Unity realmente ativar a nova cena
        while (!operation.isDone)
        {
            yield return null;
        }

        // A partir daqui a nova cena está ativa.
        // O SceneTransition da nova cena cuidará do Fade In.
    }

    private IEnumerator FadeIn()
    {
        // Garante que está ativo
        _fadeImage.gameObject.SetActive(true);

        // Começa preto
        Color color = _fadeImage.color;
        color.a = 1f;
        _fadeImage.color = color;

        // Fade para transparente
        yield return StartCoroutine(Fade(1f, 0f));
    }

    private IEnumerator Fade(float startAlpha, float endAlpha)
    {
        float timer = 0f;

        Color color = _fadeImage.color;

        while (timer < _fadeDuration)
        {
            timer += Time.deltaTime;

            float progress = timer / _fadeDuration;

            color.a = Mathf.Lerp(startAlpha, endAlpha, progress);

            _fadeImage.color = color;

            yield return null;
        }

        color.a = endAlpha;
        _fadeImage.color = color;
    }
}

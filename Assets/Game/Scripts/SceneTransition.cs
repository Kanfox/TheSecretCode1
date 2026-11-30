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
        _fadeImage.gameObject.SetActive(true);

        Color color = _fadeImage.color; 
  
        color.a = 1f;
        _fadeImage.color = color;
    }

    private void Start()
    {
        StartCoroutine(FadeIn());
    }

    public void ChangeScene(string sceneName)
    {
        StartCoroutine(LoadScene(sceneName));
    }

    private IEnumerator LoadScene(string sceneName)
    {
        yield return StartCoroutine(Fade(0f, 1f));

        AsyncOperation operation = SceneManager.LoadSceneAsync(sceneName);

        operation.allowSceneActivation = false;

        while (operation.progress < 0.9f)
        {
            yield return null;
        }

        operation.allowSceneActivation = true;

        while (!operation.isDone)
        {
            yield return null;
        }
    }

    private IEnumerator FadeIn()
    {
        _fadeImage.gameObject.SetActive(true);

        Color color = _fadeImage.color;
        color.a = 1f;
        _fadeImage.color = color;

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

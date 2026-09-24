using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class DoorScenes : MonoBehaviour, Iinteractable
{
    [SerializeField] private string _name;
    [SerializeField] private CanvasGroup _fadeCanvasGroup;
    [SerializeField] private float _fadeDuration = 1f;

    private Outline _outline;
    private bool _isTransitioning;

    private void Awake()
    {
        _outline = GetComponent<Outline>();
        if (_outline != null)
        {
            _outline.enabled = false;
        }
    }

    private void Start()
    {
        Time.timeScale = 1f;

        if (_fadeCanvasGroup != null)
        {
            StartCoroutine(FadeInRoutine());
        }
    }

    public void HideOutline()
    {
        if (_outline != null)
        {
            _outline.enabled = false;
        }
    }

    public void ShowOutline()
    {
        if (_outline != null)
        {
            _outline.enabled = true;
        }
    }

    public void Interact()
    {
        if (_isTransitioning) return;

        if (_fadeCanvasGroup != null)
        {
            StartCoroutine(FadeOutAndLoadRoutine());
        }
        else
        {
            SceneManager.LoadScene(_name);
        }
    }

    private IEnumerator FadeInRoutine()
    {
        float timer = 0f;
        _fadeCanvasGroup.alpha = 1f;

        while (timer < _fadeDuration)
        {
            timer += Time.unscaledDeltaTime;
            _fadeCanvasGroup.alpha = Mathf.Lerp(1f, 0f, timer / _fadeDuration);
            yield return null;
        }

        _fadeCanvasGroup.alpha = 0f;
        _fadeCanvasGroup.blocksRaycasts = false;
    }

    private IEnumerator FadeOutAndLoadRoutine()
    {
        _isTransitioning = true;
        float timer = 0f;
        _fadeCanvasGroup.blocksRaycasts = true;

        while (timer < _fadeDuration)
        {
            timer += Time.unscaledDeltaTime;
            _fadeCanvasGroup.alpha = Mathf.Lerp(0f, 1f, timer / _fadeDuration);
            yield return null;
        }

        _fadeCanvasGroup.alpha = 1f;
        SceneManager.LoadScene(_name);
    }
}
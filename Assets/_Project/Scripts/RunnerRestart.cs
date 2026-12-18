using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class RunnerRestart : MonoBehaviour
{
    [SerializeField] private ScreenFader _screenFader;

    private void Start()
    {
        StartCoroutine(_screenFader.FadeToLight());
    }

    private void OnEnable()
    {
        HeartPlayerUI.RunnerPlayerDeath += OnPlayerDeath;
    }

    private void OnDisable()
    {
        HeartPlayerUI.RunnerPlayerDeath -= OnPlayerDeath;
    }

    private void OnPlayerDeath()
    {
        StartCoroutine(DeathSequence());
    }

    private IEnumerator DeathSequence()
    {
        yield return StartCoroutine(_screenFader.FadeToDark());

        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}

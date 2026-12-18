using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class ScreenFader : MonoBehaviour
{
    [SerializeField] private Image _image;
    [SerializeField] private float _fadeDuration = 1f;

    public IEnumerator FadeToDark()
    {
        float elapsedTime = 0f;
        Color color = _image.color;

        while (elapsedTime < _fadeDuration)
        {
            elapsedTime += Time.deltaTime;
            color.a = Mathf.Lerp(0f, 1f, elapsedTime / _fadeDuration);
            _image.color = color;
            yield return null;
        }

        color.a = 1f;
        _image.color = color;
    }

    public IEnumerator FadeToLight()
    {
        float elapsedTime = 0f;
        Color color = _image.color;

        while (elapsedTime < _fadeDuration)
        {
            elapsedTime += Time.deltaTime;
            color.a = Mathf.Lerp(1f, 0f, elapsedTime / _fadeDuration);
            _image.color = color;
            yield return null;
        }

        color.a = 0f;
        _image.color = color;
    }
}

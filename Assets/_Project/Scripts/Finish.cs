using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Finish : MonoBehaviour
{
    [SerializeField] private float i = 0f;
    [SerializeField] private Image _blackScreen;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Finish"))
        {
            StartCoroutine(FadeOut());
        }
    }

    private IEnumerator FadeOut()
    {
        _blackScreen.gameObject.SetActive(true);
        Color test = Color.black;

        while (i != 1f)
        {
            i += Time.deltaTime;

            if (i > 1f)
            {
                i = 1f;
            }
            test.a = i;
            _blackScreen.color = test;
            yield return null;
        }

        SceneManager.LoadScene("SceneLevelOne");
    }
}

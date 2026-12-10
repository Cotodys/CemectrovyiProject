using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Finish : MonoBehaviour
{
    [SerializeField] private int i = 0;

    [SerializeField] private Image _blackScreen;
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Finish"))
        {
            while (i <= 1)
            {
                Color test = Color.black;
                test.a = 0f;
                _blackScreen.color = test;
            }
            SceneManager.LoadScene("SceneGameOne");
        }

    }

}

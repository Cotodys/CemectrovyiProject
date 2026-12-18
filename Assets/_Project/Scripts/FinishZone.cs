using UnityEngine;
using UnityEngine.SceneManagement;
using System;

public class FinishZone : MonoBehaviour
{
    public static event Action OnFinish;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            SceneManager.LoadScene("LevelOne");
        }
    }
}

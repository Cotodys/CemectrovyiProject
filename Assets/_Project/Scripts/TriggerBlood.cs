using System;
using System.Runtime.CompilerServices;
using UnityEngine;

public class TriggerBlood : MonoBehaviour
{
    public static event Action triggerBlood;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            triggerBlood?.Invoke();
        }
    }


}

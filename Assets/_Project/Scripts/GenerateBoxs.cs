using Microsoft.Win32.SafeHandles;
using Unity.VisualScripting;
using UnityEngine;

public class GenerateBoxs : MonoBehaviour
{
    [SerializeField] private GameObject _boxes;
    [SerializeField] private Transform _player;
    [SerializeField] private int _poolSize = 10;

    private void Start()
    {
        for (int i = 0; i < _poolSize; i++)
        {
            Vector3 spawnPos = transform.position + RandomIndex();
            Instantiate(_boxes, spawnPos, Quaternion.identity);
        }
    }

    private void Update()
    {
        transform.position = new Vector3(transform.position.x, _player.transform.position.y + 10f, transform.position.z);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        collision.transform.position = transform.position + RandomIndex();
    }

    private Vector3 RandomIndex()
    {
        float randomX = Random.Range(-9f, -0.5f);
        float randomY = Random.Range(-15f, -10f);
        return new Vector3(randomX, randomY, 0);
    }
}

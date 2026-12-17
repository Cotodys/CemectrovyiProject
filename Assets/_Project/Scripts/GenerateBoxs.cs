using UnityEngine;

public class GenerateBoxs : MonoBehaviour
{
    [SerializeField] private GameObject _boxes;
    [SerializeField] private Transform _triggerZone;
    [SerializeField] private int _poolSize = 10;

    private void Start()
    {
        for (int i = 0; i < _poolSize; i++)
        {
            Vector3 spawnPos = _triggerZone.transform.position + RandomIndex();
            Instantiate(_boxes, spawnPos, Quaternion.identity);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        collision.transform.position = transform.position + RandomIndex();
    }

    private Vector3 RandomIndex()
    {
        float randomX = Random.Range(-4f, 4f);
        float randomY = Random.Range(-20f, -12f);
        return new Vector3(randomX, randomY, 0);
    }
}

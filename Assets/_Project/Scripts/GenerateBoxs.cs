using UnityEngine;

public class BoxPool : MonoBehaviour
{
    [SerializeField] private Transform _player;
    [SerializeField] private GameObject _boxPrefab;
    [SerializeField] private int _count = 10;

    private Transform[] _boxes;

    private void Start()
    {
        _boxes = new Transform[_count];

        for (int i = 0; i != _count; i++)
        {
            float randomX = Random.Range(-4f, 4f);
            float startY = -5f - (i * 2f);
            Vector3 spawnPos = new Vector3(randomX, startY, 0f);

            GameObject newBox = Instantiate(_boxPrefab, spawnPos, Quaternion.identity);
            _boxes[i] = newBox.transform;
        }
    }

    private void Update()
    {
        for (int i = 0; i != _boxes.Length; i++)
        {
            if (_boxes[i].position.y - _player.position.y > 7f)
            {
                float randomX = Random.Range(-6f, 6f);
                float newY = _player.position.y - 7f;

                _boxes[i].position = new Vector3(randomX, newY, 0f);
            }
        }
    }
}

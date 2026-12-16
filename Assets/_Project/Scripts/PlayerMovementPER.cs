using System;
using UnityEngine;

public class PlayerMovementPER : MonoBehaviour
{
    [SerializeField] private float _speed = 3f;
    [SerializeField] private float _speedDown = 3f;
    [SerializeField] private Camera _mainCamera;

    [SerializeField] private Transform _spawn;
    private void Awake()
    {
        transform.position = _spawn.position;
        _mainCamera.transform.position = _spawn.position + new Vector3(0, 0, -10f);
    }

    private void Update()
    {
        transform.position += Vector3.down * _speedDown * Time.deltaTime;
        _mainCamera.transform.position = new Vector3(_mainCamera.transform.position.x, transform.position.y, _mainCamera.transform.position.z);


        if (Input.GetKey(KeyCode.A))
        {
            transform.position += Vector3.left * _speed * Time.deltaTime;
        }

        if (Input.GetKey(KeyCode.D))
        {
            transform.position += Vector3.right * _speed * Time.deltaTime;
        }
    }
}

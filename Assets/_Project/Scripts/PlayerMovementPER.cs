using System;
using UnityEngine;

public class PlayerMovementPER : MonoBehaviour
{
    [SerializeField] private float _speed = 3f;
    [SerializeField] private float _speedDown = 3f;
    [SerializeField] private Transform _player;
    [SerializeField] private Camera _mainCamera;

    private void Awake()
    {
        _player.transform.position = Vector3.zero;
    }

    private void Update()
    {
        _player.transform.position += Vector3.down * _speedDown * Time.deltaTime;
        _mainCamera.transform.position += Vector3.down * _speedDown * Time.deltaTime;

        if (Input.GetKey(KeyCode.A))
        {
            _player.transform.position += Vector3.left * _speed * Time.deltaTime;
        }

        if (Input.GetKey(KeyCode.D))
        {
            _player.transform.position += Vector3.right * _speed * Time.deltaTime;
        }
    }
}

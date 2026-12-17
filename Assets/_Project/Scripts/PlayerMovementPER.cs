using System;
using UnityEngine;

public class PlayerMovementPER : MonoBehaviour
{
    [Header("Ссылки на объекты")]
    [SerializeField] private Camera _mainCamera;
    [SerializeField] private Transform _spawn;
    [SerializeField] private Transform _triggerZone;

    [Header("Изменение настроек")]
    [SerializeField] private float _hightTriggerZone = 7f;
    [SerializeField] private float _speed = 3f;
    [SerializeField] private float _speedDown = 3f;
    [SerializeField] private float _smooth = 8f;
    private Rigidbody2D _rb;
    private float _currentSpeedX;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
        transform.position = _spawn.position;
        _mainCamera.transform.position = _spawn.position + new Vector3(0, 0, -10f);
    }

    private void Update()
    {
        _mainCamera.transform.position = new Vector3(_mainCamera.transform.position.x, transform.position.y, _mainCamera.transform.position.z);
        _triggerZone.transform.position = new Vector3(_triggerZone.transform.position.x, transform.position.y + _hightTriggerZone, _triggerZone.transform.position.z);

        float targetSpeedX = 0f;

        if (Input.GetKey(KeyCode.A))
        {
            targetSpeedX -= _speed;
        }

        if (Input.GetKey(KeyCode.D))
        {
            targetSpeedX += _speed;
        }

        _currentSpeedX = Mathf.Lerp(_currentSpeedX, targetSpeedX, _smooth * Time.deltaTime); 
    }

    private void FixedUpdate()
    {
        _rb.linearVelocity = new Vector2(_currentSpeedX, -_speedDown);
    }
}

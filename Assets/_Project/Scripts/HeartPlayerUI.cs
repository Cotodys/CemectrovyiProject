using System;
using UnityEngine;
using UnityEngine.UI;

public class HeartPlayerUI : MonoBehaviour
{
    [SerializeField] private Image _heartPrefab;
    [SerializeField] private Transform _heartsContainer;
    [SerializeField] private int _maxHP = 3;
    public static event Action RunnerPlayerDeath;

    private Image[] _hearts; 
    private int _currentHP;  

    private void Start()
    {
        SpawnHeart();
    }

    private void OnEnable()
    {
        TriggerBlood.triggerBlood += RemoveOneHeart;
    }

    private void OnDisable()
    {
        TriggerBlood.triggerBlood -= RemoveOneHeart;
    }

    private void RemoveOneHeart()
    {
        --_currentHP;
        _hearts[_currentHP].gameObject.SetActive(false);

        if (_currentHP == 0)
        {
            RunnerPlayerDeath?.Invoke();
        }
    }

    private void SpawnHeart()
    {
        _currentHP = _maxHP;
        _hearts = new Image[_maxHP];

        for (int i = 0; i < _maxHP; i++)
        {
            _hearts[i] = Instantiate(_heartPrefab, _heartsContainer);
        }
    }
}

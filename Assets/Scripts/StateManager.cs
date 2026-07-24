using System;
using Unity.VectorGraphics;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

public class StateManager : MonoBehaviour
{
    public static StateManager Instance { get; private set; }

    [SerializeField] private Player playerReference;
    [SerializeField] private int startingValue = 8;

    private int currentValue;
    public int CurrentValue => currentValue;

    public event Action OnValueChanged;
    public event Action OnReachedMin;


    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        currentValue = startingValue;
    }

    private void Start()
    {
        OnValueChanged?.Invoke();
    }

    public void CountDown(int amount = 1)
    {
        SetValue(currentValue - amount);
    }

    public void CountUp(int amount = 1)
    {
        SetValue(currentValue + amount);
    }

    public void SetValue(int newValue)
    {
        if (newValue == currentValue) return;

        currentValue = newValue;
        OnValueChanged?.Invoke();

        if (currentValue == 0) OnReachedMin?.Invoke();
    }

    public void ResetLevel()
    {
        SetValue(startingValue);
    }

    public void WinLevel()
    {
        int currentSceneIndex = SceneManager.GetActiveScene().buildIndex;
        SceneManager.LoadScene(currentSceneIndex + 1);
    }

}

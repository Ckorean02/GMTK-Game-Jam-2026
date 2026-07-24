using UnityEngine;
using UnityEngine.Events;

public class CountdownStateMachine : MonoBehaviour
{
    public static CountdownStateMachine Instance { get; private set; }

    [SerializeField] private int startingValue = 8;

    private int currentValue;
    public int CurrentValue => currentValue;

    public UnityEvent<int> OnValueChanged;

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
        OnValueChanged?.Invoke(currentValue);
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
        OnValueChanged?.Invoke(currentValue);
    }

    public void ResetToStart()
    {
        SetValue(startingValue);
    }

}

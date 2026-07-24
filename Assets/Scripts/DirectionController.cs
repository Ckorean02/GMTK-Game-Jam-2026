using System;
using UnityEngine;
using UnityEngine.UI;

public enum Direction
{
    Up,
    Down,
    Left,
    Right
}

public class DirectionController : MonoBehaviour
{
    [SerializeField] private Button upButton;
    [SerializeField] private Button downButton;
    [SerializeField] private Button leftButton;
    [SerializeField] private Button rightButton;

    public static event Action<Direction> OnDirectionClicked;

    private void Start()
    {
        upButton.onClick.AddListener(() => OnDirectionClicked?.Invoke(Direction.Up));
        downButton.onClick.AddListener(() => OnDirectionClicked?.Invoke(Direction.Down));
        leftButton.onClick.AddListener(() => OnDirectionClicked?.Invoke(Direction.Left));
        rightButton.onClick.AddListener(() => OnDirectionClicked?.Invoke(Direction.Right));
    }
}

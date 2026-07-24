using System.Collections.Generic;
using UnityEngine;

public class PlayerVisual : MonoBehaviour
{
    [SerializeField] private SpriteRenderer playerRenderer;

    [Header("Number Sprites")]
    [SerializeField] private List<Sprite> numberSprites = new();

    private void Start()
    {
        StateManager.Instance.OnValueChanged += ChangeSprite;

        ChangeSprite();
    }

    private void OnDisable()
    {
        StateManager.Instance.OnValueChanged -= ChangeSprite;
    }

    // Listener for OnValueChanged event
    private void ChangeSprite()
    {
        playerRenderer.sprite = numberSprites[StateManager.Instance.CurrentValue];
    }
}

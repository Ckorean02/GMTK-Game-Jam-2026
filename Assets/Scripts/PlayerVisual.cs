using System.Collections.Generic;
using UnityEngine;

public class PlayerVisual : MonoBehaviour
{
    [SerializeField] private SpriteRenderer playerRenderer;

    [Header("Number Sprites")]
    [SerializeField] private List<Sprite> numberSprites = new();

    private void Start()
    {
        CountdownStateMachine.Instance.OnValueChanged += ChangeSprite;
    }

    private void OnDisable()
    {
        CountdownStateMachine.Instance.OnValueChanged -= ChangeSprite;
    }

    // Listener for OnValueChanged event
    private void ChangeSprite()
    {
        playerRenderer.sprite = numberSprites[CountdownStateMachine.Instance.CurrentValue];
    }
}

using System;
using System.Collections;
using UnityEngine;

public class Player : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float resetMoveSpeed = 15f;
    [SerializeField] private Transform movePoint;

    [SerializeField] private LayerMask wallLayer;
    [SerializeField] private LayerMask winLayer;
    [SerializeField] private Vector2 castSize = new Vector2(0.8f, 0.8f);

    private bool wasMoving = false;
    private bool resetting = false;
    private Vector3 startingPoint;

    private void OnDisable()
    {
        DirectionController.OnDirectionClicked -= MoveTargetPoint;
        StateManager.Instance.OnReachedMin -= WhenPlayerReachesZero;
    }


    void Start()
    {
        movePoint.parent = null;

        startingPoint = transform.position;

        DirectionController.OnDirectionClicked += MoveTargetPoint;
        StateManager.Instance.OnReachedMin += WhenPlayerReachesZero;
    }

    private void Update()
    {
        transform.position = Vector3.MoveTowards(transform.position, movePoint.position, (resetting ? resetMoveSpeed : moveSpeed) * Time.deltaTime);

        // When Player reaches target, count down
        bool isMoving = Vector3.Distance(transform.position, movePoint.position) >= .05f;

        if (wasMoving && !isMoving)
        {
            if (resetting)
            {
                resetting = false;
                StateManager.Instance.ResetLevel();
            }
            else
            {
                StateManager.Instance.CountDown();
            }
        }

        // Fix for when player ends at starting location
        if (!wasMoving && !isMoving && resetting)
        {
            resetting = false;
            StateManager.Instance.ResetLevel();
        }

        wasMoving = isMoving;
    }

    private void MoveTargetPoint(Direction direction)
    {
        // Only move when not moving
        if (Vector3.Distance(transform.position, movePoint.position) >= .05f) return;

        Vector3 dir;
        switch (direction)
        {
            case Direction.Up:
                dir = Vector3.up;
                break;
            case Direction.Down:
                dir = Vector3.down;
                break;
            case Direction.Left:
                dir = Vector3.left;
                break;
            case Direction.Right:
                dir = Vector3.right;
                break;
            default:
                dir = Vector3.zero;
                break;
        }

        // Stop at wall
        float distance = StateManager.Instance.CurrentValue;

        RaycastHit2D hit = Physics2D.BoxCast(movePoint.position, castSize, 0f, dir, distance, wallLayer);

        if (hit.collider == null)
        {
            movePoint.position += dir * distance;
        }
        else if (hit.distance >= 1)
        {
            float safeDistance = Mathf.Floor(hit.distance);
            movePoint.position += dir * safeDistance;
        } else
        {
            return; // Don't trigger a move if moving into wall already
        }

        PlayMoveSFX();
    }

    private void WhenPlayerReachesZero()
    {
        if (Physics2D.OverlapBox(transform.position, castSize, 0f, winLayer) != null)
        {
            StateManager.Instance.WinLevel();

            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.PlayWinSFX();
            }

        }
        else
        {
            ResetMovePoint();

            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.PlayLoseSFX();
            }
        }
    }

    public void ResetMovePoint()
    {
        movePoint.position = startingPoint;
        resetting = true;
    }

    public void PlayMoveSFX()
    {
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayMoveSFX(resetting);
        }
    }
}

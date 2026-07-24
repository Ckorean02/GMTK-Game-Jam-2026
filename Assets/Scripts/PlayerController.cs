using System.Collections;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private Transform movePoint;

    [SerializeField] private LayerMask wallLayer;

    private void OnEnable()
    {
        DirectionController.OnDirectionClicked += MovePlayer;
    }

    private void OnDisable()
    {
        DirectionController.OnDirectionClicked -= MovePlayer;
    }

    void Start()
    {
        movePoint.parent = null;
    }

    private void Update()
    {
        transform.position = Vector3.MoveTowards(transform.position, movePoint.position, moveSpeed * Time.deltaTime);
    }

    private void MovePlayer(Direction direction)
    {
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

        movePoint.position += dir * CountdownStateMachine.Instance.CurrentValue;

    }
}

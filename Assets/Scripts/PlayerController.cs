using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private Transform movePoint;

    [SerializeField] private LayerMask wallLayer;

    private float horizontalInput;
    private float verticalInput;
    private float moveDistance;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        movePoint.parent = null;
    }

    // Update is called once per frame
    void Update()
    {
        // Update Player position
        transform.position = Vector3.MoveTowards(transform.position, movePoint.position, moveSpeed * Time.deltaTime);

        // Check if Player is ready to move again
        if (Vector3.Distance(transform.position, movePoint.position) <= .05f)
        {   
            // Horizontal Movement
            horizontalInput = Input.GetAxisRaw("Horizontal");
            if (Mathf.Abs(horizontalInput) == 1f)
            {
                movePoint.position += new Vector3(horizontalInput, 0f, 0f);
            }

            // Vertical Movement
            verticalInput = Input.GetAxisRaw("Vertical");
            if (Mathf.Abs(verticalInput) == 1f)
            {
                movePoint.position += new Vector3(0f, verticalInput, 0f);
            }
        }
    }
}

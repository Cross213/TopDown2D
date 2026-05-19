using UnityEngine;

public class PlayerMoviment : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    [SerializeField] private float moveSpeed = 1f;

    private PlayerControl playerControls;

    private Vector2 movement;
    private Rigidbody2D rb;
    private Animator myAnimator;

    private void Awake()
    {
        playerControls = new PlayerControl();
        rb = GetComponent<Rigidbody2D>();
        myAnimator = GetComponent<Animator>();

    }

    private void OnEnable()
    {
        playerControls.Enable();



    }

    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()

    {
        PlayerInput();

    }

    private void FixedUpdate()
    {
        Move();

    }
    private void PlayerInput()
    {
        movement = playerControls.Movement.Move.ReadValue<Vector2>();

        Debug.Log(movement.x);
        
        myAnimator.SetFloat("moveX", movement.x);
        myAnimator.SetFloat("moveY", movement.y);
    }

    private void Move()
    {
        rb.MovePosition(rb.position + movement * (moveSpeed * Time.fixedDeltaTime));


    }
}

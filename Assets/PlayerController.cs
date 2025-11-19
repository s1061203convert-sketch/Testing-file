using UnityEngine;

public class PlayerMove : MonoBehaviour
{
    public float moveSpeed = 5f;      
    public float jumpForce = 5f;      
    
    [Header("�a���˴��]�w")]
    public LayerMask groundLayer;      
    public Transform groundCheck;      
    public float groundCheckRadius = 0.2f; 

    public float rotateSpeed = 10f;    

    private Rigidbody rb;
    private Vector3 input;
    private bool jumpRequested;
    private bool isGrounded; 

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        if (rb == null)
        {
            Debug.LogError("PlayerMove: Rigidbody component not found! Please add one.");
        }
        else
        {
            rb.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
        }
    }

    void Update()
    {
        float x = Input.GetAxisRaw("Horizontal");
        float z = Input.GetAxisRaw("Vertical");
        input = new Vector3(x, 0f, z).normalized;

        
        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            jumpRequested = true;
        }
    }

    void FixedUpdate()
    {
        
        isGrounded = Physics.OverlapSphere(groundCheck.position, groundCheckRadius, groundLayer).Length > 0;

        
        Vector3 move = input * moveSpeed * Time.fixedDeltaTime;
        rb.MovePosition(rb.position + move);

        
        if (input.magnitude > 0.1f)
        {
            Quaternion targetRot = Quaternion.LookRotation(input, Vector3.up);
            rb.rotation = Quaternion.Slerp(rb.rotation, targetRot, rotateSpeed * Time.fixedDeltaTime);
        }

        
        if (jumpRequested && isGrounded) 
        {
            Vector3 v = rb.linearVelocity;
            v.y = 0f; 
            rb.linearVelocity = v;
            rb.AddForce(Vector3.up * jumpForce, ForceMode.VelocityChange);
            jumpRequested = false; 
        }
        else if (jumpRequested && !isGrounded)
        {
            
            jumpRequested = false; 
        }
        
       

    
    void OnDrawGizmosSelected()
    {
        if (groundCheck != null)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
        }
    }
}
}
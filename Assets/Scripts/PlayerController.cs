using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
public class PlayerController : MonoBehaviour
{
    private Rigidbody playerRb;
    private Transform playerTrans;
    public Transform cam;

    private MeleeCombat meleeCombatScript;

    private Vector3 playerForwardDir;

    [SerializeField] private float walkingSpeed;
    [SerializeField] private float sprintingSpeed;
    [SerializeField] private float playerTurningSpeed;
    [SerializeField] private float jumpForce;
    
    private Vector2 movementInput;
    private Vector3 moveDirection;
    private bool isSprinting;
    private float sprintStopTimer;

    

    private bool isOnGround;

    public Animator playerAnim;


    private float playerCoyoteTime = 0.2f;
    private float playerCoyoteTImeCounter;
    private float playerJumpBuffer = 0.2f;
    private float playerJumpBufferCounter;

    


    void Start()
    {
        playerRb = gameObject.GetComponent<Rigidbody>();
        playerTrans = gameObject.GetComponent<Transform>();
        meleeCombatScript = gameObject.GetComponent<MeleeCombat>();




    }


    void FixedUpdate()
    {
        playerForwardDir = (playerTrans.position - cam.position); // player faces where the camera is 
        playerForwardDir.y = 0;
        playerForwardDir = playerForwardDir.normalized;

        Vector3 playerRightDir = cam.right;
        playerRightDir.y = 0;
        playerRightDir = playerRightDir.normalized;




        moveDirection = (movementInput.y * playerForwardDir) + (movementInput.x * playerRightDir);


        float currentSpeed = isSprinting ? sprintingSpeed : walkingSpeed;

        if (moveDirection.magnitude > 0.01f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(moveDirection);
            Quaternion newRotation = Quaternion.RotateTowards(playerRb.rotation, targetRotation, playerTurningSpeed * Time.deltaTime);
            playerRb.MoveRotation(newRotation);

        }


        if (isOnGround )
        {

            playerRb.linearVelocity = new Vector3(moveDirection.x * currentSpeed,
                playerRb.linearVelocity.y, moveDirection.z * currentSpeed);


        }

        if (meleeCombatScript.playerIsAttacking && isOnGround)
        {
            playerRb.linearVelocity = new Vector3(
                0f,
                playerRb.linearVelocity.y,
                0f);

            return;
        }





    }
    private void Update()
    {
        UpdateAnimator();

        if (isOnGround)
        {

            playerCoyoteTImeCounter = playerCoyoteTime;

        }
        else
        {

            playerCoyoteTImeCounter -= Time.deltaTime;

        }

        playerJumpBufferCounter -= Time.deltaTime;
        if (playerJumpBufferCounter > 0f && playerCoyoteTImeCounter > 0f && 
            !meleeCombatScript.playerIsAttacking)
        {
            Jump();
        }
        
    }

    void UpdateAnimator()
    {
        Vector3 flatVelocity = playerRb.linearVelocity;
        flatVelocity.y = 0f;

        playerAnim.SetFloat("Speed", flatVelocity.magnitude, 0.1f, Time.deltaTime);
        playerAnim.SetBool("Grounded", isOnGround);

        bool isMoving = movementInput.sqrMagnitude > 0.001f;
        bool isRunnig = isSprinting && isMoving && isOnGround;

        if (isRunnig)
        {
            sprintStopTimer = 0.08f;

        }
        else
        {
            sprintStopTimer -= Time.deltaTime;
        }

        if (sprintStopTimer > 0f && !isMoving && isOnGround)
        {

            playerAnim.SetTrigger("Stopped");
            sprintStopTimer = 0f;


        }


    }



    private void Jump()
    {
        playerCoyoteTImeCounter = 0f;
        playerJumpBufferCounter = 0f;
        isOnGround = false;
        playerAnim.SetTrigger("Jump");
        playerRb.linearVelocity = new Vector3(playerRb.linearVelocity.x, 0f, playerRb.linearVelocity.z);
        playerRb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);


    }

    public void OnMoving(InputAction.CallbackContext context)
    {



        movementInput = context.ReadValue<Vector2>();





    }
    public void OnJump(InputAction.CallbackContext context)
    {

        if (context.performed && !meleeCombatScript.playerIsAttacking)
        {

            playerJumpBufferCounter = playerJumpBuffer;

        }


    }

    public void OnSprinting(InputAction.CallbackContext context)
    {


        if (context.performed )
        {

            isSprinting = true;
        }
        if (context.canceled)
        {

            isSprinting = false;

        }



    }


    private void OnCollisionEnter(Collision collision)
    {
        if (collision.collider.CompareTag("Ground"))
        {

            isOnGround = true;



        }



    }

    private void OnCollisionExit(Collision collision)
    {
        if (collision.collider.CompareTag("Ground"))
        {
            isOnGround = false;
        }
    }


}

using System.Net.NetworkInformation;
using UnityEngine;
using UnityEngine.InputSystem;

public class CameraBehaviour : MonoBehaviour
{
    private PlayerController playerControllerScript;

    private Vector2 lookInput;

    private float yaw;
    private float pitch;
    [SerializeField] private float mouseSens;

    public Transform playerBody;

    [SerializeField] private Vector3 offset;


    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        playerControllerScript = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerController>();
        
    }

    
    void Update()
    {
        yaw += lookInput.x * mouseSens * Time.deltaTime;
        pitch -= lookInput.y * mouseSens * Time.deltaTime;
        pitch = Mathf.Clamp(pitch, 7f, 32f);

        //playerBody.localRotation = Quaternion.Euler(0f, yaw, 0f);

        

        Quaternion cameraRotation = Quaternion.Euler(pitch, yaw, 0f);
        transform.position = playerBody.position + cameraRotation * offset;
        transform.rotation = cameraRotation;
        
        




    }

    

    public void OnLook(InputAction.CallbackContext context)
    {

        lookInput = context.ReadValue<Vector2>();
        
    
    }
}

using Unity.Cinemachine;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class FreeCamController : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private float camSpeed = 40f;
    [SerializeField] private float verticalSpeed = 10f;

    [Header("Mouse Settings")]
    [SerializeField] private float lookSensitivity = 0.5f;

    private Vector2 moveInput;
    private Vector2 lookInput;
    private Vector3 verticalMovement = Vector3.zero;

    public CinemachineCamera freeCam;
    public InputSystem_Actions.FlyCamActions freeCamActions;
    [SerializeField] private InputActionReference moveAction;
    [SerializeField] private InputActionReference lookAction;
    [SerializeField] private InputActionReference upAction;
    [SerializeField] private InputActionReference downAction;
    [SerializeField] private InputActionReference toggleFreeCamAction;

    public static FreeCamController instance;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }

    }

    private void OnEnable()
    {

        moveAction.action.performed += handleMoveInput;
        moveAction.action.canceled += handleMoveInput;

        lookAction.action.performed += handleLookInput;
        lookAction.action.canceled += handleLookInput;

        upAction.action.performed += handleMoveUpInput;
        upAction.action.canceled += handleMoveUpInput;

        downAction.action.performed += handleMoveDownInput;
        downAction.action.canceled += handleMoveDownInput;
    }

    private void OnDisable()
    {

        moveAction.action.performed -= handleMoveInput;
        moveAction.action.canceled -= handleMoveInput;

        lookAction.action.performed -= handleLookInput;
        lookAction.action.canceled -= handleLookInput;

        upAction.action.performed -= handleMoveUpInput;
        upAction.action.canceled -= handleMoveUpInput;

        downAction.action.performed -= handleMoveDownInput;
        downAction.action.canceled -= handleMoveDownInput;
    }


    private void Update()
    {
        MoveCamera();
    }

    public void handleMoveInput(InputAction.CallbackContext context)
    {
        moveInput = context.ReadValue<Vector2>();
    }

    public void handleLookInput(InputAction.CallbackContext context)
    {
        lookInput = context.ReadValue<Vector2>();
    }

    public void handleMoveUpInput(InputAction.CallbackContext context)
    {
            if (context.performed)
            {
                verticalMovement = Vector3.up;
            }
            else
            {
                verticalMovement = Vector3.zero;
            }
    }

    public void handleMoveDownInput(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            verticalMovement = Vector3.down;
        }
        else
        {
            verticalMovement = Vector3.zero;
        }
    }

    public void MoveCamera()
    {
        if (!PlayerController.instance.freeCam)
            return;

        Vector3 forwardMovement = Vector3.Normalize(transform.forward) * moveInput.y * camSpeed * Time.deltaTime;
        Vector3 rightMovement = Vector3.Normalize(transform.right) * moveInput.x * camSpeed * Time.deltaTime;

        transform.position += forwardMovement + rightMovement + (verticalMovement * verticalSpeed * Time.deltaTime);
    }

}

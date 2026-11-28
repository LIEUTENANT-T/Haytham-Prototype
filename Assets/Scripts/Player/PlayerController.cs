using Abertay.Analytics;
using System.Collections;
using System.Collections.Generic;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

public class PlayerController : MonoBehaviour
{
    [Header("Speed")]
    [SerializeField] private float m_moveSpeed = 8f;

    [Header("Jump")]
    [SerializeField] private float m_jumpForce = 8f;
    [SerializeField] private float m_gravity = -10f;
    [SerializeField] private float m_initialFallVelocity = -2f;
    private InputAction m_jumpInput;

    [Header("References")]
    public CinemachineCamera m_fpsCamera;
    public Transform m_mainCamera;
    private InputAction m_moveAction;
    [SerializeField] InputActionReference m_quitAction;
    [SerializeField] InputActionReference m_freeCamAction;

    [SerializeField] private LayerMask m_tutorialLayerMask;

    [HideInInspector] public CharacterController m_characterController;
    private Vector2 m_moveInput;
    private float m_verticalVelocity;

    public bool freeCam = false;

    public Transform m_respawnPoint;

    public static PlayerController instance;

    private void Awake()
    { 
        if (instance == null)
        {
            instance = this;
        }

        m_characterController = GetComponent<CharacterController>();
        m_moveAction = InputSystem.actions.FindAction("Move");
        m_jumpInput = InputSystem.actions.FindAction("Jump");
        
    }

    private void OnEnable()
    {
        m_moveAction.performed += StoreMovementInput;
        m_moveAction.canceled += StoreMovementInput;

        m_jumpInput.started += Jump;
        m_quitAction.action.performed += QuitGame;

        m_freeCamAction.action.performed += HandleFreeCamToggle;
    }

    private void OnDisable()
    {
        m_moveAction.performed -= StoreMovementInput;
        m_moveAction.canceled -= StoreMovementInput;

        m_jumpInput.performed -= Jump;
        m_quitAction.action.performed -= QuitGame;

        m_freeCamAction.action.performed -= HandleFreeCamToggle;
    }


    // Update is called once per frame
    void Update()
    {
        HandleMovement();
        HandleGravity();
        CheckForTutorial();
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.tag == "Hazard")
        {
            Die();
        }
    }

    private void StoreMovementInput(InputAction.CallbackContext context)
    {
        m_moveInput = context.ReadValue<Vector2>();
    }

    private void HandleMovement()
    {
        if (freeCam)
            return;

        var move = m_mainCamera.TransformDirection(new Vector3(m_moveInput.x, 0, m_moveInput.y));
        var currentSpeed = m_moveSpeed;
        var movement = move * currentSpeed;
        movement.y = m_verticalVelocity;

        m_characterController.Move(movement * Time.deltaTime);
    }

    private void Jump(InputAction.CallbackContext context)
    {
        if (freeCam)
            return;

        if (m_characterController.isGrounded)
        {
            m_verticalVelocity = m_jumpForce;
        }
    }

    private void HandleGravity()
    {
        if (m_characterController.isGrounded && m_verticalVelocity < 0)
        {
            m_verticalVelocity = m_initialFallVelocity;
        }

        m_verticalVelocity += m_gravity * Time.deltaTime;
    }

    private void Die()
    {

        Dictionary<string, object> data = new Dictionary<string, object>();
        data.Add("PlayerPos", transform.position);

        AnalyticsManager.SendCustomEvent("Player Death", data);
        Debug.Log("Dead");

        m_characterController.enabled = false;
        transform.position = m_respawnPoint.position;
        m_characterController.enabled = true;

    }

    private void CheckForTutorial()
    {
        var ray = new Ray(m_mainCamera.transform.position, m_mainCamera.transform.forward);
        if (Physics.Raycast(ray.origin, ray.direction, out RaycastHit hit, 5, m_tutorialLayerMask))
        {
            var tutorial = hit.transform.GetComponent<TutorialPopups>();

            UIManager.Instance.m_popUpText.enabled = true;

            UIManager.Instance.m_popUpText.text = tutorial.m_tutorialText;
        }
        else
        {
            UIManager.Instance.m_popUpText.enabled = false;
        }
    }

    private void QuitGame(InputAction.CallbackContext context)
    {
        Application.Quit();
    }

    private void HandleFreeCamToggle(InputAction.CallbackContext context)
    {
        if (freeCam)
        {
            m_fpsCamera.Priority = 1;
            FreeCamController.instance.freeCam.Priority = 0;
            freeCam = false;
        }
        else
        {
            m_fpsCamera.Priority = 0;
            FreeCamController.instance.freeCam.Priority = 1;
            freeCam = true;
        }

    }
}

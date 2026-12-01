using Abertay.Analytics;
using System.Collections;
using System.Collections.Generic;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

public class PlayerController : MonoBehaviour   ///---THIS SCRIPT CONTROLS THE PLAYER'S MOVEMENTS/INPUTS ETC---
{
    [Header("Movement")]
    [SerializeField] private float m_moveSpeed = 8f; //The speed at which the player moves

    [Header("Jump")]
    [SerializeField] private float m_jumpForce = 8f; //The force of the player's jump
    [SerializeField] private float m_gravity = -10f; //The gravity value applied to the player
    [SerializeField] private float m_initialFallVelocity = -2f; //Initial downward force applied when falling 

    [Header("References")]
    public CinemachineCamera m_fpsCamera;
    public Transform m_mainCamera;
    [SerializeField] private InputActionReference m_moveAction; //The move action found on the player action map
    [SerializeField] private InputActionReference m_quitAction; //The quit action found on the player action map
    [SerializeField] private InputActionReference m_freeCamAction; //The freecam action found on the player action map
    [SerializeField] private InputActionReference m_jumpAction; //The jump action found on the player action map
    [SerializeField] private LayerMask m_tutorialLayerMask; //Layer mask used for Raycast to detect tutorial orbs

    [HideInInspector] public CharacterController m_characterController; 
    private Vector2 m_moveInput; //Move input vector from 
    private float m_verticalVelocity; //The player's current vertical velocity

    public bool freeCam = false; //Is the player in freecam mode?

    public Transform m_respawnPoint; //The point at which the player respawns after death

    public static PlayerController instance; 

    private void Awake()
    { 
        if (instance == null)
        {
            instance = this;
        }

        m_characterController = GetComponent<CharacterController>();
        
    }

    private void OnEnable()
    {
        m_moveAction.action.performed += StoreMovementInput; //Calls the StoreMovementInput function when the move action is performed
        m_moveAction.action.canceled += StoreMovementInput; //Calls the StoreMovementInput function when the move action is cancelled

        m_jumpAction.action.started += Jump; //Calls the Jump function when the jump action is started
        m_quitAction.action.performed += QuitGame; //Calls the QuitGame function when the Quit action is performed

        //m_freeCamAction.action.performed += HandleFreeCamToggle; //Calls the HandleFreeCamToggle function when the FreeCam action is performed
    }

    private void OnDisable() //Unsubscribe from input events when disabled
    {
        m_moveAction.action.performed -= StoreMovementInput; 
        m_moveAction.action.canceled -= StoreMovementInput;

        m_jumpAction.action.performed -= Jump;
        m_quitAction.action.performed -= QuitGame;

        //m_freeCamAction.action.performed -= HandleFreeCamToggle;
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
        if (collision.gameObject.tag == "Hazard") //If the player collides with a hazard, kill the player
        {
            Die();
        }
    }

    private void StoreMovementInput(InputAction.CallbackContext context) //Stores the current movement input acquired from the move action
    {
        m_moveInput = context.ReadValue<Vector2>();
    }

    private void HandleMovement()
    {
        if (freeCam) //If the player is in freecam mode, do not process player movement
            return;

        var move = m_mainCamera.TransformDirection(new Vector3(m_moveInput.x, 0, m_moveInput.y)); //Calculates the movement direction based on the player's input
        var movement = move * m_moveSpeed; //Apply the movement speed
        movement.y = m_verticalVelocity; //Apply vertical velocity

        m_characterController.Move(movement * Time.deltaTime); //Move the character based on the calculated movement
    }

    private void Jump(InputAction.CallbackContext context)
    {
        if (freeCam) //If the player is in freecam mode, do not process the jump
            return;

        if (m_characterController.isGrounded) //Apply the jump force to the player if they are grounded, performing the jump
        {
            m_verticalVelocity = m_jumpForce;
        }
    }

    private void HandleGravity() 
    {
        if (m_characterController.isGrounded && m_verticalVelocity < 0) //if the player is grounded, apply the initial fall velocity to the player
        {
            m_verticalVelocity = m_initialFallVelocity;
        }

        m_verticalVelocity += m_gravity * Time.deltaTime; //Add the gravity value to the vertical velocity
    }

    private void Die() //DIsables the character controller, respawns the player at their current checkpoint
    {

        Dictionary<string, object> data = new Dictionary<string, object>();
        data.Add("PlayerPos", transform.position);

        AnalyticsManager.SendCustomEvent("Player Death", data);
        Debug.Log("Dead");

        m_characterController.enabled = false;
        transform.position = m_respawnPoint.position;
        m_characterController.enabled = true;

    }

    private void CheckForTutorial() //Used to detect tutorial orbs infront of the player
    {
        var ray = new Ray(m_mainCamera.transform.position, m_mainCamera.transform.forward); 
        if (Physics.Raycast(ray.origin, ray.direction, out RaycastHit hit, 5, m_tutorialLayerMask)) //If the ray hits an object on the tutorial layer, enable to tutorial pop up text for that tutorial orb
        {
            var tutorial = hit.transform.GetComponent<TutorialPopups>();

            UIManager.Instance.m_popUpText.enabled = true;

            UIManager.Instance.m_popUpText.text = tutorial.m_tutorialText;
        }
        else //If the ray does not hit an object on the tutorial layer, disable the pop up text
        {
            UIManager.Instance.m_popUpText.enabled = false;
        }
    }

    private void QuitGame(InputAction.CallbackContext context) //Quit the application
    {
        Application.Quit();
    }

   /* private void HandleFreeCamToggle(InputAction.CallbackContext context) //Toggles between the player camera and the free camera when the freeCam input is presssed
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

    } */
}

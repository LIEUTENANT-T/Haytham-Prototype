using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using Abertay.Analytics;
using System.Collections.Generic;

public class ObjectPlacer : MonoBehaviour ///---THIS SCRIPT CONTROLS THE OBJECT PLACEMENT SYSTEM---
{
    public bool placementMode = false; //Is the player currently in placement mode?

    [Header("Input References")]
    [SerializeField] InputActionReference m_placementModeInput; //The placement mode input on the player action map
    [SerializeField] InputActionReference m_placeObjectInput; //The place object input on the player action map
    [SerializeField] InputActionReference m_clearObjectsInput; //The clear objects input on the player action map

    [Header("Placement Parameters")] 
    [SerializeField] private GameObject m_placeableObjectPrefab; //The prefab object to be instatiate when the player places and object
    [SerializeField] private GameObject m_previewObjectPrefab; //The preview object prefab which is shown when the player is in placement mode.
    [SerializeField] private Camera m_playerCamera; //The player's camera
    [SerializeField] private LayerMask m_placementSurfaceLayerMask; //The layer mask used for the raycast to detect surfaces which objects can be placed on

    [Header("Preview Materials")]
    [SerializeField] private Material m_previewMaterial; //The material of the preview object
    [SerializeField] private Color validColour; //Colour to apply when the placement position is valid
    [SerializeField] private Color invalidColour; //Colour to apply when the placement position is invalid

    [Header("Raycast Parameters")]
    [SerializeField] private float m_placementDistance; //The distance from the player at which to start the raycast
    [SerializeField] private float m_raycastStartVerticalOffset; //Vertical offset applied to the beginning of the raycast
    [SerializeField] private float m_raycastDistance; //The distance at which objects can be placed

    private GameObject m_previewObject = null; //The preview object which is shown when the player is in placement mode
    private Vector3 m_currentPlacementPosition; //The current position at which the object will be placed if the place object input is entered
    private bool m_validPreviewState = false; //Is the current placement position a valid placement points

    [SerializeField] private List<GameObject> m_placedObjects = new List<GameObject>(); //A list of all objects placed by the player

    public static ObjectPlacer instance; 

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
    }

    private void OnEnable()
    {
        m_placementModeInput.action.started += TogglePlacementMode; //Calls the TogglePlacementMode function when the placement mode action is started
        m_placeObjectInput.action.started += PlaceObject; //Calls the PlaceObject function when the place object action is started
        m_clearObjectsInput.action.started += ClearObjects; //Calls the ClearObjects function when the clear objects action is started
        
    }

    private void OnDisable() //unsubscribe from input events when disabled
    {
        m_placementModeInput.action.started -= TogglePlacementMode;
        m_placeObjectInput.action.started -= PlaceObject;
        m_clearObjectsInput.action.started -= ClearObjects;
    }

    void Update()
    {
        if (placementMode) //update the current placement position when in placement mode
        {
            UpdateCurrentPlacementPosition();

            if (CanPlaceObject()) //If the player can place an object at the current placement position, set the preview state to valid
            {
                SetValidPreviewState();
            }
            else //If the player cannot place an object at the current placement position, set the preview state to invalid
            {
                SetInvalidPreviewState();
            }
        }
    }

    private void UpdateCurrentPlacementPosition()
    {
        Vector3 cameraForward = new Vector3(m_playerCamera.transform.forward.x, 0f, m_playerCamera.transform.forward.z);  //Get the forward direction of the camera
        cameraForward.Normalize();

        Vector3 startPos = m_playerCamera.transform.position + (cameraForward * m_placementDistance); //The start position of the raycast is calculated using the player's position, the camera's forward direction, and the placementDistance variable
        startPos.y += m_raycastStartVerticalOffset; //Apply the vertical offset to the raycast's start position

        RaycastHit hitInfo;
        if (Physics.Raycast(startPos, Vector3.down, out hitInfo, m_raycastDistance, m_placementSurfaceLayerMask)) //If the raycast hits a placement surface, set the current placement position to the hit point
        {
            m_currentPlacementPosition = hitInfo.point;
        }

        Quaternion rotation = Quaternion.Euler(-90f, m_playerCamera.transform.eulerAngles.y, 0f); //Calculate the rotation of the object
        m_previewObject.transform.position = m_currentPlacementPosition; //Set the position of the prewview object to the current placement position
        m_previewObject.transform.rotation = rotation; //Apply the rotation to the preview object
    }

    private bool CanPlaceObject()
    {
        if (m_previewObject == null) //If the prevew object is null, return false
            return false;

        return m_previewObject.GetComponentInChildren<ValidPlacementChecker>().isValid; //If the preview object's position is valid, return true
    }

    private void SetValidPreviewState() //Set the colour of the preview material to the valid colour
    {
        m_previewMaterial.color = validColour;
        m_validPreviewState = true;
    }

    private void SetInvalidPreviewState() //Set the colour of the preview material to the invalid colour
    {
        m_previewMaterial.color = invalidColour;
        m_validPreviewState = false;
    }

    private void TogglePlacementMode(InputAction.CallbackContext context) //Called when the placement mode input is entered
    {
        if (placementMode) //if the player is currently in placement mode, exit placement mode and destroy the preview object
        {
            Debug.Log("ExitPlacementMode");

            Destroy(m_previewObject);
            m_previewObject = null;
            placementMode = false;
        }
        else if (!placementMode) //If the player is not in placement mode, enter placement mode and instantiate the preview object
        {
            Debug.Log("EnterPlacementMode");

            Quaternion rotation = Quaternion.Euler(0f, m_playerCamera.transform.eulerAngles.y, 0f);
            m_previewObject = Instantiate(m_previewObjectPrefab, m_currentPlacementPosition, rotation, transform);
            placementMode = true;
        }
    }

    private void PlaceObject(InputAction.CallbackContext context) //Called when the place object input is entered
    {
        if (!placementMode || !m_validPreviewState) //If the player is not in placement mode, or the preview object is in an invalid position, return
            return;

        Quaternion rotation = Quaternion.Euler(-90f, m_playerCamera.transform.eulerAngles.y, 0f); //Get the rotation of the object to be instantiated
        var placedObject = Instantiate(m_placeableObjectPrefab, m_currentPlacementPosition, rotation, transform); //Place the object

        m_placedObjects.Add(placedObject); //Add the placed object to the list of placed objects

        Dictionary<string, object> data = new Dictionary<string, object>(); //Create a dictionary for use with the abertay analytics system
        data.Add("MirrorPosition", placedObject.transform.position); //Add the mirror's current position to the 

        AnalyticsManager.SendCustomEvent("Mirror Placed", data); //Record the Mirror Placed event in the analytics manager
    }

    private void ClearObjects(InputAction.CallbackContext context) //Called when the clear objects input is enteredd
    {
        if (!placementMode) //If the player is not in placement mode, return
            return;

        foreach (GameObject obj in m_placedObjects) //For each object in the list of placed objects, destroy the object
        {
            if (obj != null)
            {
                Destroy(obj);
            }
        }

        m_placedObjects.RemoveAll(obj => obj != null); //Remove all destroyed objects from the list

        Dictionary<string, object> data = new Dictionary<string, object>(); //Create a dictionary for use with the abertay analytics manager
        data.Add ("Player Position", PlayerController.instance.transform.position); //Add the player position to the dictionary

        AnalyticsManager.SendCustomEvent("Mirrors Reset", data); //Record the Mirrors Reset event in the Analytics Manager
    }
}

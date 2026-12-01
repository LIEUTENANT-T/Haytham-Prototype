using System.Collections.Generic;
using UnityEngine;

public class ValidPlacementChecker : MonoBehaviour ///---THIS SCRIPT CHECKS IF THE PLACEMENT POSITION OF MIRRORS IS VALID
{
    [SerializeField] private LayerMask m_invalidLayers; //Layermask including all layers that are invalid for placement

    public bool isValid { get; private set; } = true; //Is the current placement position valid
    [SerializeField] private List<Collider> m_collidingObjects = new List<Collider>(); //List all objects colliding with the preview object

    private void OnTriggerEnter(Collider other) //If the preview object is colliding with an object on an invalid layer, add any colliding objects to a list and set isValid to false
    {
        if (((1 << other.gameObject.layer) & m_invalidLayers) != 0) 
        {
            m_collidingObjects.Add(other);
            isValid = false;
        }
    }

    private void OnTriggerExit(Collider other) //If the preview object stops colliding with an object on an invalid layer, remove the previously colliding objects from the list and set isValid to true if there are no more colliding objects
    {
        if (((1 << other.gameObject.layer) & m_invalidLayers) != 0)
        {
            m_collidingObjects.Remove(other);
            isValid = m_collidingObjects.Count <= 0;
        }
    }
}

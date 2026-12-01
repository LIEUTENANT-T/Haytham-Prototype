using NUnit.Framework;
using System.Collections.Generic;
using System.Net.NetworkInformation;
using System.Runtime.CompilerServices;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering;

public class shotAnglePreview : MonoBehaviour ///---THIS SCRIPT CONTROLS THE REFLECTION ANGLE INDICATOR LASER---
{
    [Header("Indicator Settings")]
    public LayerMask layerMask; //The layer mask that the ray will interact with
    public float range; //The range of the laser indicator
    public int m_reflectionMax; //The max number of reflections the laser indicator can make

    private LineRenderer m_lineRenderer; //The line renderer component of the laser
    private RaycastHit hit; //The raycast hit point

    private Ray m_ray; 
    private Vector3 m_direction; //The direction of the ray

    private void Start()
    {
        m_lineRenderer = GetComponent<LineRenderer>();
    }

    private void LateUpdate()
    {
        m_ray = new Ray(transform.position, PlayerController.instance.m_mainCamera.forward);

        m_lineRenderer.positionCount = 1; //Sets the position count of the line to 1 (two vertices on the line)
        m_lineRenderer.SetPosition(0, transform.position); //Sets the first vertex position in the line to the current transform position

        float remainingRange = range; //Set the remaining range of the laser indicator to the max range value

        for (int i = 0; i < m_reflectionMax; i++) //Loop through the max number of reflections
        {
            if (Physics.Raycast(m_ray.origin, m_ray.direction, out hit, remainingRange, layerMask)) //If the ray collides with a mirror, increment the position count, and set the added vertex to the hit point
            {
                m_lineRenderer.positionCount += 1;
                m_lineRenderer.SetPosition(m_lineRenderer.positionCount - 1, hit.point);

                remainingRange -= Vector3.Distance(m_ray.origin, hit.point); //Reduce the remaining range by the distance travelled by the ray

                m_ray = new Ray(hit.point, Vector3.Reflect(m_ray.direction, hit.normal)); //Create a new ray, reflectingf off of the hit point of the previous


            }
            else //If the ray does not collide with a mirror, increment the position count and set a new position at the end of the ray's range
            {
                m_lineRenderer.positionCount += 1;
                m_lineRenderer.SetPosition(m_lineRenderer.positionCount - 1, m_ray.origin + (m_ray.direction * remainingRange));
            }
        }

        if (Physics.Raycast(transform.position, transform.forward, out hit, remainingRange)) //If the ray hits a mirror, Show the preview laser
        {   
            if (hit.transform.CompareTag("Mirror"))
            {

                Color visibleColour = new Color(0, 1, 0, 1);

                m_lineRenderer.startColor = visibleColour;
                m_lineRenderer.endColor = visibleColour;
            }
            else //If the ray does not collide with a mirror, hide the preview laser
            {
                Color hiddenColour = new Color(1, 0, 0, 0); 

                m_lineRenderer.startColor = hiddenColour;
                m_lineRenderer.endColor = hiddenColour;
            }
        }
    }
}
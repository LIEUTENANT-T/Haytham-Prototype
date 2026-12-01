using UnityEngine;
using UnityEngine.InputSystem;
using Abertay.Analytics;
using System.Collections.Generic;

public class GunController : MonoBehaviour ///---THIS SCRIPT CONTROLS THE PLAYER'S GUN AND THE INPUTS RELATED TO FIRING IT---
{
    [SerializeField] Projectile m_firedProjectile; //The Projectile script on the instantiated Projectile
    [SerializeField] Transform m_projectileSpawnPosition; //The spawn position of the fired projectile
    [SerializeField] private Transform m_cameraTransform; //The transform of the camera 
    [SerializeField] private InputActionReference m_shootAction; //The shoot action on the player's action map

    private int bulletsFired; //The number of bullets the player has fired (used for analytics)

    private void OnEnable() 
    {
        m_shootAction.action.performed += Shoot; //Calls the shoot function when the shoot action is performed
    }

    private void OnDisable() //Unsubscribe from input events when disabled
    {
        m_shootAction.action.performed -= Shoot;
    }

    private void Shoot(InputAction.CallbackContext context) //Called when the shoot action is performed
    {
        if (ObjectPlacer.instance.placementMode) //if the player is in placement mode, return
            return;

        bulletsFired++; //Increment bullets fired

        Dictionary<string, object> data = new Dictionary<string, object>(); //Create a dictionary for use with the analytics manager
        data.Add("PlayerPos", transform.position); //Add the player position variable to the dictionary, tracking the transform position of the player
        data.Add("BulletCount", bulletsFired); //Add the player's bullet count variable to the dictionary, tracking how many bullets have been fired by the player

        AnalyticsManager.SendCustomEvent("Bullet Fired", data); //Record the bullet fired event in the analytics manager.

        Vector3 direction = m_cameraTransform.forward; //Set the projectile direction to the camera's forward transform
        Projectile projectile = Instantiate(m_firedProjectile, m_projectileSpawnPosition.position, Quaternion.identity); //Instantiate the projectile at the projectile spawn position
        projectile.Shoot(direction.normalized); //Fire the projectile
    }
}

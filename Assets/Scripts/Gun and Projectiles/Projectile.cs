using System.Diagnostics.CodeAnalysis;
using UnityEngine;

public class Projectile : MonoBehaviour ///---THIS SCRIPT CONTROLS THE PROJECTILES FIRED BY THE PLAYER AND THEIR REFLECTIONS
{
    [SerializeField] Rigidbody rb;
    [SerializeField] float m_projectileSpeed;
    [SerializeField] float m_projectileLifetime = 5f;
    private float m_currentLifespan;

    [SerializeField] int m_projectileCharge;

    private Vector3 direction;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        UIManager.Instance.m_chargeCount.enabled = true; //When the projectile is created, display it's current charge count on the player's HUD
        m_currentLifespan = m_projectileLifetime; //Set the current lifespan to the max projectile lifetime
    }

    // Update is called once per frame
    void Update()
    {

        m_currentLifespan -= Time.deltaTime; //Reduce the projectiles lifespan over time

        if (m_currentLifespan < 0) //Destroy the projectile if it's lifetime expires
        {
            Destroy(this.gameObject);
        }

        UIManager.Instance.m_chargeCount.text = ("Charge: " + m_projectileCharge.ToString()); //Update the charge count text to reflect current projectile charge
    }

    private void OnCollisionEnter(Collision collision) 
    {
        if (collision.gameObject.tag == "Mirror") //When the projectile collides with a mirror, add to it's charge and reflect
        {
            var firstContact = collision.contacts[0]; //The first contact point of the projectile and the mirror
            var mirror = collision.gameObject.GetComponent<Mirror>(); //Get the mirror script from the mirror if there is one
            m_projectileCharge++; //Increment projectile charge
            if (mirror != null) //If the mirror has a mirror script, calculate the new reflected velocity, factoring in the "intended" angle of the reflection. The intended angle is a value applied to defaultly-placed mirrors which is designed to reduce the precision required from players
            {
                Vector3 newVelocity = (Vector3.Reflect(direction, firstContact.normal) + mirror.intendedDirection) * 0.5f;
                Shoot(newVelocity); //Fire the projectile along it's new, reflected velocity
            }
            else //If the mirror has no intended angle, reflect purely off of the surface normal and fire along the new reflected direction
            {
                Vector3 newVelocity = Vector3.Reflect(direction, firstContact.normal); 
                Shoot(newVelocity);
            }


            m_currentLifespan = m_projectileLifetime; //Reset the projectiles lifespan when reflecting
        }
        if (collision.gameObject.tag == "Teleport") //If the projectile collides with a teleport surface, set the player's position to the position of the collision
        {
            PlayerController.instance.m_characterController.enabled = false; 
            PlayerController.instance.gameObject.transform.position = this.transform.position;
            PlayerController.instance.m_characterController.enabled = true;

            Destroy(this.gameObject); //destroy the projectile
        }
        if (collision.gameObject.tag != "Teleport" && collision.gameObject.tag != "Mirror" && collision.gameObject.tag != "Forcefield") //If the projectile collides with any other surface, destroy the projectile
        {
            Destroy(this.gameObject);
        }
    }

    private void OnTriggerEnter(Collider other) 
    {

        if (other.gameObject.tag == "Forcefield") //if the projectile collides with a forcefield trigger, check if it matches the required charge of the forcefield
        {
            Forcefield field = other.gameObject.GetComponent<Forcefield>();

            if (m_projectileCharge < field.m_requiredCharge) //If it does not meet the required charge value, destroy the projectile
            {
                Destroy(this.gameObject);
            }
        }
    }

    public void Shoot(Vector3 direction) //Fire the projectile along the applied direction
    {
        this.direction = direction;
        rb.linearVelocity = this.direction * m_projectileSpeed;
    }

    private void OnDestroy() //Disable the charge counter UI when the projectile is destroyed
    {
        UIManager.Instance.m_chargeCount.enabled = false;
    }
}

using UnityEngine;

public class Projectile : MonoBehaviour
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
        UIManager.Instance.m_chargeCount.enabled = true;
        m_currentLifespan = m_projectileLifetime;
    }

    // Update is called once per frame
    void Update()
    {

        m_currentLifespan -= Time.deltaTime;

        if (m_currentLifespan < 0)
        {
            Destroy(this.gameObject);
        }

        UIManager.Instance.m_chargeCount.text = ("Charge: " + m_projectileCharge.ToString());
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.tag == "Mirror")
        {
            var firstContact = collision.contacts[0];
            var mirror = collision.gameObject.GetComponent<Mirror>();
            m_projectileCharge++;
            if (mirror != null)
            {
                Vector3 newVelocity = (Vector3.Reflect(direction, firstContact.normal) + mirror.intendedDirection) * 0.5f;
                Shoot(newVelocity);
            }
            else
            {
                Vector3 newVelocity = Vector3.Reflect(direction, firstContact.normal);
                Shoot(newVelocity);
            }


            m_currentLifespan = m_projectileLifetime;
        }
        if (collision.gameObject.tag == "Teleport")
        {
            PlayerController.instance.m_characterController.enabled = false;
            PlayerController.instance.gameObject.transform.position = this.transform.position;
            PlayerController.instance.m_characterController.enabled = true;

            Destroy(this.gameObject);
        }
        if (collision.gameObject.tag != "Teleport" && collision.gameObject.tag != "Mirror" && collision.gameObject.tag != "Forcefield")
        {
            Destroy(this.gameObject);
        }
    }

    private void OnTriggerEnter(Collider other)
    {

        if (other.gameObject.tag == "Forcefield")
        {
            Forcefield field = other.gameObject.GetComponent<Forcefield>();

            if (m_projectileCharge < field.m_requiredCharge)
            {
                Destroy(this.gameObject);
            }
        }
    }

    public void Shoot(Vector3 direction)
    {
        this.direction = direction;
        rb.linearVelocity = this.direction * m_projectileSpeed;
    }

    private void OnDestroy()
    {
        UIManager.Instance.m_chargeCount.enabled = false;
    }
}

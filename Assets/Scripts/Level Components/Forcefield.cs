using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class Forcefield : MonoBehaviour ///---THIS SCRIPT CONTROLS THE FORCEFIELDS WHICH PREVENT PROJECTILES FROM PASSING WITHOUT SUFFICIENT CHARGE
{
    public int m_requiredCharge; //The minimum charge value required by projectiles to pass through the field
    [SerializeField] private TextMeshProUGUI m_requiredChargeText; //The text object which displays the required charge of the forcefield

    private void Start()
    {
        m_requiredChargeText.text = m_requiredCharge.ToString(); //Set the required charge text
    }
}

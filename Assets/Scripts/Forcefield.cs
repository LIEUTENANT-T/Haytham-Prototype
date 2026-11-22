using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class Forcefield : MonoBehaviour
{
    public int m_requiredCharge; //The minimum charge value required by projectiles to pass through the field
    [SerializeField] private TextMeshProUGUI m_requiredChargeText;

    private void Start()
    {
        m_requiredChargeText.text = m_requiredCharge.ToString();
    }
}

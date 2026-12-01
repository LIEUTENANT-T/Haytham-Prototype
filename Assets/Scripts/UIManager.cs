using UnityEngine;
using TMPro;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance; 
    public TextMeshProUGUI m_popUpText; //The pop up text object used to display tutorials
    public TextMeshProUGUI m_chargeCount; //The text object used to display projectile charge count

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
    }


}

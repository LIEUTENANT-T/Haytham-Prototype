using UnityEngine;

public class CheckpointTrigger : MonoBehaviour
{
    [SerializeField] private Transform m_checkpointPos;

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject == PlayerController.instance.gameObject)
        {
            PlayerController.instance.m_respawnPoint = m_checkpointPos;
        }
    }
}

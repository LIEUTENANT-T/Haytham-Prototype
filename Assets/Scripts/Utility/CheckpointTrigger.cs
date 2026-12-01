using UnityEngine;

public class CheckpointTrigger : MonoBehaviour ///---THIS SCRIPT CONTROLS THE GAME'S CHECKPOINTS
{
    [SerializeField] private Transform m_checkpointPos; //The position that the player's respawn point should be set to

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject == PlayerController.instance.gameObject) //If the player enters the trigger, set their respawn point to the checkpoint position
        {
            PlayerController.instance.m_respawnPoint = m_checkpointPos;
        }
    }
}

using UnityEngine;

public class CursorController : MonoBehaviour ///---THIS SCRIPT IS USED TO LOCK AND HIDE THE CURSOR WHILE PLAYING
{
    private void Awake() //Lock the cursor to the game window and hide it 
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }
}

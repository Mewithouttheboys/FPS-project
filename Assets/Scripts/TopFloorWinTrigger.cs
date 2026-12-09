using UnityEngine;

public class TopFloorWinTrigger : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            WinHandler winHandler = other.GetComponent<WinHandler>();
            if (winHandler != null)
            {
                winHandler.StartWinCountdown();
            }
        }
    }
}
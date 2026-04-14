using TMPro;
using UnityEngine;

public class Countdown : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI countdownText;
    [SerializeField] private GameObject uiPanel; 

    private void Update()
    {
        if (GameHandler.Instance == null) return;
        
        if (GameHandler.Instance.IsGamePlaying() || GameHandler.Instance.IsGameFinished())
        {
            countdownText.gameObject.SetActive(false); 
            if (uiPanel != null) uiPanel.SetActive(false);
        }
        else if (GameHandler.Instance.IsCountdownToStartActive())
        {
            if (uiPanel != null) uiPanel.SetActive(true);
            countdownText.gameObject.SetActive(true);
            countdownText.text = "Starting in: " + Mathf.Ceil(GameHandler.Instance.GetCountdownToStartTimer()).ToString();
        }
        else 
        {
            if (uiPanel != null) uiPanel.SetActive(true);
            countdownText.gameObject.SetActive(true);

            if (GameHandler.Instance.isLocalPlayerReady)
            {
                countdownText.text = "Waiting for all players...";
            }
            else
            {
                countdownText.text = "Press 'SPACE' when ready!";
            }
        }
    }
}